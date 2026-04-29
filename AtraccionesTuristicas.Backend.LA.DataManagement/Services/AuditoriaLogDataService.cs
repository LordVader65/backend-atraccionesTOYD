using System;
using System.Collections.Generic;
using System.Text;

using AtraccionesTuristicas.Backend.LA.DataAccess.Queries;
using AtraccionesTuristicas.Backend.LA.DataAccess.Repositories.Interfaces;
using AtraccionesTuristicas.Backend.LA.DataManagement.Interfaces;
using AtraccionesTuristicas.Backend.LA.DataManagement.Mappers;
using AtraccionesTuristicas.Backend.LA.DataManagement.Models;

namespace AtraccionesTuristicas.Backend.LA.DataManagement.Services;

public class AuditoriaLogDataService : IAuditoriaLogDataService
{
    private readonly IAuditoriaLogRepository _repository;
    private readonly AuditoriaLogQueryRepository _queryRepository;
    private readonly IUnitOfWork _unitOfWork;

    public AuditoriaLogDataService(IAuditoriaLogRepository repository, AuditoriaLogQueryRepository queryRepository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _queryRepository = queryRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<AuditoriaLogDataModel?> ObtenerPorIdAsync(long logId, CancellationToken cancellationToken = default)
    {
        var entity = await _repository.ObtenerPorIdAsync(logId, cancellationToken);
        return entity is null ? null : AuditoriaLogDataMapper.ToDataModel(entity);
    }

    public async Task<IReadOnlyCollection<AuditoriaLogDataModel>> ListarAsync(CancellationToken cancellationToken = default)
    {
        var entities = await _repository.ListarAsync(cancellationToken);
        return entities.Select(AuditoriaLogDataMapper.ToDataModel).ToList();
    }

    public async Task<DataPageResult<AuditoriaLogDataModel>> BuscarAsync(AuditoriaLogFiltroDataModel filtro, CancellationToken cancellationToken = default)
    {
        var result = await _queryRepository.BuscarAsync(
            filtro.Tabla,
            filtro.Operacion,
            filtro.Usuario,
            filtro.FechaDesdeUtc,
            filtro.FechaHastaUtc,
            filtro.PageNumber,
            filtro.PageSize,
            cancellationToken);

        return new DataPageResult<AuditoriaLogDataModel>
        {
            Items = result.items.Select(AuditoriaLogDataMapper.ToDataModel).ToList(),
            PageNumber = result.page_number,
            PageSize = result.page_size,
            TotalRecords = result.total_records
        };
    }

    public async Task<IReadOnlyCollection<AuditoriaLogDataModel>> ListarPorRegistroAsync(string tabla, int? registroId, Guid? registroGuid, CancellationToken cancellationToken = default)
    {
        var entities = await _queryRepository.ListarPorRegistroAsync(tabla, registroId, registroGuid, cancellationToken);
        return entities.Select(AuditoriaLogDataMapper.ToDataModel).ToList();
    }

    public async Task<AuditoriaLogDataModel> CrearAsync(AuditoriaLogDataModel model, CancellationToken cancellationToken = default)
    {
        var entity = AuditoriaLogDataMapper.ToEntity(model);
        await _repository.InsertarAsync(entity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return AuditoriaLogDataMapper.ToDataModel(entity);
    }
}