using LibraryManagementSystem.Models;
using LibraryManagementSystem.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Microsoft.AspNetCore.Identity;


namespace LibraryManagementSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IUserRepository _repo;

        public UserController(IUserRepository repo)
        {
            _repo = repo;
        }

        
        // ADMIN: CREATE USER
        
        [Authorize(Roles = "Admin")]
        [HttpPost("create")]
        public async Task<IActionResult> CreateUser([FromBody] User user)
        {
            var created = await _repo.CreateUser(user);
            if (created == null)
                return BadRequest("Username already exists");
            return Ok(created);
        }

        
        // USER: GET OWN PROFILE
        
        [Authorize]
        [HttpGet("me")]
        public async Task<IActionResult> GetMyProfile()
        {
            var username = User.Identity?.Name;

            if (string.IsNullOrEmpty(username))
                return Unauthorized();

            var user = await _repo.GetUserByUsername(username);

            if (user == null || user.IsDeleted || user.IsBlocked)
                return Unauthorized();

            return Ok(user);
        }

        
        // ADMIN: UPDATE USER (NO PASSWORD / USERNAME)
        
        [Authorize(Roles = "Admin")]
        [HttpPatch("update/admin/{id}")]
        public async Task<IActionResult> AdminUpdateUser(
            int id,
            [FromBody] AdminUpdateUserDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var user = await _repo.GetUserById(id);

            if (user == null || user.IsDeleted)
                return NotFound();

            user.ContactNumber = dto.ContactNumber;
            user.Department = dto.Department;

            await _repo.UpdateUser(user);
            return Ok("User updated by admin");
        }

        
        // USER: UPDATE OWN PROFILE
        
        // [Authorize]
        // [HttpPatch("update/profile")]
        // public async Task<IActionResult> UpdateOwnProfile(
        //     [FromBody] UserUpdateDto dto)
        // {
        //     if (!ModelState.IsValid)
        //         return BadRequest(ModelState);

        //     var username = User.Identity?.Name;

        //     if (string.IsNullOrEmpty(username))
        //         return Unauthorized();

        //     var user = await _repo.GetUserByUsername(username);

        //     if (user == null || user.IsDeleted || user.IsBlocked)
        //         return Unauthorized();

        //     user.ContactNumber = dto.ContactNumber;
        //     user.Department = dto.Department;
        //     user.Password = dto.Password;

        //     await _repo.UpdateUser(user);
        //     return Ok("Profile updated successfully");
        // }
        [Authorize]
        [HttpPatch("update/profile")]
        public async Task<IActionResult> UpdateOwnProfile([FromBody] UserUpdateDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var username = User.Identity?.Name;
            if (string.IsNullOrEmpty(username))
                return Unauthorized();

            var user = await _repo.GetUserByUsername(username);

            if (user == null || user.IsDeleted || user.IsBlocked)
                return Unauthorized();

            // Update non-sensitive fields
            user.ContactNumber = dto.ContactNumber;
            user.Department = dto.Department;

            // Hash password ONLY if provided
            if (!string.IsNullOrWhiteSpace(dto.Password))
            {
                var hasher = new PasswordHasher<User>();
                user.Password = hasher.HashPassword(user, dto.Password);
            }

            await _repo.UpdateUser(user);
                return Ok("Profile updated successfully");
        }

        
        // ADMIN: BLOCK USER
        
        [Authorize(Roles = "Admin")]
        [HttpPatch("block/{id}")]
        public async Task<IActionResult> BlockUser(int id)
        {
            var user = await _repo.BlockUser(id);

            if (user == null)
                return NotFound();

            return Ok("User blocked successfully");
        }

        
        // ADMIN: GET ALL USERS (PAGINATED)
        
        [Authorize(Roles = "Admin")]
        [HttpGet("all")]
        public async Task<IActionResult> GetAllUsers(
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 5)
        {
            var (users, totalCount) =
                await _repo.GetUsersPaged(pageNumber, pageSize);

            return Ok(new
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalUsers = totalCount,
                TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize),
                Data = users
            });
        }

        
        // ADMIN: GET ACTIVE USERS ONLY
        
        [Authorize(Roles = "Admin")]
        [HttpGet("active")]
        public async Task<IActionResult> GetActiveUsers(
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 5)
        {
            var (users, totalCount) =
                await _repo.GetActiveUsersPaged(pageNumber, pageSize);

            return Ok(new
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalUsers = totalCount,
                TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize),
                Data = users
            });
        }

        [Authorize(Roles = "Admin")]
        [HttpPatch("unblock/{id}")]
        public async Task<IActionResult> UnblockUser(int id)
        {
            var user = await _repo.UnblockUser(id);

            if (user == null)
                return NotFound("User not found or deleted");

            return Ok("User unblocked successfully");
        }



        [Authorize(Roles = "Admin")]
        [HttpGet("blocked")]
        public async Task<IActionResult> GetBlockedUsers([FromQuery] int pageNumber = 1,[FromQuery] int pageSize = 5)
        {
            var (users, totalCount) =
            await _repo.GetBlockedUsersPaged(pageNumber, pageSize);

            return Ok(new
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalUsers = totalCount,
                TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize),
                Data = users
            });
        }
    }
}
