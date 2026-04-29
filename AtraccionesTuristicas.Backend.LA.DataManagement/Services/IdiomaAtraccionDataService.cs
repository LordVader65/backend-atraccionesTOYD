using System;
using System.Collections.Generic;
using System.Text;

using AtraccionesTuristicas.Backend.LA.DataAccess.Repositories.Interfaces;
using AtraccionesTuristicas.Backend.LA.DataManagement.Interfaces;
using AtraccionesTuristicas.Backend.LA.DataManagement.Mappers;
using AtraccionesTuristicas.Backend.LA.DataManagement.Models;

namespace AtraccionesTuristicas.Backend.LA.DataManagement.Services;

public class IdiomaAtraccionDataService : IIdiomaAtraccionDataService
{
    private readonly IIdiomaAtraccionRepository _repository;
    private readonly IUnitOfWork _unitOfWork;

    public IdiomaAtraccionDataService(IIdiomaAtraccionRepository repository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<IdiomaAtraccionDataModel?> ObtenerPorIdAsync(int idiomaId, int atraccionId, CancellationToken cancellationToken = default)
    {
        var entity = await _repository.ObtenerPorIdAsync(idiomaId, atraccionId, cancellationToken);
        return entity is null ? null : IdiomaAtraccionDataMapper.ToDataModel(entity);
    }

    public async Task<IReadOnlyCollection<IdiomaAtraccionDataModel>> ListarAsync(CancellationToken cancellationToken = default)
    {
        var entities = await _repository.ListarAsync(cancellationToken);
        return entities.Select(IdiomaAtraccionDataMapper.ToDataModel).ToList();
    }

    public async Task<IdiomaAtraccionDataModel> CrearAsync(IdiomaAtraccionDataModel model, CancellationToken cancellationToken = default)
    {
        var entity = IdiomaAtraccionDataMapper.ToEntity(model);
        await _repository.InsertarAsync(entity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return IdiomaAtraccionDataMapper.ToDataModel(entity);
    }

    public async Task<IdiomaAtraccionDataModel?> ActualizarAsync(IdiomaAtraccionDataModel model, CancellationToken cancellationToken = default)
    {
        var entity = await _repository.ObtenerPorActualizarAsync(model.IdiomaId, model.AtraccionId, cancellationToken);
        if (entity is null) return null;

        IdiomaAtraccionDataMapper.UpdateEntity(model, entity);
        await _repository.ActualizarAsync(entity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return IdiomaAtraccionDataMapper.ToDataModel(entity);
    }

    public async Task EliminarLogicoAsync(int idiomaId, int atraccionId, string usuario, CancellationToken cancellationToken = default)
    {
        await _repository.EliminarLogicoAsync(idiomaId, atraccionId, usuario, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}