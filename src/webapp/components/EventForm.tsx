"use client";

import { useState } from "react";
import { CreateEventRequestDto, CreateZoneRequestDto } from "@/types/events";
import FormField from "@/components/FormField";

type Props = {
  onSubmit: (payload: CreateEventRequestDto) => Promise<void>;
  submitting?: boolean;
};

function nowPlus(hours: number) {
  const d = new Date();
  d.setHours(d.getHours() + hours);
  // datetime-local expects "YYYY-MM-DDTHH:mm"
  return d.toISOString().slice(0, 16);
}

export default function EventForm({ onSubmit, submitting }: Props) {
  const [title, setTitle] = useState("");
  const [description, setDescription] = useState("");
  const [startsAt, setStartsAt] = useState(nowPlus(2));
  const [endsAt, setEndsAt] = useState(nowPlus(4));
  const [venueName, setVenueName] = useState("");
  const [city, setCity] = useState("");
  const [country, setCountry] = useState("");

  const [zones, setZones] = useState<CreateZoneRequestDto[]>([
    { name: "General", capacity: 100, priceAmount: 10, priceCurrency: "USD" },
  ]);

  function updateZone(i: number, patch: Partial<CreateZoneRequestDto>) {
    setZones((z) => z.map((item, idx) => (idx === i ? { ...item, ...patch } : item)));
  }

  function addZone() {
    setZones((z) => [...z, { name: "VIP", capacity: 50, priceAmount: 25, priceCurrency: "USD" }]);
  }

  function removeZone(i: number) {
    setZones((z) => z.filter((_, idx) => idx !== i));
  }

  async function handleSubmit(e: React.FormEvent) {
    e.preventDefault();

    const payload: CreateEventRequestDto = {
      title,
      description: description.trim() ? description : null,
      startsAtUtc: new Date(startsAt).toISOString(),
      endsAtUtc: new Date(endsAt).toISOString(),
      venueName: venueName.trim() ? venueName : null,
      city: city.trim() ? city : null,
      country: country.trim() ? country : null,
      zones: zones.map((z) => ({
        name: z.name,
        capacity: Number(z.capacity),
        priceAmount: Number(z.priceAmount),
        priceCurrency: (z.priceCurrency || "USD").toUpperCase(),
      })),
    };

    await onSubmit(payload);
  }

  return (
    <form onSubmit={handleSubmit} className="space-y-6">
      <div className="grid md:grid-cols-2 gap-4">
        <FormField label="Title">
          <input className="w-full border rounded px-3 py-2"
            value={title} onChange={(e) => setTitle(e.target.value)} required />
        </FormField>

        <FormField label="Venue name">
          <input className="w-full border rounded px-3 py-2"
            value={venueName} onChange={(e) => setVenueName(e.target.value)} />
        </FormField>

        <FormField label="Starts at (local)" hint="We’ll send as UTC ISO to the API">
          <input type="datetime-local" className="w-full border rounded px-3 py-2"
            value={startsAt} onChange={(e) => setStartsAt(e.target.value)} required />
        </FormField>

        <FormField label="Ends at (local)">
          <input type="datetime-local" className="w-full border rounded px-3 py-2"
            value={endsAt} onChange={(e) => setEndsAt(e.target.value)} required />
        </FormField>

        <FormField label="City">
          <input className="w-full border rounded px-3 py-2"
            value={city} onChange={(e) => setCity(e.target.value)} />
        </FormField>

        <FormField label="Country">
          <input className="w-full border rounded px-3 py-2"
            value={country} onChange={(e) => setCountry(e.target.value)} />
        </FormField>
      </div>

      <FormField label="Description">
        <textarea className="w-full border rounded px-3 py-2 min-h-[90px]"
          value={description} onChange={(e) => setDescription(e.target.value)} />
      </FormField>

      <div className="border rounded-lg p-4 space-y-3">
        <div className="flex items-center justify-between">
          <h3 className="font-semibold">Zones</h3>
          <button type="button" className="border rounded px-3 py-1" onClick={addZone}>
            Add zone
          </button>
        </div>

        <div className="space-y-3">
          {zones.map((z, i) => (
            <div key={i} className="grid md:grid-cols-4 gap-2 items-end">
              <FormField label="Name">
                <input className="w-full border rounded px-3 py-2"
                  value={z.name} onChange={(e) => updateZone(i, { name: e.target.value })} required />
              </FormField>

              <FormField label="Capacity">
                <input type="number" min={0} className="w-full border rounded px-3 py-2"
                  value={z.capacity} onChange={(e) => updateZone(i, { capacity: Number(e.target.value) })} required />
              </FormField>

              <FormField label="Price">
                <input type="number" min={0} step="0.01" className="w-full border rounded px-3 py-2"
                  value={z.priceAmount} onChange={(e) => updateZone(i, { priceAmount: Number(e.target.value) })} required />
              </FormField>

              <div className="flex gap-2">
                <div className="flex-1">
                  <FormField label="Currency">
                    <input className="w-full border rounded px-3 py-2"
                      value={z.priceCurrency} onChange={(e) => updateZone(i, { priceCurrency: e.target.value })} />
                  </FormField>
                </div>
                {zones.length > 1 ? (
                  <button type="button" className="border rounded px-3 py-2 h-[42px]"
                    onClick={() => removeZone(i)}>
                    Remove
                  </button>
                ) : null}
              </div>
            </div>
          ))}
        </div>
      </div>

      <button
        disabled={submitting}
        className="border rounded px-4 py-2 disabled:opacity-50"
        type="submit"
      >
        {submitting ? "Creating..." : "Create event"}
      </button>
    </form>
  );
}