using System.Text;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Project.V12.Lib.Data;
using Project.V12.Lib.Models;
using Project.V12.Lib.Services;

[assembly: Parallelize(Scope = ExecutionScope.MethodLevel)]

namespace Project.V12.Test
{
    internal static class TestData
    {
        public static Computer Create(
            int id = 1,
            string manufacturer = "Dell",
            string model = "OptiPlex 7010",
            string cpuType = "Intel Core i5-13500",
            double clockGHz = 4.8,
            int ramGB = 16,
            int storageGB = 512,
            DateTime? releaseDate = null,
            decimal priceRub = 50000m,
            string sellerName = "ООО «ТехноМир»",
            string sellerAddress = "г. Тюмень, ул. Республики, 10",
            string sellerPhone = "+7 (3452) 11-22-33",
            string sellerNote = "Гарантия 12 месяцев")
        {
            return new Computer
            {
                Id = id,
                Manufacturer = manufacturer,
                Model = model,
                CpuType = cpuType,
                ClockGHz = clockGHz,
                RamGB = ramGB,
                StorageGB = storageGB,
                ReleaseDate = releaseDate ?? new DateTime(2023, 5, 15),
                PriceRub = priceRub,
                SellerName = sellerName,
                SellerAddress = sellerAddress,
                SellerPhone = sellerPhone,
                SellerNote = sellerNote
            };
        }
    }

    [TestClass]
    public sealed class ComputerValidatorTest
    {
        [TestMethod]
        public void Validate_ValidRecord_ReturnsNoErrors()
        {
            var errors = ComputerValidator.Validate(TestData.Create());

            Assert.AreEqual(0, errors.Count);
            Assert.IsTrue(ComputerValidator.IsValid(TestData.Create()));
        }

        [TestMethod]
        public void Validate_BoundaryValues_AreAccepted()
        {
            var computer = TestData.Create(
                clockGHz: ComputerLimits.MinClockGHz,
                ramGB: ComputerLimits.MinRamGB,
                storageGB: ComputerLimits.MinStorageGB,
                releaseDate: ComputerLimits.MinReleaseDate,
                priceRub: ComputerLimits.MinPriceRub);

            Assert.AreEqual(0, ComputerValidator.Validate(computer).Count);

            computer = TestData.Create(
                clockGHz: ComputerLimits.MaxClockGHz,
                ramGB: ComputerLimits.MaxRamGB,
                storageGB: ComputerLimits.MaxStorageGB,
                releaseDate: ComputerLimits.MaxReleaseDate,
                priceRub: ComputerLimits.MaxPriceRub);

            Assert.AreEqual(0, ComputerValidator.Validate(computer).Count);
        }

        [TestMethod]
        public void Validate_EmptyRequiredTextFields_ReturnsErrors()
        {
            var computer = TestData.Create();
            computer.Manufacturer = " ";
            computer.Model = string.Empty;
            computer.CpuType = string.Empty;
            computer.SellerName = " ";
            computer.SellerAddress = string.Empty;
            computer.SellerPhone = string.Empty;

            var errors = ComputerValidator.Validate(computer);

            Assert.AreEqual(6, errors.Count);
        }

        [TestMethod]
        public void Validate_OutOfRangeNumbers_ReturnsErrors()
        {
            var computer = TestData.Create();
            computer.ClockGHz = 0;
            computer.RamGB = 0;
            computer.StorageGB = ComputerLimits.MaxStorageGB + 1;
            computer.PriceRub = 0;

            var errors = ComputerValidator.Validate(computer);

            Assert.AreEqual(4, errors.Count);
        }

        [TestMethod]
        public void Validate_NonPositiveIdAndTooOldDate_ReturnErrors()
        {
            var computer = TestData.Create();
            computer.Id = 0;
            computer.ReleaseDate = new DateTime(1969, 12, 31);

            var errors = ComputerValidator.Validate(computer);

            Assert.AreEqual(2, errors.Count);
        }

