using System;
using System.Collections.Generic;
using System.Text;

using AtraccionesTuristicas.Backend.LA.DataAccess.Common;
using AtraccionesTuristicas.Backend.LA.DataAccess.Queries;
using AtraccionesTuristicas.Backend.LA.DataAccess.Repositories.Interfaces;
using AtraccionesTuristicas.Backend.LA.DataManagement.Interfaces;
using AtraccionesTuristicas.Backend.LA.DataManagement.Mappers;
using AtraccionesTuristicas.Backend.LA.DataManagement.Models;

namespace AtraccionesTuristicas.Backend.LA.DataManagement.Services;

public class ClienteDataService : IClienteDataService
{
    private readonly IClienteRepository _repository;
    private readonly ClienteQueryRepository _queryRepository;
    private readonly IUnitOfWork _unitOfWork;

    public ClienteDataService(
        IClienteRepository repository,
        ClienteQueryRepository queryRepository,
        IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _queryRepository = queryRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<ClienteDataModel?> ObtenerPorIdAsync(int clienteId, CancellationToken cancellationToken = default)
    {
        var entity = await _repository.ObtenerPorIdAsync(clienteId, cancellationToken);
        return entity is null ? null : ClienteDataMapper.ToDataModel(entity);
    }

    public async Task<ClienteDataModel?> ObtenerPorGuidAsync(Guid clienteGuid, CancellationToken cancellationToken = default)
    {
        var entity = await _repository.ObtenerPorGuidAsync(clienteGuid, cancellationToken);
        return entity is null ? null : ClienteDataMapper.ToDataModel(entity);
    }

    public async Task<ClienteDataModel?> ObtenerPorNumeroIdentificacionAsync(string numeroIdentificacion, CancellationToken cancellationToken = default)
    {
        var entity = await _repository.ObtenerPorNumeroIdentificacionAsync(numeroIdentificacion, cancellationToken);
        return entity is null ? null : ClienteDataMapper.ToDataModel(entity);
    }

    public async Task<DataPageResult<ClienteDataModel>> BuscarAsync(ClienteFiltroDataModel filtro, CancellationToken cancellationToken = default)
    {
        var result = await _queryRepository.BuscarAsync(
            filtro.Texto,
            filtro.TipoIdentificacion,
            filtro.Estado,
            filtro.PageNumber,
            filtro.PageSize,
            cancellationToken);

        return new DataPageResult<ClienteDataModel>
        {
            Items = result.items.Select(ClienteDataMapper.ToDataModel).ToList(),
            PageNumber = result.page_number,
            PageSize = result.page_size,
            TotalRecords = result.total_records
        };
    }

    public async Task<IReadOnlyCollection<ClienteDataModel>> ListarAsync(CancellationToken cancellationToken = default)
    {
        var entities = await _repository.ListarAsync(cancellationToken);
        return entities.Select(ClienteDataMapper.ToDataModel).ToList();
    }

    public async Task<ClienteDataModel> CrearAsync(ClienteDataModel model, CancellationToken cancellationToken = default)
    {
        var entity = ClienteDataMapper.ToEntity(model);
        await _repository.InsertarAsync(entity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return ClienteDataMapper.ToDataModel(entity);
    }

    public async Task<ClienteDataModel?> ActualizarAsync(ClienteDataModel model, CancellationToken cancellationToken = default)
    {
        var entity = await _repository.ObtenerPorActualizarAsync(model.ClienteId, cancellationToken);
        if (entity is null) return null;

        ClienteDataMapper.UpdateEntity(model, entity);
        await _repository.ActualizarAsync(entity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return ClienteDataMapper.ToDataModel(entity);
    }

    public async Task EliminarLogicoAsync(int clienteId, string usuario, string ip, CancellationToken cancellationToken = default)
    {
        await _repository.EliminarLogicoAsync(clienteId, usuario, ip, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}