using System;
using System.Collections.Generic;
using System.Text;

using AtraccionesTuristicas.Backend.LA.DataAccess.Repositories.Interfaces;
using AtraccionesTuristicas.Backend.LA.DataManagement.Interfaces;
using AtraccionesTuristicas.Backend.LA.DataManagement.Mappers;
using AtraccionesTuristicas.Backend.LA.DataManagement.Models;

namespace AtraccionesTuristicas.Backend.LA.DataManagement.Services;

public class DatosFacturacionDataService : IDatosFacturacionDataService
{
    private readonly IDatosFacturacionRepository _repository;
    private readonly IUnitOfWork _unitOfWork;

    public DatosFacturacionDataService(IDatosFacturacionRepository repository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<DatosFacturacionDataModel?> ObtenerPorIdAsync(int datosFacturacionId, CancellationToken cancellationToken = default)
    {
        var entity = await _repository.ObtenerPorIdAsync(datosFacturacionId, cancellationToken);
        return entity is null ? null : DatosFacturacionDataMapper.ToDataModel(entity);
    }

    public async Task<DatosFacturacionDataModel?> ObtenerPorFacturaIdAsync(int facturaId, CancellationToken cancellationToken = default)
    {
        var entity = await _repository.ObtenerPorFacturaIdAsync(facturaId, cancellationToken);
        return entity is null ? null : DatosFacturacionDataMapper.ToDataModel(entity);
    }

    public async Task<IReadOnlyCollection<DatosFacturacionDataModel>> ListarAsync(CancellationToken cancellationToken = default)
    {
        var entities = await _repository.ListarAsync(cancellationToken);
        return entities.Select(DatosFacturacionDataMapper.ToDataModel).ToList();
    }

    public async Task<DatosFacturacionDataModel> CrearAsync(DatosFacturacionDataModel model, CancellationToken cancellationToken = default)
    {
        var entity = DatosFacturacionDataMapper.ToEntity(model);
        await _repository.InsertarAsync(entity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return DatosFacturacionDataMapper.ToDataModel(entity);
    }

    public async Task<DatosFacturacionDataModel?> ActualizarAsync(DatosFacturacionDataModel model, CancellationToken cancellationToken = default)
    {
        var entity = await _repository.ObtenerPorActualizarAsync(model.DatosFacturacionId, cancellationToken);
        if (entity is null) return null;

        DatosFacturacionDataMapper.UpdateEntity(model, entity);
        await _repository.ActualizarAsync(entity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return DatosFacturacionDataMapper.ToDataModel(entity);
    }

    public async Task EliminarAsync(int datosFacturacionId, CancellationToken cancellationToken = default)
    {
        await _repository.EliminarAsync(datosFacturacionId, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
