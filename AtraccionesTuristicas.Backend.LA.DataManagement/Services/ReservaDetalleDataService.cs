using System;
using System.Collections.Generic;
using System.Text;

using AtraccionesTuristicas.Backend.LA.DataAccess.Queries;
using AtraccionesTuristicas.Backend.LA.DataAccess.Repositories.Interfaces;
using AtraccionesTuristicas.Backend.LA.DataManagement.Interfaces;
using AtraccionesTuristicas.Backend.LA.DataManagement.Mappers;
using AtraccionesTuristicas.Backend.LA.DataManagement.Models;

namespace AtraccionesTuristicas.Backend.LA.DataManagement.Services;

public class ReservaDetalleDataService : IReservaDetalleDataService
{
    private readonly IReservaDetalleRepository _repository;
    private readonly ReservaDetalleQueryRepository _queryRepository;
    private readonly IUnitOfWork _unitOfWork;

    public ReservaDetalleDataService(IReservaDetalleRepository repository, ReservaDetalleQueryRepository queryRepository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _queryRepository = queryRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<ReservaDetalleDataModel?> ObtenerPorIdAsync(int reservaDetalleId, CancellationToken cancellationToken = default)
    {
        var entity = await _repository.ObtenerPorIdAsync(reservaDetalleId, cancellationToken);
        return entity is null ? null : ReservaDetalleDataMapper.ToDataModel(entity);
    }

    public async Task<IReadOnlyCollection<ReservaDetalleDataModel>> ListarAsync(CancellationToken cancellationToken = default)
    {
        var entities = await _repository.ListarAsync(cancellationToken);
        return entities.Select(ReservaDetalleDataMapper.ToDataModel).ToList();
    }

    public async Task<IReadOnlyCollection<ReservaDetalleDataModel>> ListarPorReservaAsync(int reservaId, CancellationToken cancellationToken = default)
    {
        var entities = await _repository.ListarPorReservaAsync(reservaId, cancellationToken);
        return entities.Select(ReservaDetalleDataMapper.ToDataModel).ToList();
    }

    public async Task<DataPageResult<ReservaDetalleDataModel>> BuscarAsync(ReservaDetalleFiltroDataModel filtro, CancellationToken cancellationToken = default)
    {
        var result = await _queryRepository.BuscarAsync(
            filtro.ReservaId,
            filtro.TicketId,
            filtro.Estado,
            filtro.PageNumber,
            filtro.PageSize,
            cancellationToken);

        return new DataPageResult<ReservaDetalleDataModel>
        {
            Items = result.items.Select(ReservaDetalleDataMapper.ToDataModel).ToList(),
            PageNumber = result.page_number,
            PageSize = result.page_size,
            TotalRecords = result.total_records
        };
    }

    public async Task<ReservaDetalleDataModel> CrearAsync(ReservaDetalleDataModel model, CancellationToken cancellationToken = default)
    {
        var entity = ReservaDetalleDataMapper.ToEntity(model);
        await _repository.InsertarAsync(entity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return ReservaDetalleDataMapper.ToDataModel(entity);
    }

    public async Task<ReservaDetalleDataModel?> ActualizarAsync(ReservaDetalleDataModel model, CancellationToken cancellationToken = default)
    {
        var entity = await _repository.ObtenerPorActualizarAsync(model.ReservaDetalleId, cancellationToken);
        if (entity is null) return null;

        ReservaDetalleDataMapper.UpdateEntity(model, entity);
        await _repository.ActualizarAsync(entity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return ReservaDetalleDataMapper.ToDataModel(entity);
    }

    public async Task EliminarLogicoAsync(int reservaDetalleId, string usuario, string ip, CancellationToken cancellationToken = default)
    {
        await _repository.EliminarLogicoAsync(reservaDetalleId, usuario, ip, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
