import Link from "next/link";

export default function HomePage() {
  return (
    <div className="space-y-4">
      <h1 className="text-2xl font-semibold">Event MVP</h1>
      <p className="text-gray-600">
        Simple MVP UI for your EventService + NotificationService architecture.
      </p>
      <div className="flex gap-3">
        <Link className="border rounded px-4 py-2" href="/events">View events</Link>
        <Link className="border rounded px-4 py-2" href="/events/new">Create event</Link>
      </div>
    </div>
  );
}