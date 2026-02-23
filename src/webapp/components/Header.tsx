import Link from "next/link";

export default function Header() {
  return (
    <header className="border-b">
      <div className="mx-auto max-w-5xl px-4 py-4 flex items-center justify-between">
        <Link href="/" className="font-semibold">
          Event MVP
        </Link>
        <nav className="flex gap-4 text-sm">
          <Link href="/events" className="hover:underline">
            Events
          </Link>
          <Link href="/events/new" className="hover:underline">
            Create
          </Link>
        </nav>
      </div>
    </header>
  );
}