using System;
using System.Collections.Generic;
using System.Text;

using AtraccionesTuristicas.Backend.LA.DataAccess.Repositories.Interfaces;
using AtraccionesTuristicas.Backend.LA.DataManagement.Interfaces;
using AtraccionesTuristicas.Backend.LA.DataManagement.Mappers;
using AtraccionesTuristicas.Backend.LA.DataManagement.Models;

namespace AtraccionesTuristicas.Backend.LA.DataManagement.Services;

public class ImagenDataService : IImagenDataService
{
    private readonly IImagenRepository _repository;
    private readonly IUnitOfWork _unitOfWork;

    public ImagenDataService(IImagenRepository repository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<ImagenDataModel?> ObtenerPorIdAsync(int imagenId, CancellationToken cancellationToken = default)
    {
        var entity = await _repository.ObtenerPorIdAsync(imagenId, cancellationToken);
        return entity is null ? null : ImagenDataMapper.ToDataModel(entity);
    }

    public async Task<IReadOnlyCollection<ImagenDataModel>> ListarAsync(CancellationToken cancellationToken = default)
    {
        var entities = await _repository.ListarAsync(cancellationToken);
        return entities.Select(ImagenDataMapper.ToDataModel).ToList();
    }

    public async Task<ImagenDataModel> CrearAsync(ImagenDataModel model, CancellationToken cancellationToken = default)
    {
        var entity = ImagenDataMapper.ToEntity(model);
        await _repository.InsertarAsync(entity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return ImagenDataMapper.ToDataModel(entity);
    }

    public async Task<ImagenDataModel?> ActualizarAsync(ImagenDataModel model, CancellationToken cancellationToken = default)
    {
        var entity = await _repository.ObtenerPorActualizarAsync(model.ImagenId, cancellationToken);
        if (entity is null) return null;

        ImagenDataMapper.UpdateEntity(model, entity);
        await _repository.ActualizarAsync(entity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return ImagenDataMapper.ToDataModel(entity);
    }

    public async Task EliminarLogicoAsync(int imagenId, string usuario, string ip, CancellationToken cancellationToken = default)
    {
        await _repository.EliminarLogicoAsync(imagenId, usuario, ip, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}