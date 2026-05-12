using FluentAssertions;
using ProyectoItv.Errors.Vehiculos;
using ProyectoItv.Models;
using ProyectoItv.Validator.Vehiculo;

namespace ProyectoItv.Test.Validators;

[TestFixture]
public class ValidadorVehiculoTest {
    [TestFixture]
    public class CasosPositivos {
        [SetUp]
        public void Setup() {
            _validador = new ValidarVehiculo();
        }
        
        private ValidarVehiculo _validador = null!;

        [Test]
        public void Validar_VehiculoValido_RetornarSuccess()
        {
            var vehiculo = new Vehiculo {
                Id = 1,
                Matricula = "6405JDF",
                Dni = "14722617H",
                Marca = "Audi",
                Modelo = "A8",
                TipoVehiculo = TipoVehiculo.Diesel,
                FechaMatriculacion = DateTime.Now.AddYears(-20),
                FechaInspeccion = DateTime.Now.AddYears(20)
            };
            
            var resultado = _validador.Validar(vehiculo);
            resultado.IsSuccess.Should().BeTrue();
        }

        [Test]
        public void Validar_Matricula_Success()
        {
            var vehiculo = new Vehiculo
            {
                Id = 1,
                Matricula = "6405JDF",
                Dni = "14722617H",
                Marca = "Audi",
                Modelo = "A8",
                TipoVehiculo = TipoVehiculo.Diesel,
                FechaMatriculacion = DateTime.Now.AddYears(-20),
                FechaInspeccion = DateTime.Now.AddYears(20)
            };
            
            var resultado = _validador.Validar(vehiculo);
            resultado.IsSuccess.Should().BeTrue();
        }
    }
    
    [TestFixture]
    public class CasosNegativos {
        [SetUp]
        public void Setup() {
            _validador = new ValidarVehiculo();
        }

        private ValidarVehiculo _validador = null!;

        [Test]
        public void Validar_ModeloVacio_RetornarFailure()
        {
            var vehiculo = new Vehiculo
            {
                Id = 1,
                Matricula = "6405JDF",
                Dni = "14722617H",
                Marca = "Audi",
                Modelo = "",
                TipoVehiculo = TipoVehiculo.Diesel,
                FechaMatriculacion = DateTime.Now.AddYears(-20),
                FechaInspeccion = DateTime.Now.AddYears(20)
            };
            
            var resultado = _validador.Validar(vehiculo);
            
            resultado.IsSuccess.Should().BeTrue();
            resultado.Error.Should().BeOfType<VehiculosError.Validation>();
            (resultado.Error as VehiculosError.Validation)?.Errors.Should()
                .Contain("El modelo es obligatorio (2-30 car.");
            resultado.Error.Message.Should().Contain("Se han encontrado errores de validación en la entidad:");
        }
        
        [TestCase("6405EEE")] // Letra inválida
        [TestCase("64")]      // Muy corto
        [TestCase("")]         // Vacío
        public void Validar_Matricula_RetornarFailure(string matricula) {
            var vehiculo = new Vehiculo {
                Id = 1,
                Matricula = matricula,
                Dni = "14722617H",
                Marca = "Audi",
                Modelo = "A8",
                TipoVehiculo = TipoVehiculo.Diesel,
                FechaMatriculacion = DateTime.Now.AddYears(-20),
                FechaInspeccion = DateTime.Now.AddYears(20)
            };
            
            var result = _validador.Validar(vehiculo);

            result.IsFailure.Should().BeTrue();
            var validationError = (VehiculosError.Validation)result.Error;
            validationError.Errors.Should().Contain("La matricula no es válido (4 números y 3 letras correctas)");
        }
        
        [TestCase("14722617Ñ")] // Letra inválida
        [TestCase("147")]      // Muy corto
        [TestCase("")]         // Vacío
        public void Validar_DniPropietario_RetornarFailure(string dni) {
            var v = new Vehiculo {
                Id = 1,
                Matricula = "6405JDF",
                Dni = dni,
                Marca = "Audi",
                Modelo = "A8",
                TipoVehiculo = TipoVehiculo.Diesel,
                FechaMatriculacion = DateTime.Now.AddYears(-20),
                FechaInspeccion = DateTime.Now.AddYears(20)
            };
            
            var result = _validador.Validar(v);

            result.IsFailure.Should().BeTrue();
            var validationError = (VehiculosError.Validation)result.Error;
            validationError.Errors.Should().Contain("El DNI no es válido (8 números y letra correcta)");
        }
        
