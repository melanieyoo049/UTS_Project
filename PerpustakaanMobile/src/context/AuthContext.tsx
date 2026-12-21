import AsyncStorage from '@react-native-async-storage/async-storage';
import React, { createContext, useCallback, useContext, useEffect, useState } from 'react';

import { getProfile, User } from '@/services/api';

const TOKEN_KEY = 'melani_token';
const USER_KEY = 'melani_user';

export interface AuthContextValue {
  token: string | null;
  user: User | null;
  loading: boolean;
  isAdmin: boolean;
  login: (newToken: string, userData: User) => Promise<void>;
  logout: () => Promise<void>;
}

const AuthContext = createContext<AuthContextValue | undefined>(undefined);

/**
 * Provides authentication state, persisted session loading via AsyncStorage,
 * and login/logout helpers to the mobile application.
 */
export function AuthProvider({ children }: { children: React.ReactNode }) {
  const [token, setToken] = useState<string | null>(null);
  const [user, setUser] = useState<User | null>(null);
  const [loading, setLoading] = useState(true);

  const clearSession = useCallback(async () => {
    setToken(null);
    setUser(null);
    await AsyncStorage.multiRemove([TOKEN_KEY, USER_KEY]);
  }, []);

  useEffect(() => {
    let active = true;

    async function hydrateSession() {
      try {
        const [[, savedToken], [, savedUser]] = await AsyncStorage.multiGet([
          TOKEN_KEY,
          USER_KEY,
        ]);

        if (!active) return;

        if (!savedToken) {
          return;
        }

        setToken(savedToken);

        if (savedUser) {
          try {
            setUser(JSON.parse(savedUser) as User);
          } catch {
            await AsyncStorage.removeItem(USER_KEY);
          }
        }

        const res = await getProfile(savedToken);
        if (!active) return;

        if (res.success && res.data) {
          setUser(res.data);
          await AsyncStorage.setItem(USER_KEY, JSON.stringify(res.data));
        } else if (res.status === 401 || res.status === 403) {
          await clearSession();
        }
      } catch {
        // Keep cached session during temporary network/server errors.
      } finally {
        if (active) {
          setLoading(false);
        }
      }
    }

    hydrateSession();

    return () => {
      active = false;
    };
  }, [clearSession]);

  const login = useCallback(async (newToken: string, userData: User) => {
    setToken(newToken);
    setUser(userData);
    await AsyncStorage.multiSet([
      [TOKEN_KEY, newToken],
      [USER_KEY, JSON.stringify(userData)],
    ]);
  }, []);

  const logout = useCallback(async () => {
    await clearSession();
  }, [clearSession]);

  return (
    <AuthContext.Provider
      value={{
        token,
        user,
        loading,
        isAdmin: user?.role === 'admin',
        login,
        logout,
      }}
    >
      {children}
    </AuthContext.Provider>
  );
}

/**
 * Returns the current authentication context. Must be called inside AuthProvider.
 */
export function useAuth(): AuthContextValue {
  const ctx = useContext(AuthContext);
  if (!ctx) {
    throw new Error('useAuth must be used within an AuthProvider');
  }
  return ctx;
}
