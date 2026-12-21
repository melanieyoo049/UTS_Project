import { useRouter } from 'expo-router';
import { SymbolView } from 'expo-symbols';
import { useState } from 'react';
import {
  ActivityIndicator,
  KeyboardAvoidingView,
  Platform,
  Pressable,
  ScrollView,
  StyleSheet,
  Text,
  TextInput,
  View,
} from 'react-native';
import { SafeAreaView } from 'react-native-safe-area-context';

import { ThemedText } from '@/components/themed-text';
import { ThemedView } from '@/components/themed-view';
import { Spacing } from '@/constants/theme';
import { useAuth } from '@/context/AuthContext';
import { useTheme } from '@/hooks/use-theme';
import { login as apiLogin, register as apiRegister } from '@/services/api';

type AuthMode = 'login' | 'register';
type LoginRoleMode = 'member' | 'admin';

function getInitials(name: string): string {
  const parts = name.trim().split(/\s+/).filter(Boolean);
  if (parts.length === 0) return 'U';
  if (parts.length === 1) return parts[0].slice(0, 2).toUpperCase();
  return (parts[0][0] + parts[1][0]).toUpperCase();
}

export default function AccountScreen() {
  const { user, loading: authLoading, isAdmin, login, logout } = useAuth();
  const theme = useTheme();
  const router = useRouter();

  const [mode, setMode] = useState<AuthMode>('login');
  const [roleMode, setRoleMode] = useState<LoginRoleMode>('member');
  const [identifier, setIdentifier] = useState('');
  const [name, setName] = useState('');
  const [username, setUsername] = useState('');
  const [email, setEmail] = useState('');
  const [password, setPassword] = useState('');
  const [showPassword, setShowPassword] = useState(false);
  const [submitting, setSubmitting] = useState(false);
  const [error, setError] = useState('');
  const [successMsg, setSuccessMsg] = useState('');

  const switchMode = (nextMode: AuthMode) => {
    setMode(nextMode);
    setError('');
    setSuccessMsg('');
    setPassword('');
  };

  const handleLogin = async () => {
    setError('');
    setSuccessMsg('');

    if (!identifier.trim() || !password) {
      setError('Username/email dan password wajib diisi.');
      return;
    }

    try {
      setSubmitting(true);
      const res = await apiLogin(identifier.trim(), password);
      if (res.success && res.token && res.user) {
        if (roleMode === 'admin' && res.user.role !== 'admin') {
          setError('Akun ini bukan akun Administrator. Masuk melalui mode Pengunjung.');
          return;
        }
        await login(res.token, res.user);
        setPassword('');
        router.push('/');
      } else {
        setError(res.message || 'Gagal masuk. Periksa kembali akunmu.');
      }
    } catch {
      setError('Gagal terhubung ke server. Periksa koneksi dan EXPO_PUBLIC_API_URL.');
    } finally {
      setSubmitting(false);
    }
  };

  const handleRegister = async () => {
    setError('');
    setSuccessMsg('');

    if (!name.trim() || !username.trim() || !email.trim() || !password) {
      setError('Semua kolom wajib diisi.');
      return;
    }

    if (password.length < 6) {
      setError('Password minimal terdiri dari 6 karakter.');
      return;
    }

    try {
      setSubmitting(true);
      const res = await apiRegister(name.trim(), username.trim(), email.trim(), password);
      if (res.success) {
        const createdIdentifier = username.trim();
        setName('');
        setUsername('');
        setEmail('');
        setPassword('');
        setMode('login');
        setRoleMode('member');
        setIdentifier(createdIdentifier);
        setSuccessMsg('Pendaftaran berhasil! Silakan masuk dengan akun barumu.');
      } else {
        setError(res.message || 'Pendaftaran gagal.');
      }
    } catch {
      setError('Gagal terhubung ke server. Periksa koneksi dan EXPO_PUBLIC_API_URL.');
    } finally {
      setSubmitting(false);
    }
  };

  const handleLogout = async () => {
    setError('');
    setSuccessMsg('');
    await logout();
  };

  if (authLoading) {
    return (
      <ThemedView style={styles.centered}>
        <ActivityIndicator size="large" color="#10B981" />
      </ThemedView>
    );
  }

  if (user) {
    return (
      <ThemedView style={styles.screen}>
        <SafeAreaView style={styles.safeArea} edges={['top']}>
          <ScrollView contentContainerStyle={styles.scrollContent}>
            <View style={styles.header}>
              <ThemedText type="subtitle" style={styles.headerTitle}>
                Profil Akun
              </ThemedText>
              <ThemedText type="small" themeColor="textSecondary">
                Informasi akun perpustakaan yang sedang aktif di perangkat ini.
              </ThemedText>
            </View>

            <View
              style={[
                styles.profileCard,
                {
                  backgroundColor: theme.backgroundElement,
                  borderColor: theme.backgroundSelected,
                },
              ]}>
              <View style={styles.avatar}>
                <Text style={styles.avatarText}>{getInitials(user.name)}</Text>
              </View>

              <ThemedText type="subtitle" style={styles.profileName}>
                {user.name}
              </ThemedText>
              <ThemedText type="small" themeColor="textSecondary">
                @{user.username}
              </ThemedText>

              <View style={[styles.roleBadge, isAdmin ? styles.adminBadge : styles.memberBadge]}>
                <Text style={[styles.roleBadgeText, { color: isAdmin ? '#D97706' : '#10B981' }]}>
                  {isAdmin ? 'Administrator' : 'Pengunjung Perpustakaan'}
                </Text>
              </View>

              <View
                style={[
                  styles.infoBox,
                  {
                    backgroundColor: theme.background,
                    borderColor: theme.backgroundSelected,
                  },
                ]}>
                <View style={styles.infoRow}>
                  <ThemedText type="small" themeColor="textSecondary">
                    Email
                  </ThemedText>
                  <ThemedText type="smallBold">{user.email}</ThemedText>
                </View>
                <View style={styles.infoRow}>
                  <ThemedText type="small" themeColor="textSecondary">
                    Username
                  </ThemedText>
                  <ThemedText type="smallBold">{user.username}</ThemedText>
                </View>
              </View>
            </View>

            <View style={styles.actionsColumn}>
              <Pressable
                onPress={() => router.push('/')}
                style={[
                  styles.secondaryButton,
                  {
                    backgroundColor: theme.backgroundElement,
                    borderColor: theme.backgroundSelected,
                  },
                ]}>
                <SymbolView
                  name={{ ios: 'books.vertical', android: 'library_books', web: 'library_books' }}
                  tintColor="#10B981"
                  size={18}
                />
                <ThemedText type="smallBold">Jelajahi Katalog Buku</ThemedText>
              </Pressable>

              {!isAdmin && (
                <Pressable
                  onPress={() => router.push('/borrowings')}
                  style={[
                    styles.secondaryButton,
                    {
                      backgroundColor: theme.backgroundElement,
                      borderColor: theme.backgroundSelected,
                    },
                  ]}>
                  <SymbolView
                    name={{ ios: 'book.closed', android: 'menu_book', web: 'menu_book' }}
                    tintColor="#10B981"
                    size={18}
                  />
                  <ThemedText type="smallBold">Lihat Pinjaman Saya</ThemedText>
                </Pressable>
              )}

              <Pressable
                onPress={handleLogout}
                style={({ pressed }) => [styles.logoutButton, pressed && styles.pressed]}>
                <SymbolView
                  name={{
                    ios: 'rectangle.portrait.and.arrow.right',
                    android: 'logout',
                    web: 'logout',
                  }}
                  tintColor="#F43F5E"
                  size={18}
                />
                <Text style={styles.logoutButtonText}>Keluar dari Akun</Text>
              </Pressable>
            </View>
          </ScrollView>
        </SafeAreaView>
      </ThemedView>
    );
  }

  return (
    <ThemedView style={styles.screen}>
      <SafeAreaView style={styles.safeArea} edges={['top']}>
        <KeyboardAvoidingView
          style={styles.flex}
          behavior={Platform.OS === 'ios' ? 'padding' : undefined}>
          <ScrollView
            contentContainerStyle={styles.scrollContent}
            keyboardShouldPersistTaps="handled">
            <View
              style={[
                styles.authCard,
                {
                  backgroundColor: theme.backgroundElement,
                  borderColor: theme.backgroundSelected,
                },
              ]}>
              <View style={styles.authHeader}>
                <View style={styles.iconCircle}>
                  <SymbolView
                    name={{ ios: 'person.circle', android: 'account_circle', web: 'account_circle' }}
                    tintColor="#10B981"
                    size={30}
                  />
                </View>
                <ThemedText type="subtitle" style={styles.authTitle}>
                  {mode === 'login' ? 'Masuk ke Perpustakaan' : 'Daftar Akun Baru'}
                </ThemedText>
                <ThemedText type="small" themeColor="textSecondary" style={styles.authSubtitle}>
                  {mode === 'login'
                    ? 'Masuk untuk meminjam buku dan memantau riwayat peminjamanmu.'
                    : 'Buat akun pengunjung agar bisa langsung meminjam buku.'}
                </ThemedText>
              </View>

              <View
                style={[
                  styles.segmentContainer,
                  {
                    backgroundColor: theme.background,
                    borderColor: theme.backgroundSelected,
                  },
                ]}>
                <Pressable
                  onPress={() => switchMode('login')}
                  style={[styles.segmentButton, mode === 'login' && styles.segmentActive]}>
                  <Text
                    style={[
                      styles.segmentText,
                      { color: mode === 'login' ? '#052E16' : theme.textSecondary },
                    ]}>
                    Masuk
                  </Text>
                </Pressable>
                <Pressable
                  onPress={() => switchMode('register')}
                  style={[styles.segmentButton, mode === 'register' && styles.segmentActive]}>
                  <Text
                    style={[
                      styles.segmentText,
                      { color: mode === 'register' ? '#052E16' : theme.textSecondary },
                    ]}>
                    Daftar
                  </Text>
                </Pressable>
              </View>

              {error ? (
                <View style={[styles.alertBox, styles.alertError]}>
                  <SymbolView
                    name={{ ios: 'exclamationmark.circle', android: 'error', web: 'error' }}
                    tintColor="#F43F5E"
                    size={18}
                  />
                  <Text style={styles.alertErrorText}>{error}</Text>
                </View>
              ) : null}

              {successMsg ? (
                <View style={[styles.alertBox, styles.alertSuccess]}>
                  <SymbolView
                    name={{ ios: 'checkmark.circle', android: 'check_circle', web: 'check_circle' }}
                    tintColor="#10B981"
                    size={18}
                  />
                  <Text style={styles.alertSuccessText}>{successMsg}</Text>
                </View>
              ) : null}

              {mode === 'login' ? (
                <View style={styles.form}>
                  <View style={styles.roleRow}>
                    <Pressable
                      onPress={() => setRoleMode('member')}
                      style={[
                        styles.roleChip,
                        {
                          backgroundColor:
                            roleMode === 'member' ? 'rgba(16, 185, 129, 0.16)' : theme.background,
                          borderColor:
                            roleMode === 'member' ? '#10B981' : theme.backgroundSelected,
                        },
                      ]}>
                      <Text
                        style={[
                          styles.roleChipText,
                          { color: roleMode === 'member' ? '#10B981' : theme.textSecondary },
                        ]}>
                        Pengunjung
                      </Text>
                    </Pressable>
                    <Pressable
                      onPress={() => setRoleMode('admin')}
                      style={[
                        styles.roleChip,
                        {
                          backgroundColor:
                            roleMode === 'admin' ? 'rgba(245, 158, 11, 0.16)' : theme.background,
                          borderColor:
                            roleMode === 'admin' ? '#F59E0B' : theme.backgroundSelected,
                        },
                      ]}>
                      <Text
                        style={[
                          styles.roleChipText,
                          { color: roleMode === 'admin' ? '#D97706' : theme.textSecondary },
                        ]}>
                        Admin
                      </Text>
                    </Pressable>
                  </View>

                  <View style={styles.field}>
                    <ThemedText type="smallBold">Username atau Email</ThemedText>
                    <TextInput
                      value={identifier}
                      onChangeText={setIdentifier}
                      autoCapitalize="none"
                      autoCorrect={false}
                      placeholder="Contoh: budi atau budi@email.com"
                      placeholderTextColor={theme.textSecondary}
                      style={[
                        styles.input,
                        {
                          backgroundColor: theme.background,
                          borderColor: theme.backgroundSelected,
                          color: theme.text,
                        },
                      ]}
                    />
                  </View>

                  <View style={styles.field}>
                    <ThemedText type="smallBold">Password</ThemedText>
                    <View
                      style={[
                        styles.passwordBox,
                        {
                          backgroundColor: theme.background,
                          borderColor: theme.backgroundSelected,
                        },
                      ]}>
                      <TextInput
                        value={password}
                        onChangeText={setPassword}
                        secureTextEntry={!showPassword}
                        placeholder="Masukkan password"
                        placeholderTextColor={theme.textSecondary}
                        style={[styles.passwordInput, { color: theme.text }]}
                      />
                      <Pressable onPress={() => setShowPassword((prev) => !prev)} hitSlop={8}>
                        <SymbolView
                          name={
                            showPassword
                              ? { ios: 'eye.slash', android: 'visibility_off', web: 'visibility_off' }
                              : { ios: 'eye', android: 'visibility', web: 'visibility' }
                          }
                          tintColor={theme.textSecondary}
                          size={18}
                        />
                      </Pressable>
                    </View>
                  </View>

                  <Pressable
                    onPress={handleLogin}
                    disabled={submitting}
                    style={({ pressed }) => [styles.submitButton, pressed && styles.pressed]}>
                    {submitting ? (
                      <ActivityIndicator size="small" color="#052E16" />
                    ) : (
                      <Text style={styles.submitButtonText}>Masuk</Text>
                    )}
                  </Pressable>
                </View>
              ) : (
                <View style={styles.form}>
                  <View style={styles.field}>
                    <ThemedText type="smallBold">Nama Lengkap</ThemedText>
                    <TextInput
                      value={name}
                      onChangeText={setName}
                      placeholder="Contoh: Budi Santoso"
                      placeholderTextColor={theme.textSecondary}
                      style={[
                        styles.input,
                        {
                          backgroundColor: theme.background,
                          borderColor: theme.backgroundSelected,
                          color: theme.text,
                        },
                      ]}
                    />
                  </View>

                  <View style={styles.field}>
                    <ThemedText type="smallBold">Username</ThemedText>
                    <TextInput
                      value={username}
                      onChangeText={setUsername}
                      autoCapitalize="none"
                      autoCorrect={false}
                      placeholder="Contoh: budi123"
                      placeholderTextColor={theme.textSecondary}
                      style={[
                        styles.input,
                        {
                          backgroundColor: theme.background,
                          borderColor: theme.backgroundSelected,
                          color: theme.text,
                        },
                      ]}
                    />
                  </View>

                  <View style={styles.field}>
                    <ThemedText type="smallBold">Email</ThemedText>
                    <TextInput
                      value={email}
                      onChangeText={setEmail}
                      autoCapitalize="none"
                      keyboardType="email-address"
                      autoCorrect={false}
                      placeholder="Contoh: budi@email.com"
                      placeholderTextColor={theme.textSecondary}
                      style={[
                        styles.input,
                        {
                          backgroundColor: theme.background,
                          borderColor: theme.backgroundSelected,
                          color: theme.text,
                        },
                      ]}
                    />
                  </View>

                  <View style={styles.field}>
                    <ThemedText type="smallBold">Password</ThemedText>
                    <View
                      style={[
                        styles.passwordBox,
                        {
                          backgroundColor: theme.background,
                          borderColor: theme.backgroundSelected,
                        },
                      ]}>
                      <TextInput
                        value={password}
                        onChangeText={setPassword}
                        secureTextEntry={!showPassword}
                        placeholder="Minimal 6 karakter"
                        placeholderTextColor={theme.textSecondary}
                        style={[styles.passwordInput, { color: theme.text }]}
                      />
                      <Pressable onPress={() => setShowPassword((prev) => !prev)} hitSlop={8}>
                        <SymbolView
                          name={
                            showPassword
                              ? { ios: 'eye.slash', android: 'visibility_off', web: 'visibility_off' }
                              : { ios: 'eye', android: 'visibility', web: 'visibility' }
                          }
                          tintColor={theme.textSecondary}
                          size={18}
                        />
                      </Pressable>
                    </View>
                  </View>

                  <Pressable
                    onPress={handleRegister}
                    disabled={submitting}
                    style={({ pressed }) => [styles.submitButton, pressed && styles.pressed]}>
                    {submitting ? (
                      <ActivityIndicator size="small" color="#052E16" />
                    ) : (
                      <Text style={styles.submitButtonText}>Daftar Akun</Text>
                    )}
                  </Pressable>
                </View>
              )}
            </View>
          </ScrollView>
        </KeyboardAvoidingView>
      </SafeAreaView>
    </ThemedView>
  );
}

