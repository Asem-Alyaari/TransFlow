using System;
using System.Threading.Tasks;
using TransFlow.Data;
using TransFlow.Setup.Currencies;
using TransFlow.Setup.GeoSetup;
using TransFlow.Setup.PricingTiers;
using Volo.Abp;
using Volo.Abp.Data;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Guids;
using Volo.Abp.MultiTenancy;
using Volo.Abp.Uow;

namespace TransFlow.Setup.Data;

public class SetupDataSeedContributor : IDataSeedContributor, ITransientDependency
{
    private readonly IRepository<PricingTier, Guid> _pricingTierRepository;
    private readonly IRepository<Currency, Guid> _currencyRepository;
    private readonly IRepository<Country, Guid> _countryRepository;
    private readonly IRepository<City, Guid> _cityRepository;
    private readonly IGuidGenerator _guidGenerator;
    private readonly ICurrentTenant _currentTenant;

    public SetupDataSeedContributor(
        IRepository<PricingTier, Guid> pricingTierRepository,
        IRepository<Currency, Guid> currencyRepository,
        IRepository<Country, Guid> countryRepository,
        IRepository<City, Guid> cityRepository,
        IGuidGenerator guidGenerator,
        ICurrentTenant currentTenant)
    {
        _pricingTierRepository = pricingTierRepository;
        _currencyRepository = currencyRepository;
        _countryRepository = countryRepository;
        _cityRepository = cityRepository;
        _guidGenerator = guidGenerator;
        _currentTenant = currentTenant;
    }

    [UnitOfWork]
    public async Task SeedAsync(DataSeedContext context)
    {
        using (_currentTenant.Change(context?.TenantId))
        {
            await SeedCurrenciesAsync();
            await SeedPricingTiersAsync();
            await SeedCountriesAndCitiesAsync();
        }
    }

    private async Task SeedCurrenciesAsync()
    {
        if (await _currencyRepository.CountAsync() > 0)
        {
            return;
        }

        var currencies = new[]
        {
            new Currency(
                _guidGenerator.Create(),
                "الريال اليمني",
                "Yemeni Rial",
                "YER",
                "YER",
                "فلس",
                "Fils",
                1m,
                0m,
                0m,
                true),
            new Currency(
                _guidGenerator.Create(),
                "الريال السعودي",
                "Saudi Riyal",
                "SAR",
                "SAR",
                "هللة",
                "Halala",
                1m,
                0m,
                0m,
                true),
            new Currency(
                _guidGenerator.Create(),
                "الدولار الأمريكي",
                "US Dollar",
                "USD",
                "USD",
                "سنت",
                "Cent",
                1m,
                0m,
                0m,
                true),
        };

        await _currencyRepository.InsertManyAsync(currencies);
    }

    private async Task SeedPricingTiersAsync()
    {
        if (await _pricingTierRepository.CountAsync() > 0)
        {
            return;
        }

        var pricingTiers = new[]
        {
            new PricingTier(
                _guidGenerator.Create(),
                "الافتراضي (1)",
                "Default (1)",
                true,
                true),
            new PricingTier(
                _guidGenerator.Create(),
                "الأعلى (1)",
                "Highest (1)",
                false,
                true),
            new PricingTier(
                _guidGenerator.Create(),
                "الأدنى (1)",
                "Lowest (1)",
                false,
                true),
        };

        await _pricingTierRepository.InsertManyAsync(pricingTiers);
    }

    private async Task SeedCountriesAndCitiesAsync()
    {
        if (await _countryRepository.CountAsync() > 0)
        {
            return;
        }

        var currencies = await _currencyRepository.GetListAsync();
        var yerCurrency = currencies.Find(c => c.Code == "YER");
        var sarCurrency = currencies.Find(c => c.Code == "SAR");
        var usdCurrency = currencies.Find(c => c.Code == "USD");

        var countries = new[]
        {
            new Country(
                _guidGenerator.Create(),
                "اليمن",
                "Yemen",
                "YEM",
                "YE",
                "967",
                yerCurrency?.Id,
                "يمني",
                "Yemeni",
                true),
            new Country(
                _guidGenerator.Create(),
                "المملكة العربية السعودية",
                "Saudi Arabia",
                "SAU",
                "SA",
                "966",
                sarCurrency?.Id,
                "سعودي",
                "Saudi",
                true),
            new Country(
                _guidGenerator.Create(),
                "مصر",
                "Egypt",
                "EGY",
                "EG",
                "20",
                usdCurrency?.Id,
                "مصري",
                "Egyptian",
                true),
        };

        await _countryRepository.InsertManyAsync(countries);

        var yemen = countries[0];
        var saudiArabia = countries[1];
        var egypt = countries[2];

        var cities = new[]
        {
            // Yemen cities
            new City(
                _guidGenerator.Create(),
                yemen.Id,
                "صنعاء",
                "Sana'a",
                "SAH",
                "SAH",
                "01",
                15.3694m,
                44.1910m,
                true),
            new City(
                _guidGenerator.Create(),
                yemen.Id,
                "عدن",
                "Aden",
                "ADE",
                "ADE",
                "02",
                12.7794m,
                45.0367m,
                true),
            new City(
                _guidGenerator.Create(),
                yemen.Id,
                "تعز",
                "Taiz",
                "TAI",
                "TAI",
                "04",
                13.5795m,
                44.0279m,
                true),
            // Saudi Arabia cities
            new City(
                _guidGenerator.Create(),
                saudiArabia.Id,
                "الرياض",
                "Riyadh",
                "RUH",
                "RUH",
                "011",
                24.7136m,
                46.6753m,
                true),
            new City(
                _guidGenerator.Create(),
                saudiArabia.Id,
                "جدة",
                "Jeddah",
                "JED",
                "JED",
                "012",
                21.5433m,
                39.1728m,
                true),
            // Egypt cities
            new City(
                _guidGenerator.Create(),
                egypt.Id,
                "القاهرة",
                "Cairo",
                "CAI",
                "CAI",
                "02",
                30.0444m,
                31.2357m,
                true),
            new City(
                _guidGenerator.Create(),
                egypt.Id,
                "طنطا",
                "Tanta",
                "TNT",
                "TNT",
                "040",
                30.7885m,
                31.0019m,
                true),
            new City(
                _guidGenerator.Create(),
                egypt.Id,
                "الإسكندرية",
                "Alexandria",
                "ALX",
                "ALX",
                "03",
                31.2001m,
                29.9187m,
                true),
            new City(
                _guidGenerator.Create(),
                egypt.Id,
                "السويس",
                "Suez",
                "SUZ",
                "SUZ",
                "062",
                29.9737m,
                32.5263m,
                true),
            new City(
                _guidGenerator.Create(),
                egypt.Id,
                "الغردقة",
                "Hurghada",
                "HRG",
                "HRG",
                "065",
                27.2579m,
                33.8116m,
                true),
            new City(
                _guidGenerator.Create(),
                egypt.Id,
                "شرم الشيخ",
                "Sharm El Sheikh",
                "SSH",
                "SSH",
                "069",
                27.9158m,
                34.3293m,
                true),
        };

        await _cityRepository.InsertManyAsync(cities);
    }
}
