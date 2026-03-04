using Microsoft.AspNetCore.Http;

namespace FileUploadApi.DTOs
{
    public class UpdateFileDto
    {
        public IFormFile? NewFile { get; set; }   // Optional new file

        public string? Description { get; set; }   // Optional update description

        public string? CustomFileName { get; set; }   // Optional rename
    }
}
