using FurnitureShop.Server.Data;
using FurnitureShop.Shared.Models;

namespace FurnitureShop.Server.Repositories
{
    public class FurnitureRepository : IFurnitureRepository
    {
        private readonly AppDbContext _db;

        public FurnitureRepository(AppDbContext db)
        {
            _db = db;
        }

        public List<Furniture> GetAll()
        {
            return _db.Furnitures.ToList();
        }

        public Furniture? GetById(int id)
        {
            return _db.Furnitures.Find(id);
        }

        public void Add(Furniture furniture)
        {
            _db.Furnitures.Add(furniture);
            _db.SaveChanges();
        }

        public void Update(Furniture furniture)
        {
            _db.Furnitures.Update(furniture);
            _db.SaveChanges();
        }

        public void Delete(int id)
        {
            var furniture = _db.Furnitures.Find(id);
            if (furniture != null)
            {
                _db.Furnitures.Remove(furniture);
                _db.SaveChanges();
            }
        }

        public List<Furniture> Search(string searchTerm)
        {
            return _db.Furnitures
                .Where(f => f.Name.Contains(searchTerm) ||
                           f.Category.Contains(searchTerm) ||
                           f.Style.Contains(searchTerm))
                .ToList();
        }
    }
}