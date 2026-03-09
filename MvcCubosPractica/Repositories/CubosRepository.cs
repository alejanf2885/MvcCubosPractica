using Microsoft.EntityFrameworkCore;
using MvcCubosPractica.Data;
using MvcCubosPractica.Models;

namespace MvcCubosPractica.Repositories
{
    public class CubosRepository
    {
        private Context context;

        public CubosRepository(Context context)
        {
            this.context = context;
        }

        public async Task<List<Cubo>> GetCubosAsync()
        {
            return await this.context.Cubos.ToListAsync();
        }

        public async Task<Cubo> GetCuboAsync(int id)
        {
            Cubo cubo = await
                this.context.Cubos.FirstOrDefaultAsync(z => z.IdCubo == id);
            return cubo;
        }

        public async Task InsertCuboAsync(Cubo cubo)
        {
            this.context.Cubos.Add(cubo);
            await this.context.SaveChangesAsync();
        }

        public async Task UpdateCuboAsync(Cubo cubo)
        {
            this.context.Cubos.Update(cubo);
            await this.context.SaveChangesAsync();
        }

        public int GetMaxIdCompra()
        {
            int maxIdCompra = this.context.Compras.Max(z => z.IdCompra);
            return maxIdCompra;
        }

        public async Task InsertCompraAsync(Compra compra)
        {
            this.context.Compras.Add(compra);

            // 2. Guardamos en la base de datos
            await this.context.SaveChangesAsync();

            // 3. ¡ESTA ES LA CLAVE! 
            // Desacoplamos (Detach) la entidad del contexto. 
            // Así, en la siguiente vuelta del bucle del controlador, 
            // EF no recordará que ya insertó ese ID y no te dará el error de "already being tracked".
            this.context.Entry(compra).State = Microsoft.EntityFrameworkCore.EntityState.Detached;
        }
    }

}
