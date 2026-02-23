using EventService.Application.Commands.CreateEvent;
using EventService.Application.DTOs;
using EventService.Application.Queries.GetEventById;
using EventService.Application.Queries.GetPagedEvents;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace EventService.API.Controllers
{
    [ApiController]
    [Route("events")]
    public sealed class EventsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public EventsController(IMediator mediator) => _mediator = mediator;

        /// <summary>
        /// Create event (MVP)
        /// </summary>
        [HttpPost]
        [ProducesResponseType(typeof(object), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(string), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Create([FromBody] CreateEventRequestDto request, CancellationToken ct)
        {
            try
            {
                var id = await _mediator.Send(new CreateEventCommand(request), ct);
                return Created($"/events/{id}", new { id });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// Get paged events
        /// </summary>
        [HttpGet]
        [ProducesResponseType(typeof(PagedResult<EventListItemDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<PagedResult<EventListItemDto>>> GetPaged(
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 20,
            CancellationToken ct = default)
        {
            var result = await _mediator.Send(new GetPagedEventsQuery(pageNumber, pageSize), ct);
            return Ok(result);
        }

        /// <summary>
        /// Get event by id (details + zones)
        /// </summary>
        [HttpGet("{id:long}")]
        [ProducesResponseType(typeof(EventDetailsDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetById([FromRoute] long id, CancellationToken ct)
        {
            var result = await _mediator.Send(new GetEventByIdQuery(id), ct);
            return result is null ? NotFound() : Ok(result);
        }
    }
}
