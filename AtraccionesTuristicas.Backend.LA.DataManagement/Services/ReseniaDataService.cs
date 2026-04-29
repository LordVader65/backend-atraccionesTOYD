using System;
using System.Collections.Generic;
using System.Text;

using AtraccionesTuristicas.Backend.LA.DataAccess.Queries;
using AtraccionesTuristicas.Backend.LA.DataAccess.Repositories.Interfaces;
using AtraccionesTuristicas.Backend.LA.DataManagement.Interfaces;
using AtraccionesTuristicas.Backend.LA.DataManagement.Mappers;
using AtraccionesTuristicas.Backend.LA.DataManagement.Models;

namespace AtraccionesTuristicas.Backend.LA.DataManagement.Services;

public class ReseniaDataService : IReseniaDataService
{
    private readonly IReseniaRepository _repository;
    private readonly ReseniaQueryRepository _queryRepository;
    private readonly IUnitOfWork _unitOfWork;

    public ReseniaDataService(IReseniaRepository repository, ReseniaQueryRepository queryRepository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _queryRepository = queryRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<ReseniaDataModel?> ObtenerPorIdAsync(int reseniaId, CancellationToken cancellationToken = default)
    {
        var entity = await _repository.ObtenerPorIdAsync(reseniaId, cancellationToken);
        return entity is null ? null : ReseniaDataMapper.ToDataModel(entity);
    }

    public async Task<ReseniaDataModel?> ObtenerPorReservaIdAsync(int reservaId, CancellationToken cancellationToken = default)
    {
        var entity = await _repository.ObtenerPorReservaIdAsync(reservaId, cancellationToken);
        return entity is null ? null : ReseniaDataMapper.ToDataModel(entity);
    }

    public async Task<IReadOnlyCollection<ReseniaDataModel>> ListarAsync(CancellationToken cancellationToken = default)
    {
        var entities = await _repository.ListarAsync(cancellationToken);
        return entities.Select(ReseniaDataMapper.ToDataModel).ToList();
    }

    public async Task<IReadOnlyCollection<ReseniaDataModel>> ListarPorAtraccionAsync(int atraccionId, CancellationToken cancellationToken = default)
    {
        var entities = await _queryRepository.ListarPorAtraccionAsync(atraccionId, cancellationToken);
        return entities.Select(ReseniaDataMapper.ToDataModel).ToList();
    }

    public async Task<DataPageResult<ReseniaDataModel>> BuscarAsync(ReseniaFiltroDataModel filtro, CancellationToken cancellationToken = default)
    {
        var result = await _queryRepository.BuscarAsync(
            filtro.AtraccionId,
            filtro.ReservaId,
            filtro.Rating,
            filtro.Estado,
            filtro.Texto,
            filtro.PageNumber,
            filtro.PageSize,
            cancellationToken);

        return new DataPageResult<ReseniaDataModel>
        {
            Items = result.items.Select(ReseniaDataMapper.ToDataModel).ToList(),
            PageNumber = result.page_number,
            PageSize = result.page_size,
            TotalRecords = result.total_records
        };
    }

    public async Task<ReseniaDataModel> CrearAsync(ReseniaDataModel model, CancellationToken cancellationToken = default)
    {
        var entity = ReseniaDataMapper.ToEntity(model);
        await _repository.InsertarAsync(entity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return ReseniaDataMapper.ToDataModel(entity);
    }

    public async Task<ReseniaDataModel?> ActualizarAsync(ReseniaDataModel model, CancellationToken cancellationToken = default)
    {
        var entity = await _repository.ObtenerPorActualizarAsync(model.ReseniaId, cancellationToken);
        if (entity is null) return null;

        ReseniaDataMapper.UpdateEntity(model, entity);
        await _repository.ActualizarAsync(entity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return ReseniaDataMapper.ToDataModel(entity);
    }

    public async Task EliminarLogicoAsync(int reseniaId, string usuario, string ip, CancellationToken cancellationToken = default)
    {
        await _repository.EliminarLogicoAsync(reseniaId, usuario, ip, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
