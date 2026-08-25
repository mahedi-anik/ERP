using AutoMapper;
using Base.Application.DTOs.Responses;
using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using Base.Application.Services.Interfaces;
using Base.Domain.Entities.BlobModule;
using Base.Domain.Entities.InventoryManagement;
using Base.Domain.Enums;
using InventoryManagement.Application.DTOs.Response;
using InventoryManagement.Application.Repositories.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;

namespace InventoryManagement.Application.Commands.Products;

public class UpdateProductCommandHandler(
    ILogger<UpdateProductCommandHandler> logger,
    UpdateProductCommandValidator validator,
    IAuthenticationContextProvider authenticationContextProvider,
    IStorageService storageService,
    IProductRepository repository,
    IMapper mapper
) : IRequestHandler<UpdateProductCommand, ServiceResponse>
{
    #region Methods

    public async Task<ServiceResponse> Handle(
        UpdateProductCommand command,
        CancellationToken cancellationToken
    )
    {
        try
        {
            var validationResult = await validator.ValidateAsync(command, cancellationToken);
            validationResult.EnsureValidation();

            var authCtx = authenticationContextProvider.GetAuthenticationContext();

            var product = await repository.FindAsync(command.Id);

            mapper.Map(command, product);

            await repository.UpdateAsync(product);

            await SaveAdditionalInformation(command, product);

            var productResponse = mapper.Map<ProductResponse>(product);

            return ServiceResponse.BuildSuccessResponse(productResponse, authCtx.RequestUri);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, ex.Message);
            throw;
        }
    }

    private async Task SaveAdditionalInformation(UpdateProductCommand command, Product product)
    {
        var profileImage = command.ImageURL;

        if (!string.IsNullOrEmpty(profileImage?.FileStream))
        {
            var fileData = new BlobFile()
            {
                Id = product.ImageURL ?? Guid.NewGuid().ToString(),
                Directory = FileSubDirectoryTypeEnum.Product.ToString(),
                Name = profileImage.FileName,
                Extension = profileImage.FileType,
                FileStream = profileImage.FileStream,
            };
            fileData = await storageService.SaveFile(fileData);
            product.ImageURL = fileData.Id;
        }

    }

    #endregion
}
