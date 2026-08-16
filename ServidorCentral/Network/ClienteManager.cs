namespace ServidorCentral.Network;

public class ClienteManager
{
    public static ClienteManager Instance { get; } = new();

    private readonly List<ClienteConectado> _clientes = [];

    private readonly object _lock = new();

    public void Agregar(ClienteConectado cliente)
    {
        lock (_lock)
        {
            _clientes.Add(cliente);
        }
    }

    public void Eliminar(ClienteConectado cliente)
    {
        lock (_lock)
        {
            _clientes.Remove(cliente);
        }
    }

    public List<ClienteConectado> ObtenerTodos()
    {
        lock (_lock)
        {
            return _clientes.ToList();
        }
    }

    public ClienteConectado? ObtenerPorUsuario(int idUsuario)
    {
        lock (_lock)
        {
            return _clientes
                .FirstOrDefault(
                    x => x.IdUsuario == idUsuario);
        }
    }

    public List<ClienteConectado> ObtenerPorRol(string rol)
    {
        lock (_lock)
        {
            return _clientes
                .Where(x => x.Rol == rol)
                .ToList();
        }
    }

    public List<ClienteConectado> ObtenerPorRolYSucursal(
        string rol,
        int idSucursal)
    {
        lock (_lock)
        {
            return _clientes
                .Where(x =>
                    x.Rol == rol &&
                    x.IdSucursal == idSucursal)
                .ToList();
        }
    }

    public List<ClienteConectado>
        ObtenerCocinas(int idSucursal)
    {
        lock (_lock)
        {
            return _clientes
                .Where(x =>
                    x.Autenticado &&
                    x.Rol == "Cocinero" &&
                    x.IdSucursal == idSucursal)
                .ToList();
        }
    }
}
