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

public class CreateProductCommandHandler(
    ILogger<CreateProductCommandHandler> logger,
    CreateProductCommandValidator validator,
    IAuthenticationContextProvider authenticationContextProvider,
    IProductRepository repository,
    IStorageService storageService,
    IMapper mapper
) : IRequestHandler<CreateProductCommand, ServiceResponse>
{
    #region Methods

    public async Task<ServiceResponse> Handle(
        CreateProductCommand command,
        CancellationToken cancellationToken
    )
    {
        try
        {
            var validationResult = await validator.ValidateAsync(command, cancellationToken);
            validationResult.EnsureValidation();

            var authCtx = authenticationContextProvider.GetAuthenticationContext();

            var product = mapper.Map<Product>(command);

            await repository.InsertAsync(product);

            await SaveAdditionalInfos(command, product);

            var productResponse = mapper.Map<ProductResponse>(product);

            return ServiceResponse.BuildSuccessResponse(productResponse, authCtx.RequestUri);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, ex.Message);
            throw;
        }
    }

    private async Task SaveAdditionalInfos(CreateProductCommand command, Product product)
    {
        if (!string.IsNullOrEmpty(command.ImageURL?.FileStream))
        {
            var fileData = new BlobFile()
            {
                Directory = FileSubDirectoryTypeEnum.Product.ToString(),
                Name = command.ImageURL?.FileName,
                FileStream = command.ImageURL?.FileStream,
            };

            fileData = await storageService.SaveFile(fileData);
            product.ImageURL = fileData.Id;
        }
    }

    #endregion
}
