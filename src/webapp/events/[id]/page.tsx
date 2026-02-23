import { apiFetch } from "@/lib/api";
import { EventDetailsDto } from "@/types/events";
import { formatUtc } from "@/lib/dates";

type Props = { params: { id: string } };

export default async function EventDetailsPage({ params }: Props) {
  const id = Number(params.id);
  const e = await apiFetch<EventDetailsDto>(`/events/${id}`, { cache: "no-store" });

  return (
    <div className="space-y-4">
      <div className="border rounded-lg p-4">
        <div className="flex items-start justify-between gap-4">
          <div>
            <h1 className="text-xl font-semibold">{e.title}</h1>
            <p className="text-sm text-gray-600">
              {formatUtc(e.startsAtUtc)} → {formatUtc(e.endsAtUtc)}
            </p>
            <p className="text-sm text-gray-600">
              {[e.venueName, e.city, e.country].filter(Boolean).join(" · ")}
            </p>
          </div>
          <div className="text-sm text-gray-500">#{e.id}</div>
        </div>

        {e.description ? (
          <p className="mt-3 text-sm whitespace-pre-wrap">{e.description}</p>
        ) : null}
      </div>

      <div className="border rounded-lg p-4">
        <h2 className="font-semibold mb-3">Zones</h2>
        <div className="grid gap-2">
          {e.zones.map((z) => (
            <div key={z.id} className="border rounded p-3 text-sm flex justify-between">
              <div>
                <div className="font-medium">{z.name}</div>
                <div className="text-gray-600">Capacity: {z.capacity}</div>
              </div>
              <div className="text-gray-700">
                {z.priceCurrency} {z.priceAmount}
              </div>
            </div>
          ))}
        </div>
      </div>
    </div>
  );
}