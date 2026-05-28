using FurnitureShop.Server.Repositories;
using FurnitureShop.Shared.Models;
using Xunit;

namespace FurnitureShop.Tests
{
    public class FurnitureRepositoryTests
    {
        [Fact]
        public void Add_ShouldAddFurnitureToDatabase()
        {
            using var context = TestDbContextFactory.CreateInMemoryDbContext();
            var repository = new FurnitureRepository(context);
            var item = new Furniture
            {
                Name = "Диван Тестовый",
                Category = "Мягкая",
                Style = "Модерн",
                Price = 30000,
                InStock = 5
            };

            repository.Add(item);

            Assert.Single(context.Furnitures);
            Assert.Equal("Диван Тестовый", context.Furnitures.Single().Name);
        }

        [Fact]
        public void Delete_ShouldRemoveFurnitureFromDatabase()
        {
            using var context = TestDbContextFactory.CreateInMemoryDbContext();
            var repository = new FurnitureRepository(context);
            var item = new Furniture
            {
                Name = "Для удаления",
                Category = "Тест",
                Style = "Тест",
                Price = 1000,
                InStock = 1
            };
            repository.Add(item);

            Assert.Single(context.Furnitures);

            repository.Delete(item.Id);

            Assert.Empty(context.Furnitures);
        }

        [Fact]
        public void Search_ShouldFindFurnitureByName()
        {
            using var context = TestDbContextFactory.CreateInMemoryDbContext();
            var repository = new FurnitureRepository(context);
            repository.Add(new Furniture { Name = "Диван Комфорт", Category = "Мягкая", Style = "Модерн", Price = 45000, InStock = 10 });
            repository.Add(new Furniture { Name = "Стул Венский", Category = "Корпусная", Style = "Классика", Price = 5000, InStock = 25 });

            var results = repository.Search("Диван");

            Assert.Single(results);
            Assert.Equal("Диван Комфорт", results[0].Name);
        }

        [Fact]
        public void GetAll_ShouldReturnAllFurniture()
        {
            using var context = TestDbContextFactory.CreateInMemoryDbContext();
            var repository = new FurnitureRepository(context);
            repository.Add(new Furniture { Name = "Диван", Category = "Мягкая", Style = "Модерн", Price = 45000, InStock = 10 });
            repository.Add(new Furniture { Name = "Стул", Category = "Корпусная", Style = "Классика", Price = 5000, InStock = 25 });

            var all = repository.GetAll();

            Assert.Equal(2, all.Count);
        }
    }
}