        [TestMethod]
        public void Validate_EmptySellerNote_IsAllowed()
        {
            var computer = TestData.Create(sellerNote: string.Empty);

            Assert.AreEqual(0, ComputerValidator.Validate(computer).Count);
        }
    }

    [TestClass]
    public sealed class CsvStorageTest
    {
        private string _directory = null!;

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
                Directory.Delete(_directory, recursive: true);
        }

        private string PathFor(string name) => Path.Combine(_directory, name);

        [TestMethod]
        public void SaveAndLoad_FullRecord_RoundTripsAllFields()
        {
            var path = PathFor("computers.csv");
            var source = TestData.Create(
                id: 7,
                manufacturer: "НПО «Искра»",
                model: "Искра-ПК 32",
                cpuType: "Эльбрус-8С",
                clockGHz: 1.3,
                ramGB: 32,
                storageGB: 1024,
                releaseDate: new DateTime(2021, 11, 5),
                priceRub: 125000.75m,
                sellerName: "ООО «Ромашка»; ИТ-отдел",
                sellerAddress: "625000, г. Тюмень, ул. Республики, д. 10",
                sellerPhone: "+7 (3452) 11-22-33",
                sellerNote: "Поставка \"под ключ\"\nгарантия 2 года");

            CsvStorage.Save(path, new[] { source });
            var loaded = CsvStorage.Load(path);

            Assert.AreEqual(1, loaded.Count);
            var actual = loaded[0];
            Assert.AreEqual(source.Id, actual.Id);
            Assert.AreEqual(source.Manufacturer, actual.Manufacturer);
            Assert.AreEqual(source.Model, actual.Model);
            Assert.AreEqual(source.CpuType, actual.CpuType);
            Assert.AreEqual(source.ClockGHz, actual.ClockGHz);
            Assert.AreEqual(source.RamGB, actual.RamGB);
            Assert.AreEqual(source.StorageGB, actual.StorageGB);
            Assert.AreEqual(source.ReleaseDate, actual.ReleaseDate);
            Assert.AreEqual(source.PriceRub, actual.PriceRub);
            Assert.AreEqual(source.SellerName, actual.SellerName);
            Assert.AreEqual(source.SellerAddress, actual.SellerAddress);
            Assert.AreEqual(source.SellerPhone, actual.SellerPhone);
            Assert.AreEqual(source.SellerNote, actual.SellerNote);
        }

        [TestMethod]
        public void Save_WritesHeaderAndInvariantFormattedFields()
        {
            var path = PathFor("format.csv");
            CsvStorage.Save(path, new[] { TestData.Create(clockGHz: 4.5, priceRub: 50000.25m) });

            var text = File.ReadAllText(path, Encoding.UTF8).TrimStart('\uFEFF');
            var lines = text.Split(new[] { "\r\n" }, StringSplitOptions.RemoveEmptyEntries);

            Assert.AreEqual(2, lines.Length);
            Assert.AreEqual(string.Join(";", CsvStorage.Columns), lines[0]);

            var fields = lines[1].Split(';');
            Assert.AreEqual("1", fields[0]);
            Assert.AreEqual("4.5", fields[4]);
            Assert.AreEqual("2023-05-15", fields[7]);
            Assert.AreEqual("50000.25", fields[8]);
        }

        [TestMethod]
        public void Parse_SupportsQuotesDelimiterAndMultilineFields()
        {
            const string text = "a;\"b;c\";\"d\"\"e\";\"f\ng\"\r\n1;2;3;4";

            var records = CsvStorage.Parse(text);

            Assert.AreEqual(2, records.Count);
            CollectionAssert.AreEqual(new[] { "a", "b;c", "d\"e", "f\ng" }, records[0]);
            CollectionAssert.AreEqual(new[] { "1", "2", "3", "4" }, records[1]);
        }

