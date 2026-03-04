using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace FileUploadApi.DTOs   // change to your project namespace if different
{
    public class UploadFileDto
    {
        [Required]
        public IFormFile File { get; set; }   // actual file

        public string? Description { get; set; }  // optional metadata

        public string? CustomFileName { get; set; } // optional rename
    }
}
