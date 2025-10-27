// Services/IProductoService.cs
using ProductosApi.Models;

namespace ProductosApi.Services
{
    public interface IProductoService
    {
        IEnumerable<Producto> GetAll();
        Producto? GetById(int id);
        Producto Create(Producto producto);
        bool Update(int id, Producto producto);
        bool Delete(int id);
        IEnumerable<Producto> Filter(string? categoria, decimal? preciomin);
    }
}