import { SymbolView } from 'expo-symbols';
import { useCallback, useEffect, useMemo, useState } from 'react';
import {
  ActivityIndicator,
  Modal,
  Platform,
  Pressable,
  Share,
  StyleSheet,
  Text,
  TextInput,
  View,
} from 'react-native';

import { BookCover } from '@/components/book-cover';
import { ThemedText } from '@/components/themed-text';
import { Spacing } from '@/constants/theme';
import { useTheme } from '@/hooks/use-theme';
import {
  AdminBorrowing,
  getAllBorrowings,
  returnBook,
} from '@/services/api';
import { calculateFine, FINE_PER_DAY, formatRupiah } from '@/utils/fine';

interface AdminBorrowingsSectionProps {
  token: string;
}

interface BannerMessage {
  type: 'success' | 'error';
  text: string;
}

type BorrowingFilter = 'all' | 'borrowed' | 'late' | 'returned';

const FILTERS: { key: BorrowingFilter; label: string }[] = [
  { key: 'all', label: 'Semua' },
  { key: 'borrowed', label: 'Dipinjam' },
  { key: 'late', label: 'Terlambat' },
  { key: 'returned', label: 'Kembali' },
];

function escapeCsvField(value: string | number | null | undefined): string {
  const str = String(value ?? '');
  return `"${str.replace(/"/g, '""')}"`;
}

function buildBorrowingsCsv(borrowings: AdminBorrowing[]): string {
  const headers = [
    'No',
    'Peminjam',
    'Email',
    'Judul Buku',
    'Tanggal Pinjam',
    'Tenggat Waktu',
    'Tanggal Kembali',
    'Status',
    'Hari Terlambat',
    'Denda (Rp)',
  ];

  const rows = borrowings.map((b, idx) => {
    const fineInfo = calculateFine(b);
    return [
      idx + 1,
      escapeCsvField(b.user_name),
      escapeCsvField(b.user_email),
      escapeCsvField(b.book_title),
      escapeCsvField(b.borrow_date || '-'),
      escapeCsvField(b.due_date || '-'),
      escapeCsvField(b.return_date || '-'),
      escapeCsvField(b.status === 'borrowed' ? 'Sedang Dipinjam' : 'Dikembalikan'),
      fineInfo.lateDays,
      fineInfo.fine,
    ].join(',');
  });

  return [headers.join(','), ...rows].join('\n');
}

/**
 * Admin management view for all library borrowings, fine calculation, return verification, and CSV export.
 */
