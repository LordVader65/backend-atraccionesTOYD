using System;
using System.Collections.Generic;
using System.Text;

using AtraccionesTuristicas.Backend.LA.DataAccess.Queries;
using AtraccionesTuristicas.Backend.LA.DataAccess.Repositories.Interfaces;
using AtraccionesTuristicas.Backend.LA.DataManagement.Interfaces;
using AtraccionesTuristicas.Backend.LA.DataManagement.Mappers;
using AtraccionesTuristicas.Backend.LA.DataManagement.Models;

namespace AtraccionesTuristicas.Backend.LA.DataManagement.Services;

public class FacturaDataService : IFacturaDataService
{
    private readonly IFacturaRepository _repository;
    private readonly FacturaQueryRepository _queryRepository;
    private readonly IUnitOfWork _unitOfWork;

    public FacturaDataService(IFacturaRepository repository, FacturaQueryRepository queryRepository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _queryRepository = queryRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<FacturaDataModel?> ObtenerPorIdAsync(int facturaId, CancellationToken cancellationToken = default)
    {
        var entity = await _repository.ObtenerPorIdAsync(facturaId, cancellationToken);
        return entity is null ? null : FacturaDataMapper.ToDataModel(entity);
    }

    public async Task<FacturaDataModel?> ObtenerPorGuidAsync(Guid facturaGuid, CancellationToken cancellationToken = default)
    {
        var entity = await _repository.ObtenerPorGuidAsync(facturaGuid, cancellationToken);
        return entity is null ? null : FacturaDataMapper.ToDataModel(entity);
    }

    public async Task<FacturaDataModel?> ObtenerPorNumeroAsync(string numero, CancellationToken cancellationToken = default)
    {
        var entity = await _repository.ObtenerPorNumeroAsync(numero, cancellationToken);
        return entity is null ? null : FacturaDataMapper.ToDataModel(entity);
    }

    public async Task<FacturaDataModel?> ObtenerPorReservaIdAsync(int reservaId, CancellationToken cancellationToken = default)
    {
        var entity = await _repository.ObtenerPorReservaIdAsync(reservaId, cancellationToken);
        return entity is null ? null : FacturaDataMapper.ToDataModel(entity);
    }

    public async Task<FacturaDataModel?> ObtenerDetalleAsync(int facturaId, CancellationToken cancellationToken = default)
    {
        var entity = await _queryRepository.ObtenerDetalleAsync(facturaId, cancellationToken);
        return entity is null ? null : FacturaDataMapper.ToDataModel(entity);
    }

    public async Task<FacturaDataModel?> ObtenerDetallePorGuidAsync(Guid facturaGuid, CancellationToken cancellationToken = default)
    {
        var entity = await _queryRepository.ObtenerDetallePorGuidAsync(facturaGuid, cancellationToken);
        return entity is null ? null : FacturaDataMapper.ToDataModel(entity);
    }

    public async Task<IReadOnlyCollection<FacturaDataModel>> ListarAsync(CancellationToken cancellationToken = default)
    {
        var entities = await _repository.ListarAsync(cancellationToken);
        return entities.Select(FacturaDataMapper.ToDataModel).ToList();
    }

    public async Task<DataPageResult<FacturaDataModel>> BuscarAsync(FacturaFiltroDataModel filtro, CancellationToken cancellationToken = default)
    {
        var result = await _queryRepository.BuscarAsync(
            filtro.Numero,
            filtro.ReservaId,
            filtro.Estado,
            filtro.FechaDesde,
            filtro.FechaHasta,
            filtro.PageNumber,
            filtro.PageSize,
            cancellationToken);

        return new DataPageResult<FacturaDataModel>
        {
            Items = result.items.Select(FacturaDataMapper.ToDataModel).ToList(),
            PageNumber = result.page_number,
            PageSize = result.page_size,
            TotalRecords = result.total_records
        };
    }

    public async Task<DataPageResult<FacturaDataModel>> BuscarPorClienteAsync(
        int clienteId,
        string? estado,
        DateTime? fechaDesde,
        DateTime? fechaHasta,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        var result = await _queryRepository.BuscarPorClienteAsync(
            clienteId,
            estado,
            fechaDesde,
            fechaHasta,
            pageNumber,
            pageSize,
            cancellationToken);

        return new DataPageResult<FacturaDataModel>
        {
            Items = result.items.Select(FacturaDataMapper.ToDataModel).ToList(),
            PageNumber = result.page_number,
            PageSize = result.page_size,
            TotalRecords = result.total_records
        };
    }

    public async Task<FacturaDataModel> CrearAsync(FacturaDataModel model, CancellationToken cancellationToken = default)
    {
        var entity = FacturaDataMapper.ToEntity(model);
        await _repository.InsertarAsync(entity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return FacturaDataMapper.ToDataModel(entity);
    }

    public async Task<FacturaDataModel?> ActualizarAsync(FacturaDataModel model, CancellationToken cancellationToken = default)
    {
        var entity = await _repository.ObtenerPorActualizarAsync(model.FacturaId, cancellationToken);
        if (entity is null) return null;

        FacturaDataMapper.UpdateEntity(model, entity);
        await _repository.ActualizarAsync(entity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return FacturaDataMapper.ToDataModel(entity);
    }

    public async Task EliminarLogicoAsync(int facturaId, string usuario, string ip, string motivo, CancellationToken cancellationToken = default)
    {
        await _repository.EliminarLogicoAsync(facturaId, usuario, ip, motivo, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}