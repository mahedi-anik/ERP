using System.Net.Mime;

namespace Base.Application.Extensions;

public static class ContentTypeExtensions
{
    private static readonly Dictionary<string, string> ContentTypes = new Dictionary<string, string>
    {
        { ".txt", "text/plain" },
        { ".pdf", "application/pdf" },
        { ".jpg", "image/jpeg" },
        { ".jpeg", "image/jpeg" },
        { ".png", "image/png" },
        { ".gif", "image/gif" },
        { ".xlsx", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet" },
        { ".docx", "application/vnd.openxmlformats-officedocument.wordprocessingml.document" },
        // Add more mappings as needed
    };

    public static string GetContentType(this string fileExtension)
    {
        if (string.IsNullOrWhiteSpace(fileExtension))
            throw new ArgumentException("File extension cannot be null, empty, or whitespace.", nameof(fileExtension));

        if (fileExtension.Contains(".") && !fileExtension.StartsWith("."))
            fileExtension = "." + fileExtension.Split('.')[fileExtension.Split('.').Length - 1];

        string normalizedExtension = fileExtension.Trim().ToLowerInvariant();
        if (!normalizedExtension.StartsWith("."))
            normalizedExtension = "." + normalizedExtension;

        if (ContentTypes.TryGetValue(normalizedExtension, out var contentType))
            return contentType;

        return MediaTypeNames.Application.Octet; // Default content type for unknown extensions.
    }
}
