using System;
using System.Collections.Generic;
using System.Text;

using AtraccionesTuristicas.Backend.LA.Business.DTOs.Cliente;
using AtraccionesTuristicas.Backend.LA.Business.DTOs.Usuario;
using AtraccionesTuristicas.Backend.LA.Business.DTOs.Common;
using AtraccionesTuristicas.Backend.LA.Business.Exceptions;
using AtraccionesTuristicas.Backend.LA.Business.Interfaces;
using AtraccionesTuristicas.Backend.LA.Business.Mappers;
using AtraccionesTuristicas.Backend.LA.Business.Validators;
using AtraccionesTuristicas.Backend.LA.DataManagement.Interfaces;

namespace AtraccionesTuristicas.Backend.LA.Business.Services;

public class ClienteService : IClienteService
{
    private const string RolClienteCodigo = "CLIENTE_APP";
    private readonly IClienteDataService _clienteDataService;
    private readonly IUsuarioDataService _usuarioDataService;
    private readonly IUsuarioRolDataService _usuarioRolDataService;
    private readonly IRolDataService _rolDataService;
    private readonly IUnitOfWork _unitOfWork;

    public ClienteService(
        IClienteDataService clienteDataService,
        IUsuarioDataService usuarioDataService,
        IUsuarioRolDataService usuarioRolDataService,
        IRolDataService rolDataService,
        IUnitOfWork unitOfWork)
    {
        _clienteDataService = clienteDataService;
        _usuarioDataService = usuarioDataService;
        _usuarioRolDataService = usuarioRolDataService;
        _rolDataService = rolDataService;
        _unitOfWork = unitOfWork;
    }

    public async Task<ClienteResponse?> ObtenerPorIdAsync(int clienteId, CancellationToken cancellationToken = default)
    {
        var cliente = await _clienteDataService.ObtenerPorIdAsync(clienteId, cancellationToken);
        return cliente is null ? null : ClienteBusinessMapper.ToResponse(cliente);
    }

    public async Task<ClienteResponse?> ObtenerPorNumeroIdentificacionAsync(
        string numeroIdentificacion,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(numeroIdentificacion))
        {
            throw new ValidationException(new[] { "El número de identificación es obligatorio." });
        }

