using Microsoft.AspNetCore.Mvc;

using ApiCrud.Models;
using ApiCrud.Services;

namespace ApiCrud.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EmployesController : ControllerBase
{
    private readonly EmployeService _service;

    public EmployesController(EmployeService service)
    {
        _service = service;
    }

    // GET /api/employes
    [HttpGet]
    public ActionResult<List<Employe>> GetTousLesEmployes()
    {
        var employes = _service.ObtenerTousLesEmployes();
        return Ok(employes);
    }

    // GET /api/employes/5
    [HttpGet("{id}")]
    public ActionResult<Employe> GetEmployeParId(int id)
    {
        var employe = _service.ObtenerEmployeParId(id);
        if (employe == null)
            return NotFound();

        return Ok(employe);
    }

    // POST /api/employes
    [HttpPost]
    public ActionResult<Employe> CreerEmploye([FromBody] Employe nouvelEmploye)
    {
        try
        {
            var employe = _service.CreerEmploye(nouvelEmploye);
            return CreatedAtAction(nameof(GetEmployeParId),
                new { id = employe.Id }, employe);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    // PUT /api/employes/5
    [HttpPut("{id}")]
    public ActionResult<Employe> ModifierEmploye(int id, [FromBody] Employe employeMisAJour)
    {
        try
        {
            var employe = _service.ModifierEmploye(id, employeMisAJour);
            return Ok(employe);
        }
        catch (Exception ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    // DELETE /api/employes/5
    [HttpDelete("{id}")]
    public ActionResult SupprimerEmploye(int id)
    {
        try
        {
            _service.SupprimerEmploye(id);
            return NoContent();
        }
        catch (Exception ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }
}
