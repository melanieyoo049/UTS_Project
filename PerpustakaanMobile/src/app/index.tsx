import { useFocusEffect, useRouter } from 'expo-router';
import { SymbolView } from 'expo-symbols';
import { useCallback, useEffect, useState } from 'react';
import {
  ActivityIndicator,
  FlatList,
  Modal,
  Pressable,
  RefreshControl,
  ScrollView,
  StyleSheet,
  Text,
  TextInput,
  View,
} from 'react-native';
import { SafeAreaView } from 'react-native-safe-area-context';

import { BookCover } from '@/components/book-cover';
import { ThemedText } from '@/components/themed-text';
import { ThemedView } from '@/components/themed-view';
import { Spacing } from '@/constants/theme';
import { useAuth } from '@/context/AuthContext';
import { useTheme } from '@/hooks/use-theme';
import { Book, borrowBook, getBooks, getCategories } from '@/services/api';

interface BannerMessage {
  type: 'success' | 'error';
  text: string;
}

export default function CatalogScreen() {
  const [books, setBooks] = useState<Book[]>([]);
  const [categories, setCategories] = useState<string[]>(['Semua']);
  const [selectedCategory, setSelectedCategory] = useState('Semua');
  const [search, setSearch] = useState('');
  const [loading, setLoading] = useState(true);
  const [refreshing, setRefreshing] = useState(false);
  const [borrowingId, setBorrowingId] = useState<number | null>(null);
  const [message, setMessage] = useState<BannerMessage | null>(null);
  const [selectedBook, setSelectedBook] = useState<Book | null>(null);
  const [borrowNotes, setBorrowNotes] = useState('');

  const { user, token } = useAuth();
  const theme = useTheme();
  const router = useRouter();

  const loadBooks = useCallback(
    async (isRefresh = false) => {
      try {
        if (isRefresh) {
          setRefreshing(true);
        } else {
          setLoading(true);
        }
        const categoryParam = selectedCategory === 'Semua' ? '' : selectedCategory;
        const res = await getBooks(search.trim(), categoryParam);
        if (res.success && Array.isArray(res.data)) {
          setBooks(res.data);
        } else {
          setMessage({
            type: 'error',
            text: res.message || 'Gagal memuat daftar buku.',
          });
        }
      } catch {
        setMessage({
          type: 'error',
          text: 'Tidak dapat terhubung ke server. Pastikan backend berjalan dan EXPO_PUBLIC_API_URL sesuai.',
        });
      } finally {
        setLoading(false);
        setRefreshing(false);
      }
    },
    [search, selectedCategory]
  );

  useEffect(() => {
    let active = true;

    async function fetchCategories() {
      try {
        const res = await getCategories();
        if (active && res.success && Array.isArray(res.data)) {
          setCategories(['Semua', ...res.data]);
        }
      } catch {
        // Categories remain at default ['Semua'] if server is temporarily unreachable.
      }
    }

    void fetchCategories();

    return () => {
      active = false;
    };
  }, []);

  useEffect(() => {
    const timer = setTimeout(() => {
      loadBooks();
    }, 250);
    return () => clearTimeout(timer);
  }, [loadBooks]);

  useFocusEffect(
    useCallback(() => {
      loadBooks(true);
    }, [loadBooks])
  );

  const handleBorrow = async (book: Book, notes = '') => {
    if (!user || !token) {
      setSelectedBook(null);
      router.push('/account');
      return;
    }

    if (user.role === 'admin') {
      setMessage({
        type: 'error',
        text: 'Akun Admin tidak meminjam buku. Gunakan menu manajemen admin.',
      });
      return;
    }

    try {
      setBorrowingId(book.id);
      const res = await borrowBook(token, book.id, notes.trim());
      if (res.success) {
        setMessage({
          type: 'success',
          text: `Buku "${book.title}" berhasil dipinjam.`,
        });
        setSelectedBook(null);
        setBorrowNotes('');
        loadBooks(true);
      } else {
        setMessage({
          type: 'error',
          text: res.message || 'Gagal meminjam buku.',
        });
      }
    } catch {
      setMessage({
        type: 'error',
        text: 'Terjadi kesalahan saat menghubungi server.',
      });
    } finally {
      setBorrowingId(null);
    }
  };

  const renderBookCard = ({ item }: { item: Book }) => {
    const isAvailable = item.stock > 0;
    const isBorrowing = borrowingId === item.id;

    return (
      <Pressable
        onPress={() => {
          setBorrowNotes('');
          setSelectedBook(item);
        }}
        style={[
          styles.card,
          {
            backgroundColor: theme.backgroundElement,
            borderColor: theme.backgroundSelected,
          },
        ]}>
        <View style={styles.coverContainer}>
          <BookCover url={item.cover_url} title={item.title} style={styles.cover} />
          <View
            style={[
              styles.stockBadge,
              isAvailable ? styles.stockBadgeAvailable : styles.stockBadgeEmpty,
            ]}>
            <Text
              style={[
                styles.stockBadgeText,
                { color: isAvailable ? '#10B981' : '#F43F5E' },
              ]}>
              {isAvailable ? `Tersedia: ${item.stock}` : 'Stok Habis'}
            </Text>
          </View>
        </View>

        <View style={styles.cardBody}>
          <ThemedText style={styles.categoryLabel} themeColor="textSecondary">
            {item.category}
          </ThemedText>
          <ThemedText type="smallBold" numberOfLines={1} style={styles.bookTitle}>
            {item.title}
          </ThemedText>
          <ThemedText type="small" themeColor="textSecondary" numberOfLines={1}>
            Penulis: {item.author}
          </ThemedText>
          <ThemedText
            type="small"
            themeColor="textSecondary"
            numberOfLines={2}
            style={styles.bookDesc}>
            {item.description || 'Tidak ada deskripsi singkat.'}
          </ThemedText>

          <Pressable
            onPress={() => handleBorrow(item)}
            disabled={!isAvailable || isBorrowing}
            style={({ pressed }) => [
              styles.borrowButton,
              !isAvailable && { backgroundColor: theme.backgroundSelected },
              pressed && isAvailable && styles.pressed,
            ]}>
            {isBorrowing ? (
              <ActivityIndicator size="small" color="#052E16" />
            ) : (
              <Text
                style={[
                  styles.borrowButtonText,
                  !isAvailable && { color: theme.textSecondary },
                ]}>
                {isAvailable ? 'Pinjam Buku' : 'Stok Habis'}
              </Text>
            )}
          </Pressable>
        </View>
      </Pressable>
    );
  };

  return (
    <ThemedView style={styles.screen}>
      <SafeAreaView style={styles.safeArea} edges={['top']}>
        <FlatList
          data={books}
          keyExtractor={(item) => String(item.id)}
          renderItem={renderBookCard}
          contentContainerStyle={styles.listContent}
          refreshControl={
            <RefreshControl
              refreshing={refreshing}
              onRefresh={() => loadBooks(true)}
              tintColor="#10B981"
            />
          }
          ListHeaderComponent={
            <View style={styles.headerWrapper}>
              <View
                style={[
                  styles.banner,
                  {
                    backgroundColor: theme.backgroundElement,
                    borderColor: theme.backgroundSelected,
                  },
                ]}>
                <View style={styles.bannerPill}>
                  <SymbolView
                    name={{ ios: 'books.vertical', android: 'library_books', web: 'library_books' }}
                    tintColor="#10B981"
                    size={14}
                  />
                  <Text style={styles.bannerPillText}>Perpustakaan Melani</Text>
                </View>
                <ThemedText type="subtitle" style={styles.bannerTitle}>
                  {user ? `Halo, ${user.name}` : 'Katalog Perpustakaan'}
                </ThemedText>
                <ThemedText type="small" themeColor="textSecondary">
                  Cari buku, cek ketersediaan stok, dan pinjam langsung dari ponselmu.
                </ThemedText>
              </View>

              {message && (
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
              )}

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
                  placeholder="Cari judul buku atau penulis..."
                  placeholderTextColor={theme.textSecondary}
                  style={[styles.searchInput, { color: theme.text }]}
                  returnKeyType="search"
                />
                {search.length > 0 && (
                  <Pressable onPress={() => setSearch('')} hitSlop={8}>
                    <SymbolView
                      name={{ ios: 'xmark', android: 'close', web: 'close' }}
                      tintColor={theme.textSecondary}
                      size={16}
                    />
                  </Pressable>
                )}
              </View>

              <ScrollView
                horizontal
                showsHorizontalScrollIndicator={false}
                contentContainerStyle={styles.categoriesRow}>
                {categories.map((cat) => {
                  const isActive = cat === selectedCategory;
                  return (
                    <Pressable
                      key={cat}
                      onPress={() => setSelectedCategory(cat)}
                      style={[
                        styles.categoryChip,
                        {
                          backgroundColor: isActive ? '#10B981' : theme.backgroundElement,
                          borderColor: isActive ? '#10B981' : theme.backgroundSelected,
                        },
                      ]}>
                      <Text
                        style={[
                          styles.categoryChipText,
                          { color: isActive ? '#052E16' : theme.text },
                        ]}>
                        {cat}
                      </Text>
                    </Pressable>
                  );
                })}
              </ScrollView>
            </View>
          }
          ListEmptyComponent={
            loading ? (
              <View style={styles.centerState}>
                <ActivityIndicator size="large" color="#10B981" />
                <ThemedText type="small" themeColor="textSecondary">
                  Memuat katalog buku...
                </ThemedText>
              </View>
            ) : (
              <View
                style={[
                  styles.emptyState,
                  {
                    backgroundColor: theme.backgroundElement,
                    borderColor: theme.backgroundSelected,
                  },
                ]}>
                <SymbolView
                  name={{ ios: 'book.closed', android: 'menu_book', web: 'menu_book' }}
                  tintColor={theme.textSecondary}
                  size={36}
                />
                <ThemedText type="smallBold">Buku tidak ditemukan</ThemedText>
                <ThemedText type="small" themeColor="textSecondary" style={styles.emptySubtitle}>
                  Coba ubah kata kunci pencarian atau pilih kategori lain.
                </ThemedText>
              </View>
            )
          }
        />

        <Modal
          visible={selectedBook !== null}
          transparent
          animationType="slide"
          onRequestClose={() => setSelectedBook(null)}>
          <View style={styles.modalBackdrop}>
            <View
              style={[
                styles.modalCard,
                {
                  backgroundColor: theme.background,
                  borderColor: theme.backgroundSelected,
                },
              ]}>
              {selectedBook && (
                <ScrollView showsVerticalScrollIndicator={false}>
                  <View style={styles.modalHeader}>
                    <ThemedText type="smallBold" style={styles.modalHeaderTitle}>
                      Detail Buku
                    </ThemedText>
                    <Pressable onPress={() => setSelectedBook(null)} hitSlop={8}>
                      <SymbolView
                        name={{ ios: 'xmark', android: 'close', web: 'close' }}
                        tintColor={theme.textSecondary}
                        size={20}
                      />
                    </Pressable>
                  </View>

                  <BookCover
                    url={selectedBook.cover_url}
                    title={selectedBook.title}
                    style={styles.modalCover}
                  />

                  <View style={styles.modalMetaRow}>
                    <ThemedText style={styles.categoryLabel} themeColor="textSecondary">
                      {selectedBook.category}
                    </ThemedText>
                    <Text
                      style={[
                        styles.stockBadgeText,
                        { color: selectedBook.stock > 0 ? '#10B981' : '#F43F5E' },
                      ]}>
                      {selectedBook.stock > 0 ? `Stok: ${selectedBook.stock}` : 'Stok Habis'}
                    </Text>
                  </View>

                  <ThemedText type="subtitle" style={styles.modalTitle}>
                    {selectedBook.title}
                  </ThemedText>
                  <ThemedText type="small" themeColor="textSecondary" style={styles.modalAuthor}>
                    Penulis: {selectedBook.author}
                  </ThemedText>
                  <ThemedText type="small" style={styles.modalDescription}>
                    {selectedBook.description || 'Tidak ada deskripsi singkat untuk buku ini.'}
                  </ThemedText>

                  {selectedBook.stock > 0 && (
                    <View style={styles.notesWrapper}>
                      <ThemedText type="smallBold" style={styles.notesLabel}>
                        Catatan Peminjaman (Opsional)
                      </ThemedText>
                      <TextInput
                        value={borrowNotes}
                        onChangeText={setBorrowNotes}
                        placeholder="Misal: Untuk referensi tugas..."
                        placeholderTextColor={theme.textSecondary}
                        style={[
                          styles.notesInput,
                          {
                            backgroundColor: theme.backgroundElement,
                            borderColor: theme.backgroundSelected,
                            color: theme.text,
                          },
                        ]}
                      />
                    </View>
                  )}

                  <Pressable
                    onPress={() => handleBorrow(selectedBook, borrowNotes)}
                    disabled={selectedBook.stock <= 0 || borrowingId === selectedBook.id}
                    style={({ pressed }) => [
                      styles.borrowButton,
                      styles.modalBorrowBtn,
                      selectedBook.stock <= 0 && { backgroundColor: theme.backgroundSelected },
                      pressed && selectedBook.stock > 0 && styles.pressed,
                    ]}>
                    {borrowingId === selectedBook.id ? (
                      <ActivityIndicator size="small" color="#052E16" />
                    ) : (
                      <Text
                        style={[
                          styles.borrowButtonText,
                          selectedBook.stock <= 0 && { color: theme.textSecondary },
                        ]}>
                        {!user
                          ? 'Masuk untuk Pinjam'
                          : selectedBook.stock > 0
                            ? 'Konfirmasi Pinjam Buku'
                            : 'Stok Habis'}
                      </Text>
                    )}
                  </Pressable>
                </ScrollView>
              )}
            </View>
          </View>
        </Modal>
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
  listContent: {
    padding: Spacing.three,
    paddingBottom: Spacing.five,
    gap: Spacing.three,
  },
  headerWrapper: {
    gap: Spacing.two,
    marginBottom: Spacing.one,
  },
  banner: {
    borderRadius: 16,
    borderWidth: 1,
    padding: Spacing.three,
    gap: 6,
  },
  bannerPill: {
    flexDirection: 'row',
    alignItems: 'center',
    gap: 6,
    alignSelf: 'flex-start',
    backgroundColor: 'rgba(16, 185, 129, 0.14)',
    paddingHorizontal: 10,
    paddingVertical: 4,
    borderRadius: 999,
  },
  bannerPillText: {
    color: '#10B981',
    fontSize: 12,
    fontWeight: '700',
  },
  bannerTitle: {
    fontSize: 22,
    lineHeight: 28,
  },
  alertBox: {
    flexDirection: 'row',
    alignItems: 'center',
    gap: 8,
    padding: 12,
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
    fontWeight: '500',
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
  categoriesRow: {
    gap: 8,
    paddingVertical: 4,
  },
  categoryChip: {
    paddingHorizontal: 14,
    paddingVertical: 7,
    borderRadius: 999,
    borderWidth: 1,
  },
  categoryChipText: {
    fontSize: 13,
    fontWeight: '600',
  },
  card: {
    borderRadius: 16,
    borderWidth: 1,
    overflow: 'hidden',
  },
  coverContainer: {
    position: 'relative',
    height: 170,
  },
  cover: {
    width: '100%',
    height: '100%',
  },
  stockBadge: {
    position: 'absolute',
    top: 10,
    right: 10,
    paddingHorizontal: 10,
    paddingVertical: 4,
    borderRadius: 999,
    borderWidth: 1,
  },
  stockBadgeAvailable: {
    backgroundColor: 'rgba(2, 44, 34, 0.88)',
    borderColor: 'rgba(16, 185, 129, 0.45)',
  },
  stockBadgeEmpty: {
    backgroundColor: 'rgba(76, 5, 25, 0.88)',
    borderColor: 'rgba(244, 63, 94, 0.45)',
  },
  stockBadgeText: {
    fontSize: 11,
    fontWeight: '700',
  },
  cardBody: {
    padding: Spacing.three,
    gap: 4,
  },
  categoryLabel: {
    fontSize: 11,
    fontWeight: '700',
    textTransform: 'uppercase',
    letterSpacing: 0.6,
  },
  bookTitle: {
    fontSize: 16,
  },
  bookDesc: {
    marginTop: 4,
    marginBottom: 10,
  },
  borrowButton: {
    backgroundColor: '#10B981',
    borderRadius: 10,
    paddingVertical: 11,
    alignItems: 'center',
    justifyContent: 'center',
  },
  borrowButtonText: {
    color: '#052E16',
    fontSize: 13,
    fontWeight: '700',
  },
  pressed: {
    opacity: 0.8,
  },
  centerState: {
    paddingVertical: 48,
    alignItems: 'center',
    gap: 10,
  },
  emptyState: {
    borderRadius: 16,
    borderWidth: 1,
    padding: Spacing.four,
    alignItems: 'center',
    gap: 8,
  },
  emptySubtitle: {
    textAlign: 'center',
  },
  modalBackdrop: {
    flex: 1,
    backgroundColor: 'rgba(0, 0, 0, 0.6)',
    justifyContent: 'flex-end',
  },
  modalCard: {
    borderTopLeftRadius: 24,
    borderTopRightRadius: 24,
    borderWidth: 1,
    padding: Spacing.three,
    maxHeight: '88%',
  },
  modalHeader: {
    flexDirection: 'row',
    justifyContent: 'space-between',
    alignItems: 'center',
    marginBottom: Spacing.two,
  },
  modalHeaderTitle: {
    fontSize: 16,
  },
  modalCover: {
    width: '100%',
    height: 200,
    borderRadius: 14,
    marginBottom: Spacing.two,
  },
  modalMetaRow: {
    flexDirection: 'row',
    justifyContent: 'space-between',
    alignItems: 'center',
    marginBottom: 4,
  },
  modalTitle: {
    fontSize: 20,
    lineHeight: 26,
  },
  modalAuthor: {
    marginBottom: Spacing.two,
  },
  modalDescription: {
    lineHeight: 21,
    marginBottom: Spacing.three,
  },
  notesWrapper: {
    gap: 6,
    marginBottom: Spacing.three,
  },
  notesLabel: {
    fontSize: 13,
  },
  notesInput: {
    borderWidth: 1,
    borderRadius: 10,
    paddingHorizontal: 12,
    paddingVertical: 10,
    fontSize: 14,
  },
  modalBorrowBtn: {
    marginBottom: Spacing.two,
  },
});
