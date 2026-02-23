"use client";

import { useEffect, useState } from "react";
import { apiFetch } from "@/lib/api";
import { EventListItemDto, PagedResult } from "@/types/events";
import EventCard from "@/components/EventCard";
import Pagination from "@/components/Pagination";

export default function EventsPage() {
  const [pageNumber, setPageNumber] = useState(1);
  const [pageSize] = useState(10);

  const [data, setData] = useState<PagedResult<EventListItemDto> | null>(null);
  const [error, setError] = useState<string>("");

  useEffect(() => {
    let cancelled = false;
    // eslint-disable-next-line react-hooks/set-state-in-effect
    setError("");

    apiFetch<PagedResult<EventListItemDto>>(`/events?pageNumber=${pageNumber}&pageSize=${pageSize}`)
      .then((res) => {
        if (!cancelled) setData(res);
      })
      .catch((e) => {
        if (!cancelled) setError(e?.message ?? "Error loading events");
      });

    return () => {
      cancelled = true;
    };
  }, [pageNumber, pageSize]);

  return (
    <div className="space-y-4">
      <div className="flex items-center justify-between gap-4">
        <h1 className="text-xl font-semibold">Events</h1>
        {data ? (
          <Pagination
            pageNumber={data.pageNumber}
            pageSize={data.pageSize}
            totalCount={data.totalCount}
            onChange={(p) => setPageNumber(p)}
          />
        ) : null}
      </div>

      {error ? (
        <div className="border rounded p-3 text-sm text-red-600">{error}</div>
      ) : null}

      {!data && !error ? <div className="text-sm text-gray-600">Loading...</div> : null}

      <div className="grid gap-3">
        {data?.items?.map((e) => <EventCard key={e.id} e={e} />)}
      </div>
    </div>
  );
}