using Blazor.Shop.Model.Db.Models;
using Blazor.Shop.Services.Interfaces.Manufacturer;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Internal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Blazor.Shop.Services.Services.Manufacturer
{
    public class ManufacturerService : IManufacturerService
    {

        private readonly IDbContextFactory<EshopContext> _contextFactory;


        public ManufacturerService(IDbContextFactory<EshopContext> contextFactory)
        {
            _contextFactory = contextFactory;
        }

        public async Task<long> InsertAsync(Blazor.Shop.Model.LogicalEntities.Manufacturer manufacturer, CancellationToken cancellationToken = default)
        {
            await using var _dbContext = await _contextFactory.CreateDbContextAsync(cancellationToken);
            if (manufacturer == null)
                throw new ArgumentNullException(nameof(manufacturer));

            if (manufacturer.ManufacturerInfo == null)
                throw new ArgumentException("ManufacturerInfo cannot be null.", nameof(manufacturer));

            var now = DateTime.UtcNow;

            manufacturer.ManufacturerInfo.DateAdd = now;
            manufacturer.ManufacturerInfo.DateUpd = now;

            await using var transaction = await _dbContext.Database.BeginTransactionAsync(cancellationToken);

            _dbContext.EshopManufacturers.Add(manufacturer.ManufacturerInfo);
            await _dbContext.SaveChangesAsync(cancellationToken);

            var newIdManufacturer = manufacturer.ManufacturerInfo.IdManufacturer;

            if (manufacturer.ManufacturerLangs != null && manufacturer.ManufacturerLangs.Count > 0)
            {
                foreach (var lang in manufacturer.ManufacturerLangs)
                {
                    lang.IdManufacturer = newIdManufacturer;
                }

                _dbContext.EshopManufacturerLangs.AddRange(manufacturer.ManufacturerLangs);
            }

            if (manufacturer.ManaufacturerShops != null && manufacturer.ManaufacturerShops.Count > 0)
            {
                foreach (var shop in manufacturer.ManaufacturerShops)
                {
                    shop.IdManufacturer = newIdManufacturer;
                }

                _dbContext.EshopManufacturerShops.AddRange(manufacturer.ManaufacturerShops);
            }

            await _dbContext.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);

            return newIdManufacturer;
        }

        public async Task UpdateAsync(Blazor.Shop.Model.LogicalEntities.Manufacturer manufacturer, CancellationToken cancellationToken = default)
        {
            await using var _dbContext = await _contextFactory.CreateDbContextAsync(cancellationToken);
            if (manufacturer == null)
                throw new ArgumentNullException(nameof(manufacturer));

            if (manufacturer.ManufacturerInfo == null)
                throw new ArgumentException("ManufacturerInfo cannot be null.", nameof(manufacturer));

            var idManufacturer = manufacturer.ManufacturerInfo.IdManufacturer;

            var existingManufacturer = _dbContext.EshopManufacturers
                .FirstOrDefault(x => x.IdManufacturer == idManufacturer);

            if (existingManufacturer == null)
                throw new InvalidOperationException($"Manufacturer with IdManufacturer={idManufacturer} was not found.");

            await using var transaction = await _dbContext.Database.BeginTransactionAsync(cancellationToken);

            // Update main manufacturer row
            existingManufacturer.Name = manufacturer.ManufacturerInfo.Name;
            existingManufacturer.Active = manufacturer.ManufacturerInfo.Active;
            existingManufacturer.DateUpd = DateTime.UtcNow;

            // Load existing child rows
            var existingLangs = _dbContext.EshopManufacturerLangs
                .Where(x => x.IdManufacturer == idManufacturer)
                .ToList();

            var existingShops = _dbContext.EshopManufacturerShops
                .Where(x => x.IdManufacturer == idManufacturer)
                .ToList();

            var newLangs = manufacturer.ManufacturerLangs ?? new List<EshopManufacturerLang>();
            var newShops = manufacturer.ManaufacturerShops ?? new List<EshopManufacturerShop>();

            foreach (var lang in newLangs)
            {
                lang.IdManufacturer = idManufacturer;
            }

            foreach (var shop in newShops)
            {
                shop.IdManufacturer = idManufacturer;
            }

            // Sync langs
            SyncManufacturerLangs(existingLangs, newLangs, _dbContext);

            // Sync shops
            SyncManufacturerShops(existingShops, newShops, _dbContext);

            await _dbContext.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
        }

        public async Task DeleteAsync(long idManufacturer, CancellationToken cancellationToken = default)
        {
            await using var _dbContext = await _contextFactory.CreateDbContextAsync(cancellationToken);
            var existingManufacturer = _dbContext.EshopManufacturers
                    .FirstOrDefault(x => x.IdManufacturer == idManufacturer);

            if (existingManufacturer == null)
                return;

            await using var transaction = await _dbContext.Database.BeginTransactionAsync(cancellationToken);

            var langs = _dbContext.EshopManufacturerLangs
                .Where(x => x.IdManufacturer == idManufacturer)
                .ToList();

            var shops = _dbContext.EshopManufacturerShops
                .Where(x => x.IdManufacturer == idManufacturer)
                .ToList();

            if (langs.Count > 0)
                _dbContext.EshopManufacturerLangs.RemoveRange(langs);

            if (shops.Count > 0)
                _dbContext.EshopManufacturerShops.RemoveRange(shops);

            _dbContext.EshopManufacturers.Remove(existingManufacturer);

            await _dbContext.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
        }

        public async Task<Blazor.Shop.Model.LogicalEntities.Manufacturer?> GetByIdAsync(long idManufacturer, CancellationToken cancellationToken = default)
        {
            await using var _dbContext = await _contextFactory.CreateDbContextAsync(cancellationToken);
            Blazor.Shop.Model.LogicalEntities.Manufacturer result = new Model.LogicalEntities.Manufacturer();

            var manufacturerInfo = _dbContext.EshopManufacturers
                .FirstOrDefault(x => x.IdManufacturer == idManufacturer);

            if (manufacturerInfo == null)
                return null;

            result.ManufacturerInfo = manufacturerInfo;

            var langs = _dbContext.EshopManufacturerLangs
                .Where(x => x.IdManufacturer == idManufacturer)
                .ToList();

            var shops = _dbContext.EshopManufacturerShops
                .Where(x => x.IdManufacturer == idManufacturer)
                .ToList();

            result.ManufacturerLangs = langs;
            result.ManaufacturerShops = shops;

            return result;
        }

        private void SyncManufacturerLangs(
            List<EshopManufacturerLang> existingLangs,
            List<EshopManufacturerLang> newLangs,
            EshopContext _dbContext)
        {
            // Composite key: IdManufacturer + IdLang
            var newLangIds = newLangs.Select(x => x.IdLang).ToHashSet();

            // Delete removed
            var langsToDelete = existingLangs
                .Where(x => !newLangIds.Contains(x.IdLang))
                .ToList();

            if (langsToDelete.Count > 0)
                _dbContext.EshopManufacturerLangs.RemoveRange(langsToDelete);

            // Insert or update
            foreach (var newLang in newLangs)
            {
                var existingLang = existingLangs
                    .FirstOrDefault(x => x.IdLang == newLang.IdLang);

                if (existingLang == null)
                {
                    _dbContext.EshopManufacturerLangs.Add(new EshopManufacturerLang
                    {
                        IdManufacturer = newLang.IdManufacturer,
                        IdLang = newLang.IdLang,
                        Description = newLang.Description,
                        ShortDescription = newLang.ShortDescription,
                        MetaTitle = newLang.MetaTitle,
                        MetaDescription = newLang.MetaDescription
                    });
                }
                else
                {
                    existingLang.Description = newLang.Description;
                    existingLang.ShortDescription = newLang.ShortDescription;
                    existingLang.MetaTitle = newLang.MetaTitle;
                    existingLang.MetaDescription = newLang.MetaDescription;
                }
            }
        }

        private void SyncManufacturerShops(
            List<EshopManufacturerShop> existingShops,
            List<EshopManufacturerShop> newShops,
            EshopContext _dbContext)
        {
            // Composite key: IdManufacturer + IdShop
            var newShopIds = newShops.Select(x => x.IdShop).ToHashSet();

            // Delete removed
            var shopsToDelete = existingShops
                .Where(x => !newShopIds.Contains(x.IdShop))
                .ToList();

            if (shopsToDelete.Count > 0)
                _dbContext.EshopManufacturerShops.RemoveRange(shopsToDelete);

            // Insert missing
            foreach (var newShop in newShops)
            {
                var exists = existingShops.Any(x => x.IdShop == newShop.IdShop);

                if (!exists)
                {
                    _dbContext.EshopManufacturerShops.Add(new EshopManufacturerShop
                    {
                        IdManufacturer = newShop.IdManufacturer,
                        IdShop = newShop.IdShop
                    });
                }
            }
        }

        public async Task<List<Blazor.Shop.Model.LogicalEntities.Manufacturer>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            await using var _dbContext = await _contextFactory.CreateDbContextAsync(cancellationToken);
            var result = new List<Blazor.Shop.Model.LogicalEntities.Manufacturer>();

            var manufacturers = _dbContext.EshopManufacturers.ToList();
            var langs = _dbContext.EshopManufacturerLangs.ToList();
            var shops = _dbContext.EshopManufacturerShops.ToList();

            foreach (var manufacturer in manufacturers)
            {
                var item = new Blazor.Shop.Model.LogicalEntities.Manufacturer
                {
                    ManufacturerInfo = manufacturer,
                    ManufacturerLangs = langs
                        .Where(x => x.IdManufacturer == manufacturer.IdManufacturer)
                        .ToList(),
                    ManaufacturerShops = shops
                        .Where(x => x.IdManufacturer == manufacturer.IdManufacturer)
                        .ToList()
                };

                result.Add(item);
            }

            return result;
        }
    }
}
