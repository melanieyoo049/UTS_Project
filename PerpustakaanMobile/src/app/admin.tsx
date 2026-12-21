import { useRouter } from 'expo-router';
import { SymbolView } from 'expo-symbols';
import { useState } from 'react';
import {
  ActivityIndicator,
  Pressable,
  ScrollView,
  StyleSheet,
  Text,
  View,
} from 'react-native';
import { SafeAreaView } from 'react-native-safe-area-context';

import { AdminBooksSection } from '@/components/admin/AdminBooksSection';
import { ThemedText } from '@/components/themed-text';
import { ThemedView } from '@/components/themed-view';
import { Spacing } from '@/constants/theme';
import { useAuth } from '@/context/AuthContext';
import { useTheme } from '@/hooks/use-theme';

type AdminTab = 'books' | 'borrowings' | 'members';

const TABS: { key: AdminTab; label: string }[] = [
  { key: 'books', label: 'Buku' },
  { key: 'borrowings', label: 'Pinjaman' },
  { key: 'members', label: 'Anggota' },
];

export default function AdminScreen() {
  const { user, token, isAdmin, loading } = useAuth();
  const theme = useTheme();
  const router = useRouter();
  const [activeTab, setActiveTab] = useState<AdminTab>('books');

  if (loading) {
    return (
      <ThemedView style={styles.centered}>
        <ActivityIndicator size="large" color="#10B981" />
      </ThemedView>
    );
  }

  if (!user || !token || !isAdmin) {
    return (
      <ThemedView style={styles.screen}>
        <SafeAreaView style={styles.centered} edges={['top']}>
          <View
            style={[
              styles.guardCard,
              {
                backgroundColor: theme.backgroundElement,
                borderColor: theme.backgroundSelected,
              },
            ]}>
            <View style={styles.guardIcon}>
              <SymbolView
                name={{ ios: 'lock.shield', android: 'admin_panel_settings', web: 'admin_panel_settings' }}
                tintColor="#D97706"
                size={28}
              />
            </View>
            <ThemedText type="subtitle" style={styles.guardTitle}>
              Khusus Administrator
            </ThemedText>
            <ThemedText type="small" themeColor="textSecondary" style={styles.guardDesc}>
              Halaman ini hanya dapat diakses oleh akun Administrator untuk mengelola buku,
              peminjaman, dan anggota.
            </ThemedText>
            <Pressable
              onPress={() => router.push('/account')}
              style={({ pressed }) => [styles.primaryButton, pressed && styles.pressed]}>
              <Text style={styles.primaryButtonText}>Ke Halaman Akun</Text>
            </Pressable>
          </View>
        </SafeAreaView>
      </ThemedView>
    );
  }

  return (
    <ThemedView style={styles.screen}>
      <SafeAreaView style={styles.safeArea} edges={['top']}>
        <ScrollView
          contentContainerStyle={styles.scrollContent}
          keyboardShouldPersistTaps="handled">
          <View style={styles.header}>
            <View style={styles.headerPill}>
              <SymbolView
                name={{
                  ios: 'shield.checkered',
                  android: 'admin_panel_settings',
                  web: 'admin_panel_settings',
                }}
                tintColor="#D97706"
                size={14}
              />
              <Text style={styles.headerPillText}>Mode Administrator</Text>
            </View>
            <ThemedText type="subtitle" style={styles.headerTitle}>
              Panel Admin
            </ThemedText>
            <ThemedText type="small" themeColor="textSecondary">
              Kelola katalog buku, verifikasi pengembalian, dan pantau daftar anggota.
            </ThemedText>
          </View>

          <View
            style={[
              styles.segmentContainer,
              {
                backgroundColor: theme.backgroundElement,
                borderColor: theme.backgroundSelected,
              },
            ]}>
            {TABS.map((tab) => {
              const isActive = activeTab === tab.key;
              return (
                <Pressable
                  key={tab.key}
                  onPress={() => setActiveTab(tab.key)}
                  style={[styles.segmentButton, isActive && styles.segmentActive]}>
                  <Text
                    style={[
                      styles.segmentText,
                      { color: isActive ? '#052E16' : theme.textSecondary },
                    ]}>
                    {tab.label}
                  </Text>
                </Pressable>
              );
            })}
          </View>

          {activeTab === 'books' ? (
            <AdminBooksSection token={token} />
          ) : (
            <View
              style={[
                styles.placeholderCard,
                {
                  backgroundColor: theme.backgroundElement,
                  borderColor: theme.backgroundSelected,
                },
              ]}>
              <SymbolView
                name={
                  activeTab === 'borrowings'
                    ? { ios: 'book.closed', android: 'menu_book', web: 'menu_book' }
                    : { ios: 'person.2', android: 'group', web: 'group' }
                }
                tintColor={theme.textSecondary}
                size={30}
              />
              <ThemedText type="smallBold">
                {activeTab === 'borrowings' ? 'Kelola Peminjaman' : 'Daftar Anggota'}
              </ThemedText>
              <ThemedText type="small" themeColor="textSecondary" style={styles.guardDesc}>
                Bagian ini akan kita bangun berikutnya di Tahap 5.
              </ThemedText>
            </View>
          )}
        </ScrollView>
      </SafeAreaView>
    </ThemedView>
  );
}

const styles = StyleSheet.create({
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
    padding: Spacing.three,
  },
  scrollContent: {
    padding: Spacing.three,
    paddingBottom: Spacing.five,
    gap: Spacing.three,
  },
  header: {
    gap: 6,
  },
  headerPill: {
    flexDirection: 'row',
    alignItems: 'center',
    gap: 6,
    alignSelf: 'flex-start',
    backgroundColor: 'rgba(245, 158, 11, 0.14)',
    paddingHorizontal: 10,
    paddingVertical: 4,
    borderRadius: 999,
  },
  headerPillText: {
    color: '#D97706',
    fontSize: 12,
    fontWeight: '700',
  },
  headerTitle: {
    fontSize: 22,
    lineHeight: 28,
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
  placeholderCard: {
    borderRadius: 16,
    borderWidth: 1,
    padding: Spacing.four,
    alignItems: 'center',
    gap: 8,
  },
  guardCard: {
    width: '100%',
    maxWidth: 420,
    borderRadius: 18,
    borderWidth: 1,
    padding: Spacing.four,
    alignItems: 'center',
    gap: Spacing.two,
  },
  guardIcon: {
    width: 56,
    height: 56,
    borderRadius: 16,
    backgroundColor: 'rgba(245, 158, 11, 0.14)',
    alignItems: 'center',
    justifyContent: 'center',
  },
  guardTitle: {
    fontSize: 20,
    textAlign: 'center',
  },
  guardDesc: {
    textAlign: 'center',
    lineHeight: 20,
  },
  primaryButton: {
    width: '100%',
    backgroundColor: '#10B981',
    borderRadius: 12,
    paddingVertical: 12,
    alignItems: 'center',
    marginTop: 4,
  },
  primaryButtonText: {
    color: '#052E16',
    fontSize: 14,
    fontWeight: '700',
  },
  pressed: {
    opacity: 0.8,
  },
});
