import { Borrowing } from '@/services/api';

export const FINE_PER_DAY = 1000;

export interface FineInfo {
  lateDays: number;
  fine: number;
  isLate: boolean;
}

const MS_PER_DAY = 1000 * 60 * 60 * 24;

function parseLocalDate(dateStr: string): Date {
  const match = /^(\d{4})-(\d{2})-(\d{2})/.exec(dateStr);
  if (match) {
    const [, year, month, day] = match;
    return new Date(Number(year), Number(month) - 1, Number(day));
  }
  const parsed = new Date(dateStr);
  parsed.setHours(0, 0, 0, 0);
  return parsed;
}

/**
 * Computes overdue days and fine amount using the same Rp 1.000/day rule as the web admin dashboard.
 */
export function calculateFine(
  borrow: Pick<Borrowing, 'due_date' | 'return_date'>
): FineInfo {
  const dueDate = parseLocalDate(borrow.due_date);
  const comparisonDate = borrow.return_date
    ? parseLocalDate(borrow.return_date)
    : new Date();

  comparisonDate.setHours(0, 0, 0, 0);

  if (Number.isNaN(dueDate.getTime()) || Number.isNaN(comparisonDate.getTime())) {
    return { lateDays: 0, fine: 0, isLate: false };
  }

  const diffTime = comparisonDate.getTime() - dueDate.getTime();
  const diffDays = Math.floor(diffTime / MS_PER_DAY);

  if (diffDays > 0) {
    return {
      lateDays: diffDays,
      fine: diffDays * FINE_PER_DAY,
      isLate: true,
    };
  }

  return { lateDays: 0, fine: 0, isLate: false };
}

/**
 * Formats an integer amount into Indonesian Rupiah (e.g. 5000 -> "Rp 5.000").
 */
export function formatRupiah(amount: number): string {
  const rounded = Math.max(0, Math.round(amount));
  return `Rp ${rounded.toString().replace(/\B(?=(\d{3})+(?!\d))/g, '.')}`;
}
