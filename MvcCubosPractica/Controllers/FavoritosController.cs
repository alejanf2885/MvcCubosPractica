using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using MvcCubosPractica.Models;
using MvcCubosPractica.Repositories;
using System.Threading.Tasks;

namespace MvcCubosPractica.Controllers
{
    public class FavoritosController : Controller
    {
        private IMemoryCache _memoryCache;
        private CubosRepository cubosRepository;

        public FavoritosController(IMemoryCache memoryCache, CubosRepository cubosRepository)
        {
            this._memoryCache = memoryCache;
            this.cubosRepository = cubosRepository;
        }
        public IActionResult Index()
        {
            List<Cubo> cubos = this._memoryCache.Get<List<Cubo>>("FAVORITOS");
            return View(cubos);
        }

        public async Task<IActionResult> AddFavorito(int idcubo)
        {
            Cubo cubo = await this.cubosRepository.GetCuboAsync(idcubo);
            List<Cubo> cubos = this._memoryCache.Get<List<Cubo>>("FAVORITOS");

            if (cubos == null)
            {
                cubos = new List<Cubo>();
            }

            if (!(cubos.Any(z => z.IdCubo == idcubo)))
            {
                cubos.Add(cubo);
                this._memoryCache.Set("FAVORITOS", cubos);
            }

            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Delete(int idcubo)
        {
            List<Cubo> cubos = this._memoryCache.Get<List<Cubo>>("FAVORITOS");

            if (cubos != null)
            {
                Cubo cuboEliminar = cubos.FirstOrDefault(z => z.IdCubo == idcubo);

                if (cuboEliminar != null)
                {
                    cubos.Remove(cuboEliminar);
                    this._memoryCache.Set("FAVORITOS", cubos);
                }
            }

            return RedirectToAction("Index");
        }
       
    }
}
