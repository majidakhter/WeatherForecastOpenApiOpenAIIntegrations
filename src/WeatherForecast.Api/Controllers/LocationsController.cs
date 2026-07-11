using MediatR;
using CleanCodePractice.Application.Locations.Queries;
using CleanCodePractice.Application.Locations.Models;
using Microsoft.AspNetCore.Mvc;

namespace CleanCodePractice.Api.Controllers
{
    [ApiController]
    [Route("api/locations")]
    [Produces("application/json")]
    public sealed class LocationsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public LocationsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        [ProducesResponseType(typeof(List<LocationDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> Get()
        {
            var locations = await _mediator.Send(new GetLocationsQuery());
            return Ok(locations);
        }
    }
}