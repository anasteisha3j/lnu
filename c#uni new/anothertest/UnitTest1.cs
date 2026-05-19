using Microsoft.VisualStudio.TestPlatform.TestHost;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;
using Xunit;

namespace exix
{
    public class ProgramTests
    {
        [Fact]
        public void TestGenerateBrigadeEarningsXml()
        {
            // Arrange
            var brigades = new List<Brigade>
            {
                new Brigade(1, "First"),
                new Brigade(2, "Second"),
            };
            var workers = new List<Worker>
            {
                new Worker(999, "Smith", 34, 2),
                new Worker(888, "White", 35, 1),
                new Worker(777, "Pinkman", 35, 2),
                new Worker(666, "Goodman", 34, 1)
            };
            var rozryads = new List<Rozryad>
            {
                new Rozryad(34, 120),
                new Rozryad(35, 100),
                new Rozryad(33, 150)
            };
            var naryads = new List<Naryad>
            {
                new Naryad(999, 4, 7654, 2),
                new Naryad(666, 2, 1234, 3),
                new Naryad(999, 2, 3456, 6),
                new Naryad(888, 4, 1234, 3),
                new Naryad(888, 2, 3456, 2),
                new Naryad(777, 3, 3456, 3)
            };

            // Act
            var result = Program.GenerateBrigadeEarningsXml(brigades, workers, rozryads, naryads);

            // Assert
            Assert.Equal(2, result.Count);

            var firstBrigade = result.FirstOrDefault(x => x.Attribute("Name").Value == "First");
            Assert.NotNull(firstBrigade);
            Assert.Equal(2, firstBrigade.Elements("Worker").Count());

            var secondBrigade = result.FirstOrDefault(x => x.Attribute("Name").Value == "Second");
            Assert.NotNull(secondBrigade);
            Assert.Equal(2, secondBrigade.Elements("Worker").Count());

            // Check earnings
            var white = firstBrigade.Elements("Worker").FirstOrDefault(x => x.Attribute("Lastname").Value == "White");
            Assert.NotNull(white);
            Assert.Equal("600", white.Attribute("Earnings").Value); // 4*120 + 2*120 = 720

            var goodman = firstBrigade.Elements("Worker").FirstOrDefault(x => x.Attribute("Lastname").Value == "Goodman");
            Assert.NotNull(goodman);
            Assert.Equal("240", goodman.Attribute("Earnings").Value); // 2*120 = 240

            var smith = secondBrigade.Elements("Worker").FirstOrDefault(x => x.Attribute("Lastname").Value == "Smith");
            Assert.NotNull(smith);
            Assert.Equal("720", smith.Attribute("Earnings").Value); // 4*120 + 2*120 = 720

            var pinkman = secondBrigade.Elements("Worker").FirstOrDefault(x => x.Attribute("Lastname").Value == "Pinkman");
            Assert.NotNull(pinkman);
            Assert.Equal("300", pinkman.Attribute("Earnings").Value); // 3*100 = 300
        }

        [Fact]
        public void TestGenerateDeviceUsageXml()
        {
            // Arrange
            var devices = new List<Device>
            {
                new Device("Phone", 7654),
                new Device("PC", 3456),
                new Device("Fridge", 1234)
            };

            var naryads = new List<Naryad>
            {
                new Naryad(999, 4, 7654, 2),
                new Naryad(666, 2, 1234, 3),
                new Naryad(999, 2, 3456, 6),
                new Naryad(888, 4, 1234, 3),
                new Naryad(888, 2, 3456, 2),
                new Naryad(777, 3, 3456, 3)
            };

            // Act
            var result = Program.GenerateDeviceUsageXml(devices, naryads);

            // Assert
            Assert.NotNull(result);

            var deviceElements = result.Elements("Device").ToList();
            Assert.Equal(3, deviceElements.Count);

            var firstDevice = deviceElements[0];
            Assert.Equal("PC", firstDevice.Attribute("Name").Value);
            Assert.Equal("11", firstDevice.Attribute("TotalAmount").Value); // 6+2+3 = 11

            var secondDevice = deviceElements[1];
            Assert.Equal("Fridge", secondDevice.Attribute("Name").Value);
            Assert.Equal("6", secondDevice.Attribute("TotalAmount").Value); // 3+3 = 6

            var thirdDevice = deviceElements[2];
            Assert.Equal("Phone", thirdDevice.Attribute("Name").Value);
            Assert.Equal("2", thirdDevice.Attribute("TotalAmount").Value); // 2 = 2
        }
    }
}
