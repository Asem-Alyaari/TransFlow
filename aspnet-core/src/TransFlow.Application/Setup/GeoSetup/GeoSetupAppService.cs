using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using TransFlow.Permissions;
using TransFlow.Setup.Currencies;
using TransFlow.Setup.GeoSetup;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;

namespace TransFlow.Setup.GeoSetup;

[Authorize(TransFlowPermissions.Setup.CountriesAndCities.Default)]
public class GeoSetupAppService : ApplicationService, IGeoSetupAppService
{
    private readonly GeoSetupManager _geoSetupManager;
    private readonly IRepository<Country, Guid> _countryRepo;
    private readonly IRepository<City, Guid> _cityRepo;
    private readonly IRepository<Currency, Guid> _currencyRepo;

    public GeoSetupAppService(
        GeoSetupManager geoSetupManager,
        IRepository<Country, Guid> countryRepo,
        IRepository<City, Guid> cityRepo,
        IRepository<Currency, Guid> currencyRepo)
    {
        _geoSetupManager = geoSetupManager;
        _countryRepo = countryRepo;
        _cityRepo = cityRepo;
        _currencyRepo = currencyRepo;
    }

    // Countries

    public async Task<PagedResultDto<CountryDto>> GetCountriesAsync(PagedAndSortedResultRequestDto input)
    {
        var queryable = await _countryRepo.GetQueryableAsync();

        var totalCount = await AsyncExecuter.CountAsync(queryable);

        queryable = queryable
            .OrderBy(x => x.Name)
            .Skip(input.SkipCount)
            .Take(input.MaxResultCount);

        var items = await AsyncExecuter.ToListAsync(queryable);
        var currencyIds = items.Where(x => x.CurrencyId.HasValue).Select(x => x.CurrencyId.Value).Distinct().ToList();
        var currencies = currencyIds.Any() ? await _currencyRepo.GetListAsync(x => currencyIds.Contains(x.Id)) : new List<Currency>();
        var currencyDict = currencies.ToDictionary(x => x.Id, x => x.Name);

        return new PagedResultDto<CountryDto>
        {
            TotalCount = totalCount,
            Items = items.Select(x => new CountryDto
            {
                Id = x.Id,
                Name = x.Name,
                ForeignName = x.ForeignName,
                StandardCode = x.StandardCode,
                Code = x.Code,
                PhoneCode = x.PhoneCode,
                CurrencyId = x.CurrencyId,
                CurrencyName = x.CurrencyId.HasValue && currencyDict.TryGetValue(x.CurrencyId.Value, out var currencyName) ? currencyName : null,
                Nationality = x.Nationality,
                ForeignNationality = x.ForeignNationality,
                IsActive = x.IsActive
            }).ToList()
        };
    }

    [Authorize(TransFlowPermissions.Setup.CountriesAndCities.Manage)]
    public async Task SaveCountriesBatchAsync(List<UpsertCountryDto> items)
    {
        foreach (var item in items)
        {
            if (item.Id.HasValue)
            {
                var country = await _countryRepo.GetAsync(item.Id.Value);
                await _geoSetupManager.UpdateCountryAsync(
                    country,
                    item.Name,
                    item.ForeignName,
                    item.StandardCode,
                    item.Code,
                    item.PhoneCode,
                    item.CurrencyId,
                    item.Nationality,
                    item.ForeignNationality);
                await _countryRepo.UpdateAsync(country);
            }
            else
            {
                var country = await _geoSetupManager.CreateCountryAsync(
                    item.Name,
                    item.ForeignName,
                    item.StandardCode,
                    item.Code,
                    item.PhoneCode,
                    item.CurrencyId,
                    item.Nationality,
                    item.ForeignNationality,
                    item.IsActive);
                await _countryRepo.InsertAsync(country);
            }
        }
    }

    [Authorize(TransFlowPermissions.Setup.CountriesAndCities.Delete)]
    public async Task DeleteCountryAsync(Guid id)
    {
        var country = await _countryRepo.GetAsync(id);
        await _geoSetupManager.EnsureCanDeleteCountryAsync(country);
        await _countryRepo.DeleteAsync(id);
    }