const styles = StyleSheet.create({
  flex: {
    flex: 1,
  },
  screen: {
    flex: 1,
  },
  safeArea: {
    flex: 1,
  },
  centered: {
    flex: 1,
    alignItems: 'center',
    justifyContent: 'center',
  },
  scrollContent: {
    padding: Spacing.three,
    paddingBottom: Spacing.five,
    gap: Spacing.three,
  },
  header: {
    gap: 4,
  },
  headerTitle: {
    fontSize: 22,
    lineHeight: 28,
  },
  profileCard: {
    borderRadius: 18,
    borderWidth: 1,
    padding: Spacing.four,
    alignItems: 'center',
    gap: 6,
  },
  avatar: {
    width: 68,
    height: 68,
    borderRadius: 999,
    backgroundColor: '#10B981',
    alignItems: 'center',
    justifyContent: 'center',
    marginBottom: 4,
  },
  avatarText: {
    color: '#052E16',
    fontSize: 24,
    fontWeight: '800',
  },
  profileName: {
    fontSize: 20,
  },
  roleBadge: {
    marginTop: 4,
    marginBottom: Spacing.two,
    paddingHorizontal: 12,
    paddingVertical: 4,
    borderRadius: 999,
    borderWidth: 1,
  },
  memberBadge: {
    backgroundColor: 'rgba(16, 185, 129, 0.14)',
    borderColor: 'rgba(16, 185, 129, 0.35)',
  },
  adminBadge: {
    backgroundColor: 'rgba(245, 158, 11, 0.14)',
    borderColor: 'rgba(245, 158, 11, 0.35)',
  },
  roleBadgeText: {
    fontSize: 12,
    fontWeight: '700',
  },
  infoBox: {
    width: '100%',
    borderRadius: 12,
    borderWidth: 1,
    padding: 12,
    gap: 10,
  },
  infoRow: {
    flexDirection: 'row',
    justifyContent: 'space-between',
    alignItems: 'center',
  },
  actionsColumn: {
    gap: Spacing.two,
  },
  secondaryButton: {
    flexDirection: 'row',
    alignItems: 'center',
    gap: 10,
    borderRadius: 12,
    borderWidth: 1,
    padding: 14,
  },
  logoutButton: {
    flexDirection: 'row',
    alignItems: 'center',
    justifyContent: 'center',
    gap: 8,
    borderRadius: 12,
    borderWidth: 1,
    borderColor: 'rgba(244, 63, 94, 0.35)',
    backgroundColor: 'rgba(244, 63, 94, 0.1)',
    padding: 14,
    marginTop: 4,
  },
  logoutButtonText: {
    color: '#F43F5E',
    fontSize: 14,
    fontWeight: '700',
  },
  authCard: {
    borderRadius: 18,
    borderWidth: 1,
    padding: Spacing.three,
    gap: Spacing.three,
  },
  authHeader: {
    alignItems: 'center',
    gap: 6,
  },
  iconCircle: {
    width: 56,
    height: 56,
    borderRadius: 16,
    backgroundColor: 'rgba(16, 185, 129, 0.14)',
    alignItems: 'center',
    justifyContent: 'center',
  },
  authTitle: {
    fontSize: 20,
    textAlign: 'center',
  },
  authSubtitle: {
    textAlign: 'center',
    lineHeight: 19,
  },
  segmentContainer: {
    flexDirection: 'row',
    borderRadius: 12,
    borderWidth: 1,
    padding: 4,
    gap: 4,
  },
  segmentButton: {
    flex: 1,
    paddingVertical: 9,
    borderRadius: 8,
    alignItems: 'center',
  },
  segmentActive: {
    backgroundColor: '#10B981',
  },
  segmentText: {
    fontSize: 13,
    fontWeight: '700',
  },
  alertBox: {
    flexDirection: 'row',
    alignItems: 'center',
    gap: 8,
    padding: 12,
    borderRadius: 12,
    borderWidth: 1,
  },
  alertError: {
    backgroundColor: 'rgba(244, 63, 94, 0.12)',
    borderColor: 'rgba(244, 63, 94, 0.35)',
  },
  alertSuccess: {
    backgroundColor: 'rgba(16, 185, 129, 0.12)',
    borderColor: 'rgba(16, 185, 129, 0.35)',
  },
  alertErrorText: {
    flex: 1,
    color: '#BE123C',
    fontSize: 13,
  },
  alertSuccessText: {
    flex: 1,
    color: '#047857',
    fontSize: 13,
  },
  form: {
    gap: Spacing.two,
  },
  roleRow: {
    flexDirection: 'row',
    gap: 8,
  },
  roleChip: {
    flex: 1,
    borderWidth: 1,
    borderRadius: 10,
    paddingVertical: 8,
    alignItems: 'center',
  },
  roleChipText: {
    fontSize: 13,
    fontWeight: '700',
  },
  field: {
    gap: 6,
  },
  input: {
    borderWidth: 1,
    borderRadius: 10,
    paddingHorizontal: 12,
    height: 44,
    fontSize: 14,
  },
  passwordBox: {
    flexDirection: 'row',
    alignItems: 'center',
    borderWidth: 1,
    borderRadius: 10,
    paddingHorizontal: 12,
    height: 44,
    gap: 8,
  },
  passwordInput: {
    flex: 1,
    fontSize: 14,
  },
  submitButton: {
    backgroundColor: '#10B981',
    borderRadius: 12,
    paddingVertical: 13,
    alignItems: 'center',
    marginTop: 6,
  },
  submitButtonText: {
    color: '#052E16',
    fontSize: 14,
    fontWeight: '700',
  },
  pressed: {
    opacity: 0.8,
  },
});
