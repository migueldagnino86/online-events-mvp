/* eslint-disable @typescript-eslint/no-explicit-any */
"use client";

import { useState } from "react";
import { useRouter } from "next/navigation";
import EventForm from "@/components/EventForm";
import { apiFetch } from "@/lib/api";
import { CreateEventRequestDto } from "@/types/events";

export default function CreateEventPage() {
  const router = useRouter();
  const [submitting, setSubmitting] = useState(false);
  const [error, setError] = useState("");

  async function handleSubmit(payload: CreateEventRequestDto) {
    setSubmitting(true);
    setError("");

    try {
      const res = await apiFetch<{ id: number }>(`/events`, { method: "POST", body: payload });
      router.push(`/events/${res.id}`);
    } catch (e: any) {
      setError(e?.message ?? "Failed to create event");
    } finally {
      setSubmitting(false);
    }
  }

  return (
    <div className="space-y-4">
      <h1 className="text-xl font-semibold">Create Event</h1>

      {error ? (
        <div className="border rounded p-3 text-sm text-red-600">{error}</div>
      ) : null}

      <EventForm onSubmit={handleSubmit} submitting={submitting} />
    </div>
  );
}