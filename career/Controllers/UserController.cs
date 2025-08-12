using career.Data;
using career.DTO;
using career.services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace career.Controllers
{
    public class UserController : Controller
    {
        private readonly DataContext _context;

        public UserController(DataContext context)
        {
            _context = context;
        }

        [Authorize]
        [HttpPut("update-name")]
        public async Task<IActionResult> UpdateName([FromBody] UpdateNameDto dto)
        {
            var email = User.FindFirst(ClaimTypes.Email)?.Value;
            if (string.IsNullOrEmpty(email)) return Unauthorized();

            var user = await _context.User.FirstOrDefaultAsync(u => u.Email == email);
            if (user == null) return NotFound("User not found.");

            user.Name = dto.NewName;
            await _context.SaveChangesAsync();

            return Ok(new { Message = "Name updated successfully.", user.Name });
        }

        [Authorize]
        [HttpPost("upload-avatar")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> UploadAvatar([FromForm] UpdateAvatarDto dto)
        {
            if (dto.Avatar == null || dto.Avatar.Length == 0)
                return BadRequest("No file uploaded.");

            var folderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "avatars");
            if (!Directory.Exists(folderPath))
                Directory.CreateDirectory(folderPath);

            var fileName = $"{Guid.NewGuid()}{Path.GetExtension(dto.Avatar.FileName)}";
            var filePath = Path.Combine(folderPath, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await dto.Avatar.CopyToAsync(stream);
            }

            var email = User.FindFirst(ClaimTypes.Email)?.Value;
            var user = await _context.User.FirstOrDefaultAsync(u => u.Email == email);
            user.AvatarUrl = $"/avatars/{fileName}";
            await _context.SaveChangesAsync();

            return Ok(new { Message = "Avatar uploaded successfully", user.AvatarUrl });
        }



        [Authorize]
        [HttpGet("profile")]
        public async Task<IActionResult> GetProfile()
        {
            var email = User.FindFirst(ClaimTypes.Email)?.Value;
            if (string.IsNullOrEmpty(email)) return Unauthorized();

            var user = await _context.User.FirstOrDefaultAsync(u => u.Email == email);
            if (user == null) return NotFound("User not found.");

            return Ok(new
            {
                user.Name,
                user.AvatarUrl
            });
        }


    }
}
