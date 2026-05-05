
using ProyectoItv.Errors.Common;

namespace ProyectoItv.Errors.Vehiculos;

/// <summary>
///     Contenedor de errores especifícos para el dominio de Vehículos
/// </summary>

public abstract record VehiculosError(string Message) : DomainError(Message) {
    public sealed record NotFound(string Id) :
        VehiculosError($"No se ha encontrado ningún propietario con el identificador: {Id}");

    public sealed record Validation(IEnumerable<string> Errors) :
        VehiculosError(
            $"Se ha detectado errores de validación en la entidad: {Environment.NewLine}• {{string.Join($\"{{Environment.NewLine}}• \", Errors)");

    public sealed record MatriculaAlreadyExist(string Matricula) :
        VehiculosError($"Conflicto de integracion: La Matricula {Matricula} ya esta registrada en el sistema.");

    public sealed record DniAlreadyExist(string Dni) :
        VehiculosError($"Conflicto de integridad: El DNI {{Dni}} ya está registrado en el sistema.");
    
    public sealed record DatabaseError(string Details) :
        VehiculosError($"Error de base de datos: {Details}");
    
    public sealed record StorageError(string Details) :
        VehiculosError($"Error de almacenamiento: {Details}");
}

/// <summary>
///     Factory para crear errores de dominio de Vehículos
/// </summary>

public static class VehiculosErrors {
    public static DomainError NotFound(string id) {
        return new VehiculosError.NotFound(id);
    }

    public static DomainError Validation(IEnumerable<string> errors) {
        return new VehiculosError.Validation(errors);
    }

    public static DomainError MatriculaAlreadyExits(string matricula) {
        return new VehiculosError.MatriculaAlreadyExist(matricula);
    }
    
    public static DomainError DniAlreadyExits(string dni) {
        return new VehiculosError.DniAlreadyExist(dni);
    }
    
    public static DomainError DatabaseError(string details) {
        return new VehiculosError.DatabaseError(details);
    }
    
    public static DomainError StorageError(string details) {
        return new VehiculosError.StorageError(details);
    }
}