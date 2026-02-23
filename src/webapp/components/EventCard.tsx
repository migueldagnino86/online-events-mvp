import Link from "next/link";
import { EventListItemDto } from "@/types/events";
import { formatUtc } from "@/lib/dates";

export default function EventCard({ e }: { e: EventListItemDto }) {
  return (
    <Link
      href={`/events/${e.id}`}
      className="block border rounded-lg p-4 hover:bg-gray-50"
    >
      <div className="flex items-start justify-between gap-4">
        <div>
          <h3 className="font-semibold">{e.title}</h3>
          <p className="text-sm text-gray-600">
            {formatUtc(e.startsAtUtc)} → {formatUtc(e.endsAtUtc)}
          </p>
          <p className="text-sm text-gray-600">
            {[e.venueName, e.city, e.country].filter(Boolean).join(" · ")}
          </p>
        </div>
        <div className="text-sm text-gray-500">#{e.id}</div>
      </div>
    </Link>
  );
}