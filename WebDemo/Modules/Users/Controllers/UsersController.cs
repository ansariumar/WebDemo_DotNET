using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using WebDemo.Modules.Users.DTOs;
using WebDemo.Modules.Users.Services;

namespace WebDemo.Modules.Users.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase 
    {
        private readonly IUserService _userService;

        public UsersController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<UserResponseDto>>> GetAllUsers()
        {
            var users = await _userService.GetAllUserAsync();

            return Ok(users); 
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<UserResponseDto>> GetUserById( int id)
        {
            var user = await _userService.GetUserByIdAsync(id);
            if (user is null) return BadRequest();
            return Ok(user);
        }

        [HttpPost]
        public async Task<ActionResult<UserResponseDto>> CreateUser([FromBody] CreateUserDto newUser)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            try
            {
                var user = await _userService.CreateUserAsync(newUser);
                return CreatedAtAction(nameof(GetUserById), new { id = user.Id }, user);
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { error = ex.Message });
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<UserResponseDto>> UpdateUser(int id, [FromBody] UpdateUserDto newUserData)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            try
            {
                var user = await _userService.UpdateUserAsync(id, newUserData);
                return Ok(user);
            }
            catch(InvalidOperationException ex)
            {
                return Conflict(new { error = ex.Message });
            }
        }

        [HttpPatch("{id}")]
        public async Task<ActionResult<UserResponseDto>> PartialUpdateUser(int id, [FromBody] PatchUserDto newUserData)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            try
            {
                var user = await _userService.PatrialUpdateUserAsync(id, newUserData);
                return Ok(user);
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { error = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DelteUser(int id)
        {
            try
            {
                var user = await _userService.DeleteUserAsync(id);
                return NoContent();
            } 
            catch (InvalidOperationException ex)
            {
                return Conflict(new { error = ex.Message });
            }
        }
    }
}
