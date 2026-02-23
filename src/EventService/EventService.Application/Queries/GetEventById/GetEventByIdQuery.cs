using EventService.Application.DTOs;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EventService.Application.Queries.GetEventById
{
    public sealed record GetEventByIdQuery(long Id) : IRequest<EventDetailsDto?>;
}
