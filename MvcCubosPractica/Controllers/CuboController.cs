using Microsoft.AspNetCore.Mvc;
using MvcCubosPractica.Models;
using MvcCubosPractica.Repositories;
using MvcCubosPractica.Dtos;
using Microsoft.AspNetCore.Hosting;
using System.IO;
using System;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace MvcCubosPractica.Controllers
{
    public class CuboController : Controller
    {
        private CubosRepository repository;
        private IWebHostEnvironment hostEnvironment;

        public CuboController(CubosRepository repository, IWebHostEnvironment hostEnvironment)
        {
            this.repository = repository;
            this.hostEnvironment = hostEnvironment;
        }

        public async Task<IActionResult> Index()
        {
            List<Cubo> cubos = await this.repository.GetCubosAsync();
            return View(cubos);
        }

        public async Task<IActionResult> Details(int id)
        {
            Cubo cubo = await this.repository.GetCuboAsync(id);
            return View(cubo);
        }

        public IActionResult Create()
        {
            return View(new CuboDTO());
        }

        [HttpPost]
        public async Task<IActionResult> Create(CuboDTO cuboDto)
        {
            Cubo cubo = new Cubo
            {
                IdCubo = cuboDto.IdCubo,
                Nombre = cuboDto.Nombre,
                Modelo = cuboDto.Modelo,
                Marca = cuboDto.Marca,
                Precio = cuboDto.Precio
            };

            if (cuboDto.ImagenFile != null && cuboDto.ImagenFile.Length > 0)
            {
                string uploadsFolder = Path.Combine(this.hostEnvironment.WebRootPath, "images");

                if (!Directory.Exists(uploadsFolder))
                {
                    Directory.CreateDirectory(uploadsFolder);
                }

                Guid guid = Guid.NewGuid();
                string extension = Path.GetExtension(cuboDto.ImagenFile.FileName);
                string fileName = guid.ToString() + extension;
                string path = Path.Combine(uploadsFolder, fileName);

                using (FileStream stream = new FileStream(path, FileMode.Create))
                {
                    await cuboDto.ImagenFile.CopyToAsync(stream);
                }

                cubo.Imagen = fileName;
            }

            await this.repository.InsertCuboAsync(cubo);
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Edit(int id)
        {
            Cubo cubo = await this.repository.GetCuboAsync(id);

            CuboDTO cuboDto = new CuboDTO
            {
                IdCubo = cubo.IdCubo,
                Nombre = cubo.Nombre,
                Modelo = cubo.Modelo,
                Marca = cubo.Marca,
                Imagen = cubo.Imagen,
                Precio = cubo.Precio
            };

            return View(cuboDto);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(CuboDTO cuboDto)
        {
            Cubo cubo = await this.repository.GetCuboAsync(cuboDto.IdCubo);

            cubo.Nombre = cuboDto.Nombre;
            cubo.Modelo = cuboDto.Modelo;
            cubo.Marca = cuboDto.Marca;
            cubo.Precio = cuboDto.Precio;

            if (cuboDto.ImagenFile != null && cuboDto.ImagenFile.Length > 0)
            {
                string uploadsFolder = Path.Combine(this.hostEnvironment.WebRootPath, "images");

                if (!Directory.Exists(uploadsFolder))
                {
                    Directory.CreateDirectory(uploadsFolder);
                }

                Guid guid = Guid.NewGuid();
                string extension = Path.GetExtension(cuboDto.ImagenFile.FileName);
                string fileName = guid.ToString() + extension;
                string path = Path.Combine(uploadsFolder, fileName);

                using (FileStream stream = new FileStream(path, FileMode.Create))
                {
                    await cuboDto.ImagenFile.CopyToAsync(stream);
                }

                cubo.Imagen = fileName;
            }

            await this.repository.UpdateCuboAsync(cubo);

            return RedirectToAction("Index");
        }
    }
}