using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using TransFlow.Pricing.Permissions;
using Volo.Abp;
using Volo.Abp.Domain.Repositories;

namespace TransFlow.Pricing.Seasons;

[Authorize]
public class SeasonalFactorAppService : PricingAppService, ISeasonalFactorAppService
{
    private readonly IRepository<SeasonalFactor, Guid> _seasonalFactorRepository;

    public SeasonalFactorAppService(IRepository<SeasonalFactor, Guid> seasonalFactorRepository)
    {
        _seasonalFactorRepository = seasonalFactorRepository;
    }

    [Authorize(PricingPermissions.Seasons.Default)]
    public async Task<List<SeasonalFactorDto>> GetListAsync()
    {
        var items = await _seasonalFactorRepository.GetListAsync();
        return items
            .OrderByDescending(x => x.IsActive)
            .ThenBy(x => x.Code)
            .Select(MapToDto)
            .ToList();
    }

    public async Task<List<SeasonalFactorDto>> GetActiveListAsync()
    {
        var items = await _seasonalFactorRepository.GetListAsync(x => x.IsActive);
        return items
            .OrderBy(x => x.Code)
            .Select(MapToDto)
            .ToList();
    }

    [Authorize(PricingPermissions.Seasons.Create)]
    public async Task<SeasonalFactorDto> CreateAsync(CreateUpdateSeasonalFactorDto input)
    {
        var code = string.IsNullOrWhiteSpace(input.Code)
            ? $"season_{Guid.NewGuid().ToString("N")[..8]}"
            : input.Code.Trim();

        if (await _seasonalFactorRepository.AnyAsync(x => x.Code == code))
        {
            throw new BusinessException(PricingErrorCodes.SeasonalFactorCodeAlreadyExists);
        }

        var icon = string.IsNullOrWhiteSpace(input.Icon) ? "☀️" : input.Icon.Trim();
        var startTime = ParseOptionalTime(input.StartTime);
        var endTime = ParseOptionalTime(input.EndTime);

        var entity = new SeasonalFactor(
            GuidGenerator.Create(),
            code,
            input.Label,
            icon,
            input.Multiplier,
            startTime,
            endTime,
            input.IsActive);

        await _seasonalFactorRepository.InsertAsync(entity, autoSave: true);
        return MapToDto(entity);
    }

    [Authorize(PricingPermissions.Seasons.Edit)]
    public async Task<SeasonalFactorDto> UpdateAsync(Guid id, CreateUpdateSeasonalFactorDto input)
    {
        var entity = await _seasonalFactorRepository.FindAsync(id);
        if (entity == null)
        {
            throw new BusinessException(PricingErrorCodes.SeasonalFactorNotFound);
        }

        if (!string.IsNullOrWhiteSpace(input.Code) &&
            !string.Equals(entity.Code, input.Code.Trim(), StringComparison.OrdinalIgnoreCase))
        {
            var newCode = input.Code.Trim();
            if (await _seasonalFactorRepository.AnyAsync(x => x.Code == newCode && x.Id != id))
            {
                throw new BusinessException(PricingErrorCodes.SeasonalFactorCodeAlreadyExists);
            }

            entity.SetCode(newCode);
        }

        var icon = string.IsNullOrWhiteSpace(input.Icon) ? entity.Icon : input.Icon.Trim();
        var startTime = ParseOptionalTime(input.StartTime);
        var endTime = ParseOptionalTime(input.EndTime);

        entity.Update(
            input.Label,
            icon,
            input.Multiplier,
            startTime,
            endTime,
            input.IsActive);

        await _seasonalFactorRepository.UpdateAsync(entity, autoSave: true);
        return MapToDto(entity);
    }

    [Authorize(PricingPermissions.Seasons.Edit)]
    public async Task<SeasonalFactorDto> ToggleActiveAsync(Guid id)
    {
        var entity = await _seasonalFactorRepository.FindAsync(id);
        if (entity == null)
        {
            throw new BusinessException(PricingErrorCodes.SeasonalFactorNotFound);
        }

        entity.ToggleActive();
        await _seasonalFactorRepository.UpdateAsync(entity, autoSave: true);
        return MapToDto(entity);
    }

    [Authorize(PricingPermissions.Seasons.Delete)]
    public async Task DeleteAsync(Guid id)
    {
        var entity = await _seasonalFactorRepository.FindAsync(id);
        if (entity == null)
        {
            throw new BusinessException(PricingErrorCodes.SeasonalFactorNotFound);
        }

        await _seasonalFactorRepository.DeleteAsync(entity, autoSave: true);
    }

    private static TimeOnly? ParseOptionalTime(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return null;
        }

        if (TimeOnly.TryParseExact(value.Trim(), "HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsed) ||
            TimeOnly.TryParse(value.Trim(), CultureInfo.InvariantCulture, out parsed))
        {
            return parsed;
        }

        return null;
    }

    private static SeasonalFactorDto MapToDto(SeasonalFactor entity)
    {
        return new SeasonalFactorDto
        {
            Id = entity.Id,
            Code = entity.Code,
            Label = entity.Label,
            Icon = entity.Icon,
            Multiplier = entity.Multiplier,
            StartTime = entity.StartTime?.ToString("HH:mm", CultureInfo.InvariantCulture),
            EndTime = entity.EndTime?.ToString("HH:mm", CultureInfo.InvariantCulture),
            IsActive = entity.IsActive,
            CreationTime = entity.CreationTime,
            CreatorId = entity.CreatorId,
            LastModificationTime = entity.LastModificationTime,
            LastModifierId = entity.LastModifierId,
            IsDeleted = entity.IsDeleted,
            DeleterId = entity.DeleterId,
            DeletionTime = entity.DeletionTime,
        };
    }
}