export function AdminBorrowingsSection({ token }: AdminBorrowingsSectionProps) {
  const theme = useTheme();

  const [borrowings, setBorrowings] = useState<AdminBorrowing[]>([]);
  const [search, setSearch] = useState('');
  const [filter, setFilter] = useState<BorrowingFilter>('all');
  const [loading, setLoading] = useState(true);
  const [refreshing, setRefreshing] = useState(false);
  const [message, setMessage] = useState<BannerMessage | null>(null);

  const [selectedToReturn, setSelectedToReturn] = useState<AdminBorrowing | null>(null);
  const [returning, setReturning] = useState(false);
  const [exporting, setExporting] = useState(false);

  const loadBorrowings = useCallback(
    async (isRefresh = false) => {
      try {
        if (isRefresh) {
          setRefreshing(true);
        } else {
          setLoading(true);
        }
        const res = await getAllBorrowings(token);
        if (res.success && Array.isArray(res.data)) {
          setBorrowings(res.data);
        } else {
          setMessage({
            type: 'error',
            text: res.message || 'Gagal memuat daftar peminjaman.',
          });
        }
      } catch {
        setMessage({
          type: 'error',
          text: 'Tidak dapat terhubung ke server.',
        });
      } finally {
        setLoading(false);
        setRefreshing(false);
      }
    },
    [token]
  );

  useEffect(() => {
    let active = true;

    async function fetchInitial() {
      try {
        const res = await getAllBorrowings(token);
        if (!active) return;
        if (res.success && Array.isArray(res.data)) {
          setBorrowings(res.data);
        } else {
          setMessage({
            type: 'error',
            text: res.message || 'Gagal memuat daftar peminjaman.',
          });
        }
      } catch {
        if (active) {
          setMessage({
            type: 'error',
            text: 'Tidak dapat terhubung ke server.',
          });
        }
      } finally {
        if (active) {
          setLoading(false);
        }
      }
    }

    void fetchInitial();

    return () => {
      active = false;
    };
  }, [token]);

  const stats = useMemo(() => {
    let activeCount = 0;
    let lateCount = 0;
    let totalActiveFine = 0;

    for (const item of borrowings) {
      const fineInfo = calculateFine(item);
      if (item.status === 'borrowed') {
        activeCount += 1;
        if (fineInfo.isLate) {
          lateCount += 1;
          totalActiveFine += fineInfo.fine;
        }
      }
    }

    return {
      total: borrowings.length,
      activeCount,
      lateCount,
      totalActiveFine,
    };
  }, [borrowings]);

  const filteredBorrowings = useMemo(() => {
    const query = search.trim().toLowerCase();
    return borrowings.filter((b) => {
      const fineInfo = calculateFine(b);
      if (filter === 'borrowed' && b.status !== 'borrowed') return false;
      if (filter === 'returned' && b.status !== 'returned') return false;
      if (filter === 'late' && !(b.status === 'borrowed' && fineInfo.isLate)) return false;

      if (!query) return true;
      return (
        b.book_title.toLowerCase().includes(query) ||
        b.user_name.toLowerCase().includes(query) ||
        b.user_email.toLowerCase().includes(query)
      );
    });
  }, [borrowings, search, filter]);

  const handleConfirmReturn = async () => {
    if (!selectedToReturn) return;
    try {
      setReturning(true);
      const res = await returnBook(token, selectedToReturn.id);
      if (res.success) {
        setMessage({
          type: 'success',
          text: `Buku "${selectedToReturn.book_title}" berhasil diverifikasi kembali. Stok buku bertambah.`,
        });
        setSelectedToReturn(null);
        await loadBorrowings(true);
      } else {
        setMessage({
          type: 'error',
          text: res.message || 'Gagal memproses pengembalian buku.',
        });
        setSelectedToReturn(null);
      }
    } catch {
      setMessage({
        type: 'error',
        text: 'Gagal terhubung ke server saat memproses pengembalian.',
      });
      setSelectedToReturn(null);
    } finally {
      setReturning(false);
    }
  };

  const handleExportCsv = async () => {
    if (borrowings.length === 0) {
      setMessage({
        type: 'error',
        text: 'Tidak ada data peminjaman untuk diekspor.',
      });
      return;
    }

    const filename = `data_peminjaman_${new Date().toISOString().slice(0, 10)}.csv`;
    const csvBody = buildBorrowingsCsv(borrowings);

    try {
      setExporting(true);
      if (Platform.OS === 'web' && typeof document !== 'undefined') {
        const blob = new Blob([`\uFEFF${csvBody}`], {
          type: 'text/csv;charset=utf-8;',
        });
        const url = URL.createObjectURL(blob);
        const link = document.createElement('a');
        link.href = url;
        link.download = filename;
        document.body.appendChild(link);
        link.click();
        document.body.removeChild(link);
        URL.revokeObjectURL(url);
        setMessage({
          type: 'success',
          text: `Data peminjaman berhasil diunduh (${filename}).`,
        });
      } else {
        await Share.share({
          title: filename,
          message: csvBody,
        });
      }
    } catch {
      setMessage({
        type: 'error',
        text: 'Gagal mengekspor data peminjaman.',
      });
    } finally {
      setExporting(false);
    }
  };

  const selectedFine = selectedToReturn ? calculateFine(selectedToReturn) : null;

  return (
    <View style={styles.container}>
      <View style={styles.statsGrid}>
        <View
          style={[
            styles.statCard,
            {
              backgroundColor: theme.backgroundElement,
              borderColor: theme.backgroundSelected,
            },
          ]}>
          <ThemedText type="small" themeColor="textSecondary">
            Total Transaksi
          </ThemedText>
          <ThemedText type="smallBold" style={styles.statValue}>
            {stats.total}
          </ThemedText>
        </View>
        <View
          style={[
            styles.statCard,
            {
              backgroundColor: theme.backgroundElement,
              borderColor: theme.backgroundSelected,
            },
          ]}>
          <ThemedText type="small" themeColor="textSecondary">
            Sedang Dipinjam
          </ThemedText>
          <Text style={[styles.statValue, styles.amberText]}>{stats.activeCount}</Text>
        </View>
        <View
          style={[
            styles.statCard,
            {
              backgroundColor: theme.backgroundElement,
              borderColor: theme.backgroundSelected,
            },
          ]}>
          <ThemedText type="small" themeColor="textSecondary">
            Terlambat
          </ThemedText>
          <Text style={[styles.statValue, styles.roseText]}>{stats.lateCount}</Text>
        </View>
        <View
          style={[
            styles.statCard,
            {
              backgroundColor: theme.backgroundElement,
              borderColor: theme.backgroundSelected,
            },
          ]}>
          <ThemedText type="small" themeColor="textSecondary">
            Denda Aktif
          </ThemedText>
          <Text style={[styles.statValue, styles.roseText]} numberOfLines={1}>
            {formatRupiah(stats.totalActiveFine)}
          </Text>
        </View>
      </View>

      <ThemedText type="small" themeColor="textSecondary" style={styles.fineRule}>
        Tarif denda: {formatRupiah(FINE_PER_DAY)} / hari keterlambatan dari tanggal tenggat.
      </ThemedText>

      <View style={styles.toolbar}>
        <View
          style={[
            styles.searchBox,
            {
              backgroundColor: theme.backgroundElement,
              borderColor: theme.backgroundSelected,
            },
          ]}>
          <SymbolView
            name={{ ios: 'magnifyingglass', android: 'search', web: 'search' }}
            tintColor={theme.textSecondary}
            size={18}
          />
          <TextInput
            value={search}
            onChangeText={setSearch}
            placeholder="Cari peminjam, email, judul buku..."
            placeholderTextColor={theme.textSecondary}
            style={[styles.searchInput, { color: theme.text }]}
          />
          {search.length > 0 ? (
            <Pressable onPress={() => setSearch('')} hitSlop={8}>
              <SymbolView
                name={{ ios: 'xmark', android: 'close', web: 'close' }}
                tintColor={theme.textSecondary}
                size={16}
              />
            </Pressable>
          ) : null}
        </View>

        <View style={styles.filterRow}>
          {FILTERS.map((item) => {
            const isActive = filter === item.key;
            return (
              <Pressable
                key={item.key}
                onPress={() => setFilter(item.key)}
                style={[
                  styles.filterChip,
                  {
                    backgroundColor: isActive ? '#10B981' : theme.backgroundElement,
                    borderColor: isActive ? '#10B981' : theme.backgroundSelected,
                  },
                ]}>
                <Text
                  style={[
                    styles.filterChipText,
                    { color: isActive ? '#052E16' : theme.textSecondary },
                  ]}>
                  {item.label}
                </Text>
              </Pressable>
            );
          })}
        </View>

        <View style={styles.actionRow}>
          <ThemedText type="small" themeColor="textSecondary">
            Menampilkan {filteredBorrowings.length} dari {borrowings.length} data
          </ThemedText>
          <View style={styles.actionButtons}>
            <Pressable
              onPress={() => loadBorrowings(true)}
              disabled={refreshing}
              style={({ pressed }) => [
                styles.iconButton,
                {
                  backgroundColor: theme.backgroundElement,
                  borderColor: theme.backgroundSelected,
                },
                pressed && styles.pressed,
              ]}>
              {refreshing ? (
                <ActivityIndicator size="small" color="#10B981" />
              ) : (
                <SymbolView
                  name={{ ios: 'arrow.clockwise', android: 'refresh', web: 'refresh' }}
                  tintColor={theme.text}
                  size={18}
                />
              )}
            </Pressable>

            <Pressable
              onPress={handleExportCsv}
              disabled={exporting || borrowings.length === 0}
              style={({ pressed }) => [
                styles.exportButton,
                (exporting || borrowings.length === 0) && styles.disabledBtn,
                pressed && styles.pressed,
              ]}>
              {exporting ? (
                <ActivityIndicator size="small" color="#451A03" />
              ) : (
                <>
                  <SymbolView
                    name={{ ios: 'square.and.arrow.up', android: 'download', web: 'download' }}
                    tintColor="#451A03"
                    size={16}
                  />
                  <Text style={styles.exportButtonText}>Export CSV</Text>
                </>
              )}
            </Pressable>
          </View>
        </View>
      </View>

      {message ? (
        <View
          style={[
            styles.alertBox,
            message.type === 'success' ? styles.alertSuccess : styles.alertError,
          ]}>
          <SymbolView
            name={
              message.type === 'success'
                ? { ios: 'checkmark.circle', android: 'check_circle', web: 'check_circle' }
                : { ios: 'exclamationmark.circle', android: 'error', web: 'error' }
            }
            tintColor={message.type === 'success' ? '#10B981' : '#F43F5E'}
            size={18}
          />
          <Text
            style={[
              styles.alertText,
              { color: message.type === 'success' ? '#047857' : '#BE123C' },
            ]}>
            {message.text}
          </Text>
          <Pressable onPress={() => setMessage(null)} hitSlop={8}>
            <SymbolView
              name={{ ios: 'xmark', android: 'close', web: 'close' }}
              tintColor={theme.textSecondary}
              size={16}
            />
          </Pressable>
        </View>
      ) : null}

      {loading ? (
        <View style={styles.centerState}>
          <ActivityIndicator size="large" color="#10B981" />
          <ThemedText type="small" themeColor="textSecondary">
            Memuat data peminjaman...
          </ThemedText>
        </View>
      ) : filteredBorrowings.length === 0 ? (
        <View
          style={[
            styles.emptyBox,
            {
              backgroundColor: theme.backgroundElement,
              borderColor: theme.backgroundSelected,
            },
          ]}>
          <SymbolView
            name={{ ios: 'book.closed', android: 'menu_book', web: 'menu_book' }}
            tintColor={theme.textSecondary}
            size={32}
          />
          <ThemedText type="smallBold">Belum ada data peminjaman</ThemedText>
          <ThemedText type="small" themeColor="textSecondary" style={styles.emptySubtitle}>
            Coba ubah filter status atau kata kunci pencarian.
          </ThemedText>
        </View>
      ) : (
        <View style={styles.list}>
          {filteredBorrowings.map((item) => {
            const fineInfo = calculateFine(item);
            const isBorrowed = item.status === 'borrowed';

            return (
              <View
                key={item.id}
                style={[
                  styles.card,
                  {
                    backgroundColor: theme.backgroundElement,
                    borderColor: theme.backgroundSelected,
                  },
                ]}>
                <View style={styles.cardTop}>
                  <BookCover
                    url={item.cover_url}
                    title={item.book_title}
                    style={styles.cover}
                    compact
                  />
                  <View style={styles.cardMain}>
                    <View style={styles.badgeRow}>
                      <View
                        style={[
                          styles.statusPill,
                          isBorrowed ? styles.statusBorrowed : styles.statusReturned,
                        ]}>
                        <Text
                          style={[
                            styles.statusPillText,
                            { color: isBorrowed ? '#D97706' : '#10B981' },
                          ]}>
                          {isBorrowed ? 'Sedang Dipinjam' : 'Dikembalikan'}
                        </Text>
                      </View>
                      <ThemedText type="small" themeColor="textSecondary">
                        #{item.id}
                      </ThemedText>
                    </View>

                    <ThemedText type="smallBold" numberOfLines={2} style={styles.bookTitle}>
                      {item.book_title}
                    </ThemedText>
                    <ThemedText type="small" themeColor="textSecondary" numberOfLines={1}>
                      {item.user_name} ({item.user_email})
                    </ThemedText>
                  </View>
                </View>

                <View
                  style={[
                    styles.metaBox,
                    {
                      backgroundColor: theme.background,
                      borderColor: theme.backgroundSelected,
                    },
                  ]}>
                  <View style={styles.dateRow}>
                    <View style={styles.dateCol}>
                      <Text style={[styles.dateLabel, { color: theme.textSecondary }]}>
                        Pinjam
                      </Text>
                      <ThemedText type="smallBold">{item.borrow_date || '-'}</ThemedText>
                    </View>
                    <View style={styles.dateCol}>
                      <Text style={[styles.dateLabel, { color: theme.textSecondary }]}>
                        Tenggat
                      </Text>
                      <ThemedText type="smallBold">{item.due_date || '-'}</ThemedText>
                    </View>
                    <View style={styles.dateCol}>
                      <Text style={[styles.dateLabel, { color: theme.textSecondary }]}>
                        Kembali
                      </Text>
                      <ThemedText type="smallBold">{item.return_date || '-'}</ThemedText>
                    </View>
                  </View>

                  {item.notes ? (
                    <ThemedText type="small" themeColor="textSecondary" numberOfLines={2}>
                      Catatan: {item.notes}
                    </ThemedText>
                  ) : null}
                </View>

                <View style={styles.cardFooter}>
                  {fineInfo.isLate ? (
                    <View style={styles.fineLatePill}>
                      <SymbolView
                        name={{
                          ios: 'exclamationmark.triangle',
                          android: 'warning',
                          web: 'warning',
                        }}
                        tintColor="#F43F5E"
                        size={14}
                      />
                      <Text style={styles.fineLateText}>
                        {fineInfo.lateDays} hr • {formatRupiah(fineInfo.fine)}
                      </Text>
                    </View>
                  ) : (
                    <View style={styles.fineOkPill}>
                      <Text style={styles.fineOkText}>Tepat Waktu (Rp 0)</Text>
                    </View>
                  )}

                  {isBorrowed ? (
                    <Pressable
                      onPress={() => setSelectedToReturn(item)}
                      style={({ pressed }) => [styles.returnBtn, pressed && styles.pressed]}>
                      <SymbolView
                        name={{ ios: 'checkmark.seal', android: 'task_alt', web: 'task_alt' }}
                        tintColor="#052E16"
                        size={15}
                      />
                      <Text style={styles.returnBtnText}>Verifikasi Kembali</Text>
                    </Pressable>
                  ) : null}
                </View>
              </View>
            );
          })}
        </View>
      )}

      {/* Modal Konfirmasi Pengembalian */}
      <Modal
        visible={selectedToReturn !== null}
        transparent
        animationType="fade"
        onRequestClose={() => {
          if (!returning) setSelectedToReturn(null);
        }}>
        <View style={styles.confirmBackdrop}>
          <View
            style={[
              styles.confirmCard,
              {
                backgroundColor: theme.background,
                borderColor: theme.backgroundSelected,
              },
            ]}>
            <View style={styles.confirmIconWrap}>
              <SymbolView
                name={{ ios: 'checkmark.seal', android: 'task_alt', web: 'task_alt' }}
                tintColor="#10B981"
                size={26}
              />
            </View>
            <ThemedText type="smallBold" style={styles.confirmTitle}>
              Verifikasi Pengembalian?
            </ThemedText>
            <ThemedText type="small" themeColor="textSecondary" style={styles.confirmDesc}>
              Konfirmasi pengembalian buku &quot;{selectedToReturn?.book_title}&quot; oleh{' '}
              {selectedToReturn?.user_name}. Stok buku akan bertambah otomatis.
            </ThemedText>

            {selectedFine?.isLate ? (
              <View style={styles.confirmFineBanner}>
                <SymbolView
                  name={{
                    ios: 'exclamationmark.triangle',
                    android: 'warning',
                    web: 'warning',
                  }}
                  tintColor="#F43F5E"
                  size={16}
                />
                <Text style={styles.confirmFineText}>
                  Terlambat {selectedFine.lateDays} hari — Denda{' '}
                  {formatRupiah(selectedFine.fine)}
                </Text>
              </View>
            ) : null}

            <View style={styles.modalActions}>
              <Pressable
                onPress={() => setSelectedToReturn(null)}
                disabled={returning}
                style={({ pressed }) => [
                  styles.cancelBtn,
                  {
                    backgroundColor: theme.backgroundElement,
                    borderColor: theme.backgroundSelected,
                  },
                  pressed && styles.pressed,
                ]}>
                <ThemedText type="smallBold">Batal</ThemedText>
              </Pressable>

              <Pressable
                onPress={handleConfirmReturn}
                disabled={returning}
                style={({ pressed }) => [styles.confirmReturnBtn, pressed && styles.pressed]}>
                {returning ? (
                  <ActivityIndicator size="small" color="#052E16" />
                ) : (
                  <Text style={styles.confirmReturnBtnText}>Ya, Kembalikan</Text>
                )}
              </Pressable>
            </View>
          </View>
        </View>
      </Modal>
    </View>
  );
}