    public Task<List<CountryCatalogDto>> GetStandardCountriesCatalogAsync()
    {
        var catalog = new List<CountryCatalogDto>
        {
            new() { Name = "اليمن", ForeignName = "Yemen", StandardCode = "YEM", Code = "YE", PhoneCode = "967", Nationality = "يمني", ForeignNationality = "Yemeni" },
            new() { Name = "المملكة العربية السعودية", ForeignName = "Saudi Arabia", StandardCode = "SAU", Code = "SA", PhoneCode = "966", Nationality = "سعودي", ForeignNationality = "Saudi" },
            new() { Name = "مصر", ForeignName = "Egypt", StandardCode = "EGY", Code = "EG", PhoneCode = "20", Nationality = "مصري", ForeignNationality = "Egyptian" },
            new() { Name = "الإمارات العربية المتحدة", ForeignName = "United Arab Emirates", StandardCode = "ARE", Code = "AE", PhoneCode = "971", Nationality = "إماراتي", ForeignNationality = "Emirati" },
            new() { Name = "الكويت", ForeignName = "Kuwait", StandardCode = "KWT", Code = "KW", PhoneCode = "965", Nationality = "كويتي", ForeignNationality = "Kuwaiti" },
            new() { Name = "قطر", ForeignName = "Qatar", StandardCode = "QAT", Code = "QA", PhoneCode = "974", Nationality = "قطري", ForeignNationality = "Qatari" },
            new() { Name = "البحرين", ForeignName = "Bahrain", StandardCode = "BHR", Code = "BH", PhoneCode = "973", Nationality = "بحريني", ForeignNationality = "Bahraini" },
            new() { Name = "عمان", ForeignName = "Oman", StandardCode = "OMN", Code = "OM", PhoneCode = "968", Nationality = "عماني", ForeignNationality = "Omani" },
            new() { Name = "الأردن", ForeignName = "Jordan", StandardCode = "JOR", Code = "JO", PhoneCode = "962", Nationality = "أردني", ForeignNationality = "Jordanian" },
            new() { Name = "الجزائر", ForeignName = "Algeria", StandardCode = "DZA", Code = "DZ", PhoneCode = "213", Nationality = "جزائري", ForeignNationality = "Algerian" },
            new() { Name = "المغرب", ForeignName = "Morocco", StandardCode = "MAR", Code = "MA", PhoneCode = "212", Nationality = "مغربي", ForeignNationality = "Moroccan" },
            new() { Name = "تونس", ForeignName = "Tunisia", StandardCode = "TUN", Code = "TN", PhoneCode = "216", Nationality = "تونسي", ForeignNationality = "Tunisian" },
            new() { Name = "السودان", ForeignName = "Sudan", StandardCode = "SDN", Code = "SD", PhoneCode = "249", Nationality = "سوداني", ForeignNationality = "Sudanese" },
            new() { Name = "الصومال", ForeignName = "Somalia", StandardCode = "SOM", Code = "SO", PhoneCode = "252", Nationality = "صومالي", ForeignNationality = "Somali" },
            new() { Name = "جيبوتي", ForeignName = "Djibouti", StandardCode = "DJI", Code = "DJ", PhoneCode = "253", Nationality = "جيبوتي", ForeignNationality = "Djiboutian" },
            new() { Name = "ليبيا", ForeignName = "Libya", StandardCode = "LBY", Code = "LY", PhoneCode = "218", Nationality = "ليبي", ForeignNationality = "Libyan" },
            new() { Name = "موريتانيا", ForeignName = "Mauritania", StandardCode = "MRT", Code = "MR", PhoneCode = "222", Nationality = "موريتاني", ForeignNationality = "Mauritanian" },
        };

        return Task.FromResult(catalog);
    }

    public async Task<ListResultDto<CountryLookupDto>> GetCountriesLookupAsync()
    {
        var queryable = await _countryRepo.GetQueryableAsync();
        var items = await AsyncExecuter.ToListAsync(queryable.Where(x => x.IsActive));

        return new ListResultDto<CountryLookupDto>
        {
            Items = items.Select(x => new CountryLookupDto
            {
                Id = x.Id,
                Name = x.Name,
                Code = x.Code
            }).ToList()
        };
    }

    // Cities

