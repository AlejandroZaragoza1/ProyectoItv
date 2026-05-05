namespace ProyectoItv.Errors.Common;

/// <summary>
///     Clase base abstracta para todos los errores del dominio.
/// </summary>

public abstract record DomainError(string Message);