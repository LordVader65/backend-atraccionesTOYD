using System;
using System.Collections.Generic;
using System.Text;

using AtraccionesTuristicas.Backend.LA.DataAccess.Repositories.Interfaces;
using AtraccionesTuristicas.Backend.LA.DataManagement.Interfaces;
using AtraccionesTuristicas.Backend.LA.DataManagement.Mappers;
using AtraccionesTuristicas.Backend.LA.DataManagement.Models;

namespace AtraccionesTuristicas.Backend.LA.DataManagement.Services;

public class IdiomaDataService : IIdiomaDataService
{
    private readonly IIdiomaRepository _repository;
    private readonly IUnitOfWork _unitOfWork;

    public IdiomaDataService(IIdiomaRepository repository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<IdiomaDataModel?> ObtenerPorIdAsync(int idiomaId, CancellationToken cancellationToken = default)
    {
        var entity = await _repository.ObtenerPorIdAsync(idiomaId, cancellationToken);
        return entity is null ? null : IdiomaDataMapper.ToDataModel(entity);
    }

    public async Task<IReadOnlyCollection<IdiomaDataModel>> ListarAsync(CancellationToken cancellationToken = default)
    {
        var entities = await _repository.ListarAsync(cancellationToken);
        return entities.Select(IdiomaDataMapper.ToDataModel).ToList();
    }

    public async Task<IdiomaDataModel> CrearAsync(IdiomaDataModel model, CancellationToken cancellationToken = default)
    {
        var entity = IdiomaDataMapper.ToEntity(model);
        await _repository.InsertarAsync(entity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return IdiomaDataMapper.ToDataModel(entity);
    }

    public async Task<IdiomaDataModel?> ActualizarAsync(IdiomaDataModel model, CancellationToken cancellationToken = default)
    {
        var entity = await _repository.ObtenerPorActualizarAsync(model.IdiomaId, cancellationToken);
        if (entity is null) return null;

        IdiomaDataMapper.UpdateEntity(model, entity);
        await _repository.ActualizarAsync(entity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return IdiomaDataMapper.ToDataModel(entity);
    }

    public async Task EliminarLogicoAsync(int idiomaId, string usuario, string ip, CancellationToken cancellationToken = default)
    {
        await _repository.EliminarLogicoAsync(idiomaId, usuario, ip, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}