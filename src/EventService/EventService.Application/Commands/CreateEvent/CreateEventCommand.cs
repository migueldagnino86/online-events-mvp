using EventService.Application.DTOs;
using MediatR;

namespace EventService.Application.Commands.CreateEvent
{
    public sealed record CreateEventCommand(CreateEventRequestDto Request) : IRequest<long>;
}
