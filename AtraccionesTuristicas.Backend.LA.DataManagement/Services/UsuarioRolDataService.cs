using System;
using System.Collections.Generic;
using System.Text;

using AtraccionesTuristicas.Backend.LA.DataAccess.Repositories.Interfaces;
using AtraccionesTuristicas.Backend.LA.DataManagement.Interfaces;
using AtraccionesTuristicas.Backend.LA.DataManagement.Mappers;
using AtraccionesTuristicas.Backend.LA.DataManagement.Models;

namespace AtraccionesTuristicas.Backend.LA.DataManagement.Services;

public class UsuarioRolDataService : IUsuarioRolDataService
{
    private readonly IUsuarioRolRepository _repository;
    private readonly IUnitOfWork _unitOfWork;

    public UsuarioRolDataService(IUsuarioRolRepository repository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<UsuarioRolDataModel?> ObtenerPorIdAsync(int usuarioRolId, CancellationToken cancellationToken = default)
    {
        var entity = await _repository.ObtenerPorIdAsync(usuarioRolId, cancellationToken);
        return entity is null ? null : UsuarioRolDataMapper.ToDataModel(entity);
    }

    public async Task<UsuarioRolDataModel?> ObtenerPorUsuarioRolAsync(int usuarioId, int rolId, CancellationToken cancellationToken = default)
    {
        var entity = await _repository.ObtenerPorUsuarioRolAsync(usuarioId, rolId, cancellationToken);
        return entity is null ? null : UsuarioRolDataMapper.ToDataModel(entity);
    }

    public async Task<IReadOnlyCollection<UsuarioRolDataModel>> ListarAsync(CancellationToken cancellationToken = default)
    {
        var entities = await _repository.ListarAsync(cancellationToken);
        return entities.Select(UsuarioRolDataMapper.ToDataModel).ToList();
    }

    public async Task<IReadOnlyCollection<UsuarioRolDataModel>> ListarPorUsuarioAsync(int usuarioId, CancellationToken cancellationToken = default)
    {
        var entities = await _repository.ListarPorUsuarioAsync(usuarioId, cancellationToken);
        return entities.Select(UsuarioRolDataMapper.ToDataModel).ToList();
    }

    public async Task<UsuarioRolDataModel> CrearAsync(UsuarioRolDataModel model, CancellationToken cancellationToken = default)
    {
        var entity = UsuarioRolDataMapper.ToEntity(model);
        await _repository.InsertarAsync(entity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return UsuarioRolDataMapper.ToDataModel(entity);
    }

    public async Task<UsuarioRolDataModel?> ActualizarAsync(UsuarioRolDataModel model, CancellationToken cancellationToken = default)
    {
        var entity = await _repository.ObtenerPorActualizarAsync(model.UsuarioRolId, cancellationToken);
        if (entity is null) return null;

        UsuarioRolDataMapper.UpdateEntity(model, entity);
        await _repository.ActualizarAsync(entity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return UsuarioRolDataMapper.ToDataModel(entity);
    }

    public async Task EliminarLogicoAsync(int usuarioRolId, CancellationToken cancellationToken = default)
    {
        await _repository.EliminarLogicoAsync(usuarioRolId, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
