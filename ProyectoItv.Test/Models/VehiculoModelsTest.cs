using FluentAssertions;
using ProyectoItv.Models;

namespace ProyectoItv.Test.Models;

[TestFixture]
public class VehiculoTest {
    [TestFixture]
    public class CasosPositivos {
        [Test]
        public void ToString_FormatoPositivo() {
            // Arrange
            var vehiculo = new Vehiculo
            {
                Id = 1,
                Matricula = "6405JDF",
                Dni = "14722617H",
                Marca = "Audi",
                Modelo = "A8",
                TipoVehiculo = TipoVehiculo.Diesel
            };

            // Act
            var resultado = vehiculo.ToString();

            // Assert
            resultado.Should().Contain("[Vehiculo]");
            resultado.Should().Contain("[6405JDF]");
            resultado.Should().Contain("[14722617H]");
            resultado.Should().Contain("[Audi]");
            resultado.Should().Contain("[A8]");
        }

        [Test]
        public void VehiculoCompleto_ConcatenarMatriculaMarcaModeloyMotor()
        {
            //Arrange
            var vehiculo = new Vehiculo
                { Matricula = "6405JDF", Marca = "Audi", Modelo = "A8", TipoVehiculo = TipoVehiculo.Diesel };

            //Act
            var resultado = vehiculo.DatosTecnicos;

            //Assert
            resultado.Should().Be("6405JDF");
        }

        [Test]
        public void Equals_MismaMatricula_DeberiaSerIgual()
        {
            //Arrange
            var vehiculo1 = new Vehiculo { Matricula = "6405JDF", Marca = "Audi" };
            var vehiculo2 = new Vehiculo { Matricula = "6405JDF", Marca = "Toyota" };

            //Act
            var resultado = vehiculo1.Equals(vehiculo2);

            //Assert
            resultado.Should().BeTrue();
        }

        [Test]
        public void Equals_DiferenteMatricula_DeberiaSerDiferente()
        {
            //Arrange
            var vehiculo1 = new Vehiculo { Matricula = "6405JDF" };
            var vehiculo2 = new Vehiculo { Matricula = "5966DHM" };

            //Act
            var resultado = vehiculo1.Equals(vehiculo2);

            //Assert
            resultado.Should().BeFalse();
        }

        [Test]
        public void GetHashCode_MismaMatricula_MismoHashCode()
        {
            var vehiculo1 = new Vehiculo { Matricula = "6405JDF" };
            var vehiculo2 = new Vehiculo { Matricula = "6405JDF" };

            //Act
            var has1 = vehiculo1.GetHashCode();
            var has2 = vehiculo2.GetHashCode();

            //Assert
            has1.Should().Be(has2);
        }
    }

    [TestFixture]
    public class CasosNegativos
    {
        [Test]
        public void Equals_Nulo_DeberiaRetornarFalse()
        {
            //Arrange
            var vehiculo = new Vehiculo { Matricula = "6405JDF" };

            //Act
            var resultado = vehiculo.Equals(null);

            //Assert
            resultado.Should().BeFalse();
        }
    }
}