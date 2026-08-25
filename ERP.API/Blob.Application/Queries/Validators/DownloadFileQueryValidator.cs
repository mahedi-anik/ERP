using Base.Application.Extensions;
using Base.Application.Services.Interfaces;
using FluentValidation;

namespace Blob.Application.Queries.Validators;

public class DownloadFileQueryValidator : AbstractValidator<DownloadFileQuery>
{
    private readonly IStorageService _storageService;

    public DownloadFileQueryValidator(
        IStorageService storageService)
    {
        _storageService = storageService;

        RuleFor(x => x.FileId)
            .NotNull().NotEmpty();

        RuleFor(x => x.FileId)
            .MustAsync(BeAnExistingBlobFile)
            .WithMessage("File doesn't exist.").When(x => !x.FileId.IsNullOrBlank());
    }

    private async Task<bool> BeAnExistingBlobFile(string fileId, CancellationToken token)
    {
        return await _storageService.BeAnExistingBlobFile(fileId);
    }
}