        [TestMethod]
        public void Load_AlternativeDateFormat_IsAccepted()
        {
            var path = PathFor("date.csv");
            var row = "1;Dell;X;B;4,8;16;512;15.05.2023;50000;Seller;Address;Phone;Note";
            File.WriteAllText(path, string.Join(";", CsvStorage.Columns) + "\r\n" + row, Encoding.UTF8);

            var loaded = CsvStorage.Load(path);

            Assert.AreEqual(1, loaded.Count);
            Assert.AreEqual(new DateTime(2023, 5, 15), loaded[0].ReleaseDate);
            Assert.AreEqual(4.8, loaded[0].ClockGHz);
        }

        [TestMethod]
        public void Load_MissingFile_ThrowsFileNotFoundException()
        {
            Assert.ThrowsException<FileNotFoundException>(() => CsvStorage.Load(PathFor("absent.csv")));
        }

        [TestMethod]
        public void Load_EmptyFile_ThrowsInvalidDataException()
        {
            var path = PathFor("empty.csv");
            File.WriteAllText(path, string.Empty, Encoding.UTF8);

            Assert.ThrowsException<InvalidDataException>(() => CsvStorage.Load(path));
        }

        [TestMethod]
        public void Load_InvalidHeader_ThrowsInvalidDataException()
        {
            var path = PathFor("header.csv");
            File.WriteAllText(path, "Id;Manufacturer;Model", Encoding.UTF8);

            Assert.ThrowsException<InvalidDataException>(() => CsvStorage.Load(path));
        }

        [TestMethod]
        public void Load_WrongFieldCount_ThrowsInvalidDataException()
        {
            var path = PathFor("columns.csv");
            File.WriteAllText(path, string.Join(";", CsvStorage.Columns) + "\r\n1;2;3", Encoding.UTF8);

            Assert.ThrowsException<InvalidDataException>(() => CsvStorage.Load(path));
        }

        [TestMethod]
        public void Load_InvalidClock_ThrowsInvalidDataException()
        {
            var path = PathFor("clock.csv");
            var row = "1;Dell;X;B;abc;16;512;2023-05-15;50000;Seller;Address;Phone;Note";
            File.WriteAllText(path, string.Join(";", CsvStorage.Columns) + "\r\n" + row, Encoding.UTF8);

            Assert.ThrowsException<InvalidDataException>(() => CsvStorage.Load(path));
        }

        [TestMethod]
        public void Load_DuplicateIds_ThrowsInvalidDataException()
        {
            var path = PathFor("duplicate.csv");
            var text = string.Join(";", CsvStorage.Columns) + "\r\n"
                + "1;Dell;X;B;4.8;16;512;2023-05-15;50000;Seller;Address;Phone;Note\r\n"
                + "1;HP;Y;C;3.2;8;256;2022-04-10;30000;Seller;Address;Phone;Note";
            File.WriteAllText(path, text, Encoding.UTF8);

            Assert.ThrowsException<InvalidDataException>(() => CsvStorage.Load(path));
        }

        [TestMethod]
        public void Save_InvalidRecord_ThrowsInvalidDataException()
        {
            var path = PathFor("invalid.csv");
            var invalid = TestData.Create();
            invalid.Manufacturer = " ";

            Assert.ThrowsException<InvalidDataException>(() => CsvStorage.Save(path, new[] { invalid }));
        }