        var cliente = await _clienteDataService.ObtenerPorNumeroIdentificacionAsync(numeroIdentificacion.Trim(), cancellationToken);
        return cliente is null ? null : ClienteBusinessMapper.ToResponse(cliente);
    }

    public async Task<IReadOnlyCollection<ClienteResponse>> ListarAsync(CancellationToken cancellationToken = default)
    {
        var clientes = await _clienteDataService.ListarAsync(cancellationToken);
        return clientes.Select(ClienteBusinessMapper.ToResponse).ToList();
    }

    public async Task<PagedResponse<ClienteResponse>> BuscarAsync(
        ClienteFiltroRequest request,
        CancellationToken cancellationToken = default)
    {
        var errors = ClienteValidator.ValidateFilter(request);
        if (errors.Count > 0)
        {
            throw new ValidationException(errors);
        }

        var filtro = ClienteBusinessMapper.ToDataModel(request);
        var result = await _clienteDataService.BuscarAsync(filtro, cancellationToken);

        return ClienteBusinessMapper.ToPagedResponse(result);
    }

    public async Task<ClienteResponse> CrearAsync(
        CrearClienteRequest request,
        CancellationToken cancellationToken = default)
    {
        var errors = ClienteValidator.ValidateCreate(request);
        if (errors.Count > 0)
        {
            throw new ValidationException(errors);
        }

        var usuario = await _usuarioDataService.ObtenerPorIdAsync(request.UsuarioId, cancellationToken);
        if (usuario is null)
        {
            throw new NotFoundException("Usuario", request.UsuarioId);
        }

        if (!string.Equals(usuario.Estado, "A", StringComparison.OrdinalIgnoreCase))
        {
            throw new BusinessException("No es posible asociar el cliente a un usuario inactivo.");
        }

        var clienteExistente = await _clienteDataService.ObtenerPorNumeroIdentificacionAsync(
            request.NumeroIdentificacion.Trim(),
            cancellationToken);

        if (clienteExistente is not null)
        {
            throw new BusinessException("Ya existe un cliente con el mismo número de identificación.");
        }

        var model = ClienteBusinessMapper.ToDataModel(request);
        var creado = await _clienteDataService.CrearAsync(model, cancellationToken);

        return ClienteBusinessMapper.ToResponse(creado);
    }

    public async Task<RegistroClienteResponse> RegistrarAsync(
        RegistrarClienteRequest request,
        CancellationToken cancellationToken = default)
    {
        var errors = ValidateRegistro(request);
        if (errors.Count > 0)
        {
            throw new ValidationException(errors);
        }

        var loginNormalizado = request.Login.Trim().ToLowerInvariant();

        var usuarioExistente = await _usuarioDataService.ObtenerPorLoginAsync(loginNormalizado, cancellationToken);
        if (usuarioExistente is not null)
        {
            throw new BusinessException("Ya existe un usuario con el mismo login.");
        }

        var clienteExistente = await _clienteDataService.ObtenerPorNumeroIdentificacionAsync(
            request.NumeroIdentificacion.Trim(),
            cancellationToken);
        if (clienteExistente is not null)
        {
            throw new BusinessException("Ya existe un cliente con el mismo número de identificación.");
        }

        var rolCliente = (await _rolDataService.ListarAsync(cancellationToken))
            .FirstOrDefault(x =>
                string.Equals(x.RolCodigo, RolClienteCodigo, StringComparison.OrdinalIgnoreCase) &&
                string.Equals(x.RolEstado, "A", StringComparison.OrdinalIgnoreCase));

        if (rolCliente is null)
        {
            throw new BusinessException("No existe un rol activo CLIENTE_APP para asignar al usuario registrado.");
        }

        await _unitOfWork.BeginTransactionAsync(cancellationToken);
        try
        {
            var usuarioCreado = await _usuarioDataService.CrearAsync(
                UsuarioBusinessMapper.ToDataModel(new CrearUsuarioAdminRequest
                {
                    Login = loginNormalizado,
                    Password = request.Password,
                    Estado = "A",
                    UsuarioRegistro = request.UsuarioRegistro.Trim(),
                    IpRegistro = request.IpRegistro.Trim()
                }),
                cancellationToken);

            var clienteCreado = await _clienteDataService.CrearAsync(
                ClienteBusinessMapper.ToDataModel(new CrearClienteRequest
                {
                    UsuarioId = usuarioCreado.UsuarioId,
                    TipoIdentificacion = request.TipoIdentificacion.Trim().ToUpperInvariant(),
                    NumeroIdentificacion = request.NumeroIdentificacion.Trim(),
                    Nombres = request.Nombres?.Trim(),
                    Apellidos = request.Apellidos?.Trim(),
                    RazonSocial = request.RazonSocial?.Trim(),
                    Correo = request.CorreoCliente.Trim(),
                    Telefono = request.Telefono?.Trim(),
                    Direccion = request.Direccion?.Trim(),
                    UsuarioIngreso = request.UsuarioRegistro.Trim(),
                    IpIngreso = request.IpRegistro.Trim()
                }),
                cancellationToken);

            await _usuarioRolDataService.CrearAsync(
                new AtraccionesTuristicas.Backend.LA.DataManagement.Models.UsuarioRolDataModel
                {
                    UsuarioId = usuarioCreado.UsuarioId,
                    RolId = rolCliente.RolId,
                    Estado = "A",
                    UsuarioRolUsuarioIngreso = loginNormalizado
                },
                cancellationToken);

            await _unitOfWork.CommitTransactionAsync(cancellationToken);

            return new RegistroClienteResponse
            {
                UsuarioId = usuarioCreado.UsuarioId,
                UsuarioGuid = usuarioCreado.UsuarioGuid,
                Login = usuarioCreado.Login,
                ClienteId = clienteCreado.ClienteId,
                ClienteGuid = clienteCreado.ClienteGuid,
                Roles = new[] { RolClienteCodigo }
            };
        }
        catch
        {
            await _unitOfWork.RollbackTransactionAsync(cancellationToken);
            throw;
        }
    }

    public async Task<ClienteResponse?> ActualizarAsync(
        ActualizarClienteRequest request,
        CancellationToken cancellationToken = default)
    {
        var errors = ClienteValidator.ValidateUpdate(request);
        if (errors.Count > 0)
        {
            throw new ValidationException(errors);
        }

        var clienteActual = await _clienteDataService.ObtenerPorIdAsync(request.ClienteId, cancellationToken);
        if (clienteActual is null)
        {
            throw new NotFoundException("Cliente", request.ClienteId);
        }

        var usuario = await _usuarioDataService.ObtenerPorIdAsync(request.UsuarioId, cancellationToken);
        if (usuario is null)
        {
            throw new NotFoundException("Usuario", request.UsuarioId);
        }

        if (!string.Equals(usuario.Estado, "A", StringComparison.OrdinalIgnoreCase))
        {
            throw new BusinessException("No es posible asociar el cliente a un usuario inactivo.");
        }

        var clienteConMismaIdentificacion = await _clienteDataService.ObtenerPorNumeroIdentificacionAsync(
            request.NumeroIdentificacion.Trim(),
            cancellationToken);

        if (clienteConMismaIdentificacion is not null &&
            clienteConMismaIdentificacion.ClienteId != request.ClienteId)
        {
            throw new BusinessException("Ya existe otro cliente con el mismo número de identificación.");
        }

        var model = ClienteBusinessMapper.ToDataModel(request, clienteActual);
        var actualizado = await _clienteDataService.ActualizarAsync(model, cancellationToken);

        if (actualizado is null)
        {
            throw new BusinessException("No fue posible actualizar el cliente.");
        }

        return ClienteBusinessMapper.ToResponse(actualizado);
    }

    public async Task EliminarLogicoAsync(
        int clienteId,
        string usuario,
        string ip,
        CancellationToken cancellationToken = default)
    {
        if (clienteId <= 0)
        {
            throw new ValidationException(new[] { "El identificador del cliente debe ser mayor a cero." });
        }

        if (string.IsNullOrWhiteSpace(usuario))
        {
            throw new ValidationException(new[] { "El usuario que ejecuta la operación es obligatorio." });
        }

        if (string.IsNullOrWhiteSpace(ip))
        {
            throw new ValidationException(new[] { "La IP que ejecuta la operación es obligatoria." });
        }

        var clienteActual = await _clienteDataService.ObtenerPorIdAsync(clienteId, cancellationToken);
        if (clienteActual is null)
        {
            throw new NotFoundException("Cliente", clienteId);
        }

        if (!string.Equals(clienteActual.Estado, "A", StringComparison.OrdinalIgnoreCase))
        {
            throw new BusinessException("Solo se puede eliminar lógicamente un cliente activo.");
        }

        await _clienteDataService.EliminarLogicoAsync(clienteId, usuario, ip, cancellationToken);
    }

    private static IReadOnlyCollection<string> ValidateRegistro(RegistrarClienteRequest request)
    {
        var errors = new List<string>();
        if (request is null)
        {
            errors.Add("La solicitud de registro es obligatoria.");
            return errors;
        }

        if (string.IsNullOrWhiteSpace(request.Login))
        {
            errors.Add("El login es obligatorio.");
        }
        else if (request.Login.Length > 100)
        {
            errors.Add("El login no puede superar los 100 caracteres.");
        }

        if (string.IsNullOrWhiteSpace(request.Password))
        {
            errors.Add("La contraseña es obligatoria.");
        }

        if (string.IsNullOrWhiteSpace(request.CorreoUsuario))
        {
            errors.Add("El correo del usuario es obligatorio.");
        }
        else if (request.CorreoUsuario.Length > 150)
        {
            errors.Add("El correo del usuario no puede superar los 150 caracteres.");
        }

        var clienteErrors = ClienteValidator.ValidateCreate(new CrearClienteRequest
        {
            UsuarioId = 1,
            TipoIdentificacion = request.TipoIdentificacion,
            NumeroIdentificacion = request.NumeroIdentificacion,
            Nombres = request.Nombres,
            Apellidos = request.Apellidos,
            RazonSocial = request.RazonSocial,
            Correo = request.CorreoCliente,
            Telefono = request.Telefono,
            Direccion = request.Direccion,
            UsuarioIngreso = request.UsuarioRegistro,
            IpIngreso = request.IpRegistro
        }).Where(x => !x.Contains("usuario asociado", StringComparison.OrdinalIgnoreCase));

        errors.AddRange(clienteErrors);

        if (string.IsNullOrWhiteSpace(request.UsuarioRegistro))
        {
            errors.Add("El usuario de registro es obligatorio.");
        }

        if (string.IsNullOrWhiteSpace(request.IpRegistro))
        {
            errors.Add("La IP de registro es obligatoria.");
        }

        return errors;
    }
}