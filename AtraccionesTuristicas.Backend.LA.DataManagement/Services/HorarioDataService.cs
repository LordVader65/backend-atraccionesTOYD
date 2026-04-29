using System;
using System.Collections.Generic;
using System.Text;

using AtraccionesTuristicas.Backend.LA.DataAccess.Queries;
using AtraccionesTuristicas.Backend.LA.DataAccess.Repositories.Interfaces;
using AtraccionesTuristicas.Backend.LA.DataManagement.Interfaces;
using AtraccionesTuristicas.Backend.LA.DataManagement.Mappers;
using AtraccionesTuristicas.Backend.LA.DataManagement.Models;

namespace AtraccionesTuristicas.Backend.LA.DataManagement.Services;

public class HorarioDataService : IHorarioDataService
{
    private readonly IHorarioRepository _repository;
    private readonly HorarioQueryRepository _queryRepository;
    private readonly IUnitOfWork _unitOfWork;

    public HorarioDataService(IHorarioRepository repository, HorarioQueryRepository queryRepository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _queryRepository = queryRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<HorarioDataModel?> ObtenerPorIdAsync(int horarioId, CancellationToken cancellationToken = default)
    {
        var entity = await _repository.ObtenerPorIdAsync(horarioId, cancellationToken);
        return entity is null ? null : HorarioDataMapper.ToDataModel(entity);
    }

    public async Task<IReadOnlyCollection<HorarioDataModel>> ListarAsync(CancellationToken cancellationToken = default)
    {
        var entities = await _repository.ListarAsync(cancellationToken);
        return entities.Select(HorarioDataMapper.ToDataModel).ToList();
    }

    public async Task<IReadOnlyCollection<HorarioDataModel>> ListarPorAtraccionAsync(int atraccionId, CancellationToken cancellationToken = default)
    {
        var entities = await _repository.ListarPorAtraccionAsync(atraccionId, cancellationToken);
        return entities.Select(HorarioDataMapper.ToDataModel).ToList();
    }

    public async Task<IReadOnlyCollection<HorarioDataModel>> ListarDisponiblesAsync(int atraccionId, DateOnly fechaDesde, DateOnly fechaHasta, CancellationToken cancellationToken = default)
    {
        var entities = await _queryRepository.ListarDisponiblesAsync(atraccionId, fechaDesde, fechaHasta, cancellationToken);
        return entities.Select(HorarioDataMapper.ToDataModel).ToList();
    }

    public async Task<DataPageResult<HorarioDataModel>> BuscarAsync(HorarioFiltroDataModel filtro, CancellationToken cancellationToken = default)
    {
        var result = await _queryRepository.BuscarAsync(
            filtro.AtraccionId,
            filtro.FechaDesde,
            filtro.FechaHasta,
            filtro.Estado,
            filtro.PageNumber,
            filtro.PageSize,
            cancellationToken);

        return new DataPageResult<HorarioDataModel>
        {
            Items = result.items.Select(HorarioDataMapper.ToDataModel).ToList(),
            PageNumber = result.page_number,
            PageSize = result.page_size,
            TotalRecords = result.total_records
        };
    }

    public async Task<HorarioDataModel> CrearAsync(HorarioDataModel model, CancellationToken cancellationToken = default)
    {
        var entity = HorarioDataMapper.ToEntity(model);
        await _repository.InsertarAsync(entity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return HorarioDataMapper.ToDataModel(entity);
    }

    public async Task<HorarioDataModel?> ActualizarAsync(HorarioDataModel model, CancellationToken cancellationToken = default)
    {
        var entity = await _repository.ObtenerPorActualizarAsync(model.HorarioId, cancellationToken);
        if (entity is null) return null;

        HorarioDataMapper.UpdateEntity(model, entity);
        await _repository.ActualizarAsync(entity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return HorarioDataMapper.ToDataModel(entity);
    }

    public async Task EliminarLogicoAsync(int horarioId, string usuario, string ip, CancellationToken cancellationToken = default)
    {
        await _repository.EliminarLogicoAsync(horarioId, usuario, ip, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
