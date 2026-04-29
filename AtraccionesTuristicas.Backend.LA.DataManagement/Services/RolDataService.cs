using System;
using System.Collections.Generic;
using System.Text;

using AtraccionesTuristicas.Backend.LA.DataAccess.Repositories.Interfaces;
using AtraccionesTuristicas.Backend.LA.DataManagement.Interfaces;
using AtraccionesTuristicas.Backend.LA.DataManagement.Mappers;
using AtraccionesTuristicas.Backend.LA.DataManagement.Models;

namespace AtraccionesTuristicas.Backend.LA.DataManagement.Services;

public class RolDataService : IRolDataService
{
    private readonly IRolRepository _repository;
    private readonly IUnitOfWork _unitOfWork;

    public RolDataService(IRolRepository repository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<RolDataModel?> ObtenerPorIdAsync(int rolId, CancellationToken cancellationToken = default)
    {
        var entity = await _repository.ObtenerPorIdAsync(rolId, cancellationToken);
        return entity is null ? null : RolDataMapper.ToDataModel(entity);
    }

    public async Task<RolDataModel?> ObtenerPorDescripcionAsync(string rolDescripcion, CancellationToken cancellationToken = default)
    {
        var entity = await _repository.ObtenerPorDescripcionAsync(rolDescripcion, cancellationToken);
        return entity is null ? null : RolDataMapper.ToDataModel(entity);
    }

    public async Task<IReadOnlyCollection<RolDataModel>> ListarAsync(CancellationToken cancellationToken = default)
    {
        var entities = await _repository.ListarAsync(cancellationToken);
        return entities.Select(RolDataMapper.ToDataModel).ToList();
    }

    public async Task<RolDataModel> CrearAsync(RolDataModel model, CancellationToken cancellationToken = default)
    {
        var entity = RolDataMapper.ToEntity(model);
        await _repository.InsertarAsync(entity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return RolDataMapper.ToDataModel(entity);
    }

    public async Task<RolDataModel?> ActualizarAsync(RolDataModel model, CancellationToken cancellationToken = default)
    {
        var entity = await _repository.ObtenerPorActualizarAsync(model.RolId, cancellationToken);
        if (entity is null) return null;

        RolDataMapper.UpdateEntity(model, entity);
        await _repository.ActualizarAsync(entity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return RolDataMapper.ToDataModel(entity);
    }

    public async Task EliminarLogicoAsync(int rolId, string usuario, string ip, CancellationToken cancellationToken = default)
    {
        await _repository.EliminarLogicoAsync(rolId, usuario, ip, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
