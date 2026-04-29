using AtraccionesTuristicas.Backend.LA.DataAccess.Repositories.Interfaces;
using AtraccionesTuristicas.Backend.LA.DataManagement.Interfaces;
using AtraccionesTuristicas.Backend.LA.DataManagement.Mappers;
using AtraccionesTuristicas.Backend.LA.DataManagement.Models;

namespace AtraccionesTuristicas.Backend.LA.DataManagement.Services;

public class ReservaEstadoHistorialDataService : IReservaEstadoHistorialDataService
{
    private readonly IReservaEstadoHistorialRepository _repository;

    public ReservaEstadoHistorialDataService(IReservaEstadoHistorialRepository repository)
    {
        _repository = repository;
    }

    public async Task<IReadOnlyCollection<ReservaEstadoHistorialDataModel>> ListarPorReservaAsync(int reservaId, CancellationToken cancellationToken = default)
    {
        var entities = await _repository.ListarPorReservaAsync(reservaId, cancellationToken);
        return entities.Select(ReservaEstadoHistorialDataMapper.ToDataModel).ToList();
    }
}

