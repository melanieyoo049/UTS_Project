import { SymbolView } from 'expo-symbols';
import { useCallback, useEffect, useState } from 'react';
import {
  ActivityIndicator,
  KeyboardAvoidingView,
  Modal,
  Platform,
  Pressable,
  ScrollView,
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
  Book,
  createBook,
  deleteBook,
  getBooks,
  updateBook,
} from '@/services/api';

interface AdminBooksSectionProps {
  token: string;
}

interface BannerMessage {
  type: 'success' | 'error';
  text: string;
}

interface BookFormState {
  title: string;
  author: string;
  category: string;
  stock: string;
  cover_url: string;
  description: string;
}

const EMPTY_FORM: BookFormState = {
  title: '',
  author: '',
  category: '',
  stock: '1',
  cover_url: '',
  description: '',
};

/**
 * Admin CRUD management view for library books (list, search, create, edit, delete).
 */
export function AdminBooksSection({ token }: AdminBooksSectionProps) {
  const theme = useTheme();

  const [books, setBooks] = useState<Book[]>([]);
  const [search, setSearch] = useState('');
  const [loading, setLoading] = useState(true);
  const [refreshing, setRefreshing] = useState(false);
  const [message, setMessage] = useState<BannerMessage | null>(null);

  const [modalVisible, setModalVisible] = useState(false);
  const [editingBook, setEditingBook] = useState<Book | null>(null);
  const [form, setForm] = useState<BookFormState>(EMPTY_FORM);
  const [formError, setFormError] = useState('');
  const [saving, setSaving] = useState(false);

  const [bookToDelete, setBookToDelete] = useState<Book | null>(null);
  const [deleting, setDeleting] = useState(false);

  const loadBooks = useCallback(async (isRefresh = false) => {
    try {
      if (isRefresh) {
        setRefreshing(true);
      } else {
        setLoading(true);
      }
      const res = await getBooks();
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
        text: 'Tidak dapat terhubung ke server.',
      });
    } finally {
      setLoading(false);
      setRefreshing(false);
    }
  }, []);

  useEffect(() => {
    let active = true;

    async function fetchInitial() {
      try {
        const res = await getBooks();
        if (!active) return;
        if (res.success && Array.isArray(res.data)) {
          setBooks(res.data);
        } else {
          setMessage({
            type: 'error',
            text: res.message || 'Gagal memuat daftar buku.',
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
  }, []);

  const normalizedQuery = search.trim().toLowerCase();
  const filteredBooks = normalizedQuery
    ? books.filter(
        (b) =>
          b.title.toLowerCase().includes(normalizedQuery) ||
          b.author.toLowerCase().includes(normalizedQuery) ||
          b.category.toLowerCase().includes(normalizedQuery)
      )
    : books;

  const openAddModal = () => {
    setEditingBook(null);
    setForm(EMPTY_FORM);
    setFormError('');
    setModalVisible(true);
  };

  const openEditModal = (book: Book) => {
    setEditingBook(book);
    setForm({
      title: book.title,
      author: book.author,
      category: book.category,
      stock: String(book.stock),
      cover_url: book.cover_url || '',
      description: book.description || '',
    });
    setFormError('');
    setModalVisible(true);
  };

  const closeFormModal = () => {
    if (saving) return;
    setModalVisible(false);
    setEditingBook(null);
    setFormError('');
  };

  const handleSaveBook = async () => {
    setFormError('');

    if (!form.title.trim() || !form.author.trim() || !form.category.trim()) {
      setFormError('Judul, penulis, dan kategori wajib diisi.');
      return;
    }

    const parsedStock = parseInt(form.stock.trim(), 10);
    if (Number.isNaN(parsedStock) || parsedStock < 0) {
      setFormError('Stok harus berupa angka bulat minimal 0.');
      return;
    }

    const payload = {
      title: form.title.trim(),
      author: form.author.trim(),
      category: form.category.trim(),
      stock: parsedStock,
      cover_url: form.cover_url.trim(),
      description: form.description.trim(),
    };

    try {
      setSaving(true);
      const res = editingBook
        ? await updateBook(token, editingBook.id, payload)
        : await createBook(token, payload);

      if (res.success) {
        setMessage({
          type: 'success',
          text: editingBook
            ? `Buku "${payload.title}" berhasil diperbarui.`
            : `Buku "${payload.title}" berhasil ditambahkan.`,
        });
        setModalVisible(false);
        setEditingBook(null);
        await loadBooks(true);
      } else {
        setFormError(res.message || 'Gagal menyimpan data buku.');
      }
    } catch {
      setFormError('Gagal terhubung ke server.');
    } finally {
      setSaving(false);
    }
  };

  const handleConfirmDelete = async () => {
    if (!bookToDelete) return;
    try {
      setDeleting(true);
      const res = await deleteBook(token, bookToDelete.id);
      if (res.success) {
        setMessage({
          type: 'success',
          text: `Buku "${bookToDelete.title}" berhasil dihapus.`,
        });
        setBookToDelete(null);
        await loadBooks(true);
      } else {
        setMessage({
          type: 'error',
          text: res.message || 'Gagal menghapus buku.',
        });
        setBookToDelete(null);
      }
    } catch {
      setMessage({
        type: 'error',
        text: 'Gagal terhubung ke server saat menghapus buku.',
      });
      setBookToDelete(null);
    } finally {
      setDeleting(false);
    }
  };

  return (
    <View style={styles.container}>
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
            placeholder="Cari judul, penulis, kategori..."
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

        <View style={styles.actionRow}>
          <ThemedText type="small" themeColor="textSecondary">
            Menampilkan {filteredBooks.length} dari {books.length} buku
          </ThemedText>
          <View style={styles.actionButtons}>
            <Pressable
              onPress={() => loadBooks(true)}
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
              onPress={openAddModal}
              style={({ pressed }) => [styles.addButton, pressed && styles.pressed]}>
              <SymbolView
                name={{ ios: 'plus', android: 'add', web: 'add' }}
                tintColor="#052E16"
                size={16}
              />
              <Text style={styles.addButtonText}>Tambah Buku</Text>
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
            Memuat data buku...
          </ThemedText>
        </View>
      ) : filteredBooks.length === 0 ? (
        <View
          style={[
            styles.emptyBox,
            {
              backgroundColor: theme.backgroundElement,
              borderColor: theme.backgroundSelected,
            },
          ]}>
          <SymbolView
            name={{ ios: 'books.vertical', android: 'library_books', web: 'library_books' }}
            tintColor={theme.textSecondary}
            size={32}
          />
          <ThemedText type="smallBold">Belum ada buku yang sesuai</ThemedText>
          <ThemedText type="small" themeColor="textSecondary" style={styles.emptySubtitle}>
            Coba ubah kata kunci pencarian atau tambahkan buku baru.
          </ThemedText>
        </View>
      ) : (
        <View style={styles.list}>
          {filteredBooks.map((book) => {
            const isAvailable = book.stock > 0;
            return (
              <View
                key={book.id}
                style={[
                  styles.card,
                  {
                    backgroundColor: theme.backgroundElement,
                    borderColor: theme.backgroundSelected,
                  },
                ]}>
                <BookCover
                  url={book.cover_url}
                  title={book.title}
                  style={styles.cover}
                  compact
                />
                <View style={styles.cardInfo}>
                  <View style={styles.cardTopRow}>
                    <ThemedText style={styles.categoryLabel} themeColor="textSecondary">
                      {book.category}
                    </ThemedText>
                    <View
                      style={[
                        styles.stockPill,
                        isAvailable ? styles.stockAvailable : styles.stockEmpty,
                      ]}>
                      <Text
                        style={[
                          styles.stockPillText,
                          { color: isAvailable ? '#10B981' : '#F43F5E' },
                        ]}>
                        Stok: {book.stock}
                      </Text>
                    </View>
                  </View>

                  <ThemedText type="smallBold" numberOfLines={2} style={styles.bookTitle}>
                    {book.title}
                  </ThemedText>
                  <ThemedText type="small" themeColor="textSecondary" numberOfLines={1}>
                    {book.author}
                  </ThemedText>

                  <View style={styles.cardActions}>
                    <Pressable
                      onPress={() => openEditModal(book)}
                      style={({ pressed }) => [styles.editBtn, pressed && styles.pressed]}>
                      <SymbolView
                        name={{ ios: 'pencil', android: 'edit', web: 'edit' }}
                        tintColor="#D97706"
                        size={14}
                      />
                      <Text style={styles.editBtnText}>Edit</Text>
                    </Pressable>

                    <Pressable
                      onPress={() => setBookToDelete(book)}
                      style={({ pressed }) => [styles.deleteBtn, pressed && styles.pressed]}>
                      <SymbolView
                        name={{ ios: 'trash', android: 'delete', web: 'delete' }}
                        tintColor="#F43F5E"
                        size={14}
                      />
                      <Text style={styles.deleteBtnText}>Hapus</Text>
                    </Pressable>
                  </View>
                </View>
              </View>
            );
          })}
        </View>
      )}

      {/* Modal Form Tambah / Edit Buku */}
      <Modal
        visible={modalVisible}
        transparent
        animationType="slide"
        onRequestClose={closeFormModal}>
        <KeyboardAvoidingView
          style={styles.modalBackdrop}
          behavior={Platform.OS === 'ios' ? 'padding' : undefined}>
          <View
            style={[
              styles.modalCard,
              {
                backgroundColor: theme.background,
                borderColor: theme.backgroundSelected,
              },
            ]}>
            <View style={styles.modalHeader}>
              <ThemedText type="smallBold" style={styles.modalHeaderTitle}>
                {editingBook ? 'Edit Data Buku' : 'Tambah Buku Baru'}
              </ThemedText>
              <Pressable onPress={closeFormModal} hitSlop={8}>
                <SymbolView
                  name={{ ios: 'xmark', android: 'close', web: 'close' }}
                  tintColor={theme.textSecondary}
                  size={20}
                />
              </Pressable>
            </View>

            <ScrollView
              showsVerticalScrollIndicator={false}
              keyboardShouldPersistTaps="handled"
              contentContainerStyle={styles.formContent}>
              {formError ? (
                <View style={[styles.alertBox, styles.alertError]}>
                  <SymbolView
                    name={{ ios: 'exclamationmark.circle', android: 'error', web: 'error' }}
                    tintColor="#F43F5E"
                    size={16}
                  />
                  <Text style={styles.alertErrorText}>{formError}</Text>
                </View>
              ) : null}

              <View style={styles.field}>
                <ThemedText type="smallBold">Judul Buku *</ThemedText>
                <TextInput
                  value={form.title}
                  onChangeText={(value) => setForm((prev) => ({ ...prev, title: value }))}
                  placeholder="Contoh: Laskar Pelangi"
                  placeholderTextColor={theme.textSecondary}
                  style={[
                    styles.input,
                    {
                      backgroundColor: theme.backgroundElement,
                      borderColor: theme.backgroundSelected,
                      color: theme.text,
                    },
                  ]}
                />
              </View>

              <View style={styles.field}>
                <ThemedText type="smallBold">Penulis *</ThemedText>
                <TextInput
                  value={form.author}
                  onChangeText={(value) => setForm((prev) => ({ ...prev, author: value }))}
                  placeholder="Contoh: Andrea Hirata"
                  placeholderTextColor={theme.textSecondary}
                  style={[
                    styles.input,
                    {
                      backgroundColor: theme.backgroundElement,
                      borderColor: theme.backgroundSelected,
                      color: theme.text,
                    },
                  ]}
                />
              </View>

              <View style={styles.rowFields}>
                <View style={[styles.field, styles.flex2]}>
                  <ThemedText type="smallBold">Kategori *</ThemedText>
                  <TextInput
                    value={form.category}
                    onChangeText={(value) => setForm((prev) => ({ ...prev, category: value }))}
                    placeholder="Contoh: Novel"
                    placeholderTextColor={theme.textSecondary}
                    style={[
                      styles.input,
                      {
                        backgroundColor: theme.backgroundElement,
                        borderColor: theme.backgroundSelected,
                        color: theme.text,
                      },
                    ]}
                  />
                </View>

                <View style={[styles.field, styles.flex1]}>
                  <ThemedText type="smallBold">Stok *</ThemedText>
                  <TextInput
                    value={form.stock}
                    onChangeText={(value) => setForm((prev) => ({ ...prev, stock: value }))}
                    keyboardType="number-pad"
                    placeholder="0"
                    placeholderTextColor={theme.textSecondary}
                    style={[
                      styles.input,
                      {
                        backgroundColor: theme.backgroundElement,
                        borderColor: theme.backgroundSelected,
                        color: theme.text,
                      },
                    ]}
                  />
                </View>
              </View>

              <View style={styles.field}>
                <ThemedText type="smallBold">URL Cover (Opsional)</ThemedText>
                <TextInput
                  value={form.cover_url}
                  onChangeText={(value) => setForm((prev) => ({ ...prev, cover_url: value }))}
                  autoCapitalize="none"
                  autoCorrect={false}
                  placeholder="https://..."
                  placeholderTextColor={theme.textSecondary}
                  style={[
                    styles.input,
                    {
                      backgroundColor: theme.backgroundElement,
                      borderColor: theme.backgroundSelected,
                      color: theme.text,
                    },
                  ]}
                />
              </View>

              <View style={styles.field}>
                <ThemedText type="smallBold">Deskripsi (Opsional)</ThemedText>
                <TextInput
                  value={form.description}
                  onChangeText={(value) => setForm((prev) => ({ ...prev, description: value }))}
                  placeholder="Ringkasan singkat isi buku..."
                  placeholderTextColor={theme.textSecondary}
                  multiline
                  numberOfLines={3}
                  textAlignVertical="top"
                  style={[
                    styles.input,
                    styles.textArea,
                    {
                      backgroundColor: theme.backgroundElement,
                      borderColor: theme.backgroundSelected,
                      color: theme.text,
                    },
                  ]}
                />
              </View>

              <View style={styles.modalActions}>
                <Pressable
                  onPress={closeFormModal}
                  disabled={saving}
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
                  onPress={handleSaveBook}
                  disabled={saving}
                  style={({ pressed }) => [styles.saveBtn, pressed && styles.pressed]}>
                  {saving ? (
                    <ActivityIndicator size="small" color="#052E16" />
                  ) : (
                    <Text style={styles.saveBtnText}>
                      {editingBook ? 'Simpan Perubahan' : 'Tambahkan Buku'}
                    </Text>
                  )}
                </Pressable>
              </View>
            </ScrollView>
          </View>
        </KeyboardAvoidingView>
      </Modal>

      {/* Modal Konfirmasi Hapus Buku */}
      <Modal
        visible={bookToDelete !== null}
        transparent
        animationType="fade"
        onRequestClose={() => {
          if (!deleting) setBookToDelete(null);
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
                name={{ ios: 'trash', android: 'delete', web: 'delete' }}
                tintColor="#F43F5E"
                size={24}
              />
            </View>
            <ThemedText type="smallBold" style={styles.confirmTitle}>
              Hapus Buku Ini?
            </ThemedText>
            <ThemedText type="small" themeColor="textSecondary" style={styles.confirmDesc}>
              Buku &quot;{bookToDelete?.title}&quot; akan dihapus permanen dari katalog perpustakaan.
            </ThemedText>

            <View style={styles.modalActions}>
              <Pressable
                onPress={() => setBookToDelete(null)}
                disabled={deleting}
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
                onPress={handleConfirmDelete}
                disabled={deleting}
                style={({ pressed }) => [styles.confirmDeleteBtn, pressed && styles.pressed]}>
                {deleting ? (
                  <ActivityIndicator size="small" color="#FFF" />
                ) : (
                  <Text style={styles.confirmDeleteBtnText}>Ya, Hapus</Text>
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
    gap: Spacing.two,
  },
  toolbar: {
    gap: Spacing.two,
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
  actionRow: {
    flexDirection: 'row',
    justifyContent: 'space-between',
    alignItems: 'center',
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
  addButton: {
    flexDirection: 'row',
    alignItems: 'center',
    gap: 6,
    backgroundColor: '#10B981',
    borderRadius: 10,
    paddingHorizontal: 12,
    height: 38,
  },
  addButtonText: {
    color: '#052E16',
    fontSize: 13,
    fontWeight: '700',
  },
  pressed: {
    opacity: 0.8,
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
  alertErrorText: {
    flex: 1,
    color: '#BE123C',
    fontSize: 13,
  },
  centerState: {
    paddingVertical: 40,
    alignItems: 'center',
    gap: 10,
  },
  emptyBox: {
    borderRadius: 14,
    borderWidth: 1,
    padding: Spacing.four,
    alignItems: 'center',
    gap: 8,
  },
  emptySubtitle: {
    textAlign: 'center',
  },
  list: {
    gap: Spacing.two,
  },
  card: {
    flexDirection: 'row',
    gap: 12,
    borderRadius: 14,
    borderWidth: 1,
    padding: 12,
  },
  cover: {
    width: 72,
    height: 102,
    borderRadius: 10,
  },
  cardInfo: {
    flex: 1,
    gap: 4,
  },
  cardTopRow: {
    flexDirection: 'row',
    justifyContent: 'space-between',
    alignItems: 'center',
    gap: 6,
  },
  categoryLabel: {
    fontSize: 11,
    fontWeight: '700',
    textTransform: 'uppercase',
    letterSpacing: 0.5,
  },
  stockPill: {
    paddingHorizontal: 8,
    paddingVertical: 2,
    borderRadius: 999,
    borderWidth: 1,
  },
  stockAvailable: {
    backgroundColor: 'rgba(16, 185, 129, 0.12)',
    borderColor: 'rgba(16, 185, 129, 0.35)',
  },
  stockEmpty: {
    backgroundColor: 'rgba(244, 63, 94, 0.12)',
    borderColor: 'rgba(244, 63, 94, 0.35)',
  },
  stockPillText: {
    fontSize: 11,
    fontWeight: '700',
  },
  bookTitle: {
    fontSize: 15,
  },
  cardActions: {
    flexDirection: 'row',
    gap: 8,
    marginTop: 8,
  },
  editBtn: {
    flexDirection: 'row',
    alignItems: 'center',
    gap: 5,
    paddingHorizontal: 10,
    paddingVertical: 6,
    borderRadius: 8,
    backgroundColor: 'rgba(245, 158, 11, 0.14)',
    borderWidth: 1,
    borderColor: 'rgba(245, 158, 11, 0.35)',
  },
  editBtnText: {
    color: '#D97706',
    fontSize: 12,
    fontWeight: '700',
  },
  deleteBtn: {
    flexDirection: 'row',
    alignItems: 'center',
    gap: 5,
    paddingHorizontal: 10,
    paddingVertical: 6,
    borderRadius: 8,
    backgroundColor: 'rgba(244, 63, 94, 0.12)',
    borderWidth: 1,
    borderColor: 'rgba(244, 63, 94, 0.35)',
  },
  deleteBtnText: {
    color: '#F43F5E',
    fontSize: 12,
    fontWeight: '700',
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
    maxHeight: '90%',
  },
  modalHeader: {
    flexDirection: 'row',
    justifyContent: 'space-between',
    alignItems: 'center',
    marginBottom: Spacing.two,
  },
  modalHeaderTitle: {
    fontSize: 17,
  },
  formContent: {
    gap: Spacing.two,
    paddingBottom: Spacing.three,
  },
  field: {
    gap: 6,
  },
  rowFields: {
    flexDirection: 'row',
    gap: Spacing.two,
  },
  flex1: {
    flex: 1,
  },
  flex2: {
    flex: 2,
  },
  input: {
    borderWidth: 1,
    borderRadius: 10,
    paddingHorizontal: 12,
    height: 44,
    fontSize: 14,
  },
  textArea: {
    height: 84,
    paddingTop: 10,
    paddingBottom: 10,
  },
  modalActions: {
    flexDirection: 'row',
    gap: 10,
    marginTop: Spacing.one,
  },
  cancelBtn: {
    flex: 1,
    borderWidth: 1,
    borderRadius: 10,
    paddingVertical: 12,
    alignItems: 'center',
    justifyContent: 'center',
  },
  saveBtn: {
    flex: 1.5,
    backgroundColor: '#10B981',
    borderRadius: 10,
    paddingVertical: 12,
    alignItems: 'center',
    justifyContent: 'center',
  },
  saveBtnText: {
    color: '#052E16',
    fontSize: 13,
    fontWeight: '700',
  },
  confirmBackdrop: {
    flex: 1,
    backgroundColor: 'rgba(0, 0, 0, 0.6)',
    alignItems: 'center',
    justifyContent: 'center',
    padding: Spacing.three,
  },
  confirmCard: {
    width: '100%',
    maxWidth: 380,
    borderRadius: 18,
    borderWidth: 1,
    padding: Spacing.three,
    alignItems: 'center',
    gap: Spacing.two,
  },
  confirmIconWrap: {
    width: 52,
    height: 52,
    borderRadius: 999,
    backgroundColor: 'rgba(244, 63, 94, 0.12)',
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
  confirmDeleteBtn: {
    flex: 1,
    backgroundColor: '#F43F5E',
    borderRadius: 10,
    paddingVertical: 12,
    alignItems: 'center',
    justifyContent: 'center',
  },
  confirmDeleteBtnText: {
    color: '#FFFFFF',
    fontSize: 13,
    fontWeight: '700',
  },
});
