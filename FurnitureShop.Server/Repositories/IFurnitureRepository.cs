using FurnitureShop.Shared.Models;

namespace FurnitureShop.Server.Repositories
{
    public interface IFurnitureRepository
    {
        List<Furniture> GetAll();
        Furniture? GetById(int id);
        void Add(Furniture furniture);
        void Update(Furniture furniture);
        void Delete(int id);
        List<Furniture> Search(string searchTerm);
    }
}