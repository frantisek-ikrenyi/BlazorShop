using Blazor.Shop.Model.Db.Models;
using Blazor.Shop.Services.Interfaces.Supplier;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Internal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Blazor.Shop.Services.Services.Supplier
{


    public class SupplierService : ISupplierService
    {
        private readonly IDbContextFactory<EshopContext> _contextFactory;

        public SupplierService(IDbContextFactory<EshopContext> contextFactory)
        {
            _contextFactory = contextFactory;
        }

        public async Task<long> InsertAsync(Blazor.Shop.Model.LogicalEntities.Supplier supplier, CancellationToken cancellationToken = default)
        {
            await using var _dbContext = await _contextFactory.CreateDbContextAsync(cancellationToken);
            if (supplier == null)
                throw new ArgumentNullException(nameof(supplier));

            if (supplier.SupplierInfo == null)
                throw new ArgumentException("SupplierInfo cannot be null.", nameof(supplier));

            var now = DateTime.UtcNow;

            supplier.SupplierInfo.DateAdd = now;
            supplier.SupplierInfo.DateUpd = now;

            await using var transaction = await _dbContext.Database.BeginTransactionAsync(cancellationToken);

            _dbContext.EshopSuppliers.Add(supplier.SupplierInfo);
            await _dbContext.SaveChangesAsync(cancellationToken);

            var newIdSupplier = supplier.SupplierInfo.IdSupplier;

            if (supplier.SupplierLangs != null && supplier.SupplierLangs.Count > 0)
            {
                foreach (var lang in supplier.SupplierLangs)
                {
                    lang.IdSupplier = newIdSupplier;
                }

                _dbContext.EshopSupplierLangs.AddRange(supplier.SupplierLangs);
            }

            if (supplier.SupplierShop != null && supplier.SupplierShop.Count > 0)
            {
                foreach (var shop in supplier.SupplierShop)
                {
                    shop.IdSupplier = newIdSupplier;
                }

                _dbContext.EshopSupplierShops.AddRange(supplier.SupplierShop);
            }

            await _dbContext.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);

            return newIdSupplier;
        }

        public async Task UpdateAsync(Blazor.Shop.Model.LogicalEntities.Supplier supplier, CancellationToken cancellationToken = default)
        {
            await using var _dbContext = await _contextFactory.CreateDbContextAsync(cancellationToken);
            if (supplier == null)
                throw new ArgumentNullException(nameof(supplier));

            if (supplier.SupplierInfo == null)
                throw new ArgumentException("SupplierInfo cannot be null.", nameof(supplier));

            var idSupplier = supplier.SupplierInfo.IdSupplier;

            var existingSupplier = _dbContext.EshopSuppliers.FirstOrDefault(x => x.IdSupplier == idSupplier);

            if (existingSupplier == null)
                throw new InvalidOperationException($"Supplier with IdSupplier={idSupplier} was not found.");

            await using var transaction = await _dbContext.Database.BeginTransactionAsync(cancellationToken);

            // Update main supplier row
            existingSupplier.Name = supplier.SupplierInfo.Name;
            existingSupplier.Active = supplier.SupplierInfo.Active;
            existingSupplier.DateUpd = DateTime.UtcNow;

            // Load existing child rows
            var existingLangs =  _dbContext.EshopSupplierLangs
                .Where(x => x.IdSupplier == idSupplier)
                .ToList();

            var existingShops = _dbContext.EshopSupplierShops
                .Where(x => x.IdSupplier == idSupplier)
                .ToList();

            var newLangs = supplier.SupplierLangs ?? new List<EshopSupplierLang>();
            var newShops = supplier.SupplierShop ?? new List<EshopSupplierShop>();

            foreach (var lang in newLangs)
            {
                lang.IdSupplier = idSupplier;
            }

            foreach (var shop in newShops)
            {
                shop.IdSupplier = idSupplier;
            }

            // Sync langs
            SyncSupplierLangs(existingLangs, newLangs, _dbContext);

            // Sync shops
            SyncSupplierShops(existingShops, newShops, _dbContext);

            await _dbContext.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
        }

        public async Task DeleteAsync(long idSupplier, CancellationToken cancellationToken = default)
        {
            await using var _dbContext = await _contextFactory.CreateDbContextAsync(cancellationToken);
            var existingSupplier = _dbContext.EshopSuppliers
                .FirstOrDefault(x => x.IdSupplier == idSupplier);

            if (existingSupplier == null)
                return;

            await using var transaction = await _dbContext.Database.BeginTransactionAsync(cancellationToken);

            var langs = _dbContext.EshopSupplierLangs
                .Where(x => x.IdSupplier == idSupplier)
                .ToList();

            var shops = _dbContext.EshopSupplierShops
                .Where(x => x.IdSupplier == idSupplier)
                .ToList();

            if (langs.Count > 0)
                _dbContext.EshopSupplierLangs.RemoveRange(langs);

            if (shops.Count > 0)
                _dbContext.EshopSupplierShops.RemoveRange(shops);

            _dbContext.EshopSuppliers.Remove(existingSupplier);

            await _dbContext.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
        }

        public async Task<Blazor.Shop.Model.LogicalEntities.Supplier?> GetByIdAsync(long idSupplier, CancellationToken cancellationToken = default)
        {
            await using var _dbContext = await _contextFactory.CreateDbContextAsync(cancellationToken);
            Blazor.Shop.Model.LogicalEntities.Supplier result = new Model.LogicalEntities.Supplier(); 
            var supplierInfo = _dbContext.EshopSuppliers
                .FirstOrDefault(x => x.IdSupplier == idSupplier);

            if (supplierInfo == null)
                return null;

            result.SupplierInfo = supplierInfo; 
            var langs = _dbContext.EshopSupplierLangs
                .Where(x => x.IdSupplier == idSupplier)
                .ToList();

            var shops = _dbContext.EshopSupplierShops
                .Where(x => x.IdSupplier == idSupplier)
                .ToList();
            result.SupplierShop = shops;
            result.SupplierLangs = langs;
            return result;
        }

        private void SyncSupplierLangs(
            List<EshopSupplierLang> existingLangs,
            List<EshopSupplierLang> newLangs,
            EshopContext _dbContext
            )
        {
            // Composite key: IdSupplier + IdLang
            var newLangIds = newLangs.Select(x => x.IdLang).ToHashSet();

            // Delete removed
            var langsToDelete = existingLangs
                .Where(x => !newLangIds.Contains(x.IdLang))
                .ToList();

            if (langsToDelete.Count > 0)
                _dbContext.EshopSupplierLangs.RemoveRange(langsToDelete);

            // Insert or update
            foreach (var newLang in newLangs)
            {
                var existingLang = existingLangs
                    .FirstOrDefault(x => x.IdLang == newLang.IdLang);

                if (existingLang == null)
                {
                    _dbContext.EshopSupplierLangs.Add(new EshopSupplierLang
                    {
                        IdSupplier = newLang.IdSupplier,
                        IdLang = newLang.IdLang,
                        Description = newLang.Description,
                        MetaTitle = newLang.MetaTitle,
                        MetaDescription = newLang.MetaDescription
                    });
                }
                else
                {
                    existingLang.Description = newLang.Description;
                    existingLang.MetaTitle = newLang.MetaTitle;
                    existingLang.MetaDescription = newLang.MetaDescription;
                }
            }
        }

        private void SyncSupplierShops(
            List<EshopSupplierShop> existingShops,
            List<EshopSupplierShop> newShops,
            EshopContext _dbContext)
        {
            // Composite key: IdSupplier + IdShop
            var newShopIds = newShops.Select(x => x.IdShop).ToHashSet();

            // Delete removed
            var shopsToDelete = existingShops
                .Where(x => !newShopIds.Contains(x.IdShop))
                .ToList();

            if (shopsToDelete.Count > 0)
                _dbContext.EshopSupplierShops.RemoveRange(shopsToDelete);

            // Insert missing
            foreach (var newShop in newShops)
            {
                var exists = existingShops.Any(x => x.IdShop == newShop.IdShop);

                if (!exists)
                {
                    _dbContext.EshopSupplierShops.Add(new EshopSupplierShop
                    {
                        IdSupplier = newShop.IdSupplier,
                        IdShop = newShop.IdShop
                    });
                }
            }
        }

        public async Task<List<Blazor.Shop.Model.LogicalEntities.Supplier>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            await using var _dbContext = await _contextFactory.CreateDbContextAsync(cancellationToken);
            var result = new List<Blazor.Shop.Model.LogicalEntities.Supplier>();

            var suppliers = _dbContext.EshopSuppliers.ToList();
            var langs = _dbContext.EshopSupplierLangs.ToList();
            var shops = _dbContext.EshopSupplierShops.ToList();

            foreach (var supplier in suppliers)
            {
                var item = new Blazor.Shop.Model.LogicalEntities.Supplier
                {
                    SupplierInfo = supplier,
                    SupplierLangs = langs
                        .Where(x => x.IdSupplier == supplier.IdSupplier)
                        .ToList(),
                    SupplierShop = shops
                        .Where(x => x.IdSupplier == supplier.IdSupplier)
                        .ToList()
                };

                result.Add(item);
            }

            return result;
        }
    }
}

