using CA_2.DTOs;
using CA_2.Models;
using CA_2.Services;
using Microsoft.AspNetCore.Mvc;

namespace CA_2.Controllers;

[ApiController]
[Route("api/hideout/stations")]
public class HideoutController(IHideoutService hideoutService) : ControllerBase
{
    /// <summary>
    /// Gets all available hideout stations 
    /// </summary>
    /// <remarks>
    /// The player does not need to be authenticated to access
    /// this generic endpoint for hideout stations. Returns a list
    /// of hideout DTOs.
    /// </remarks>
    /// <response code="200">
    /// Return a List of all hideout station DTOs
    /// </response>
    /// <response code="404">
    /// The stations were not found.
    /// </response>
    [HttpGet]
    [ProducesResponseType( typeof(IEnumerable<HideoutStationDto>), 200)]
    [ProducesResponseType( 404)]
    public async Task<ActionResult<List<HideoutStationDto>>> GetStations()
    {
        var stations = await hideoutService.GetStationsAsync();
        
        return Ok(stations);
    }
    /// <summary>
    /// Get a particular hideout station using the stations ID
    /// </summary>
    /// <remarks>
    /// The player does not need to be authenticated. The endpoint
    /// returns one station, of type HideoutStationDto, respective to the given station ID
    /// </remarks>
    /// <param name="stationId">
    /// The unique ID of the hideout station.
    /// </param>
    /// <response code="200">
    /// Return the respective hideout station
    /// </response>
    /// <response code="404">
    /// The station is not found.
    /// </response>
    [HttpGet("{stationId:int}")]
    [ProducesResponseType( typeof(HideoutStationDto), 200)]
    [ProducesResponseType( 404)]
    public async Task<ActionResult<HideoutStationDto>> GetStation(int stationId)
    {
        var station = await hideoutService.GetStationAsync(stationId);
        if (station is null)
            return NotFound("Hideout station does not exist");
        
        return Ok(station);
    }
}