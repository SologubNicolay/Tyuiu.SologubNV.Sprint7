using System.Text;
using Project.V12.Lib;

namespace Project.V12.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        private string _directory;

        [TestInitialize]
        public void Initialize()
        {
            _directory = Path.Combine(Path.GetTempPath(), "ProjectV12Test_" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(_directory);
        }

        [TestCleanup]
        public void Cleanup()
        {
            if (Directory.Exists(_directory))
                Directory.Delete(_directory, true);
        }

        [TestMethod]
        public void SaveAndLoad_TwoRecords_DataIsPreserved()
        {
            string path = Path.Combine(_directory, "computers.csv");
            DataService service = new DataService();

            List<Computer> computers = new List<Computer>();
            computers.Add(CreateComputer(1, "Dell", "OptiPlex 7010", "Intel Core i5-13400", 4.1, 16, 512, new DateTime(2023, 2, 15), 52990m));
            computers.Add(CreateComputer(2, "HP", "ProBook 450 G10", "Intel Core i7-1355U", 5.0, 16, 512, new DateTime(2023, 6, 1), 74990m));

            service.Save(path, computers);
            List<Computer> loaded = service.Load(path);

            Assert.AreEqual(2, loaded.Count);
            Assert.AreEqual("Dell", loaded[0].Manufacturer);
            Assert.AreEqual("OptiPlex 7010", loaded[0].Model);
            Assert.AreEqual(52990m, loaded[0].PriceRub);
            Assert.AreEqual(new DateTime(2023, 2, 15), loaded[0].ReleaseDate);
            Assert.AreEqual("HP", loaded[1].Manufacturer);
            Assert.AreEqual("Учебная запись", loaded[1].SellerNote);
        }

        [TestMethod]
        public void Load_ExistingCsvFile_ReadsRecords()
        {
            string path = Path.Combine(_directory, "source.csv");
            string[] lines =
            {
                "Id;Manufacturer;Model;CpuType;ClockGHz;RamGB;StorageGB;ReleaseDate;PriceRub;SellerName;SellerAddress;SellerPhone;SellerNote",
                "1;ASUS;Zenbook 14;Intel Core i7-13700H;5.0;16;1024;2024-05-10;109990.00;ООО «Тест»;г. Тюмень, ул. Республики, 1;+7 (3452) 00-00-00;Учебная запись"
            };
            File.WriteAllLines(path, lines, Encoding.UTF8);

            DataService service = new DataService();
            List<Computer> loaded = service.Load(path);

            Assert.AreEqual(1, loaded.Count);
            Assert.AreEqual(1, loaded[0].Id);
            Assert.AreEqual("Zenbook 14", loaded[0].Model);
            Assert.AreEqual(5.0, loaded[0].ClockGHz);
            Assert.AreEqual(16, loaded[0].RamGB);
            Assert.AreEqual(1024, loaded[0].StorageGB);
            Assert.AreEqual(new DateTime(2024, 5, 10), loaded[0].ReleaseDate);
            Assert.AreEqual(109990m, loaded[0].PriceRub);
            Assert.AreEqual("ООО «Тест»", loaded[0].SellerName);
        }

        [TestMethod]
        public void Save_NewFile_CreatesCsvWithHeader()
        {
            string path = Path.Combine(_directory, "new.csv");
            DataService service = new DataService();
            List<Computer> computers = new List<Computer>();
            computers.Add(CreateComputer(1, "Acer", "Aspire 5", "Intel Core i3-1215U", 4.4, 8, 512, new DateTime(2024, 1, 20), 49990m));

            service.Save(path, computers);

            Assert.IsTrue(File.Exists(path));
            string[] lines = File.ReadAllLines(path);
            Assert.AreEqual(2, lines.Length);
            Assert.IsTrue(lines[0].StartsWith("Id;Manufacturer;Model;CpuType;"));
        }

        private Computer CreateComputer(int id, string manufacturer, string model, string cpuType,
            double clockGHz, int ramGB, int storageGB, DateTime releaseDate, decimal priceRub)
        {
            Computer computer = new Computer();
            computer.Id = id;
            computer.Manufacturer = manufacturer;
            computer.Model = model;
            computer.CpuType = cpuType;
            computer.ClockGHz = clockGHz;
            computer.RamGB = ramGB;
            computer.StorageGB = storageGB;
            computer.ReleaseDate = releaseDate;
            computer.PriceRub = priceRub;
            computer.SellerName = "ООО «Тест»";
            computer.SellerAddress = "г. Тюмень, ул. Республики, 1";
            computer.SellerPhone = "+7 (3452) 00-00-00";
            computer.SellerNote = "Учебная запись";
            return computer;
        }
    }
}
