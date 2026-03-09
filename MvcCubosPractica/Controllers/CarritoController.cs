using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MvcCubosCarrito.Extensions;
using MvcCubosPractica.Dtos;
using MvcCubosPractica.Models;
using MvcCubosPractica.Repositories;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MvcCubosPractica.Controllers
{
    public class CarritoController : Controller
    {
        private IHttpContextAccessor httpContextAccessor;
        private CubosRepository cubosRepository;

        public CarritoController(IHttpContextAccessor httpContextAccessor, CubosRepository cubosRepository)
        {
            this.httpContextAccessor = httpContextAccessor;
            this.cubosRepository = cubosRepository;
        }

        public async Task<IActionResult> Index()
        {
            List<CuboCarrito> carrito = this.httpContextAccessor.HttpContext.Session.GetObject<List<CuboCarrito>>("CARRITO");
            List<CuboCarritoDto> carritoDto = new List<CuboCarritoDto>();

            // Si el carrito NO es nulo (es decir, el usuario ya ha añadido algo previamente a la sesión).
            // Esto evita que el foreach intente recorrer una lista vacía y lance una excepción (error 500).
            if (carrito != null)
            {
                foreach (CuboCarrito cuboCarrito in carrito)
                {
                    Cubo cubo = await this.cubosRepository.GetCuboAsync(cuboCarrito.IdCubo);
                    carritoDto.Add(new CuboCarritoDto { cubo = cubo, cantidad = cuboCarrito.Cantidad });
                }
            }

            return View(carritoDto);
        }

        public async Task<IActionResult> Add(int id)
        {
            List<CuboCarrito> carrito = this.httpContextAccessor.HttpContext.Session.GetObject<List<CuboCarrito>>("CARRITO");

            // Si es la primera vez que el usuario añade un producto, la sesión devolverá null.
            // Si es así, inicializamos una lista nueva en blanco para poder empezar a meterle productos.
            if (carrito == null)
            {
                carrito = new List<CuboCarrito>();
            }

            CuboCarrito cuboCarrito = carrito.FirstOrDefault(z => z.IdCubo == id);

            // Si cuboCarrito es null, significa que ese ID específico NO está en el carrito actual.
            // Por lo tanto, lo añadimos como un producto nuevo con cantidad 1.
            if (cuboCarrito == null)
            {
                carrito.Add(new CuboCarrito { IdCubo = id, Cantidad = 1 });
            }
            // Si cuboCarrito NO es null, significa que el usuario ya tenía ese cubo en el carrito.
            // En vez de añadirlo otra vez (duplicar la fila), simplemente le sumamos 1 a su cantidad.
            else
            {
                cuboCarrito.Cantidad++;
            }

            this.httpContextAccessor.HttpContext.Session.SetObject("CARRITO", carrito);
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Remove(int id)
        {
            List<CuboCarrito> carrito = this.httpContextAccessor.HttpContext.Session.GetObject<List<CuboCarrito>>("CARRITO");

            // Verificamos que el carrito exista. Si no hay carrito, no hay nada que borrar.
            if (carrito != null)
            {
                CuboCarrito cuboCarrito = carrito.FirstOrDefault(z => z.IdCubo == id);

                // Comprobamos que el producto que nos han pedido borrar realmente esté dentro de la lista.
                // Si existe, lo eliminamos completamente de la colección y actualizamos la sesión.
                if (cuboCarrito != null)
                {
                    carrito.Remove(cuboCarrito);
                    this.httpContextAccessor.HttpContext.Session.SetObject("CARRITO", carrito);
                }
            }
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> RemoveOne(int id)
        {
            List<CuboCarrito> carrito = this.httpContextAccessor.HttpContext.Session.GetObject<List<CuboCarrito>>("CARRITO");

            // Al igual que antes, nos aseguramos de que haya un carrito del que poder restar.
            if (carrito != null)
            {
                CuboCarrito cuboCarrito = carrito.FirstOrDefault(z => z.IdCubo == id);

                // Si el producto a restar existe en el carrito...
                if (cuboCarrito != null)
                {
                    // Le restamos 1 a la cantidad de golpe
                    cuboCarrito.Cantidad--;

                    // Comprobamos si, tras restar 1, la cantidad ha llegado a 0 (o menos, por seguridad).
                    // Si es así, significa que ya no quedan unidades, por lo que borramos el producto de la lista.
                    if (cuboCarrito.Cantidad <= 0)
                    {
                        carrito.Remove(cuboCarrito);
                    }

                    // Guardamos los cambios en la sesión, tanto si se restó como si se eliminó del todo.
                    this.httpContextAccessor.HttpContext.Session.SetObject("CARRITO", carrito);
                }
            }
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Comprar()
        {
            List<CuboCarrito> carrito = this.httpContextAccessor.HttpContext.Session.GetObject<List<CuboCarrito>>("CARRITO");

            if (carrito != null && carrito.Count > 0)
            {

                //Sacar el idCompra máximo de la base de datos y sumarle 1 para crear el nuevo idCompra.
                int idCompraMax = this.cubosRepository.GetMaxIdCompra();

                foreach(CuboCarrito cuboCarrito in carrito)
                {
                    Compra compra = new Compra
                    {
                        IdCompra = idCompraMax + 1,
                        IdCubo = cuboCarrito.IdCubo,
                        Cantidad = cuboCarrito.Cantidad,
                        Precio = (await this.cubosRepository.GetCuboAsync(cuboCarrito.IdCubo)).Precio,
                        FechaPedido = DateTime.UtcNow
                    };
                    // Insertar la compra en la base de datos.
                   await this.cubosRepository.InsertCompraAsync(compra);
                }

                // Luego, vaciamos el carrito.
                this.httpContextAccessor.HttpContext.Session.Remove("CARRITO");
            }

            return RedirectToAction("Index");
        }
    }
}