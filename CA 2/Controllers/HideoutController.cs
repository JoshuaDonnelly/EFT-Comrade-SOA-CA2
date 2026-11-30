using CA_2.DTOs;
using CA_2.Models;
using CA_2.Services;
using Microsoft.AspNetCore.Mvc;

namespace CA_2.Controllers;
[ApiController]
[Route("api/hideout/stations")]
public class HideoutController(IHideoutService hideoutService) : ControllerBase
{
    // GET /api/hideout/stations
    [HttpGet]
    public async Task<ActionResult<List<HideoutStationDto>>> GetStations()
    {
        var stations = await hideoutService.GetStationsAsync();
        
        return Ok(stations);
    }
    // GET /api/hideout/stations/1
    [HttpGet("{stationId:int}")]
    public async Task<ActionResult<HideoutStationDto>> GetStation(int stationId)
    {
        var station = await hideoutService.GetStationAsync(stationId);
        if (station is null)
            return NotFound("Hideout station does not exist");
        
        return Ok(station);
    }
}