namespace ProyectoItv.Validator.Vehiculo;

public static class ValidadorVehiculoExtensions {
    public static bool IsValidMatricula(this string matricula)
    {
        if (string.IsNullOrWhiteSpace(matricula)) return false;

        matricula = matricula.Trim().ToUpper().Replace(" ", " ").Replace("-", "");
        
        if(!Regex.IsMatch)
    }
}