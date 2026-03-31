using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MExpress.Infrastructure;

namespace MExpress.Web.Controllers;

[Route("api/ubigeo")]
[ApiController]
public class UbigeoController : ControllerBase
{
    private readonly AppDbContext _db;

    public UbigeoController(AppDbContext db)
    {
        _db = db;
    }

    // GET /api/ubigeo/departamentos
    [HttpGet("departamentos")]
    public async Task<IActionResult> GetDepartamentos()
    {
        var data = await _db.Ubigeo
            .Where(u => u.Provincia == "" && u.Distrito == "")
            .OrderBy(u => u.Departamento)
            .Select(u => new { u.Departamento })
            .Distinct()
            .ToListAsync();

        return Ok(data);
    }

    // GET /api/ubigeo/provincias?departamento=Lima
    [HttpGet("provincias")]
    public async Task<IActionResult> GetProvincias([FromQuery] string departamento)
    {
        var data = await _db.Ubigeo
            .Where(u => u.Departamento == departamento
                        && u.Provincia != ""
                        && u.Distrito == "")
            .OrderBy(u => u.Provincia)
            .Select(u => new { u.Provincia })
            .Distinct()
            .ToListAsync();

        return Ok(data);
    }

    // GET /api/ubigeo/distritos?departamento=Lima&provincia=Lima
    [HttpGet("distritos")]
    public async Task<IActionResult> GetDistritos(
        [FromQuery] string departamento,
        [FromQuery] string provincia)
    {
        var data = await _db.Ubigeo
            .Where(u => u.Departamento == departamento
                        && u.Provincia == provincia
                        && u.Distrito != "")
            .OrderBy(u => u.Distrito)
            .Select(u => new { u.CodigoUbigeo, u.Distrito })
            .ToListAsync();

        return Ok(data);
    }
}