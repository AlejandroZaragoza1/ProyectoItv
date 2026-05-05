using ProyectoItv.Enums;

namespace ProyectoItv.Models;

/// <summary>
///     Clase base abstracta e inmutable para cualquier persona registrada en el sistema.
/// </summary>

public abstract record Vehiculo {
    public int Id { get; init; }
    public string Matricula { get; init; } = string.Empty;
    public string Dni { get; init; } = string.Empty;
    public string Marca { get; init; } = string.Empty;
    public string Modelo { get; init; } = string.Empty;
    public TipoVehiculo TipoVehiculo { get; init; }
    public DateTime FechaMatriculacion { get; init; }
    public DateTime FechaInspeccion { get; init; }
    public DateTime CreatedAt { get; init; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; init; } = DateTime.UtcNow;
    public bool isDeleted { get; init; } = false;
    
    /// <summary>
    ///     Retorna los datos técnicos formateado para la visualización. 
    /// </summary>
    
    public string DatosTecnicos => $"{Marca} {Modelo} {TipoVehiculo}";

    /// <summary>
    ///     Determina si dos matrículas son idénticas comparandos sus matrículas insensibles a mayúsculas.
    /// </summary>
    /// <param name="other">Instancias de vehiculos a comparar</param>
    /// <returns>True si las matriculas coinciden</returns>
    
    public virtual bool Equals(Vehiculo? other) {
        return other is not null && string.Equals(Matricula, other.Matricula, StringComparison.OrdinalIgnoreCase);
    }
    
    /// <summary>
    ///     Calcula el código hash basado exclusivamente en la matrícula para mantener coherencia con la igualdad.
    /// </summary>
    /// <returns>Código hash entero</returns>
    public override int GetHashCode() {
        return HashCode.Combine(Matricula.ToLowerInvariant());
    }
}