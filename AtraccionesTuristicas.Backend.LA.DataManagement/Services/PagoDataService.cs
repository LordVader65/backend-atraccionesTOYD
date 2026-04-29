using AtraccionesTuristicas.Backend.LA.DataAccess.Queries;
using AtraccionesTuristicas.Backend.LA.DataAccess.Repositories.Interfaces;
using AtraccionesTuristicas.Backend.LA.DataManagement.Interfaces;
using AtraccionesTuristicas.Backend.LA.DataManagement.Mappers;
using AtraccionesTuristicas.Backend.LA.DataManagement.Models;

namespace AtraccionesTuristicas.Backend.LA.DataManagement.Services;

public class PagoDataService : IPagoDataService
{
    private readonly IPagoRepository _repository;
    private readonly PagoQueryRepository _queryRepository;

    public PagoDataService(IPagoRepository repository, PagoQueryRepository queryRepository)
    {
        _repository = repository;
        _queryRepository = queryRepository;
    }

    public async Task<PagoDataModel?> ObtenerPorIdAsync(int pagoId, CancellationToken cancellationToken = default)
    {
        var entity = await _repository.ObtenerPorIdAsync(pagoId, cancellationToken);
        return entity is null ? null : PagoDataMapper.ToDataModel(entity);
    }

    public async Task<PagoDataModel?> ObtenerPorGuidAsync(Guid pagoGuid, CancellationToken cancellationToken = default)
    {
        var entity = await _repository.ObtenerPorGuidAsync(pagoGuid, cancellationToken);
        return entity is null ? null : PagoDataMapper.ToDataModel(entity);
    }

    public async Task<IReadOnlyCollection<PagoDataModel>> ListarPorReservaAsync(int reservaId, CancellationToken cancellationToken = default)
    {
        var entities = await _repository.ListarPorReservaAsync(reservaId, cancellationToken);
        return entities.Select(PagoDataMapper.ToDataModel).ToList();
    }

    public async Task<DataPageResult<PagoDataModel>> BuscarAsync(PagoFiltroDataModel filtro, CancellationToken cancellationToken = default)
    {
        var result = await _queryRepository.BuscarAsync(
            filtro.Estado,
            filtro.Metodo,
            filtro.PagoGuid,
            filtro.ReservaId,
            filtro.FechaDesdeUtc,
            filtro.FechaHastaUtc,
            filtro.PageNumber,
            filtro.PageSize,
            cancellationToken);

        return new DataPageResult<PagoDataModel>
        {
            Items = result.items.Select(PagoDataMapper.ToDataModel).ToList(),
            PageNumber = result.page_number,
            PageSize = result.page_size,
            TotalRecords = result.total_records
        };
    }
}

