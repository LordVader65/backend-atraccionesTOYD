using System;
using System.Collections.Generic;
using System.Text;

using AtraccionesTuristicas.Backend.LA.DataAccess.Repositories.Interfaces;
using AtraccionesTuristicas.Backend.LA.DataManagement.Interfaces;
using AtraccionesTuristicas.Backend.LA.DataManagement.Mappers;
using AtraccionesTuristicas.Backend.LA.DataManagement.Models;

namespace AtraccionesTuristicas.Backend.LA.DataManagement.Services;

public class CategoriaAtraccionDataService : ICategoriaAtraccionDataService
{
    private readonly ICategoriaAtraccionRepository _repository;
    private readonly IUnitOfWork _unitOfWork;

    public CategoriaAtraccionDataService(ICategoriaAtraccionRepository repository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<CategoriaAtraccionDataModel?> ObtenerPorIdAsync(int categoriaId, int atraccionId, CancellationToken cancellationToken = default)
    {
        var entity = await _repository.ObtenerPorIdAsync(categoriaId, atraccionId, cancellationToken);
        return entity is null ? null : CategoriaAtraccionDataMapper.ToDataModel(entity);
    }

    public async Task<IReadOnlyCollection<CategoriaAtraccionDataModel>> ListarAsync(CancellationToken cancellationToken = default)
    {
        var entities = await _repository.ListarAsync(cancellationToken);
        return entities.Select(CategoriaAtraccionDataMapper.ToDataModel).ToList();
    }

    public async Task<CategoriaAtraccionDataModel> CrearAsync(CategoriaAtraccionDataModel model, CancellationToken cancellationToken = default)
    {
        var entity = CategoriaAtraccionDataMapper.ToEntity(model);
        await _repository.InsertarAsync(entity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return CategoriaAtraccionDataMapper.ToDataModel(entity);
    }

    public async Task<CategoriaAtraccionDataModel?> ActualizarAsync(CategoriaAtraccionDataModel model, CancellationToken cancellationToken = default)
    {
        var entity = await _repository.ObtenerPorActualizarAsync(model.CategoriaId, model.AtraccionId, cancellationToken);
        if (entity is null) return null;

        CategoriaAtraccionDataMapper.UpdateEntity(model, entity);
        await _repository.ActualizarAsync(entity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return CategoriaAtraccionDataMapper.ToDataModel(entity);
    }

    public async Task EliminarLogicoAsync(int categoriaId, int atraccionId, string usuario, CancellationToken cancellationToken = default)
    {
        await _repository.EliminarLogicoAsync(categoriaId, atraccionId, usuario, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}