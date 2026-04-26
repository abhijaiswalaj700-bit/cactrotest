using cactro_api.Data;
using cactro_api.DTOs;
using cactro_api.Entities;
using cactro_api.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace cactro_api.Services.Services
{
    public class ReleaseService : IReleaseService
    {
        private readonly CactroDbContext _dbcontext;

        static readonly string[] Steps =
        [
            "All relevant GitHub PRs merged",
            "CHANGELOG.md updated",
            "All tests passing",
            "Release created on GitHub",
            "Deployed to demo",
            "Tested thoroughly in demo",
            "Deployed to production",
            "Stakeholders notified"
        ];

        public ReleaseService(CactroDbContext dbcontext)
        {
            _dbcontext = dbcontext;
        }

        public async Task<List<ReleaseDto>> GetAllAsync()
        {
            var releases = await _dbcontext.Releases.Include(r => r.Steps).ToListAsync();
            return releases.Select(MapToDto).ToList();
        }

        public async Task<ReleaseDto?> GetByIdAsync(int id)
        {
            var release = await _dbcontext.Releases.Include(r => r.Steps)
                                            .FirstOrDefaultAsync(r => r.Id == id);
            return release == null ? null : MapToDto(release);
        }

        public async Task<ReleaseDto> CreateAsync(CreateReleaseDto dto)
        {
            var release = new Release
            {
                Name = dto.Name,
                Date = DateTime.SpecifyKind(dto.Date, DateTimeKind.Utc),
                AdditionalInfo = dto.AdditionalInfo,
                Steps = Steps.Select((s, i) => new ReleaseStep
                {
                    StepIndex = i,
                    IsCompleted = false
                }).ToList()
            };

            _dbcontext.Releases.Add(release);
            await _dbcontext.SaveChangesAsync();
            return MapToDto(release);
        }

        public async Task<ReleaseDto?> UpdateAsync(int id, UpdateReleaseDto dto)
        {
            var release = await _dbcontext.Releases.Include(r => r.Steps)
                                            .FirstOrDefaultAsync(r => r.Id == id);
            if (release == null) return null;

            release.Name = dto.Name;
            release.Date = DateTime.SpecifyKind(dto.Date, DateTimeKind.Utc);
            release.AdditionalInfo = dto.AdditionalInfo;

            foreach (var stepDto in dto.Steps)
            {
                var step = release.Steps.FirstOrDefault(s => s.StepIndex == stepDto.StepIndex);
                if (step != null) step.IsCompleted = stepDto.IsCompleted;
            }

            await _dbcontext.SaveChangesAsync();
            return MapToDto(release);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var release = await _dbcontext.Releases.FindAsync(id);
            if (release == null) return false;

            _dbcontext.Releases.Remove(release);
            await _dbcontext.SaveChangesAsync();
            return true;
        }

        private static ReleaseDto MapToDto(Release r) => new()
        {
            Id = r.Id,
            Name = r.Name,
            Date = r.Date,
            AdditionalInfo = r.AdditionalInfo,
            Status = r.Steps.All(s => s.IsCompleted) ? "done"
                   : r.Steps.Any(s => s.IsCompleted) ? "ongoing"
                   : "planned",
            Steps = r.Steps.OrderBy(s => s.StepIndex).Select(s => new StepDto
            {
                StepIndex = s.StepIndex,
                StepName = Steps[s.StepIndex],
                IsCompleted = s.IsCompleted
            }).ToList()
        };
    }
}
