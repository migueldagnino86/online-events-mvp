using EventService.Application.DTOs;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EventService.Application.Queries.GetPagedEvents
{
    public sealed record GetPagedEventsQuery(int PageNumber, int PageSize) : IRequest<PagedResult<EventListItemDto>>;
}
