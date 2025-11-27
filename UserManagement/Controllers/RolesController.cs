using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using UserManagement.Interfaces;
using UserManagement.Requests;
namespace UserManagement.Controllers;

[ApiController]
[Route("api/roles")]
[Authorize(Roles = "Admin")]
public class RolesController : ControllerBase
{
    private readonly IRoleService _svc;
    private readonly IStringLocalizer<SharedResources> _loc;

    public RolesController(IRoleService svc, IStringLocalizer<SharedResources> loc)
    {
        _svc = svc;
        _loc = loc;
    }

    [HttpGet]
    public async Task<IActionResult> List(CancellationToken ct)
    {
        var roles = await _svc.ListAsync(ct);
        return Ok(new { message = _loc["RolesFetched"], data = roles });
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> Get(Guid id, CancellationToken ct)
    {
        var role = await _svc.GetAsync(id, ct);
        if (role is null) return NotFound(new { message = _loc["RoleNotFound"] });
        return Ok(new { message = _loc["RoleFetched"], data = role });
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] RoleCreateRequest dto, CancellationToken ct)
    {
        var role = await _svc.CreateAsync(dto, ct);
        return CreatedAtAction(nameof(Get), new { id = role.Id }, new { message = _loc["RoleCreated"], data = role });
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] RoleUpdateRequest dto, CancellationToken ct)
    {
        try
        {
            var role = await _svc.UpdateAsync(id, dto, ct);
            return Ok(new { message = _loc["RoleUpdated"], data = role });
        }
        catch (KeyNotFoundException)
        {
            return NotFound(new { message = _loc["RoleNotFound"] });
        }
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        await _svc.DeleteAsync(id, ct);
        return Ok(new { message = _loc["RoleDeleted"] });
    }
}