    public async Task<PagedResultDto<CityDto>> GetCitiesAsync(GetCitiesInput input)
    {
        var queryable = await _cityRepo.GetQueryableAsync();

        queryable = queryable
            .WhereIf(input.CountryId.HasValue, x => x.CountryId == input.CountryId.Value)
            .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), x => x.Name.Contains(input.Filter) || (x.ForeignName != null && x.ForeignName.Contains(input.Filter!)));

        var totalCount = await AsyncExecuter.CountAsync(queryable);

        queryable = queryable
            .OrderBy(x => x.Name)
            .Skip(input.SkipCount)
            .Take(input.MaxResultCount);

        var items = await AsyncExecuter.ToListAsync(queryable);
        var countryIds = items.Select(x => x.CountryId).Distinct().ToList();
        var countries = await _countryRepo.GetListAsync(x => countryIds.Contains(x.Id));
        var countryDict = countries.ToDictionary(x => x.Id, x => x.Name);

        return new PagedResultDto<CityDto>
        {
            TotalCount = totalCount,
            Items = items.Select(x => new CityDto
            {
                Id = x.Id,
                CountryId = x.CountryId,
                CountryName = countryDict.TryGetValue(x.CountryId, out var countryName) ? countryName : string.Empty,
                Name = x.Name,
                ForeignName = x.ForeignName,
                StandardCode = x.StandardCode,
                Code = x.Code,
                PhoneAreaCode = x.PhoneAreaCode,
                Latitude = x.Latitude,
                Longitude = x.Longitude,
                IsActive = x.IsActive
            }).ToList()
        };
    }

    [Authorize(TransFlowPermissions.Setup.CountriesAndCities.Manage)]
    public async Task SaveCitiesBatchAsync(List<UpsertCityDto> items)
    {
        foreach (var item in items)
        {
            if (item.Id.HasValue)
            {
                var city = await _cityRepo.GetAsync(item.Id.Value);
                await _geoSetupManager.UpdateCityAsync(
                    city,
                    item.Name,
                    item.ForeignName,
                    item.StandardCode,
                    item.Code,
                    item.PhoneAreaCode,
                    item.Latitude,
                    item.Longitude);
                await _cityRepo.UpdateAsync(city);
            }
            else
            {
                var city = await _geoSetupManager.CreateCityAsync(
                    item.CountryId,
                    item.Name,
                    item.ForeignName,
                    item.StandardCode,
                    item.Code,
                    item.PhoneAreaCode,
                    item.Latitude,
                    item.Longitude,
                    item.IsActive);
                await _cityRepo.InsertAsync(city);
            }
        }
    }

    [Authorize(TransFlowPermissions.Setup.CountriesAndCities.Delete)]
    public async Task DeleteCityAsync(Guid id)
    {
        await _cityRepo.DeleteAsync(id);
    }

    public Task<List<CityCatalogDto>> GetStandardCitiesCatalogAsync(string? countryStandardCode)
    {
        List<CityCatalogDto> catalog;

        if (countryStandardCode == "YEM")
        {
            catalog = new List<CityCatalogDto>
            {
                new() { Name = "صنعاء", ForeignName = "Sana'a", Code = "SAH", PhoneAreaCode = "01", Latitude = 15.3694m, Longitude = 44.1910m },
                new() { Name = "عدن", ForeignName = "Aden", Code = "ADE", PhoneAreaCode = "02", Latitude = 12.7794m, Longitude = 45.0367m },
                new() { Name = "تعز", ForeignName = "Taiz", Code = "TAI", PhoneAreaCode = "04", Latitude = 13.5795m, Longitude = 44.0279m },
                new() { Name = "الحديدة", ForeignName = "Al Hudaydah", Code = "HOD", PhoneAreaCode = "03", Latitude = 14.7977m, Longitude = 42.9549m },
                new() { Name = "إب", ForeignName = "Ibb", Code = "IBB", PhoneAreaCode = "04", Latitude = 13.9667m, Longitude = 44.1833m },
                new() { Name = "المكلا", ForeignName = "Mukalla", Code = "MKX", PhoneAreaCode = "05", Latitude = 14.5425m, Longitude = 49.1242m },
                new() { Name = "الضالع", ForeignName = "Al Dhalae", Code = "DHL", PhoneAreaCode = "04", Latitude = 13.7000m, Longitude = 44.3833m },
                new() { Name = "ذمار", ForeignName = "Dhamar", Code = "DHR", PhoneAreaCode = "04", Latitude = 14.5422m, Longitude = 44.4036m },
            };
        }
        else if (countryStandardCode == "SAU")
        {
            catalog = new List<CityCatalogDto>
            {
                new() { Name = "الرياض", ForeignName = "Riyadh", Code = "RUH", PhoneAreaCode = "011", Latitude = 24.7136m, Longitude = 46.6753m },
                new() { Name = "جدة", ForeignName = "Jeddah", Code = "JED", PhoneAreaCode = "012", Latitude = 21.5433m, Longitude = 39.1728m },
                new() { Name = "مكة المكرمة", ForeignName = "Mecca", Code = "MEC", PhoneAreaCode = "012", Latitude = 21.4225m, Longitude = 39.8262m },
                new() { Name = "المدينة المنورة", ForeignName = "Medina", Code = "MED", PhoneAreaCode = "014", Latitude = 24.4672m, Longitude = 39.6157m },
                new() { Name = "الدمام", ForeignName = "Dammam", Code = "DMM", PhoneAreaCode = "013", Latitude = 26.4267m, Longitude = 50.0834m },
                new() { Name = "الخبر", ForeignName = "Al Khobar", Code = "KBR", PhoneAreaCode = "013", Latitude = 26.2773m, Longitude = 50.2008m },
                new() { Name = "الطائف", ForeignName = "Ta'if", Code = "TIF", PhoneAreaCode = "012", Latitude = 21.2708m, Longitude = 40.4158m },
                new() { Name = "تبوك", ForeignName = "Tabuk", Code = "TBU", PhoneAreaCode = "014", Latitude = 28.3833m, Longitude = 36.5667m },
                new() { Name = "أبها", ForeignName = "Abha", Code = "AHB", PhoneAreaCode = "017", Latitude = 18.2164m, Longitude = 42.5053m },
                new() { Name = "بريدة", ForeignName = "Buraidah", Code = "QUR", PhoneAreaCode = "016", Latitude = 26.3261m, Longitude = 43.9750m },
            };
        }
        else if (countryStandardCode == "EGY")
        {
            catalog = new List<CityCatalogDto>
            {
                new() { Name = "القاهرة", ForeignName = "Cairo", Code = "CAI", PhoneAreaCode = "02", Latitude = 30.0444m, Longitude = 31.2357m },
                new() { Name = "الإسكندرية", ForeignName = "Alexandria", Code = "ALY", PhoneAreaCode = "03", Latitude = 31.2001m, Longitude = 29.9187m },
                new() { Name = "الجيزة", ForeignName = "Giza", Code = "GIZ", PhoneAreaCode = "02", Latitude = 30.0131m, Longitude = 31.2089m },
                new() { Name = "شرم الشيخ", ForeignName = "Sharm El Sheikh", Code = "SSH", PhoneAreaCode = "069", Latitude = 27.9158m, Longitude = 34.3291m },
                new() { Name = "الأقصر", ForeignName = "Luxor", Code = "LXR", PhoneAreaCode = "095", Latitude = 25.6872m, Longitude = 32.6396m },
                new() { Name = "أسوان", ForeignName = "Aswan", Code = "ASW", PhoneAreaCode = "097", Latitude = 24.0889m, Longitude = 32.8999m },
                new() { Name = "المنصورة", ForeignName = "Mansoura", Code = "MDT", PhoneAreaCode = "050", Latitude = 31.0379m, Longitude = 31.3785m },
                new() { Name = "طنطا", ForeignName = "Tanta", Code = "TNT", PhoneAreaCode = "040", Latitude = 30.7885m, Longitude = 31.0019m },
            };
        }
        else
        {
            catalog = new List<CityCatalogDto>();
        }

        return Task.FromResult(catalog);
    }

    public async Task<ListResultDto<CityLookupDto>> GetCitiesLookupAsync(Guid? countryId)
    {
        var queryable = await _cityRepo.GetQueryableAsync();
        queryable = queryable.Where(x => x.IsActive);
        
        if (countryId.HasValue)
        {
            queryable = queryable.Where(x => x.CountryId == countryId.Value);
        }

        var items = await AsyncExecuter.ToListAsync(queryable);

        return new ListResultDto<CityLookupDto>
        {
            Items = items.Select(x => new CityLookupDto
            {
                Id = x.Id,
                Name = x.Name,
                Code = x.Code,
                CountryId = x.CountryId
            }).ToList()
        };
    }
}
