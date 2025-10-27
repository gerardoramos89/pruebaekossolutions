// Services/ProductoService.cs
using ProductosApi.Models;

namespace ProductosApi.Services
{
    public class ProductoService : IProductoService
    {
        private static List<Producto> _productos = new()
        {
            new() { Id = 1, Nombre = "Laptop", Precio = 1200, Categoria = "Electrónica", Stock = 10 }
        };
        private static int _nextId = 2;

        public IEnumerable<Producto> GetAll() => _productos;

        public Producto? GetById(int id) => _productos.FirstOrDefault(p => p.Id == id);

        public Producto Create(Producto p)
        {
            p.Id = _nextId++;
            _productos.Add(p);
            return p;
        }

        public bool Update(int id, Producto p)
        {
            var existente = GetById(id);
            if (existente == null) return false;
            p.Id = id;
            _productos.RemoveAll(x => x.Id == id);
            _productos.Add(p);
            return true;
        }

        public bool Delete(int id) => _productos.RemoveAll(p => p.Id == id) > 0;

        public IEnumerable<Producto> Filter(string? categoria, decimal? preciomin)
        {
            var query = _productos.AsQueryable();
            if (!string.IsNullOrEmpty(categoria))
                query = query.Where(p => p.Categoria == categoria);
            if (preciomin.HasValue)
                query = query.Where(p => p.Precio >= preciomin.Value);
            return query.ToList();
        }
    }
}