using System.Reflection;
using BuildLibrary;
using Tumakov;

namespace BuildLibraryTest
{
    [Collection("ConsoleTests")]
    public class BuildingTests
    {
        [Fact]
        public void ConstructorWithParameters_SetsAllPropertiesAndGeneratesUniqueNumber()
        {
            // Arrange & Act
            var buildCreator = new Creator();
            var b1 = buildCreator.CreateBuild(30.0, 10, 80, 2);
            var b2 = buildCreator.CreateBuild(45.0, 15, 120, 3);

            // Assert
            Assert.Equal(30.0, b1.Height);
            Assert.Equal((byte)10, b1.FloorsQuantity);
            Assert.Equal(80u, b1.ApartmentQuantity);
            Assert.Equal((byte)2, b1.EntrantsQuantity);
            Assert.Equal(b1.BuildNum + 1, b2.BuildNum); // Номер второго здания на 1 больше первого
        }

        [Fact]
        public void Properties_SetAndGet_UpdateValuesCorrectly()
        {
            // Arrange
            var buildCreator = new Creator();
            var building = buildCreator.CreateBuild(30.0, 10, 80, 2);

            // Act
            building.BuildNum = 99;
            building.Height = 27.5;
            building.FloorsQuantity = 9;
            building.ApartmentQuantity = 72;
            building.EntrantsQuantity = 2;

            // Assert
            Assert.Equal(99u, building.BuildNum);
            Assert.Equal(27.5, building.Height);
            Assert.Equal((byte)9, building.FloorsQuantity);
            Assert.Equal(72u, building.ApartmentQuantity);
            Assert.Equal((byte)2, building.EntrantsQuantity);
        }

        [Fact]
        public void FloorHeight_ValidValues_ReturnsCorrectHeightPerFloor()
        {
            // Arrange
            var buildCreator = new Creator();
            var building = buildCreator.CreateBuild(30.0, 10, 80, 2);

            // Act
            double floorHeight = building.FloorHeight();

            // Assert
            Assert.Equal(3.0, floorHeight, precision: 2);
        }

        [Fact]
        public void ApartmentsInEntrants_ValidValues_ReturnsCorrectCount()
        {
            // Arrange
            var buildCreator = new Creator();
            var building = buildCreator.CreateBuild(30.0, 10, 80, 4);

            // Act
            uint result = building.apartmentsInEntrants();

            // Assert
            Assert.Equal(20u, result);
        }

        [Fact]
        public void ApartmentsInFloors_ValidValues_ReturnsCorrectCount()
        {
            // Arrange
            var buildCreator = new Creator();
            var building = buildCreator.CreateBuild(30.0, 10, 80, 4);

            // Act
            byte result = building.apartmentsInFloors();

            // Assert
            Assert.Equal((byte)8, result);
        }

        [Fact]
        public void PrintInfo_OutputsFormattedInformationToConsole()
        {
            // Arrange
            var buildCreator = new Creator();
            var originalOut = Console.Out;
            using var stringWriter = new StringWriter();
            Console.SetOut(stringWriter);

            var building = buildCreator.CreateBuild(36.0, 12, 96, 3);

            try
            {
                // Act
                building.PrintInfo();

                // Assert
                string output = stringWriter.ToString();
                Assert.Contains($"Номер здания - {building.BuildNum}", output);
                Assert.Contains("Высота - 36", output);
                Assert.Contains("Количество этажей - 12", output);
                Assert.Contains("Количество квартир - 96", output);
                Assert.Contains("Количество подъездов - 3", output);
            }
            finally
            {
                Console.SetOut(originalOut);
            }
        }

        [Fact]
        public void BuildingClass_HasDeveloperOrgInfoAttribute()
        {
            // Arrange
            Type type = typeof(Building);

            // Act
            var attr = type.GetCustomAttribute<DeveloperOrgInfoAttribute>();

            // Assert
            Assert.NotNull(attr);
            Assert.Equal("Testik Testov", attr.DeveloperName);
            Assert.Equal("TestikOrg", attr.OrganizationName);
        }
    }
}
