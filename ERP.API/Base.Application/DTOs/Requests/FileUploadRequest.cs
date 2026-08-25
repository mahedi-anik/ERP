namespace Base.Application.DTOs.Requests
{
    public class FileUploadRequest
    {
        public string FileName { get; set; } = string.Empty;

        public string FileStream { get; set; } = string.Empty;

        public string FileType { get; set; } = string.Empty;
    }
}