        [TestMethod]
        public void Save_NoRecords_WritesOnlyHeader_AndLoadReturnsEmptyList()
        {
            var path = PathFor("only-header.csv");

            CsvStorage.Save(path, Array.Empty<Computer>());
            var loaded = CsvStorage.Load(path);

            Assert.AreEqual(0, loaded.Count);
        }
    }

    [TestClass]
    public sealed class ComputerSearchServiceTest
    {
        private static List<Computer> CreateSet() => new()
        {
            TestData.Create(id: 1, manufacturer: "Dell", model: "OptiPlex 7010", cpuType: "Intel Core i5-13500",
                sellerName: "ООО «Ромашка»", sellerAddress: "г. Тюмень, ул. Ленина, 1", sellerNote: "Офисный ПК"),
            TestData.Create(id: 2, manufacturer: "HP", model: "ProBook 450", cpuType: "AMD Ryzen 7 5800H",
                sellerName: "ООО «Вектор»", sellerAddress: "г. Екатеринбург, ул. Мира, 2", sellerNote: "Ноутбук"),
            TestData.Create(id: 3, manufacturer: "Lenovo", model: "ThinkCentre M70q", cpuType: "AMD Ryzen 5 5600G",
                sellerName: "ООО «Ромашка»", sellerAddress: "г. Тюмень, ул. Республики, 5", sellerNote: "Для дома")
        };

        [TestMethod]
        public void Search_NullEmptyOrWhitespace_ReturnsAllRecords()
        {
            var data = CreateSet();

            Assert.AreEqual(3, ComputerSearchService.Search(data, null).Count);
            Assert.AreEqual(3, ComputerSearchService.Search(data, string.Empty).Count);
            Assert.AreEqual(3, ComputerSearchService.Search(data, "   ").Count);
        }

        [TestMethod]
        public void Search_ByCpuType_IsCaseInsensitive()
        {
            var result = ComputerSearchService.Search(CreateSet(), "intel CORE");

            CollectionAssert.AreEqual(new[] { 1 }, result.Select(computer => computer.Id).ToArray());
        }

        [TestMethod]
        public void Search_ByRussianSellerAddress_IsCaseInsensitive()
        {
            var result = ComputerSearchService.Search(CreateSet(), "тюмень");

            CollectionAssert.AreEqual(new[] { 1, 3 }, result.Select(computer => computer.Id).ToArray());
        }

        [TestMethod]
        public void Search_ByModel_ReturnsMatchingRecord()
        {
            var result = ComputerSearchService.Search(CreateSet(), "  probook ");

            CollectionAssert.AreEqual(new[] { 2 }, result.Select(computer => computer.Id).ToArray());
        }

        [TestMethod]
        public void Search_BySellerName_ReturnsAllMatchingRecords()
        {
            var result = ComputerSearchService.Search(CreateSet(), "ромашка");

            CollectionAssert.AreEqual(new[] { 1, 3 }, result.Select(computer => computer.Id).ToArray());
        }

        [TestMethod]
        public void Search_UnknownText_ReturnsEmptyList()
        {
            var result = ComputerSearchService.Search(CreateSet(), "Acer");

            Assert.AreEqual(0, result.Count);
        }

        [TestMethod]
        public void Matches_EmptyQuery_ReturnsTrue()
        {
            Assert.IsTrue(ComputerSearchService.Matches(TestData.Create(), "   "));
        }
    }

    [TestClass]
    public sealed class ComputerFilterServiceTest
    {
        private static List<Computer> CreateSet() => new()
        {
            TestData.Create(id: 1, manufacturer: "Dell", cpuType: "Intel Core i5", clockGHz: 3.0, ramGB: 8,
                storageGB: 256, releaseDate: new DateTime(2022, 1, 10), priceRub: 40000m),
            TestData.Create(id: 2, manufacturer: "dell", cpuType: "Intel Core i7", clockGHz: 4.0, ramGB: 16,
                storageGB: 512, releaseDate: new DateTime(2023, 5, 15), priceRub: 60000m),
            TestData.Create(id: 3, manufacturer: "HP", cpuType: "AMD Ryzen 5", clockGHz: 4.5, ramGB: 32,
                storageGB: 1024, releaseDate: new DateTime(2024, 2, 20), priceRub: 80000m),
            TestData.Create(id: 4, manufacturer: "Lenovo", cpuType: "AMD Ryzen 7", clockGHz: 2.5, ramGB: 16,
                storageGB: 512, releaseDate: new DateTime(2021, 11, 5), priceRub: 50000m)
        };

        [TestMethod]
        public void Apply_EmptyFilter_ReturnsAllRecords()
        {
            var result = ComputerFilterService.Apply(CreateSet(), new ComputerFilter());

            Assert.AreEqual(4, result.Count);
        }

        [TestMethod]
        public void Apply_ByManufacturer_IsCaseInsensitive()
        {
            var filter = new ComputerFilter { Manufacturer = "DELL" };

            var result = ComputerFilterService.Apply(CreateSet(), filter);

            CollectionAssert.AreEqual(new[] { 1, 2 }, result.Select(computer => computer.Id).ToArray());
        }

        [TestMethod]
        public void Apply_ByCpuType_ReturnsOnlyMatching()
        {
            var filter = new ComputerFilter { CpuType = "amd ryzen 5" };

            var result = ComputerFilterService.Apply(CreateSet(), filter);

            CollectionAssert.AreEqual(new[] { 3 }, result.Select(computer => computer.Id).ToArray());
        }

        [TestMethod]
        public void Apply_ClockRange_IncludesBothBoundaries()
        {
            var filter = new ComputerFilter { ClockFrom = 3.0, ClockTo = 4.0 };

            var result = ComputerFilterService.Apply(CreateSet(), filter);

            CollectionAssert.AreEqual(new[] { 1, 2 }, result.Select(computer => computer.Id).ToArray());
        }

        [TestMethod]
        public void Apply_NumericRanges_CombineWithAnd()
        {
            var filter = new ComputerFilter
            {
                RamFrom = 16, RamTo = 32,
                StorageFrom = 512, StorageTo = 1024,
                PriceFrom = 50000m, PriceTo = 80000m
            };

            var result = ComputerFilterService.Apply(CreateSet(), filter);

            CollectionAssert.AreEqual(new[] { 2, 3, 4 }, result.Select(computer => computer.Id).ToArray());
        }

        [TestMethod]
        public void Apply_ReleasePeriod_IncludesBothBoundaries()
        {
            var filter = new ComputerFilter
            {
                ReleaseFrom = new DateTime(2022, 1, 10),
                ReleaseTo = new DateTime(2023, 5, 15)
            };

            var result = ComputerFilterService.Apply(CreateSet(), filter);

            CollectionAssert.AreEqual(new[] { 1, 2 }, result.Select(computer => computer.Id).ToArray());
        }

        [TestMethod]
        public void Apply_ReleaseFromOnly_ExcludesEarlierComputers()
        {
            var filter = new ComputerFilter { ReleaseFrom = new DateTime(2024, 1, 1) };

            var result = ComputerFilterService.Apply(CreateSet(), filter);

            CollectionAssert.AreEqual(new[] { 3 }, result.Select(computer => computer.Id).ToArray());
        }

        [TestMethod]
        public void Apply_ManufacturerAndCpuType_RequiresBothConditions()
        {
            var filter = new ComputerFilter { Manufacturer = "Dell", CpuType = "AMD Ryzen 5" };

            var result = ComputerFilterService.Apply(CreateSet(), filter);

            Assert.AreEqual(0, result.Count);
        }

        [TestMethod]
        public void Apply_PriceRange_ReturnsRecordsInside()
        {
            var filter = new ComputerFilter { PriceFrom = 45000m, PriceTo = 65000m };

            var result = ComputerFilterService.Apply(CreateSet(), filter);

            CollectionAssert.AreEqual(new[] { 2, 4 }, result.Select(computer => computer.Id).ToArray());
        }
    }

    [TestClass]
    public sealed class ComputerSortServiceTest
    {
        private static List<Computer> CreateSet() => new()
        {
            TestData.Create(id: 1, manufacturer: "Lenovo", clockGHz: 3.6, ramGB: 8, storageGB: 256,
                releaseDate: new DateTime(2021, 1, 1), priceRub: 60000m),
            TestData.Create(id: 2, manufacturer: "ASUS", clockGHz: 4.8, ramGB: 16, storageGB: 512,
                releaseDate: new DateTime(2023, 1, 1), priceRub: 40000m),
            TestData.Create(id: 3, manufacturer: "Dell", clockGHz: 2.4, ramGB: 32, storageGB: 1024,
                releaseDate: new DateTime(2022, 1, 1), priceRub: 50000m),
            TestData.Create(id: 4, manufacturer: "HP", clockGHz: 3.0, ramGB: 16, storageGB: 512,
                releaseDate: new DateTime(2020, 1, 1), priceRub: 70000m)
        };

        private static int[] SortedIds(ComputerSortField field, bool ascending) =>
            ComputerSortService.Sort(CreateSet(), field, ascending).Select(computer => computer.Id).ToArray();

        [TestMethod]
        public void Sort_ByManufacturerAscending_IsAlphabetical()
        {
            CollectionAssert.AreEqual(new[] { 2, 3, 4, 1 }, SortedIds(ComputerSortField.Manufacturer, true));
        }

        [TestMethod]
        public void Sort_ByManufacturerDescending_IsReverseAlphabetical()
        {
            CollectionAssert.AreEqual(new[] { 1, 4, 3, 2 }, SortedIds(ComputerSortField.Manufacturer, false));
        }

        [TestMethod]
        public void Sort_ByClockAscending_UsesNumericOrder()
        {
            CollectionAssert.AreEqual(new[] { 3, 4, 1, 2 }, SortedIds(ComputerSortField.ClockGHz, true));
        }

        [TestMethod]
        public void Sort_ByClockDescending_UsesNumericOrder()
        {
            CollectionAssert.AreEqual(new[] { 2, 1, 4, 3 }, SortedIds(ComputerSortField.ClockGHz, false));
        }

        [TestMethod]
        public void Sort_ByReleaseDateAscending_UsesChronologicalOrder()
        {
            CollectionAssert.AreEqual(new[] { 4, 1, 3, 2 }, SortedIds(ComputerSortField.ReleaseDate, true));
        }

        [TestMethod]
        public void Sort_ByReleaseDateDescending_UsesChronologicalOrder()
        {
            CollectionAssert.AreEqual(new[] { 2, 3, 1, 4 }, SortedIds(ComputerSortField.ReleaseDate, false));
        }

        [TestMethod]
        public void Sort_ByPriceAscending_UsesDecimalValues()
        {
            CollectionAssert.AreEqual(new[] { 2, 3, 1, 4 }, SortedIds(ComputerSortField.PriceRub, true));
        }

        [TestMethod]
        public void Sort_ByPriceDescending_UsesDecimalValues()
        {
            CollectionAssert.AreEqual(new[] { 4, 1, 3, 2 }, SortedIds(ComputerSortField.PriceRub, false));
        }

        [TestMethod]
        public void Sort_ByRam_ReturnsOrderedIds()
        {
            CollectionAssert.AreEqual(new[] { 1, 2, 4, 3 }, SortedIds(ComputerSortField.RamGB, true));
        }

        [TestMethod]
        public void Sort_EqualKeys_AreOrderedById()
        {
            var data = new[]
            {
                TestData.Create(id: 5, manufacturer: "Dell"),
                TestData.Create(id: 2, manufacturer: "Dell")
            };

            var result = ComputerSortService.Sort(data, ComputerSortField.Manufacturer, true);

            CollectionAssert.AreEqual(new[] { 2, 5 }, result.Select(computer => computer.Id).ToArray());
        }

        [TestMethod]
        public void Sort_DoesNotModifySourceCollection()
        {
            var data = CreateSet();

            ComputerSortService.Sort(data, ComputerSortField.PriceRub, false);

            CollectionAssert.AreEqual(new[] { 1, 2, 3, 4 }, data.Select(computer => computer.Id).ToArray());
        }
    }

    [TestClass]
    public sealed class StatisticsServiceTest
    {
        private static List<Project.V12.Lib.Models.Computer> CreateSet() => new()
        {
            TestData.Create(id: 1, clockGHz: 2.0, ramGB: 8, storageGB: 256, priceRub: 1000m),
            TestData.Create(id: 2, clockGHz: 4.0, ramGB: 16, storageGB: 512, priceRub: 2000m),
            TestData.Create(id: 3, clockGHz: 6.0, ramGB: 32, storageGB: 1024, priceRub: 3000m)
        };

        [TestMethod]
        public void PriceStatistics_ReturnExpectedValues()
        {
            var data = CreateSet();

            Assert.AreEqual(3, StatisticsService.Count(data));
            Assert.AreEqual(6000m, StatisticsService.SumPrice(data));
            Assert.AreEqual(2000m, StatisticsService.AveragePrice(data));
            Assert.AreEqual(1000m, StatisticsService.MinPrice(data));
            Assert.AreEqual(3000m, StatisticsService.MaxPrice(data));
        }

        [TestMethod]
        public void HardwareStatistics_ReturnExpectedValues()
        {
            var data = CreateSet();

            Assert.AreEqual(4.0, StatisticsService.AverageClockGHz(data), 1e-9);
            Assert.AreEqual(2.0, StatisticsService.MinClockGHz(data), 1e-9);
            Assert.AreEqual(6.0, StatisticsService.MaxClockGHz(data), 1e-9);
            Assert.AreEqual(56.0 / 3.0, StatisticsService.AverageRamGB(data), 1e-9);
            Assert.AreEqual(1792.0 / 3.0, StatisticsService.AverageStorageGB(data), 1e-9);
        }

        [TestMethod]
        public void Statistics_SingleRecord_EqualItsValues()
        {
            var data = new[] { TestData.Create(priceRub: 12345.67m, clockGHz: 3.3) };

            Assert.AreEqual(12345.67m, StatisticsService.AveragePrice(data));
            Assert.AreEqual(12345.67m, StatisticsService.MinPrice(data));
            Assert.AreEqual(12345.67m, StatisticsService.MaxPrice(data));
            Assert.AreEqual(12345.67m, StatisticsService.SumPrice(data));
            Assert.AreEqual(3.3, StatisticsService.AverageClockGHz(data), 1e-9);
        }

        [TestMethod]
        public void EmptySet_CountIsZero_AndSumPriceIsZero()
        {
            var data = Array.Empty<Project.V12.Lib.Models.Computer>();

            Assert.AreEqual(0, StatisticsService.Count(data));
            Assert.AreEqual(0m, StatisticsService.SumPrice(data));
        }

        [TestMethod]
        public void EmptySet_AverageMinAndMax_ThrowInvalidOperationException()
        {
            var data = Array.Empty<Project.V12.Lib.Models.Computer>();

            Assert.ThrowsException<InvalidOperationException>(() => StatisticsService.AveragePrice(data));
            Assert.ThrowsException<InvalidOperationException>(() => StatisticsService.MinPrice(data));
            Assert.ThrowsException<InvalidOperationException>(() => StatisticsService.MaxPrice(data));
            Assert.ThrowsException<InvalidOperationException>(() => StatisticsService.AverageClockGHz(data));
            Assert.ThrowsException<InvalidOperationException>(() => StatisticsService.MinClockGHz(data));
            Assert.ThrowsException<InvalidOperationException>(() => StatisticsService.MaxClockGHz(data));
            Assert.ThrowsException<InvalidOperationException>(() => StatisticsService.AverageRamGB(data));
            Assert.ThrowsException<InvalidOperationException>(() => StatisticsService.AverageStorageGB(data));
        }
    }

    [TestClass]
    public sealed class ChartDataServiceTest
    {
        [TestMethod]
        public void CountByManufacturer_GroupsCaseInsensitive_AndSortsByCountDescending()
        {
            var data = new[]
            {
                TestData.Create(id: 1, manufacturer: "Dell"),
                TestData.Create(id: 2, manufacturer: "dell"),
                TestData.Create(id: 3, manufacturer: "HP"),
                TestData.Create(id: 4, manufacturer: "Lenovo"),
                TestData.Create(id: 5, manufacturer: "HP")
            };

            var points = ChartDataService.CountByManufacturer(data);

            Assert.AreEqual(3, points.Count);
            Assert.AreEqual(2, points[0].Value);
            Assert.AreEqual(5, points.Sum(point => point.Value));
            Assert.AreEqual("Dell", points[0].Label);
        }

        [TestMethod]
        public void AveragePriceByManufacturer_ComputesAverages()
        {
            var data = new[]
            {
                TestData.Create(id: 1, manufacturer: "Dell", priceRub: 40000m),
                TestData.Create(id: 2, manufacturer: "Dell", priceRub: 60000m),
                TestData.Create(id: 3, manufacturer: "HP", priceRub: 30000m)
            };

            var points = ChartDataService.AveragePriceByManufacturer(data);

            Assert.AreEqual(2, points.Count);
            Assert.AreEqual("Dell", points[0].Label);
            Assert.AreEqual(50000.0, points[0].Value, 1e-9);
            Assert.AreEqual("HP", points[1].Label);
            Assert.AreEqual(30000.0, points[1].Value, 1e-9);
        }

        [TestMethod]
        public void PriceHistogram_DistributesAllRecordsAcrossBuckets()
        {
            var data = new[]
            {
                TestData.Create(id: 1, priceRub: 10m),
                TestData.Create(id: 2, priceRub: 20m),
                TestData.Create(id: 3, priceRub: 30m),
                TestData.Create(id: 4, priceRub: 40m),
                TestData.Create(id: 5, priceRub: 50m)
            };

            var points = ChartDataService.PriceHistogram(data, 5);

            Assert.AreEqual(5, points.Count);
            foreach (var point in points)
                Assert.AreEqual(1.0, point.Value, 1e-9);
            Assert.IsTrue(points[0].Label.StartsWith("10", StringComparison.Ordinal));
        }

        [TestMethod]
        public void PriceHistogram_MaximumFallsIntoLastBucket()
        {
            var data = new[]
            {
                TestData.Create(id: 1, priceRub: 9m),
                TestData.Create(id: 2, priceRub: 10m),
                TestData.Create(id: 3, priceRub: 20m)
            };

            var points = ChartDataService.PriceHistogram(data, 2);

            Assert.AreEqual(2, points.Count);
            Assert.AreEqual(3.0, points.Sum(point => point.Value), 1e-9);
            Assert.AreEqual(2.0, points[0].Value, 1e-9);
            Assert.AreEqual(1.0, points[1].Value, 1e-9);
        }

        [TestMethod]
        public void PriceHistogram_EqualPrices_ReturnsSingleBucket()
        {
            var data = new[]
            {
                TestData.Create(id: 1, priceRub: 5000m),
                TestData.Create(id: 2, priceRub: 5000m)
            };

            var points = ChartDataService.PriceHistogram(data, 4);

            Assert.AreEqual(1, points.Count);
            Assert.AreEqual(2.0, points[0].Value, 1e-9);
        }

        [TestMethod]
        public void PriceHistogram_EmptySet_ReturnsEmptyList()
        {
            var points = ChartDataService.PriceHistogram(Array.Empty<Project.V12.Lib.Models.Computer>());

            Assert.AreEqual(0, points.Count);
        }

        [TestMethod]
        public void PriceHistogram_NonPositiveBucketCount_Throws()
        {
            var data = new[] { TestData.Create() };

            Assert.ThrowsException<ArgumentOutOfRangeException>(() => ChartDataService.PriceHistogram(data, 0));
        }
    }
}
