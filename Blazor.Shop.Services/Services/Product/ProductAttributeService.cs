using Blazor.Shop.Model.Db.Models;
using Blazor.Shop.Model.LogicalEntities;
using Blazor.Shop.Services.Interfaces.Product;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Internal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Blazor.Shop.Services.Services.Product
{
    public sealed class ProductAttributeService : IProductAttributeService
    {

        private readonly IDbContextFactory<EshopContext> _contextFactory;


        public ProductAttributeService(IDbContextFactory<EshopContext> contextFactory)
        {
            _contextFactory = contextFactory;
        }
        public async Task<ProductAttributes?> GetAsync(long id, CancellationToken ct = default)
        {
            await using var db = await _contextFactory.CreateDbContextAsync(ct);
            var e = await db.EshopProductAttributes.FindAsync(new object?[] { id }, ct);
                if (e is null) return null;

                var langs = await db.EshopProductAttributeLangs.Where(x => x.IdProductAttribute == id).ToListAsync(ct);
                var imgs = await db.EshopProductAttributeImages.Where(x => x.IdProductAttribute == id).ToListAsync(ct);
                var combs = await db.EshopProductAttributeCombinations.Where(x => x.IdProductAttribute == id).ToListAsync(ct);
                var shops = await db.EshopProductAttributeShops.Where(x => x.IdProductAttribute == id).ToListAsync(ct);

                return ProductAttributes.FromEntity(e, langs, imgs, combs, shops);

        }

        public async Task<IReadOnlyList<EshopProductAttribute>> ListAsync(int take = 200, CancellationToken ct = default)
        {
            await using var db = await _contextFactory.CreateDbContextAsync(ct);
            return await db.EshopProductAttributes
                .OrderByDescending(x => x.IdProductAttribute)
                .Take(take)
                .ToListAsync(ct);
        }

        public async Task<long> CreateAsync(ProductAttributes dto, CancellationToken ct = default)
        {
            await using var db = await _contextFactory.CreateDbContextAsync(ct);
            var e = dto.ToEntity();
                db.EshopProductAttributes.Add(e);
                await db.SaveChangesAsync(ct); // obtain generated key
                var id = e.IdProductAttribute;

                await ReplaceRelatedAsync(db, id, dto, ct);
                await db.SaveChangesAsync(ct);

                return id;
        }

        public async Task UpdateAsync(ProductAttributes dto, CancellationToken ct = default)
        {
            await using var db = await _contextFactory.CreateDbContextAsync(ct);
            if (dto.Attribute.IdProductAttribute == 0)
                throw new ArgumentException("Missing IdProductAttribute for update", nameof(dto));

                var e = await db.EshopProductAttributes.FindAsync(new object?[] { dto.Attribute.IdProductAttribute }, ct)
                    ?? throw new InvalidOperationException("Entity not found");

                dto.ApplyTo(e);
                await ReplaceRelatedAsync(db, e.IdProductAttribute, dto, ct);
                await db.SaveChangesAsync(ct);
        }

        private static async Task ReplaceRelatedAsync(EshopContext db, long id, ProductAttributes dto, CancellationToken ct)
        {
            // LANGS
            var oldLangs = await db.EshopProductAttributeLangs.Where(x => x.IdProductAttribute == id).ToListAsync(ct);
            db.EshopProductAttributeLangs.RemoveRange(oldLangs);
            foreach (var l in dto.EshopProductAttributeLang)
            {
                l.IdProductAttribute = id;
                db.EshopProductAttributeLangs.Add(l);
            }

            // IMAGES
            var oldImgs = await db.EshopProductAttributeImages.Where(x => x.IdProductAttribute == id).ToListAsync(ct);
            db.EshopProductAttributeImages.RemoveRange(oldImgs);
            foreach (var i in dto.EshopProductAttributeImage)
            {
                i.IdProductAttribute = id;
                db.EshopProductAttributeImages.Add(i);
            }

            // COMBINATIONS
            var oldCombs = await db.EshopProductAttributeCombinations.Where(x => x.IdProductAttribute == id).ToListAsync(ct);
            db.EshopProductAttributeCombinations.RemoveRange(oldCombs);
            foreach (var c in dto.EshopProductAttributeCombinations)
            {
                c.IdProductAttribute = id;
                db.EshopProductAttributeCombinations.Add(c);
            }

            // SHOPS
            var oldShops = await db.EshopProductAttributeShops.Where(x => x.IdProductAttribute == id).ToListAsync(ct);
            db.EshopProductAttributeShops.RemoveRange(oldShops);
            foreach (var s in dto.EshopProductAttributeShop)
            {
                s.IdProductAttribute = id;
                db.EshopProductAttributeShops.Add(s);
            }
        }
    }
}
