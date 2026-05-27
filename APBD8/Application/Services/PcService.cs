using APBD8.Application.DTOs;
using APBD8.Domain.Entities;
using APBD8.Infrastucture;
using Microsoft.EntityFrameworkCore;

namespace APBD8.Application.Services;

public class PcService : IPcService
{
    private readonly AppDbContext _context;

    public PcService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<PcListDto>> GetAllAsync()
    {
        return await _context.PCs
            .AsNoTracking()
            .Select(x => new PcListDto
            {
                Id = x.Id,
                Name = x.Name,
                Weight = x.Weight,
                Warranty = x.Warranty,
                CreatedAt = x.CreatedAt,
                Stock = x.Stock
            })
            .ToListAsync();
    }

    public async Task<PcDetailsDto?> GetByIdWithComponentsAsync(int id)
    {
        var pc = await _context.PCs
            .AsNoTracking()
            .Include(x => x.PcComponents)
                .ThenInclude(x => x.Component)
                    .ThenInclude(x => x.ComponentManufacturer)
            .Include(x => x.PcComponents)
                .ThenInclude(x => x.Component)
                    .ThenInclude(x => x.ComponentType)
            .FirstOrDefaultAsync(x => x.Id == id);

        if (pc == null)
            return null;

        return new PcDetailsDto
        {
            Id = pc.Id,
            Name = pc.Name,
            Weight = pc.Weight,
            Warranty = pc.Warranty,
            CreatedAt = pc.CreatedAt,
            Stock = pc.Stock,
            Components = pc.PcComponents.Select(x => new PcComponentDetailsDto
            {
                Amount = x.Amount,
                Component = new ComponentDto
                {
                    Code = x.Component.Code,
                    Name = x.Component.Name,
                    Description = x.Component.Description,
                    Manufacturer = new ComponentManufacturerDto
                    {
                        Id = x.Component.ComponentManufacturer.Id,
                        Abbreviation = x.Component.ComponentManufacturer.Abbreviation,
                        FullName = x.Component.ComponentManufacturer.FullName,
                        FoundationDate = x.Component.ComponentManufacturer.FoundationDate
                    },
                    Type = new ComponentTypeDto
                    {
                        Id = x.Component.ComponentType.Id,
                        Abbreviation = x.Component.ComponentType.Abbreviation,
                        Name = x.Component.ComponentType.Name
                    }
                }
            }).ToList()
        };
    }

    public async Task<PcListDto> CreateAsync(PcCreateUpdateDto dto)
    {
        var pc = new Pc
        {
            Name = dto.Name,
            Weight = dto.Weight,
            Warranty = dto.Warranty,
            CreatedAt = dto.CreatedAt,
            Stock = dto.Stock
        };

        _context.PCs.Add(pc);
        await _context.SaveChangesAsync();

        return new PcListDto
        {
            Id = pc.Id,
            Name = pc.Name,
            Weight = pc.Weight,
            Warranty = pc.Warranty,
            CreatedAt = pc.CreatedAt,
            Stock = pc.Stock
        };
    }

    public async Task<PcListDto?> UpdateAsync(int id, PcCreateUpdateDto dto)
    {
        var pc = await _context.PCs.FirstOrDefaultAsync(x => x.Id == id);
        if (pc == null)
            return null;

        pc.Name = dto.Name;
        pc.Weight = dto.Weight;
        pc.Warranty = dto.Warranty;
        pc.CreatedAt = dto.CreatedAt;
        pc.Stock = dto.Stock;

        await _context.SaveChangesAsync();

        return new PcListDto
        {
            Id = pc.Id,
            Name = pc.Name,
            Weight = pc.Weight,
            Warranty = pc.Warranty,
            CreatedAt = pc.CreatedAt,
            Stock = pc.Stock
        };
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var pc = await _context.PCs.FirstOrDefaultAsync(x => x.Id == id);
        if (pc == null)
            return false;

        _context.PCs.Remove(pc);
        await _context.SaveChangesAsync();
        return true;
    }
}