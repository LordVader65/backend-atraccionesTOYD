using System;
using System.Collections.Generic;
using System.Text;

using AtraccionesTuristicas.Backend.LA.DataAccess.Repositories.Interfaces;
using AtraccionesTuristicas.Backend.LA.DataManagement.Interfaces;
using AtraccionesTuristicas.Backend.LA.DataManagement.Mappers;
using AtraccionesTuristicas.Backend.LA.DataManagement.Models;

namespace AtraccionesTuristicas.Backend.LA.DataManagement.Services;

public class DestinoDataService : IDestinoDataService
{
    private readonly IDestinoRepository _repository;
    private readonly IUnitOfWork _unitOfWork;

    public DestinoDataService(IDestinoRepository repository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<DestinoDataModel?> ObtenerPorIdAsync(int destinoId, CancellationToken cancellationToken = default)
    {
        var entity = await _repository.ObtenerPorIdAsync(destinoId, cancellationToken);
        return entity is null ? null : DestinoDataMapper.ToDataModel(entity);
    }

    public async Task<IReadOnlyCollection<DestinoDataModel>> ListarAsync(CancellationToken cancellationToken = default)
    {
        var entities = await _repository.ListarAsync(cancellationToken);
        return entities.Select(DestinoDataMapper.ToDataModel).ToList();
    }

    public async Task<DestinoDataModel> CrearAsync(DestinoDataModel model, CancellationToken cancellationToken = default)
    {
        var entity = DestinoDataMapper.ToEntity(model);
        await _repository.InsertarAsync(entity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return DestinoDataMapper.ToDataModel(entity);
    }

    public async Task<DestinoDataModel?> ActualizarAsync(DestinoDataModel model, CancellationToken cancellationToken = default)
    {
        var entity = await _repository.ObtenerPorActualizarAsync(model.DestinoId, cancellationToken);
        if (entity is null) return null;

        DestinoDataMapper.UpdateEntity(model, entity);
        await _repository.ActualizarAsync(entity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return DestinoDataMapper.ToDataModel(entity);
    }

    public async Task EliminarLogicoAsync(int destinoId, string usuario, string ip, CancellationToken cancellationToken = default)
    {
        await _repository.EliminarLogicoAsync(destinoId, usuario, ip, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}