        [Test]
        public void Validar_MarcaCorto_RetornarFailure()
        {
            var vehiculo = new Vehiculo
            {
                Id = 1,
                Matricula = "6405JDF",
                Dni = "14722617H",
                Marca = "A",
                Modelo = "A8",
                TipoVehiculo = TipoVehiculo.Diesel,
                FechaMatriculacion = DateTime.Now.AddYears(-20),
                FechaInspeccion = DateTime.Now.AddYears(20)
            };
            
            var resultado = _validador.Validar(vehiculo);
            
            resultado.IsFailure.Should().BeTrue();
            resultado.Error.Should().BeOfType<VehiculosError.Validation>();
            (resultado.Error as VehiculosError.Validation)?.Errors.Should()
                .Contain("La marca es obligatorio (2-30 car.");
            resultado.Error.Message.Should().Contain("Se han encontrado errores de validacion en la entidad:");
        }

        [Test]
        public void Validar_MotorInvalido_RetornarFailure()
        {
            var vehiculo = new Vehiculo
            {
                Id = 1,
                Matricula = "6405JDF",
                Dni = "14722617H",
                Marca = "Audi",
                Modelo = "A8",
                TipoVehiculo = (TipoVehiculo)99,
                FechaMatriculacion = DateTime.Now.AddYears(-20),
                FechaInspeccion = DateTime.Now.AddYears(20)
            };
            
            var resultado = _validador.Validar(vehiculo);
            
            resultado.IsFailure.Should().BeTrue();
            resultado.Error.Should().BeOfType<VehiculosError.Validation>();
            (resultado.Error as VehiculosError.Validation)?.Errors.Should()
                .Contain("El motor es obligatorio");
            resultado.Error.Message.Should().Contain("El motor debe estar en la base de datos");
        }

        [Test]
        public void Validar_FechaFutura_RetornarFailure()
        {
            var vehiculo = new Vehiculo
            {
                Id = 1,
                Matricula = "6405JDF",
                Dni = "14722617H",
                Marca = "Audi",
                Modelo = "A8",
                TipoVehiculo = TipoVehiculo.Diesel,
                FechaMatriculacion = DateTime.UtcNow.AddYears(1).AddDays(1),
                FechaInspeccion = DateTime.Now.AddYears(20)
            };
            
            var resultado = _validador.Validar(vehiculo);
            
            resultado.IsFailure.Should().BeTrue();
            resultado.Error.Should().BeOfType<VehiculosError.Validation>();
            (resultado.Error as VehiculosError.Validation)?.Errors.Should()
                .Contain("La fecha de matriculación debe ser pasado a hoy.");
            resultado.Error.Message.Should().Contain("Se han detectado errores de validación en la entidad:");
        }
        
        [Test]
        public void Validar_FechaInspeccion_RetornarFailure()
        {
            var vehiculo = new Vehiculo
            {
                Id = 1,
                Matricula = "6405JDF",
                Dni = "14722617H",
                Marca = "Audi",
                Modelo = "A8",
                TipoVehiculo = TipoVehiculo.Diesel,
                FechaMatriculacion = DateTime.UtcNow.AddYears(1).AddDays(1),
                FechaInspeccion = DateTime.Now.AddYears(40)
            };
            
            var resultado = _validador.Validar(vehiculo);
            
            resultado.IsFailure.Should().BeTrue();
            resultado.Error.Should().BeOfType<VehiculosError.Validation>();
            (resultado.Error as VehiculosError.Validation)?.Errors.Should()
                .Contain("La fecha de inspeccion debe ser entre la actual o 30 dias mas.");
            resultado.Error.Message.Should().Contain("Se han detectado errores de validación en la entidad:");
        }
    }
}