const styles = StyleSheet.create({
  container: {
    gap: Spacing.three,
  },
  statsGrid: {
    flexDirection: 'row',
    flexWrap: 'wrap',
    gap: 8,
  },
  statCard: {
    flexBasis: '48%',
    flexGrow: 1,
    borderRadius: 12,
    borderWidth: 1,
    padding: 12,
    gap: 4,
  },
  statValue: {
    fontSize: 18,
    lineHeight: 22,
    fontWeight: '700',
  },
  amberText: {
    color: '#D97706',
  },
  roseText: {
    color: '#F43F5E',
  },
  fineRule: {
    marginTop: -4,
  },
  toolbar: {
    gap: 10,
  },
  searchBox: {
    flexDirection: 'row',
    alignItems: 'center',
    gap: 8,
    borderRadius: 12,
    borderWidth: 1,
    paddingHorizontal: 12,
    height: 44,
  },
  searchInput: {
    flex: 1,
    fontSize: 14,
  },
  filterRow: {
    flexDirection: 'row',
    flexWrap: 'wrap',
    gap: 8,
  },
  filterChip: {
    borderRadius: 999,
    borderWidth: 1,
    paddingHorizontal: 12,
    paddingVertical: 6,
  },
  filterChipText: {
    fontSize: 12,
    fontWeight: '700',
  },
  actionRow: {
    flexDirection: 'row',
    alignItems: 'center',
    justifyContent: 'space-between',
    gap: 8,
  },
  actionButtons: {
    flexDirection: 'row',
    alignItems: 'center',
    gap: 8,
  },
  iconButton: {
    width: 38,
    height: 38,
    borderRadius: 10,
    borderWidth: 1,
    alignItems: 'center',
    justifyContent: 'center',
  },
  exportButton: {
    flexDirection: 'row',
    alignItems: 'center',
    gap: 6,
    backgroundColor: '#FBBF24',
    paddingHorizontal: 12,
    height: 38,
    borderRadius: 10,
  },
  exportButtonText: {
    color: '#451A03',
    fontSize: 13,
    fontWeight: '700',
  },
  disabledBtn: {
    opacity: 0.5,
  },
  alertBox: {
    flexDirection: 'row',
    alignItems: 'center',
    gap: 8,
    paddingHorizontal: 12,
    paddingVertical: 10,
    borderRadius: 12,
    borderWidth: 1,
  },
  alertSuccess: {
    backgroundColor: 'rgba(16, 185, 129, 0.12)',
    borderColor: 'rgba(16, 185, 129, 0.35)',
  },
  alertError: {
    backgroundColor: 'rgba(244, 63, 94, 0.12)',
    borderColor: 'rgba(244, 63, 94, 0.35)',
  },
  alertText: {
    flex: 1,
    fontSize: 13,
    fontWeight: '600',
  },
  centerState: {
    alignItems: 'center',
    justifyContent: 'center',
    paddingVertical: Spacing.five,
    gap: 10,
  },
  emptyBox: {
    borderRadius: 16,
    borderWidth: 1,
    padding: Spacing.four,
    alignItems: 'center',
    gap: 8,
  },
  emptySubtitle: {
    textAlign: 'center',
  },
  list: {
    gap: 12,
  },
  card: {
    borderRadius: 16,
    borderWidth: 1,
    padding: 12,
    gap: 10,
  },
  cardTop: {
    flexDirection: 'row',
    gap: 12,
  },
  cover: {
    width: 56,
    height: 80,
    borderRadius: 8,
  },
  cardMain: {
    flex: 1,
    gap: 4,
    justifyContent: 'center',
  },
  badgeRow: {
    flexDirection: 'row',
    alignItems: 'center',
    justifyContent: 'space-between',
    gap: 8,
  },
  statusPill: {
    borderRadius: 999,
    paddingHorizontal: 8,
    paddingVertical: 3,
  },
  statusBorrowed: {
    backgroundColor: 'rgba(245, 158, 11, 0.15)',
  },
  statusReturned: {
    backgroundColor: 'rgba(16, 185, 129, 0.15)',
  },
  statusPillText: {
    fontSize: 11,
    fontWeight: '700',
  },
  bookTitle: {
    fontSize: 15,
    lineHeight: 20,
  },
  metaBox: {
    borderRadius: 10,
    borderWidth: 1,
    padding: 10,
    gap: 8,
  },
  dateRow: {
    flexDirection: 'row',
    justifyContent: 'space-between',
    gap: 8,
  },
  dateCol: {
    flex: 1,
    gap: 2,
  },
  dateLabel: {
    fontSize: 11,
  },
  cardFooter: {
    flexDirection: 'row',
    alignItems: 'center',
    justifyContent: 'space-between',
    flexWrap: 'wrap',
    gap: 8,
  },
  fineLatePill: {
    flexDirection: 'row',
    alignItems: 'center',
    gap: 5,
    backgroundColor: 'rgba(244, 63, 94, 0.12)',
    borderColor: 'rgba(244, 63, 94, 0.3)',
    borderWidth: 1,
    borderRadius: 8,
    paddingHorizontal: 8,
    paddingVertical: 5,
  },
  fineLateText: {
    color: '#F43F5E',
    fontSize: 12,
    fontWeight: '700',
  },
  fineOkPill: {
    backgroundColor: 'rgba(16, 185, 129, 0.12)',
    borderRadius: 8,
    paddingHorizontal: 8,
    paddingVertical: 5,
  },
  fineOkText: {
    color: '#10B981',
    fontSize: 12,
    fontWeight: '700',
  },
  returnBtn: {
    flexDirection: 'row',
    alignItems: 'center',
    gap: 5,
    backgroundColor: '#10B981',
    borderRadius: 10,
    paddingHorizontal: 12,
    paddingVertical: 7,
  },
  returnBtnText: {
    color: '#052E16',
    fontSize: 12,
    fontWeight: '700',
  },
  confirmBackdrop: {
    flex: 1,
    backgroundColor: 'rgba(0,0,0,0.55)',
    alignItems: 'center',
    justifyContent: 'center',
    padding: Spacing.three,
  },
  confirmCard: {
    width: '100%',
    maxWidth: 380,
    borderRadius: 18,
    borderWidth: 1,
    padding: Spacing.four,
    alignItems: 'center',
    gap: 10,
  },
  confirmIconWrap: {
    width: 52,
    height: 52,
    borderRadius: 16,
    backgroundColor: 'rgba(16, 185, 129, 0.14)',
    alignItems: 'center',
    justifyContent: 'center',
  },
  confirmTitle: {
    fontSize: 17,
    textAlign: 'center',
  },
  confirmDesc: {
    textAlign: 'center',
    lineHeight: 20,
  },
  confirmFineBanner: {
    flexDirection: 'row',
    alignItems: 'center',
    gap: 6,
    backgroundColor: 'rgba(244, 63, 94, 0.12)',
    borderColor: 'rgba(244, 63, 94, 0.3)',
    borderWidth: 1,
    borderRadius: 10,
    paddingHorizontal: 12,
    paddingVertical: 8,
    width: '100%',
    justifyContent: 'center',
  },
  confirmFineText: {
    color: '#F43F5E',
    fontSize: 12,
    fontWeight: '700',
  },
  modalActions: {
    flexDirection: 'row',
    gap: 10,
    width: '100%',
    marginTop: 4,
  },
  cancelBtn: {
    flex: 1,
    borderRadius: 12,
    borderWidth: 1,
    paddingVertical: 11,
    alignItems: 'center',
    justifyContent: 'center',
  },
  confirmReturnBtn: {
    flex: 1,
    borderRadius: 12,
    backgroundColor: '#10B981',
    paddingVertical: 11,
    alignItems: 'center',
    justifyContent: 'center',
  },
  confirmReturnBtnText: {
    color: '#052E16',
    fontSize: 14,
    fontWeight: '700',
  },
  pressed: {
    opacity: 0.75,
  },
});
