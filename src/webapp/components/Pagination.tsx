"use client";

type Props = {
  pageNumber: number;
  pageSize: number;
  totalCount: number;
  onChange: (page: number) => void;
};

export default function Pagination({ pageNumber, pageSize, totalCount, onChange }: Props) {
  const totalPages = Math.max(1, Math.ceil(totalCount / pageSize));

  return (
    <div className="flex items-center gap-3">
      <button
        className="border rounded px-3 py-1 disabled:opacity-50"
        onClick={() => onChange(pageNumber - 1)}
        disabled={pageNumber <= 1}
      >
        Prev
      </button>

      <span className="text-sm">
        Page <b>{pageNumber}</b> / {totalPages} · Total <b>{totalCount}</b>
      </span>

      <button
        className="border rounded px-3 py-1 disabled:opacity-50"
        onClick={() => onChange(pageNumber + 1)}
        disabled={pageNumber >= totalPages}
      >
        Next
      </button>
    </div>
  );
}