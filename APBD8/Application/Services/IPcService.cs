using APBD8.Application.DTOs;

namespace APBD8.Application.Services;

public interface IPcService
{
    Task<List<PcListDto>> GetAllAsync();
    Task<PcDetailsDto?> GetByIdWithComponentsAsync(int id);
    Task<PcListDto> CreateAsync(PcCreateUpdateDto dto);
    Task<PcListDto?> UpdateAsync(int id, PcCreateUpdateDto dto);
    Task<bool> DeleteAsync(int id);
}