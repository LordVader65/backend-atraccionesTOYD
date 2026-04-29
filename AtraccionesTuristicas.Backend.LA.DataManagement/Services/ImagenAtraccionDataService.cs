using System;
using System.Collections.Generic;
using System.Text;

using AtraccionesTuristicas.Backend.LA.DataAccess.Repositories.Interfaces;
using AtraccionesTuristicas.Backend.LA.DataManagement.Interfaces;
using AtraccionesTuristicas.Backend.LA.DataManagement.Mappers;
using AtraccionesTuristicas.Backend.LA.DataManagement.Models;

namespace AtraccionesTuristicas.Backend.LA.DataManagement.Services;

public class ImagenAtraccionDataService : IImagenAtraccionDataService
{
    private readonly IImagenAtraccionRepository _repository;
    private readonly IUnitOfWork _unitOfWork;

    public ImagenAtraccionDataService(IImagenAtraccionRepository repository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<ImagenAtraccionDataModel?> ObtenerPorIdAsync(int imagenId, int atraccionId, CancellationToken cancellationToken = default)
    {
        var entity = await _repository.ObtenerPorIdAsync(imagenId, atraccionId, cancellationToken);
        return entity is null ? null : ImagenAtraccionDataMapper.ToDataModel(entity);
    }

    public async Task<IReadOnlyCollection<ImagenAtraccionDataModel>> ListarAsync(CancellationToken cancellationToken = default)
    {
        var entities = await _repository.ListarAsync(cancellationToken);
        return entities.Select(ImagenAtraccionDataMapper.ToDataModel).ToList();
    }

    public async Task<ImagenAtraccionDataModel> CrearAsync(ImagenAtraccionDataModel model, CancellationToken cancellationToken = default)
    {
        var entity = ImagenAtraccionDataMapper.ToEntity(model);
        await _repository.InsertarAsync(entity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return ImagenAtraccionDataMapper.ToDataModel(entity);
    }

    public async Task<ImagenAtraccionDataModel?> ActualizarAsync(ImagenAtraccionDataModel model, CancellationToken cancellationToken = default)
    {
        var entity = await _repository.ObtenerPorActualizarAsync(model.ImagenId, model.AtraccionId, cancellationToken);
        if (entity is null) return null;

        ImagenAtraccionDataMapper.UpdateEntity(model, entity);
        await _repository.ActualizarAsync(entity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return ImagenAtraccionDataMapper.ToDataModel(entity);
    }

    public async Task EliminarLogicoAsync(int imagenId, int atraccionId, string usuario, CancellationToken cancellationToken = default)
    {
        await _repository.EliminarLogicoAsync(imagenId, atraccionId, usuario, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}