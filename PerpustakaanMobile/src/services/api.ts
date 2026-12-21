const API_BASE =
  process.env.EXPO_PUBLIC_API_URL || 'http://localhost:3000/api';

export interface User {
  id: number;
  name: string;
  username: string;
  email: string;
  role: 'admin' | 'member';
  created_at?: string;
}

export interface Book {
  id: number;
  title: string;
  author: string;
  category: string;
  stock: number;
  cover_url: string;
  description: string;
}

export interface Borrowing {
  id: number;
  user_id: number;
  book_id: number;
  borrow_date: string;
  due_date: string;
  return_date: string | null;
  status: 'borrowed' | 'returned';
  notes: string;
  book_title: string;
  book_author: string;
  cover_url: string;
  category?: string;
}

export interface AdminBorrowing extends Borrowing {
  user_name: string;
  user_email: string;
}

export interface BookPayload {
  title: string;
  author: string;
  category: string;
  stock: number;
  cover_url?: string;
  description?: string;
}

export interface BasicApiResponse {
  success: boolean;
  message?: string;
  status?: number;
}

export interface ApiResponse<T> {
  success: boolean;
  data: T;
  message?: string;
  status?: number;
}

export interface LoginResponse {
  success: boolean;
  message?: string;
  token?: string;
  user?: User;
  status?: number;
}

async function request<T>(
  path: string,
  options: RequestInit = {},
  token?: string
): Promise<T> {
  const headers: Record<string, string> = {
    'Content-Type': 'application/json',
    ...(options.headers as Record<string, string>),
  };

  if (token) {
    headers.Authorization = `Bearer ${token}`;
  }

  const res = await fetch(`${API_BASE}${path}`, {
    ...options,
    headers,
  });

  const data = (await res.json()) as T;
  return {
    ...data,
    status: res.status,
  };
}

// --- Auth ---
export function login(identifier: string, password: string) {
  return request<LoginResponse>('/auth/login', {
    method: 'POST',
    body: JSON.stringify({ identifier, password }),
  });
}

export function register(
  name: string,
  username: string,
  email: string,
  password: string
) {
  return request<ApiResponse<User>>('/auth/register', {
    method: 'POST',
    body: JSON.stringify({ name, username, email, password }),
  });
}

export function getProfile(token: string) {
  return request<ApiResponse<User>>('/auth/me', {}, token);
}

// --- Buku ---
export function getCategories() {
  return request<ApiResponse<string[]>>('/books/categories');
}

export function getBooks(search = '', category = '') {
  const params = new URLSearchParams();
  if (search) params.append('search', search);
  if (category) params.append('category', category);

  const query = params.toString();
  const path = query ? `/books?${query}` : '/books';

  return request<ApiResponse<Book[]>>(path);
}

export function getBookById(id: number | string) {
  return request<ApiResponse<Book>>(`/books/${id}`);
}

// --- Peminjaman ---
export function borrowBook(token: string, book_id: number, notes = '') {
  return request<ApiResponse<{ borrow_id: number; book_title: string }>>(
    '/borrowings',
    {
      method: 'POST',
      body: JSON.stringify({ book_id, notes }),
    },
    token
  );
}

export function getMyBorrowings(token: string) {
  return request<ApiResponse<Borrowing[]>>('/borrowings/my', {}, token);
}

// --- Admin: Pengguna ---
export function getUsers(token: string) {
  return request<ApiResponse<User[]>>('/auth/users', {}, token);
}

// --- Admin: Kelola Buku ---
export function createBook(token: string, payload: BookPayload) {
  return request<ApiResponse<Book>>(
    '/books',
    {
      method: 'POST',
      body: JSON.stringify(payload),
    },
    token
  );
}

export function updateBook(
  token: string,
  id: number | string,
  payload: Partial<BookPayload>
) {
  return request<ApiResponse<Book>>(
    `/books/${id}`,
    {
      method: 'PUT',
      body: JSON.stringify(payload),
    },
    token
  );
}

export function deleteBook(token: string, id: number | string) {
  return request<BasicApiResponse>(
    `/books/${id}`,
    {
      method: 'DELETE',
    },
    token
  );
}

// --- Admin: Kelola Peminjaman ---
export function getAllBorrowings(token: string) {
  return request<ApiResponse<AdminBorrowing[]>>('/borrowings', {}, token);
}

export function returnBook(token: string, borrowId: number | string) {
  return request<BasicApiResponse>(
    `/borrowings/${borrowId}/return`,
    {
      method: 'PUT',
    },
    token
  );
}
