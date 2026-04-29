using System;
using System.Collections.Generic;
using System.Text;

using AtraccionesTuristicas.Backend.LA.DataAccess.Queries;
using AtraccionesTuristicas.Backend.LA.DataAccess.Repositories.Interfaces;
using AtraccionesTuristicas.Backend.LA.DataManagement.Interfaces;
using AtraccionesTuristicas.Backend.LA.DataManagement.Mappers;
using AtraccionesTuristicas.Backend.LA.DataManagement.Models;

namespace AtraccionesTuristicas.Backend.LA.DataManagement.Services;

public class AtraccionDataService : IAtraccionDataService
{
    private readonly IAtraccionRepository _repository;
    private readonly AtraccionQueryRepository _queryRepository;
    private readonly IUnitOfWork _unitOfWork;

    public AtraccionDataService(
        IAtraccionRepository repository,
        AtraccionQueryRepository queryRepository,
        IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _queryRepository = queryRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<AtraccionDataModel?> ObtenerPorIdAsync(int atraccionId, CancellationToken cancellationToken = default)
    {
        var entity = await _repository.ObtenerPorIdAsync(atraccionId, cancellationToken);
        return entity is null ? null : AtraccionDataMapper.ToDataModel(entity);
    }

    public async Task<AtraccionDataModel?> ObtenerDetalleAsync(int atraccionId, CancellationToken cancellationToken = default)
    {
        var entity = await _queryRepository.ObtenerDetalleAsync(atraccionId, cancellationToken);
        return entity is null ? null : AtraccionDataMapper.ToDataModel(entity);
    }

    public async Task<DataPageResult<AtraccionDataModel>> BuscarAsync(AtraccionFiltroDataModel filtro, CancellationToken cancellationToken = default)
    {
        var result = await _queryRepository.BuscarAsync(
            filtro.Texto,
            filtro.DestinoId,
            filtro.Disponible,
            filtro.Estado,
            filtro.PageNumber,
            filtro.PageSize,
            cancellationToken);

        return new DataPageResult<AtraccionDataModel>
        {
            Items = result.items.Select(AtraccionDataMapper.ToDataModel).ToList(),
            PageNumber = result.page_number,
            PageSize = result.page_size,
            TotalRecords = result.total_records
        };
    }

    public async Task<IReadOnlyCollection<AtraccionDataModel>> ListarAsync(CancellationToken cancellationToken = default)
    {
        var entities = await _repository.ListarAsync(cancellationToken);
        return entities.Select(AtraccionDataMapper.ToDataModel).ToList();
    }

    public async Task<AtraccionDataModel> CrearAsync(AtraccionDataModel model, CancellationToken cancellationToken = default)
    {
        var entity = AtraccionDataMapper.ToEntity(model);
        await _repository.InsertarAsync(entity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return AtraccionDataMapper.ToDataModel(entity);
    }

    public async Task<AtraccionDataModel?> ActualizarAsync(AtraccionDataModel model, CancellationToken cancellationToken = default)
    {
        var entity = await _repository.ObtenerPorActualizarAsync(model.AtraccionId, cancellationToken);
        if (entity is null) return null;

        AtraccionDataMapper.UpdateEntity(model, entity);
        await _repository.ActualizarAsync(entity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return AtraccionDataMapper.ToDataModel(entity);
    }

    public async Task EliminarLogicoAsync(int atraccionId, string usuario, string ip, CancellationToken cancellationToken = default)
    {
        await _repository.EliminarLogicoAsync(atraccionId, usuario, ip, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task<AtraccionDataModel?> ObtenerPorGuidAsync(Guid atraccionGuid, CancellationToken cancellationToken = default)
    {
        var entity = await _repository.ObtenerPorGuidAsync(atraccionGuid, cancellationToken);
        return entity is null ? null : AtraccionDataMapper.ToDataModel(entity);
    }

    public async Task<AtraccionDataModel?> ObtenerDetallePorGuidAsync(Guid atraccionGuid, CancellationToken cancellationToken = default)
    {
        var entity = await _queryRepository.ObtenerDetallePorGuidAsync(atraccionGuid, cancellationToken);
        return entity is null ? null : AtraccionDataMapper.ToDataModel(entity);
    }

    public async Task<IReadOnlyCollection<AtraccionDataModel>> ListarPorCiudadAsync(string ciudad, CancellationToken cancellationToken = default)
    {
        var entities = await _repository.ListarPorCiudadAsync(ciudad, cancellationToken);
        return entities.Select(AtraccionDataMapper.ToDataModel).ToList();
    }
}