export type EventListItemDto = {
  id: number;
  title: string;
  startsAtUtc: string;
  endsAtUtc: string;
  venueName?: string | null;
  city?: string | null;
  country?: string | null;
  createdAtUtc: string;
};

export type PagedResult<T> = {
  items: T[];
  pageNumber: number;
  pageSize: number;
  totalCount: number;
};

export type EventZoneDto = {
  id: number;
  name: string;
  capacity: number;
  priceAmount: number;
  priceCurrency: string;
};

export type EventDetailsDto = {
  id: number;
  title: string;
  description?: string | null;
  startsAtUtc: string;
  endsAtUtc: string;
  venueName?: string | null;
  city?: string | null;
  country?: string | null;
  createdAtUtc: string;
  zones: EventZoneDto[];
};

export type CreateZoneRequestDto = {
  name: string;
  capacity: number;
  priceAmount: number;
  priceCurrency: string;
};

export type CreateEventRequestDto = {
  title: string;
  description?: string | null;
  startsAtUtc: string;  // ISO
  endsAtUtc: string;    // ISO
  venueName?: string | null;
  city?: string | null;
  country?: string | null;
  zones: CreateZoneRequestDto[];
};