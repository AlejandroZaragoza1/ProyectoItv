using FluentAssertions;
using ProyectoItv.Cache;

namespace ProyectoItv.Test.Cache;

[TestFixture]
public class LruCacheTests {
    [TestFixture]
    public class CasosPositivos {
        [SetUp]
        public void SetUp() {
            _cache = new LruCache<int, string>(3);
        }

        private LruCache<int, string> _cache = null;

        [Test]
        public void Add_ConElementoValido_GuardarElemento() {
            //Arrange (ya hecho en SetUp)
            
            //Act
            _cache.Add(1, "uno");
            
            //Assert
            _cache.Get(1).Should().Be("uno");
        }

        [Test]
        public void Add_MultiplesElementos_GuardarTodos() {
            //Arrange (ya hecho en SetUp)
            
            //Act
            _cache.Add(1, "uno");
            _cache.Add(2, "uno");
            _cache.Add(3, "tres");
            
            //Assert
            _cache.Get(1).Should().Be("uno");
            _cache.Get(2).Should().Be("dos");
            _cache.Get(3).Should().Be("tres");
        }
        
        [Test]
        public void Add_SuperarCapacidad_EliminarMasAntiguo() {
            //Arrange (ya hecho en SetUp)
            
            //Act
            _cache.Add(1, "uno");
            _cache.Add(2, "uno");
            _cache.Add(3, "tres");
            _cache.Add(4, "cuatro");
            
            //Assert
            _cache.Get(1).Should().BeNull();
            _cache.Get(2).Should().Be("dos");
            _cache.Get(3).Should().Be("tres");
            _cache.Get(4).Should().Be("cuatro");
        }

        [Test]
        public void Get_CuandoExiste_ActualizarOrdenLRU() {
            //Arrange (ya hecho en SetUp)
            
            //Act
            _cache.Add(1, "uno");
            _cache.Add(2, "uno");
            _cache.Get(1);
            _cache.Add(3, "tres");
            
            //Assert
            _cache.Get(2).Should().Be("dos");
            _cache.Get(1).Should().Be("uno");
        }

        [Test]
        public void Remove_CuandoExiste_EliminarElemento() {
            //Arrange (ya hecho en SetUp)
            
            //Act
            _cache.Add(1, "uno");
            _cache.Add(2, "uno");
            var resultado = _cache.remove(1);
            
            //Assert
            resultado.Should().BeTrue();
            _cache.Get(1).Should().BeNull();
            _cache.Get(2).Should().Be("dos");
        }

        [Test]
        public void Remove_CuandoNoExiste_DevolverFalse() {
            //Arrange (ya hecho en SetUp)
            
            //Act
            var resultado = _cache.remove(999);
            
            //Assert
            resultado.Should().BeFalse();
        }

        [Test]
        public void Get_CuandoNoExiste_DevolverNull() {
            //Arrange (ya hecho en SetUp)
            
            //Act
            var resultado = _cache.Get(1);
            
            //Assert
            resultado.Should().BeNull();
        }

        [Test]
        public void Add_ConClaveExistente_ReemplazarValor() {
            //Arrange (ya hecho en SetUp)
            
            //Act
            _cache.Add(1, "uno");
            _cache.Add(1, "UNO");
            
            //Assert
            _cache.Get(1).Should().Be("UNO");
        }
    }
    
    [TestFixture]
    public class CasosNegativos {
        [SetUp]
        public void SetUp() {
            _cache = new LruCache<int, string?>(3);
        }
        
        private LruCache<int, string?> _cache = null;
        
        [Test]
        public void Add_ConValorNulo_GuardarNull() {
            //Arrange (ya hecho en SetUp)
            
            //Act
            _cache.Add(1, null);
            
            //Assert
            _cache.Get(1).Should().BeNull();
        }

        [Test]
        public void Constructor_CapacidadCero_LanzarExcepcion() {
            //Arrange y Act
            var action = () => new LruCache<int, string>(0);
            
            //Assert
            action.Should().Throw<ArgumentException>();
        }

        [Test]
        public void Constructor_CapacidadNegativa_LanzarExcepcion() {
            //Arrange y act
            var action = () => new LruCache<int, string>(1);
            
            //Assert
            action.Should().Throw<ArgumentException>();
        }
    }
}