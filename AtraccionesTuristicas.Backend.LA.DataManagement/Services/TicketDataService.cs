using System;
using System.Collections.Generic;
using System.Text;

using AtraccionesTuristicas.Backend.LA.DataAccess.Queries;
using AtraccionesTuristicas.Backend.LA.DataAccess.Repositories.Interfaces;
using AtraccionesTuristicas.Backend.LA.DataManagement.Interfaces;
using AtraccionesTuristicas.Backend.LA.DataManagement.Mappers;
using AtraccionesTuristicas.Backend.LA.DataManagement.Models;

namespace AtraccionesTuristicas.Backend.LA.DataManagement.Services;

public class TicketDataService : ITicketDataService
{
    private readonly ITicketRepository _repository;
    private readonly TicketQueryRepository _queryRepository;
    private readonly IUnitOfWork _unitOfWork;

    public TicketDataService(ITicketRepository repository, TicketQueryRepository queryRepository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _queryRepository = queryRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<TicketDataModel?> ObtenerPorIdAsync(int ticketId, CancellationToken cancellationToken = default)
    {
        var entity = await _repository.ObtenerPorIdAsync(ticketId, cancellationToken);
        return entity is null ? null : TicketDataMapper.ToDataModel(entity);
    }

    public async Task<IReadOnlyCollection<TicketDataModel>> ListarAsync(CancellationToken cancellationToken = default)
    {
        var entities = await _repository.ListarAsync(cancellationToken);
        return entities.Select(TicketDataMapper.ToDataModel).ToList();
    }

    public async Task<IReadOnlyCollection<TicketDataModel>> ListarPorAtraccionAsync(int atraccionId, CancellationToken cancellationToken = default)
    {
        var entities = await _repository.ListarPorAtraccionAsync(atraccionId, cancellationToken);
        return entities.Select(TicketDataMapper.ToDataModel).ToList();
    }

    public async Task<IReadOnlyCollection<TicketDataModel>> ListarDisponiblesPorAtraccionAsync(int atraccionId, CancellationToken cancellationToken = default)
    {
        var entities = await _queryRepository.ListarDisponiblesPorAtraccionAsync(atraccionId, cancellationToken);
        return entities.Select(TicketDataMapper.ToDataModel).ToList();
    }

    public async Task<DataPageResult<TicketDataModel>> BuscarAsync(TicketFiltroDataModel filtro, CancellationToken cancellationToken = default)
    {
        var result = await _queryRepository.BuscarAsync(
            filtro.AtraccionId,
            filtro.TipoParticipante,
            filtro.Estado,
            filtro.PrecioMin,
            filtro.PrecioMax,
            filtro.PageNumber,
            filtro.PageSize,
            cancellationToken);

        return new DataPageResult<TicketDataModel>
        {
            Items = result.items.Select(TicketDataMapper.ToDataModel).ToList(),
            PageNumber = result.page_number,
            PageSize = result.page_size,
            TotalRecords = result.total_records
        };
    }

    public async Task<TicketDataModel> CrearAsync(TicketDataModel model, CancellationToken cancellationToken = default)
    {
        var entity = TicketDataMapper.ToEntity(model);
        await _repository.InsertarAsync(entity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return TicketDataMapper.ToDataModel(entity);
    }

    public async Task<TicketDataModel?> ActualizarAsync(TicketDataModel model, CancellationToken cancellationToken = default)
    {
        var entity = await _repository.ObtenerPorActualizarAsync(model.TicketId, cancellationToken);
        if (entity is null) return null;

        TicketDataMapper.UpdateEntity(model, entity);
        await _repository.ActualizarAsync(entity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return TicketDataMapper.ToDataModel(entity);
    }

    public async Task EliminarLogicoAsync(int ticketId, string usuario, string ip, CancellationToken cancellationToken = default)
    {
        await _repository.EliminarLogicoAsync(ticketId, usuario, ip, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}