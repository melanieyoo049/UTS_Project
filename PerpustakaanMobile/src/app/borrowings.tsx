import { useFocusEffect, useRouter } from 'expo-router';
import { SymbolView } from 'expo-symbols';
import { useCallback, useState } from 'react';
import {
  ActivityIndicator,
  Pressable,
  RefreshControl,
  ScrollView,
  StyleSheet,
  Text,
  View,
} from 'react-native';
import { SafeAreaView } from 'react-native-safe-area-context';

import { BookCover } from '@/components/book-cover';
import { ThemedText } from '@/components/themed-text';
import { ThemedView } from '@/components/themed-view';
import { Spacing } from '@/constants/theme';
import { useAuth } from '@/context/AuthContext';
import { useTheme } from '@/hooks/use-theme';
import { Borrowing, getMyBorrowings } from '@/services/api';
import { calculateFine, FINE_PER_DAY, formatRupiah } from '@/utils/fine';

export default function BorrowingsScreen() {
  const [borrowings, setBorrowings] = useState<Borrowing[]>([]);
  const [loading, setLoading] = useState(false);
  const [refreshing, setRefreshing] = useState(false);
  const [error, setError] = useState('');

  const { token, user, loading: authLoading } = useAuth();
  const theme = useTheme();
  const router = useRouter();

  const loadBorrowings = useCallback(
    async (isRefresh = false) => {
      if (!token) return;
      try {
        setError('');
        if (isRefresh) {
          setRefreshing(true);
        } else {
          setLoading(true);
        }
        const res = await getMyBorrowings(token);
        if (res.success && Array.isArray(res.data)) {
          setBorrowings(res.data);
        } else {
          setError(res.message || 'Gagal memuat daftar peminjaman.');
        }
      } catch {
        setError('Gagal terhubung ke server.');
      } finally {
        setLoading(false);
        setRefreshing(false);
      }
    },
    [token]
  );

  useFocusEffect(
    useCallback(() => {
      if (token && user?.role !== 'admin') {
        loadBorrowings();
      }
    }, [token, user?.role, loadBorrowings])
  );

  const activeBorrows = borrowings.filter((b) => b.status === 'borrowed');
  const pastBorrows = borrowings.filter((b) => b.status === 'returned');
  const totalActiveFine = activeBorrows.reduce(
    (sum, item) => sum + calculateFine(item).fine,
    0
  );

  if (authLoading) {
    return (
      <ThemedView style={styles.centered}>
        <ActivityIndicator size="large" color="#10B981" />
      </ThemedView>
    );
  }

  if (!user || !token) {
    return (
      <ThemedView style={styles.screen}>
        <SafeAreaView style={styles.centered} edges={['top']}>
          <View
            style={[
              styles.promptCard,
              {
                backgroundColor: theme.backgroundElement,
                borderColor: theme.backgroundSelected,
              },
            ]}>
            <View style={styles.iconBadge}>
              <SymbolView
                name={{ ios: 'book.closed', android: 'menu_book', web: 'menu_book' }}
                tintColor="#10B981"
                size={28}
              />
            </View>
            <ThemedText type="subtitle" style={styles.promptTitle}>
              Belum Masuk
            </ThemedText>
            <ThemedText type="small" themeColor="textSecondary" style={styles.promptDesc}>
              Masuk dengan akun pengunjung untuk melihat buku yang sedang kamu pinjam dan riwayat
              pengembalian.
            </ThemedText>
            <Pressable
              onPress={() => router.push('/account')}
              style={({ pressed }) => [styles.primaryButton, pressed && styles.pressed]}>
              <Text style={styles.primaryButtonText}>Masuk / Daftar</Text>
            </Pressable>
          </View>
        </SafeAreaView>
      </ThemedView>
    );
  }

  if (user.role === 'admin') {
    return (
      <ThemedView style={styles.screen}>
        <SafeAreaView style={styles.centered} edges={['top']}>
          <View
            style={[
              styles.promptCard,
              {
                backgroundColor: theme.backgroundElement,
                borderColor: theme.backgroundSelected,
              },
            ]}>
            <ThemedText type="subtitle" style={styles.promptTitle}>
              Mode Administrator
            </ThemedText>
            <ThemedText type="small" themeColor="textSecondary" style={styles.promptDesc}>
              Akun Admin tidak memiliki daftar pinjaman pribadi. Gunakan dashboard admin untuk
              mengelola peminjaman anggota.
            </ThemedText>
            <Pressable
              onPress={() => router.push('/')}
              style={({ pressed }) => [styles.primaryButton, pressed && styles.pressed]}>
              <Text style={styles.primaryButtonText}>Lihat Katalog</Text>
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
          refreshControl={
            <RefreshControl
              refreshing={refreshing}
              onRefresh={() => loadBorrowings(true)}
              tintColor="#10B981"
            />
          }>
          <View style={styles.header}>
            <ThemedText type="subtitle" style={styles.headerTitle}>
              Buku Pinjaman Saya
            </ThemedText>
            <ThemedText type="small" themeColor="textSecondary">
              Pantau buku yang sedang kamu bawa dan riwayat pengembalianmu.
            </ThemedText>
          </View>

          {error ? (
            <View style={styles.errorBox}>
              <SymbolView
                name={{ ios: 'exclamationmark.circle', android: 'error', web: 'error' }}
                tintColor="#F43F5E"
                size={18}
              />
              <Text style={styles.errorText}>{error}</Text>
              <Pressable onPress={() => loadBorrowings()} hitSlop={8}>
                <SymbolView
                  name={{ ios: 'arrow.clockwise', android: 'refresh', web: 'refresh' }}
                  tintColor="#F43F5E"
                  size={18}
                />
              </Pressable>
            </View>
          ) : null}

          {totalActiveFine > 0 ? (
            <View style={styles.fineSummaryCard}>
              <SymbolView
                name={{ ios: 'exclamationmark.triangle', android: 'warning', web: 'warning' }}
                tintColor="#F43F5E"
                size={20}
              />
              <View style={styles.fineSummaryContent}>
                <Text style={styles.fineSummaryLabel}>Total Denda Berjalan</Text>
                <Text style={styles.fineSummaryAmount}>{formatRupiah(totalActiveFine)}</Text>
                <Text style={styles.fineSummaryHint}>
                  Tarif keterlambatan {formatRupiah(FINE_PER_DAY)}/hari. Segera kembalikan buku ke
                  petugas.
                </Text>
              </View>
            </View>
          ) : null}

          <View style={styles.section}>
            <View style={styles.sectionHeader}>
              <ThemedText type="smallBold" style={styles.sectionTitle}>
                Sedang Dipinjam
              </ThemedText>
              <View style={styles.amberCountBadge}>
                <Text style={styles.amberCountText}>{activeBorrows.length}</Text>
              </View>
            </View>

            {loading && !refreshing ? (
              <View style={styles.loadingBlock}>
                <ActivityIndicator size="small" color="#10B981" />
                <ThemedText type="small" themeColor="textSecondary">
                  Memuat data...
                </ThemedText>
              </View>
            ) : activeBorrows.length === 0 ? (
              <View
                style={[
                  styles.emptyBox,
                  {
                    backgroundColor: theme.backgroundElement,
                    borderColor: theme.backgroundSelected,
                  },
                ]}>
                <ThemedText type="small" themeColor="textSecondary" style={styles.emptyText}>
                  Tidak ada buku yang sedang dipinjam saat ini.
                </ThemedText>
                <Pressable onPress={() => router.push('/')}>
                  <Text style={styles.linkText}>Jelajahi Katalog Buku</Text>
                </Pressable>
              </View>
            ) : (
              <View style={styles.cardsColumn}>
                {activeBorrows.map((item) => {
                  const fineInfo = calculateFine(item);
                  return (
                    <View
                      key={item.id}
                      style={[
                        styles.borrowCard,
                        {
                          backgroundColor: theme.backgroundElement,
                          borderColor: fineInfo.isLate
                            ? 'rgba(244, 63, 94, 0.45)'
                            : theme.backgroundSelected,
                        },
                      ]}>
                      <BookCover
                        url={item.cover_url}
                        title={item.book_title}
                        style={styles.borrowCover}
                        compact
                      />
                      <View style={styles.borrowInfo}>
                        <Text
                          style={
                            fineInfo.isLate ? styles.lateBadgeText : styles.activeBadgeText
                          }>
                          {fineInfo.isLate
                            ? `TERLAMBAT ${fineInfo.lateDays} HARI`
                            : 'AKTIF DIPINJAM'}
                        </Text>
                        <ThemedText type="smallBold" numberOfLines={1} style={styles.borrowTitle}>
                          {item.book_title}
                        </ThemedText>
                        <ThemedText type="small" themeColor="textSecondary" numberOfLines={1}>
                          {item.book_author}
                        </ThemedText>

                        <View
                          style={[
                            styles.dateBox,
                            {
                              backgroundColor: theme.background,
                              borderColor: theme.backgroundSelected,
                            },
                          ]}>
                          <View style={styles.dateRow}>
                            <SymbolView
                              name={{
                                ios: 'calendar',
                                android: 'calendar_today',
                                web: 'calendar_today',
                              }}
                              tintColor={theme.textSecondary}
                              size={13}
                            />
                            <ThemedText style={styles.dateText} themeColor="textSecondary">
                              Dipinjam: {item.borrow_date}
                            </ThemedText>
                          </View>
                          <View style={styles.dateRow}>
                            <SymbolView
                              name={{ ios: 'clock', android: 'schedule', web: 'schedule' }}
                              tintColor={fineInfo.isLate ? '#F43F5E' : '#F59E0B'}
                              size={13}
                            />
                            <Text style={fineInfo.isLate ? styles.lateDueText : styles.dueText}>
                              Tenggat: {item.due_date}
                            </Text>
                          </View>
                          {fineInfo.isLate ? (
                            <View style={styles.fineInlineRow}>
                              <Text style={styles.fineInlineText}>
                                Denda: {formatRupiah(fineInfo.fine)}
                              </Text>
                            </View>
                          ) : null}
                        </View>

                        {item.notes ? (
                          <ThemedText
                            style={styles.notesText}
                            themeColor="textSecondary"
                            numberOfLines={2}>
                            Catatan: {item.notes}
                          </ThemedText>
                        ) : null}
                      </View>
                    </View>
                  );
                })}
              </View>
            )}
          </View>

          <View style={styles.section}>
            <View style={styles.sectionHeader}>
              <ThemedText type="smallBold" style={styles.sectionTitle}>
                Riwayat Pengembalian
              </ThemedText>
              <View
                style={[
                  styles.neutralCountBadge,
                  { backgroundColor: theme.backgroundElement },
                ]}>
                <ThemedText type="smallBold" themeColor="textSecondary">
                  {pastBorrows.length}
                </ThemedText>
              </View>
            </View>

            {pastBorrows.length === 0 ? (
              <View
                style={[
                  styles.emptyBox,
                  {
                    backgroundColor: theme.backgroundElement,
                    borderColor: theme.backgroundSelected,
                  },
                ]}>
                <ThemedText type="small" themeColor="textSecondary">
                  Belum ada riwayat buku yang dikembalikan.
                </ThemedText>
              </View>
            ) : (
              <View style={styles.cardsColumn}>
                {pastBorrows.map((item) => {
                  const fineInfo = calculateFine(item);
                  return (
                    <View
                      key={item.id}
                      style={[
                        styles.historyCard,
                        {
                          backgroundColor: theme.backgroundElement,
                          borderColor: theme.backgroundSelected,
                        },
                      ]}>
                      <View style={styles.historyTopRow}>
                        <View style={styles.historyTitleCol}>
                          <ThemedText type="smallBold" numberOfLines={1}>
                            {item.book_title}
                          </ThemedText>
                          <ThemedText type="small" themeColor="textSecondary" numberOfLines={1}>
                            {item.book_author}
                          </ThemedText>
                        </View>
                        <View
                          style={
                            fineInfo.isLate ? styles.returnedLateBadge : styles.returnedBadge
                          }>
                          <Text
                            style={
                              fineInfo.isLate
                                ? styles.returnedLateBadgeText
                                : styles.returnedBadgeText
                            }>
                            {fineInfo.isLate ? `Telat ${fineInfo.lateDays} hr` : 'Dikembalikan'}
                          </Text>
                        </View>
                      </View>

                      <View style={styles.historyDates}>
                        <ThemedText style={styles.historyDateText} themeColor="textSecondary">
                          Pinjam: {item.borrow_date}
                        </ThemedText>
                        <ThemedText style={styles.historyDateText} themeColor="textSecondary">
                          Kembali: {item.return_date || '-'}
                        </ThemedText>
                      </View>

                      {fineInfo.isLate ? (
                        <Text style={styles.historyFineText}>
                          Denda keterlambatan: {formatRupiah(fineInfo.fine)}
                        </Text>
                      ) : null}
                    </View>
                  );
                })}
              </View>
            )}
          </View>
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
    gap: Spacing.four,
  },
  header: {
    gap: 4,
  },
  headerTitle: {
    fontSize: 22,
    lineHeight: 28,
  },
  promptCard: {
    width: '100%',
    maxWidth: 420,
    borderRadius: 18,
    borderWidth: 1,
    padding: Spacing.four,
    alignItems: 'center',
    gap: Spacing.two,
  },
  iconBadge: {
    width: 56,
    height: 56,
    borderRadius: 16,
    backgroundColor: 'rgba(16, 185, 129, 0.14)',
    alignItems: 'center',
    justifyContent: 'center',
    marginBottom: 4,
  },
  promptTitle: {
    fontSize: 20,
    textAlign: 'center',
  },
  promptDesc: {
    textAlign: 'center',
    lineHeight: 20,
    marginBottom: Spacing.one,
  },
  primaryButton: {
    width: '100%',
    backgroundColor: '#10B981',
    borderRadius: 12,
    paddingVertical: 12,
    alignItems: 'center',
  },
  primaryButtonText: {
    color: '#052E16',
    fontSize: 14,
    fontWeight: '700',
  },
  pressed: {
    opacity: 0.8,
  },
  errorBox: {
    flexDirection: 'row',
    alignItems: 'center',
    gap: 8,
    padding: 12,
    borderRadius: 12,
    backgroundColor: 'rgba(244, 63, 94, 0.12)',
    borderWidth: 1,
    borderColor: 'rgba(244, 63, 94, 0.35)',
  },
  errorText: {
    flex: 1,
    color: '#BE123C',
    fontSize: 13,
  },
  fineSummaryCard: {
    flexDirection: 'row',
    alignItems: 'flex-start',
    gap: 10,
    padding: 14,
    borderRadius: 14,
    backgroundColor: 'rgba(244, 63, 94, 0.1)',
    borderWidth: 1,
    borderColor: 'rgba(244, 63, 94, 0.35)',
  },
  fineSummaryContent: {
    flex: 1,
    gap: 2,
  },
  fineSummaryLabel: {
    color: '#BE123C',
    fontSize: 12,
    fontWeight: '700',
  },
  fineSummaryAmount: {
    color: '#F43F5E',
    fontSize: 20,
    fontWeight: '800',
  },
  fineSummaryHint: {
    color: '#BE123C',
    fontSize: 11,
    lineHeight: 16,
  },
  section: {
    gap: Spacing.two,
  },
  sectionHeader: {
    flexDirection: 'row',
    alignItems: 'center',
    gap: 8,
  },
  sectionTitle: {
    fontSize: 16,
  },
  amberCountBadge: {
    backgroundColor: 'rgba(245, 158, 11, 0.16)',
    borderColor: 'rgba(245, 158, 11, 0.35)',
    borderWidth: 1,
    paddingHorizontal: 9,
    paddingVertical: 2,
    borderRadius: 999,
  },
  amberCountText: {
    color: '#D97706',
    fontSize: 12,
    fontWeight: '700',
  },
  neutralCountBadge: {
    paddingHorizontal: 9,
    paddingVertical: 2,
    borderRadius: 999,
  },
  loadingBlock: {
    paddingVertical: 28,
    alignItems: 'center',
    gap: 8,
  },
  emptyBox: {
    borderRadius: 14,
    borderWidth: 1,
    padding: Spacing.three,
    alignItems: 'center',
    gap: 8,
  },
  emptyText: {
    textAlign: 'center',
  },
  linkText: {
    color: '#10B981',
    fontSize: 13,
    fontWeight: '700',
  },
  cardsColumn: {
    gap: Spacing.two,
  },
  borrowCard: {
    flexDirection: 'row',
    gap: 12,
    borderRadius: 14,
    borderWidth: 1,
    padding: 12,
  },
  borrowCover: {
    width: 78,
    height: 112,
    borderRadius: 10,
  },
  borrowInfo: {
    flex: 1,
    gap: 3,
  },
  activeBadgeText: {
    color: '#D97706',
    fontSize: 10,
    fontWeight: '700',
    letterSpacing: 0.6,
  },
  lateBadgeText: {
    color: '#F43F5E',
    fontSize: 10,
    fontWeight: '700',
    letterSpacing: 0.6,
  },
  borrowTitle: {
    fontSize: 15,
  },
  dateBox: {
    marginTop: 6,
    borderRadius: 10,
    borderWidth: 1,
    padding: 8,
    gap: 4,
  },
  dateRow: {
    flexDirection: 'row',
    alignItems: 'center',
    gap: 6,
  },
  dateText: {
    fontSize: 12,
  },
  dueText: {
    fontSize: 12,
    color: '#D97706',
    fontWeight: '600',
  },
  lateDueText: {
    fontSize: 12,
    color: '#F43F5E',
    fontWeight: '700',
  },
  fineInlineRow: {
    marginTop: 2,
    paddingTop: 4,
    borderTopWidth: 1,
    borderTopColor: 'rgba(244, 63, 94, 0.2)',
  },
  fineInlineText: {
    fontSize: 12,
    color: '#F43F5E',
    fontWeight: '700',
  },
  notesText: {
    fontSize: 11,
    marginTop: 4,
    fontStyle: 'italic',
  },
  historyCard: {
    borderRadius: 14,
    borderWidth: 1,
    padding: 12,
    gap: 8,
  },
  historyTopRow: {
    flexDirection: 'row',
    justifyContent: 'space-between',
    alignItems: 'flex-start',
    gap: 8,
  },
  historyTitleCol: {
    flex: 1,
    gap: 2,
  },
  returnedBadge: {
    backgroundColor: 'rgba(16, 185, 129, 0.14)',
    borderColor: 'rgba(16, 185, 129, 0.35)',
    borderWidth: 1,
    paddingHorizontal: 8,
    paddingVertical: 3,
    borderRadius: 999,
  },
  returnedBadgeText: {
    color: '#10B981',
    fontSize: 11,
    fontWeight: '700',
  },
  returnedLateBadge: {
    backgroundColor: 'rgba(244, 63, 94, 0.14)',
    borderColor: 'rgba(244, 63, 94, 0.35)',
    borderWidth: 1,
    paddingHorizontal: 8,
    paddingVertical: 3,
    borderRadius: 999,
  },
  returnedLateBadgeText: {
    color: '#F43F5E',
    fontSize: 11,
    fontWeight: '700',
  },
  historyFineText: {
    fontSize: 12,
    color: '#F43F5E',
    fontWeight: '600',
  },
  historyDates: {
    flexDirection: 'row',
    justifyContent: 'space-between',
  },
  historyDateText: {
    fontSize: 12,
  },
});
