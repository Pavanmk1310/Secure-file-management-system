namespace FileUploadApi.DTOs
{
    public class FileResponseDto
    {
        public string FileName { get; set; }

        public string FileUrl { get; set; }   // Firebase URL OR local path

        public string? Description { get; set; }

        public long Size { get; set; }

        public DateTime UploadedAt { get; set; }
    }
}
