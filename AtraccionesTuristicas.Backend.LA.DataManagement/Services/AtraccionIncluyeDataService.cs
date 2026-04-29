using System;
using System.Collections.Generic;
using System.Text;

using AtraccionesTuristicas.Backend.LA.DataAccess.Repositories.Interfaces;
using AtraccionesTuristicas.Backend.LA.DataManagement.Interfaces;
using AtraccionesTuristicas.Backend.LA.DataManagement.Mappers;
using AtraccionesTuristicas.Backend.LA.DataManagement.Models;

namespace AtraccionesTuristicas.Backend.LA.DataManagement.Services;

public class AtraccionIncluyeDataService : IAtraccionIncluyeDataService
{
    private readonly IAtraccionIncluyeRepository _repository;
    private readonly IUnitOfWork _unitOfWork;

    public AtraccionIncluyeDataService(IAtraccionIncluyeRepository repository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<AtraccionIncluyeDataModel?> ObtenerPorIdAsync(int incluyeId, int atraccionId, CancellationToken cancellationToken = default)
    {
        var entity = await _repository.ObtenerPorIdAsync(incluyeId, atraccionId, cancellationToken);
        return entity is null ? null : AtraccionIncluyeDataMapper.ToDataModel(entity);
    }

    public async Task<IReadOnlyCollection<AtraccionIncluyeDataModel>> ListarAsync(CancellationToken cancellationToken = default)
    {
        var entities = await _repository.ListarAsync(cancellationToken);
        return entities.Select(AtraccionIncluyeDataMapper.ToDataModel).ToList();
    }

    public async Task<AtraccionIncluyeDataModel> CrearAsync(AtraccionIncluyeDataModel model, CancellationToken cancellationToken = default)
    {
        var entity = AtraccionIncluyeDataMapper.ToEntity(model);
        await _repository.InsertarAsync(entity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return AtraccionIncluyeDataMapper.ToDataModel(entity);
    }

    public async Task<AtraccionIncluyeDataModel?> ActualizarAsync(AtraccionIncluyeDataModel model, CancellationToken cancellationToken = default)
    {
        var entity = await _repository.ObtenerPorActualizarAsync(model.IncluyeId, model.AtraccionId, cancellationToken);
        if (entity is null) return null;

        AtraccionIncluyeDataMapper.UpdateEntity(model, entity);
        await _repository.ActualizarAsync(entity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return AtraccionIncluyeDataMapper.ToDataModel(entity);
    }

    public async Task EliminarLogicoAsync(int incluyeId, int atraccionId, string usuario, CancellationToken cancellationToken = default)
    {
        await _repository.EliminarLogicoAsync(incluyeId, atraccionId, usuario, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
