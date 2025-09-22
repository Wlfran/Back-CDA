using AutoMapper;
using Microsoft.EntityFrameworkCore;
using ReparacionVehiculos.Models;
using ReparacionVehiculos.Models.DTOs.Request;
using ReparacionVehiculos.Services.Interfaces;

namespace ReparacionVehiculos.Services.Implementations
{
    public class FotosServicioService : IFotosServicioService
    {
        private readonly PruebaTecnicaContext _context;
        private readonly IMapper _mapper;

        public FotosServicioService(PruebaTecnicaContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<IEnumerable<FotosServicioDTO>> GetAllAsync()
        {
            var fotos = await _context.FotosServicios.ToListAsync();

            return fotos.Select(f => new FotosServicioDTO
            {
                Id = f.Id,
                ServicioId = f.ServicioId.GetValueOrDefault(),
                Url = f.Url != null && f.Url.Contains("Uploads")
                    ? "/Uploads/FotosServicios/" + Path.GetFileName(f.Url)
                    : f.Url ?? string.Empty,
                FechaSubida = f.FechaSubida.GetValueOrDefault()
            }).ToList();
        }

        public async Task<FotosServicioDTO?> GetByIdAsync(int id)
        {
            var foto = await _context.FotosServicios.FindAsync(id);
            if (foto == null) return null;

            return new FotosServicioDTO
            {
                Id = foto.Id,
                ServicioId = foto.ServicioId.GetValueOrDefault(),
                Url = foto.Url != null && foto.Url.Contains("Uploads")
                    ? "/Uploads/FotosServicios/" + Path.GetFileName(foto.Url)
                    : foto.Url ?? string.Empty,
                FechaSubida = foto.FechaSubida.GetValueOrDefault()
            };
        }

        public async Task<IEnumerable<FotosServicioDTO>> GetByServicioIdAsync(int servicioId)
        {
            var fotos = await _context.FotosServicios
                .Where(f => f.ServicioId == servicioId)
                .ToListAsync();

            return fotos.Select(f => new FotosServicioDTO
            {
                Id = f.Id,
                ServicioId = f.ServicioId.GetValueOrDefault(),
                Url = f.Url != null && f.Url.Contains("Uploads")
                    ? "/Uploads/FotosServicios/" + Path.GetFileName(f.Url)
                    : f.Url ?? string.Empty,
                FechaSubida = f.FechaSubida.GetValueOrDefault()
            }).ToList();
        }


        public async Task<FotosServicioDTO> AddAsync(FotosServicioDTO dto)
        {
            var entity = _mapper.Map<FotosServicio>(dto);
            _context.FotosServicios.Add(entity);
            await _context.SaveChangesAsync();

            return new FotosServicioDTO
            {
                Id = entity.Id,
                ServicioId = entity.ServicioId.GetValueOrDefault(),
                Url = entity.Url != null && entity.Url.Contains("Uploads")
                    ? "/Uploads/FotosServicios/" + Path.GetFileName(entity.Url)
                    : entity.Url ?? string.Empty,
                FechaSubida = entity.FechaSubida.GetValueOrDefault()
            };
        }

        public async Task<FotosServicioDTO?> UpdateAsync(int id, FotosServicioDTO dto)
        {
            var entity = await _context.FotosServicios.FindAsync(id);
            if (entity == null) return null;

            _mapper.Map(dto, entity);
            _context.FotosServicios.Update(entity);
            await _context.SaveChangesAsync();

            return new FotosServicioDTO
            {
                Id = entity.Id,
                ServicioId = entity.ServicioId.GetValueOrDefault(),
                Url = entity.Url != null && entity.Url.Contains("Uploads")
                    ? "/Uploads/FotosServicios/" + Path.GetFileName(entity.Url)
                    : entity.Url ?? string.Empty,
                FechaSubida = entity.FechaSubida.GetValueOrDefault()
            };
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var entity = await _context.FotosServicios.FindAsync(id);
            if (entity == null) return false;

            _context.FotosServicios.Remove(entity);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
