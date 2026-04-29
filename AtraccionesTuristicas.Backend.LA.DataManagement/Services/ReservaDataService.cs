using System;
using System.Collections.Generic;
using System.Text;

using AtraccionesTuristicas.Backend.LA.DataAccess.Queries;
using AtraccionesTuristicas.Backend.LA.DataAccess.Repositories.Interfaces;
using AtraccionesTuristicas.Backend.LA.DataManagement.Interfaces;
using AtraccionesTuristicas.Backend.LA.DataManagement.Mappers;
using AtraccionesTuristicas.Backend.LA.DataManagement.Models;

namespace AtraccionesTuristicas.Backend.LA.DataManagement.Services;

public class ReservaDataService : IReservaDataService
{
    private readonly IReservaRepository _repository;
    private readonly ReservaQueryRepository _queryRepository;
    private readonly IUnitOfWork _unitOfWork;

    public ReservaDataService(IReservaRepository repository, ReservaQueryRepository queryRepository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _queryRepository = queryRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<ReservaDataModel?> ObtenerPorIdAsync(int reservaId, CancellationToken cancellationToken = default)
    {
        var entity = await _repository.ObtenerPorIdAsync(reservaId, cancellationToken);
        return entity is null ? null : ReservaDataMapper.ToDataModel(entity);
    }

    public async Task<ReservaDataModel?> ObtenerPorGuidAsync(Guid reservaGuid, CancellationToken cancellationToken = default)
    {
        var entity = await _repository.ObtenerPorGuidAsync(reservaGuid, cancellationToken);
        return entity is null ? null : ReservaDataMapper.ToDataModel(entity);
    }

    public async Task<ReservaDataModel?> ObtenerPorCodigoAsync(string codigo, CancellationToken cancellationToken = default)
    {
        var entity = await _repository.ObtenerPorCodigoAsync(codigo, cancellationToken);
        return entity is null ? null : ReservaDataMapper.ToDataModel(entity);
    }

    public async Task<ReservaDataModel?> ObtenerDetalleAsync(int reservaId, CancellationToken cancellationToken = default)
    {
        var entity = await _queryRepository.ObtenerDetalleAsync(reservaId, cancellationToken);
        return entity is null ? null : ReservaDataMapper.ToDataModel(entity);
    }

    public async Task<ReservaDataModel?> ObtenerDetallePorGuidAsync(Guid reservaGuid, CancellationToken cancellationToken = default)
    {
        var entity = await _queryRepository.ObtenerDetallePorGuidAsync(reservaGuid, cancellationToken);
        return entity is null ? null : ReservaDataMapper.ToDataModel(entity);
    }

    public async Task<IReadOnlyCollection<ReservaDataModel>> ListarAsync(CancellationToken cancellationToken = default)
    {
        var entities = await _repository.ListarAsync(cancellationToken);
        return entities.Select(ReservaDataMapper.ToDataModel).ToList();
    }

    public async Task<DataPageResult<ReservaDataModel>> BuscarAsync(ReservaFiltroDataModel filtro, CancellationToken cancellationToken = default)
    {
        var result = await _queryRepository.BuscarAsync(
            filtro.Codigo,
            filtro.ClienteId,
            filtro.HorarioId,
            filtro.Estado,
            filtro.FechaDesdeUtc,
            filtro.FechaHastaUtc,
            filtro.PageNumber,
            filtro.PageSize,
            cancellationToken);

        return new DataPageResult<ReservaDataModel>
        {
            Items = result.items.Select(ReservaDataMapper.ToDataModel).ToList(),
            PageNumber = result.page_number,
            PageSize = result.page_size,
            TotalRecords = result.total_records
        };
    }

    public async Task<ReservaDataModel> CrearAsync(ReservaDataModel model, CancellationToken cancellationToken = default)
    {
        var entity = ReservaDataMapper.ToEntity(model);
        await _repository.InsertarAsync(entity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return ReservaDataMapper.ToDataModel(entity);
    }

    public async Task<ReservaDataModel?> ActualizarAsync(ReservaDataModel model, CancellationToken cancellationToken = default)
    {
        var entity = await _repository.ObtenerPorActualizarAsync(model.ReservaId, cancellationToken);
        if (entity is null) return null;

        ReservaDataMapper.UpdateEntity(model, entity);
        await _repository.ActualizarAsync(entity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return ReservaDataMapper.ToDataModel(entity);
    }

    public async Task CancelarAsync(int reservaId, string usuario, string ip, string motivo, CancellationToken cancellationToken = default)
    {
        await _repository.CancelarAsync(reservaId, usuario, ip, motivo, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task EliminarLogicoAsync(int reservaId, string usuario, string ip, CancellationToken cancellationToken = default)
    {
        await _repository.EliminarLogicoAsync(reservaId, usuario, ip, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}