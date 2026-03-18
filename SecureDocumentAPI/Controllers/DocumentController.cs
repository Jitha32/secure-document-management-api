using Microsoft.AspNetCore.Mvc;
using SecureDocumentAPI.Data;
using SecureDocumentAPI.Models;
using SecureDocumentAPI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace SecureDocumentAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class DocumentController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly S3Service _s3Service;

        public DocumentController(ApplicationDbContext context, S3Service s3Service)
        {
            _context = context;
            _s3Service = s3Service;
        }
        public async Task<IActionResult> UploadDocument(IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                return BadRequest("File is empty");
            }

            if (file.Length > 10 * 1024 * 1024)
            {
                return BadRequest("File size exceeds 10MB");
            }

            var allowedTypes = new[] { ".png", ".jpg", ".jpeg", ".pdf" };

            var extension = Path.GetExtension(file.FileName).ToLower();

            if (!allowedTypes.Contains(extension))
            {
                return BadRequest("File type not allowed");
            }

            var userEmail = User.FindFirst(ClaimTypes.Email)?.Value;

            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Email == userEmail);

            if (user == null)
            {
                return Unauthorized("User not found");
            }

            var key = await _s3Service.UploadFileAsync(file);

            var document = new Document
            {
                FileName = file.FileName,
                S3Key = key,
                UploadedBy = user.Id,
                UploadDate = DateTime.Now
            };

            _context.Documents.Add(document);
            await _context.SaveChangesAsync();

            return Ok("File uploaded successfully");
        }


        [Authorize]
        [HttpGet]
        public async Task<IActionResult> GetDocuments()
        {
            var documents = await _context.Documents
                .Select(d => new
                {
                    d.Id,
                    d.FileName,
                    d.UploadDate
                })
                .ToListAsync();

            return Ok(documents);
        }

        [Authorize]
        [HttpGet("{id}")]
        public async Task<IActionResult> DownloadDocument(int id)
        {
            var document = await _context.Documents.FindAsync(id);

            if (document == null)
            {
                return NotFound("Document not found");
            }

            var fileStream = await _s3Service.DownloadFileAsync(document.S3Key);

            return File(fileStream, "application/octet-stream", document.FileName);
        }

        [Authorize]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteDocument(int id)
        {
            var document = await _context.Documents.FindAsync(id);

            if (document == null)
            {
                return NotFound("Document not found");
            }

            await _s3Service.DeleteFileAsync(document.S3Key);

            _context.Documents.Remove(document);
            await _context.SaveChangesAsync();

            return Ok("Document deleted successfully");
        }
    }
}