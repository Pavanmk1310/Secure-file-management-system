using Microsoft.AspNetCore.Mvc;

namespace FileUploadApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FileUploadController : ControllerBase
    {
        private readonly string _uploadPath;

        public FileUploadController()
        {
            _uploadPath = Path.Combine(Directory.GetCurrentDirectory(), "Uploads");

            if (!Directory.Exists(_uploadPath))
                Directory.CreateDirectory(_uploadPath);
        }

        // ===================== GET ALL FILES =====================
        [HttpGet("all")]
        public IActionResult GetAllFiles()
        {
            var files = Directory.GetFiles(_uploadPath)
                                 .Select(f => new
                                 {
                                     FileName = Path.GetFileName(f),
                                     Size = new FileInfo(f).Length
                                 });

            return Ok(files);
        }

        // ===================== VIEW FILE =====================
        [HttpGet("view/{fileName}")]
        public IActionResult ViewFile(string fileName)
        {
            var filePath = Path.Combine(_uploadPath, fileName);

            if (!System.IO.File.Exists(filePath))
                return NotFound("File not found.");

            return PhysicalFile(filePath, "application/octet-stream", fileName);
        }

        // ===================== UPLOAD =====================
        [HttpPost("upload")]
        [Consumes("multipart/form-data")]   // IMPORTANT FOR SWAGGER
        public async Task<IActionResult> UploadFile(
            IFormFile file,
            [FromForm] string? name,
            [FromForm] string? description)
        {
            if (file == null || file.Length == 0)
                return BadRequest("No file uploaded.");

            var filePath = Path.Combine(_uploadPath, file.FileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            return Ok(new
            {
                Message = "File uploaded",
                FileName = file.FileName,
                Name = name,
                Description = description
            });
        }

        // ===================== DELETE =====================
        [HttpDelete("delete/{fileName}")]
        public IActionResult DeleteFile(string fileName)
        {
            var filePath = Path.Combine(_uploadPath, fileName);

            if (!System.IO.File.Exists(filePath))
                return NotFound("File not found.");

            System.IO.File.Delete(filePath);

            return Ok(new { Message = "File deleted", FileName = fileName });
        }

        // ===================== UPDATE =====================
        [HttpPut("update/{fileName}")]
        [Consumes("multipart/form-data")]   // IMPORTANT FOR SWAGGER
        public async Task<IActionResult> UpdateFile(
            string fileName,
            IFormFile newFile,
            [FromForm] string? name,
            [FromForm] string? description)
        {
            if (newFile == null || newFile.Length == 0)
                return BadRequest("No file uploaded.");

            var oldPath = Path.Combine(_uploadPath, fileName);

            if (!System.IO.File.Exists(oldPath))
                return NotFound("File not found.");

            System.IO.File.Delete(oldPath);

            var newPath = Path.Combine(_uploadPath, newFile.FileName);

            using (var stream = new FileStream(newPath, FileMode.Create))
            {
                await newFile.CopyToAsync(stream);
            }

            return Ok(new
            {
                Message = "File updated",
                OldFile = fileName,
                NewFile = newFile.FileName,
                Name = name,
                Description = description
            });
        }
    }
}
