using System;
using System.Collections.Generic;
using System.Text;

using AtraccionesTuristicas.Backend.LA.DataAccess.Repositories.Interfaces;
using AtraccionesTuristicas.Backend.LA.DataManagement.Interfaces;
using AtraccionesTuristicas.Backend.LA.DataManagement.Mappers;
using AtraccionesTuristicas.Backend.LA.DataManagement.Models;

namespace AtraccionesTuristicas.Backend.LA.DataManagement.Services;

public class IncluyeDataService : IIncluyeDataService
{
    private readonly IIncluyeRepository _repository;
    private readonly IUnitOfWork _unitOfWork;

    public IncluyeDataService(IIncluyeRepository repository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<IncluyeDataModel?> ObtenerPorIdAsync(int incluyeId, CancellationToken cancellationToken = default)
    {
        var entity = await _repository.ObtenerPorIdAsync(incluyeId, cancellationToken);
        return entity is null ? null : IncluyeDataMapper.ToDataModel(entity);
    }

    public async Task<IReadOnlyCollection<IncluyeDataModel>> ListarAsync(CancellationToken cancellationToken = default)
    {
        var entities = await _repository.ListarAsync(cancellationToken);
        return entities.Select(IncluyeDataMapper.ToDataModel).ToList();
    }

    public async Task<IncluyeDataModel> CrearAsync(IncluyeDataModel model, CancellationToken cancellationToken = default)
    {
        var entity = IncluyeDataMapper.ToEntity(model);
        await _repository.InsertarAsync(entity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return IncluyeDataMapper.ToDataModel(entity);
    }

    public async Task<IncluyeDataModel?> ActualizarAsync(IncluyeDataModel model, CancellationToken cancellationToken = default)
    {
        var entity = await _repository.ObtenerPorActualizarAsync(model.IncluyeId, cancellationToken);
        if (entity is null) return null;

        IncluyeDataMapper.UpdateEntity(model, entity);
        await _repository.ActualizarAsync(entity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return IncluyeDataMapper.ToDataModel(entity);
    }

    public async Task EliminarLogicoAsync(int incluyeId, CancellationToken cancellationToken = default)
    {
        await _repository.EliminarLogicoAsync(incluyeId, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
