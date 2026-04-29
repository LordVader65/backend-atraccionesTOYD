using System;
using System.Collections.Generic;
using System.Text;

using AtraccionesTuristicas.Backend.LA.DataAccess.Repositories.Interfaces;
using AtraccionesTuristicas.Backend.LA.DataManagement.Interfaces;
using AtraccionesTuristicas.Backend.LA.DataManagement.Mappers;
using AtraccionesTuristicas.Backend.LA.DataManagement.Models;

namespace AtraccionesTuristicas.Backend.LA.DataManagement.Services;

public class CategoriaDataService : ICategoriaDataService
{
    private readonly ICategoriaRepository _repository;
    private readonly IUnitOfWork _unitOfWork;

    public CategoriaDataService(ICategoriaRepository repository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<CategoriaDataModel?> ObtenerPorIdAsync(int categoriaId, CancellationToken cancellationToken = default)
    {
        var entity = await _repository.ObtenerPorIdAsync(categoriaId, cancellationToken);
        return entity is null ? null : CategoriaDataMapper.ToDataModel(entity);
    }

    public async Task<IReadOnlyCollection<CategoriaDataModel>> ListarAsync(CancellationToken cancellationToken = default)
    {
        var entities = await _repository.ListarAsync(cancellationToken);
        return entities.Select(CategoriaDataMapper.ToDataModel).ToList();
    }

    public async Task<CategoriaDataModel> CrearAsync(CategoriaDataModel model, CancellationToken cancellationToken = default)
    {
        var entity = CategoriaDataMapper.ToEntity(model);
        await _repository.InsertarAsync(entity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return CategoriaDataMapper.ToDataModel(entity);
    }

    public async Task<CategoriaDataModel?> ActualizarAsync(CategoriaDataModel model, CancellationToken cancellationToken = default)
    {
        var entity = await _repository.ObtenerPorActualizarAsync(model.CategoriaId, cancellationToken);
        if (entity is null) return null;

        CategoriaDataMapper.UpdateEntity(model, entity);
        await _repository.ActualizarAsync(entity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return CategoriaDataMapper.ToDataModel(entity);
    }

    public async Task EliminarLogicoAsync(int categoriaId, string usuario, string ip, CancellationToken cancellationToken = default)
    {
        await _repository.EliminarLogicoAsync(categoriaId, usuario, ip, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
