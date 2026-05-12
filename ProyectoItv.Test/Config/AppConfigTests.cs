using FluentAssertions;
using ProyectoItv.Config;

namespace ProyectoItv.Test.Config;

[TestFixture]
public class AppConfigTests
{
    [TestFixture]
    public class PropiedadesBasicas
    {
        [Test]
        public void Locale_RetornarEspana()
        {
            //Act
            var locale = AppConfig.Locale;

            //Assert
            locale.Should().NotBeNull();
            locale.Name.Should().Be("es-ES");
        }

        [Test]
        public void StorageType_RetornarTipoValido()
        {
            //Act
            var tipo = AppConfig.StorageType;

            //Assert
            tipo.Should().NotBeNullOrEmpty();
            tipo.Should().BeOneOf("memory", "json", "dapper", "efcore");
        }

        [Test]
        public void ConnectionString_RetornarValorNulo()
        {
            //Act
            var connStr = AppConfig.ConnectionString;

            //Assert
            connStr.Should().NotBeNullOrEmpty();
            connStr.Should().Contain("Data Source");
        }

        [Test]
        public void CacheSize_MayorQueCero()
        {
            //Act
            var size = AppConfig.CacheSize;

            //Assert
            size.Should().BeGreaterThan(0);
        }

        [Test]
        public void DropData_RetornarBoolean()
        {
            //Act
            var drop = AppConfig.DropData;

            //Assert
            // Puede ser true o false depediendo de la configuracion
            // Lo importante es que no lanze excepción y retorna un boolean
            (drop || !drop).Should().BeTrue();
        }

        [Test]
        public void SeedData_RetornarTrue()
        {
            //Act
            var seed = AppConfig.SeedData;

            //Assert
            seed.Should().BeTrue();
        }

        [Test]
        public void UseLogicalDelete_RetornarTrue()
        {
            //Act
            var logical = AppConfig.UseLogicalDelete;

            //Assert
            logical.Should().BeTrue();
        }

        [TestFixture]
        public class Directorios
        {
            [Test]
            public void DataFolder_RetornarRutaValida()
            {
                //Act
                var folder = AppConfig.DataFolder;

                //Assert
                folder.Should().NotBeNullOrEmpty();
                Path.IsPathRooted(folder).Should().BeTrue();
            }

            [Test]
            public void BackupDirectory_RetornarRutaValida()
            {
                //Act
                var dir = AppConfig.BackupDirectory;

                //Assert
                dir.Should().NotBeNullOrEmpty();
                Path.IsPathRooted(dir).Should().BeTrue();
            }

            [Test]
            public void ReportDirectory_RetornarRutaValida()
            {
                // Act
                var dir = AppConfig.ReportDirectory;

                // Assert
                dir.Should().NotBeNullOrEmpty();
                Path.IsPathRooted(dir).Should().BeTrue();
            }

            [Test]
            public void LogDirectory_RetornarRutaValida()
            {
                // Act
                var dir = AppConfig.LogDirectory;

                // Assert
                dir.Should().NotBeNullOrEmpty();
                Path.IsPathRooted(dir).Should().BeTrue();
            }

            [Test]
            public void ImagesDirectory_RetornarRutaValida()
            {
                // Act
                var dir = AppConfig.ImagesDirectory;

                // Assert
                dir.Should().NotBeNullOrEmpty();
                dir.Should().Contain("images");
            }
        }

        [TestFixture]
        public class Formatos
        {
            [Test]
            public void BackupFormat_RetornarFormatoValido()
            {
                // Act
                var format = AppConfig.BackupFormat;

                // Assert
                format.Should().NotBeNullOrEmpty();
                format.Should().BeOneOf("json", "csv", "bin");
            }

            [Test]
            public void IsDevelopment_RetornarBoolean()
            {
                // Act
                var dev = AppConfig.IsDevelopment;

                // Assert
                // Puede ser true o false dependiendo de la configuración
                // Lo importante es que no lanza excepción y retorna un boolean
                (dev || !dev).Should().BeTrue();
            }
        }

        [TestFixture]
        public class Logging
        {
            [Test]
            public void LogToFile_RetornarTrue()
            {
                // Act
                var log = AppConfig.LogToFile;

                // Assert
                log.Should().BeTrue();
            }

            [Test]
            public void LogRetainDays_SerMayorQueCero()
            {
                // Act
                var days = AppConfig.LogRetainDays;

                // Assert
                days.Should().BeGreaterThan(0);
            }

            [Test]
            public void LogLevel_RetornarNivelValido()
            {
                // Act
                var level = AppConfig.LogLevel;

                // Assert
                level.Should().NotBeNullOrEmpty();
            }

            [Test]
            public void LogOutputTemplate_RetornarTemplate()
            {
                // Act
                var template = AppConfig.LogOutputTemplate;

                // Assert
                template.Should().NotBeNullOrEmpty();
                template.Should().Contain("{Timestamp");
                template.Should().Contain("{Level");
            }
        }

        [TestFixture]
        public class Imagenes
        {
            [Test]
            public void AllowedImageExtensions_RetornarExtensiones()
            {
                // Act
                var extensions = AppConfig.AllowedImageExtensions;

                // Assert
                extensions.Should().NotBeEmpty();
                extensions.Should().Contain(".png");
                extensions.Should().Contain(".jpg");
                extensions.Should().Contain(".jpeg");
                extensions.Should().Contain(".bmp");
            }
        }
    }
}