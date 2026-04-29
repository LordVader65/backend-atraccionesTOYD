using System;
using System.Collections.Generic;
using System.Text;

using AtraccionesTuristicas.Backend.LA.DataAccess.Repositories.Interfaces;
using AtraccionesTuristicas.Backend.LA.DataManagement.Interfaces;
using AtraccionesTuristicas.Backend.LA.DataManagement.Mappers;
using AtraccionesTuristicas.Backend.LA.DataManagement.Models;

namespace AtraccionesTuristicas.Backend.LA.DataManagement.Services;

public class UsuarioDataService : IUsuarioDataService
{
    private readonly IUsuarioRepository _repository;
    private readonly IUnitOfWork _unitOfWork;

    public UsuarioDataService(IUsuarioRepository repository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<UsuarioDataModel?> ObtenerPorIdAsync(int usuarioId, CancellationToken cancellationToken = default)
    {
        var entity = await _repository.ObtenerPorIdAsync(usuarioId, cancellationToken);
        return entity is null ? null : UsuarioDataMapper.ToDataModel(entity);
    }

    public async Task<UsuarioDataModel?> ObtenerPorLoginAsync(string login, CancellationToken cancellationToken = default)
    {
        var entity = await _repository.ObtenerPorLoginAsync(login, cancellationToken);
        return entity is null ? null : UsuarioDataMapper.ToDataModel(entity);
    }

    public async Task<IReadOnlyCollection<UsuarioDataModel>> ListarAsync(CancellationToken cancellationToken = default)
    {
        var entities = await _repository.ListarAsync(cancellationToken);
        return entities.Select(UsuarioDataMapper.ToDataModel).ToList();
    }

    public async Task<UsuarioDataModel> CrearAsync(UsuarioDataModel model, CancellationToken cancellationToken = default)
    {
        var entity = UsuarioDataMapper.ToEntity(model);
        await _repository.InsertarAsync(entity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return UsuarioDataMapper.ToDataModel(entity);
    }

    public async Task<UsuarioDataModel?> ActualizarAsync(UsuarioDataModel model, CancellationToken cancellationToken = default)
    {
        var entity = await _repository.ObtenerPorActualizarAsync(model.UsuarioId, cancellationToken);
        if (entity is null) return null;

        UsuarioDataMapper.UpdateEntity(model, entity);
        await _repository.ActualizarAsync(entity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return UsuarioDataMapper.ToDataModel(entity);
    }

    public async Task EliminarLogicoAsync(int usuarioId, string usuario, string ip, CancellationToken cancellationToken = default)
    {
        await _repository.EliminarLogicoAsync(usuarioId, usuario, ip, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}