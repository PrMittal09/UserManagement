using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using UserManagement.Interfaces;
using UserManagement.Requests;

namespace UserManagement.Controllers
{
    [ApiController]
    [Route("api/users")]
    [Authorize]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _svc;
        private readonly IStringLocalizer<SharedResources> _loc;

        public UsersController(IUserService svc, IStringLocalizer<SharedResources> loc)
        {
            _svc = svc;
            _loc = loc;
        }

        [HttpGet]
        public async Task<IActionResult> List([FromQuery] int page = 1, [FromQuery] int size = 20, CancellationToken ct = default)
        {
            var users = await _svc.ListAsync(page, size, ct);
            return Ok(new { message = _loc["UsersFetched"], data = users });
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> Get(Guid id, CancellationToken ct)
        {
            var user = await _svc.GetAsync(id, ct);
            if (user is null) return NotFound(new { message = _loc["UserNotFound"] });
            return Ok(new { message = _loc["UserFetched"], data = user });
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] UserCreateRequest dto, CancellationToken ct)
        {
            var user = await _svc.CreateAsync(dto, ct);
            return CreatedAtAction(nameof(Get), new { id = user.Id }, new { message = _loc["UserCreated"], data = user });
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] UserUpdateRequest dto, CancellationToken ct)
        {
            try
            {
                var user = await _svc.UpdateAsync(id, dto, ct);
                return Ok(new { message = _loc["UserUpdated"], data = user });
            }
            catch (KeyNotFoundException)
            {
                return NotFound(new { message = _loc["UserNotFound"] });
            }
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
        {
            await _svc.DeleteAsync(id, ct);
            return Ok(new { message = _loc["UserDeleted"] });
        }
    }
}
