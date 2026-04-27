namespace DefaultNamespace;

public class Test
{
using System.IO;
using System.Linq;
using Store.Model;
using Xunit;

namespace Store.Tests
{
    public class ProductContextTests
    {
        private readonly string _dbPath;
        private readonly ProductContext _db;

        public ProductContextTests()
        {
            _dbPath = Path.Combine(Path.GetTempPath(), $"store_test_{System.Guid.NewGuid():N}.db");
            var connectionString = $"Data Source={_dbPath};";
            _db = new ProductContext(connectionString);

            // Наполняем тестовыми данными
            _db.AddProduct(new Product("r52ff", "мандарин", "Дерево", 134, 45, false));
            _db.AddProduct(new Product("k11aa", "апельсин", "Дерево", 120, 10, false));
            _db.AddProduct(new Product("m22bb", "яблоко", "Сад", 120, 45, false));
        }

        [Fact]
        public void GetAll_ReturnsAllProducts()
        {
            var list = _db.GetAll().ToList();

            Assert.Equal(3, list.Count);
        }

        [Fact]
        public void GetByName_ReturnsProductByName()
        {
            var list = _db.GetByName("апельсин").ToList();

            Assert.Single(list);
            Assert.Equal("апельсин", list[0].Name);
        }

        [Fact]
        public void GetByPrice_ReturnsProductsByPrice()
        {
            var list = _db.GetByPrice(120).ToList();

            Assert.Equal(2, list.Count);
            Assert.All(list, p => Assert.Equal(120, p.Price));
        }

        [Fact]
        public void GetByStock_ReturnsProductsByStock()
        {
            var list = _db.GetByStock(45).ToList();

            Assert.Equal(2, list.Count);
            Assert.All(list, p => Assert.Equal(45, p.Stock));
        }
    }
}
}