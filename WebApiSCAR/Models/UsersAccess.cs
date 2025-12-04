using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApiSCAR.Models
{
    /// <summary>
    /// Clase que representa un usuario del sistema.
    /// </summary>
    public class User
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public Residente? Residente { get; set; }
    }

    /// <summary>
    /// Clase que representa un residente en el fraccionamiento.
    /// </summary>
    public class Residente
    {

        public int Id_Residente { get; set; }
        public string Nombre { get; set; }
        public string Apellidos { get; set; }
        public string Telefono { get; set; }
        public string Direccion { get; set; }

        public string? Token { get; set; }

        public int? UserId { get; set; }
        public User User { get; set; }

        public ICollection<Vehiculo> Vehiculos { get; set; }
        public ICollection<Invitado> Invitados { get; set; }

    }

    /// <summary>
    /// Clase que representa un vehículo asociado a un residente.
    /// </summary>
    public class Vehiculo
    {
        public int Id_Vehiculo { get; set; }
        public string Placa { get; set; }
        public string Modelo { get; set; }

        public int Id_Residente { get; set; }
        public Residente Residente { get; set; }
    }

    /// <summary>
    /// Clase que representa un invitado asociado a un residente.
    /// </summary>
    public class Invitado
    {
        public int Id_Invitado { get; set; }
        public string Nombre { get; set; }
        public string Apellidos { get; set; }
        public string Telefono { get; set; }
        public string? Token { get; set; }

        public int Id_Residente { get; set; }
        public Residente? Residente { get; set; }
    }

    /// <summary>
    /// Clase que representa un registro en la bitácora de accesos.
    /// </summary>
    public class BitacoraRegistro
    {
        public int Id_Registro { get; set; }
        public string Nombre { get; set; }
        public string Apellidos { get; set; }
        public DateTime Entrada { get; set; }
        public DateTime? Salida { get; set; } // Nullable
        public EstadoAcceso Estado { get; set; }
        public TipoAcceso Tipo { get; set; }
    }

    /// <summary>
    /// Clase que representa el estado de acceso (entrada o salida).
    /// </summary>
    public enum EstadoAcceso
    {
        Entrada,
        Salida
    }

    /// <summary>
    /// Clase que representa el tipo de acceso (residente o invitado).
    /// </summary>
    public enum TipoAcceso
    {
        Residente,
        Invitado
    }
}
