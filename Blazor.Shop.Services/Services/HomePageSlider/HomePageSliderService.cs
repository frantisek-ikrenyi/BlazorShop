using Blazor.Shop.Model.Db.Models;
using Blazor.Shop.Model.LogicalEntities;
using Blazor.Shop.Services.Interfaces.HomePageSlider;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Blazor.Shop.Services.Services.HomePageSlider
{
    public class HomePageSliderService : IHomePageSliderService
    {
        private readonly IDbContextFactory<EshopContext> _contextFactory;

        public HomePageSliderService(IDbContextFactory<EshopContext> contextFactory)
        {
            _contextFactory = contextFactory;
        }

        public async Task<Blazor.Shop.Model.LogicalEntities.HomePageSlider> InsertAsync(
        Blazor.Shop.Model.LogicalEntities.HomePageSlider aggregate,
        CancellationToken cancellationToken = default)
        {
            await using var _context = await _contextFactory.CreateDbContextAsync(cancellationToken);
            ArgumentNullException.ThrowIfNull(aggregate);
            ValidateAggregate(aggregate);

            await using var transaction =
                await _context.Database.BeginTransactionAsync(cancellationToken);

            try
            {
                // Prevent EF from trying to insert entities that may have been
                // loaded or tracked by another context.
                var slider = CopySlider(aggregate.Slider);

                _context.EshopHomePageSliders.Add(slider);
                await _context.SaveChangesAsync(cancellationToken);

                var shop = CopyShop(aggregate.Shop);
                shop.IdSlider = slider.Id;

                _context.EshopHomePageSliderShops.Add(shop);

                foreach (var logicalImage in aggregate.Images ?? [])
                {
                    AddImage(slider.Id, logicalImage, cancellationToken);
                }

                await _context.SaveChangesAsync(cancellationToken);
                await transaction.CommitAsync(cancellationToken);

                return await GetByIdAsync(slider.Id, cancellationToken)
                       ?? throw new InvalidOperationException(
                           $"Slider {slider.Id} was inserted but could not be reloaded.");
            }
            catch
            {
                await transaction.RollbackAsync(cancellationToken);
                throw;
            }
        }

        public async Task<Blazor.Shop.Model.LogicalEntities.HomePageSlider> UpdateAsync(
            Blazor.Shop.Model.LogicalEntities.HomePageSlider aggregate,
            CancellationToken cancellationToken = default)
        {
            await using var _context = await _contextFactory.CreateDbContextAsync(cancellationToken);
            ArgumentNullException.ThrowIfNull(aggregate);
            ValidateAggregate(aggregate);

            if (aggregate.Slider.Id <= 0)
            {
                throw new ArgumentException(
                    "Slider ID must be specified when updating a slider.",
                    nameof(aggregate));
            }

            await using var transaction =
                await _context.Database.BeginTransactionAsync(cancellationToken);

            try
            {
                var slider = await _context.EshopHomePageSliders
                    .SingleOrDefaultAsync(
                        x => x.Id == aggregate.Slider.Id,
                        cancellationToken);

                if (slider is null)
                {
                    throw new KeyNotFoundException(
                        $"Home-page slider {aggregate.Slider.Id} was not found.");
                }

                slider.Active = aggregate.Slider.Active;
                slider.Hook = aggregate.Slider.Hook;
                slider.LazyLoad = aggregate.Slider.LazyLoad;

                var shop = await _context.EshopHomePageSliderShops
                    .SingleOrDefaultAsync(
                        x => x.IdSlider == slider.Id,
                        cancellationToken);

                if (shop is null)
                {
                    shop = CopyShop(aggregate.Shop);
                    shop.Id = 0;
                    shop.IdSlider = slider.Id;

                    _context.EshopHomePageSliderShops.Add(shop);
                }
                else
                {
                    shop.IdShop = aggregate.Shop.IdShop;
                }

                // Replace the image collection. This avoids tracking conflicts
                // caused by attaching entities supplied by the caller.
                await RemoveImagesAsync(slider.Id, cancellationToken);

                foreach (var logicalImage in aggregate.Images ?? [])
                {
                    AddImage(slider.Id, logicalImage);
                }

                await _context.SaveChangesAsync(cancellationToken);
                await transaction.CommitAsync(cancellationToken);

                return await GetByIdAsync(slider.Id, cancellationToken)
                       ?? throw new InvalidOperationException(
                           $"Slider {slider.Id} was updated but could not be reloaded.");
            }
            catch
            {
                await transaction.RollbackAsync(cancellationToken);
                throw;
            }
        }

        public async Task<List<Blazor.Shop.Model.LogicalEntities.HomePageSlider>> GetByShopIdAsync(
            int shopId,
            CancellationToken cancellationToken = default)
        {
            await using var _context = await _contextFactory.CreateDbContextAsync(cancellationToken);
            var sliderIds = await _context.EshopHomePageSliderShops
                .AsNoTracking()
                .Where(x => x.IdShop == shopId)
                .Select(x => x.IdSlider)
                .Distinct()
                .ToListAsync(cancellationToken);

            if (sliderIds.Count == 0)
            {
                return [];
            }

            return await LoadAggregatesAsync(sliderIds, cancellationToken);
        }

        public async Task<Blazor.Shop.Model.LogicalEntities.HomePageSlider?> GetByIdAsync(
            int sliderId,
            CancellationToken cancellationToken = default)
        {
            var results = await LoadAggregatesAsync(
                [sliderId],
                cancellationToken);

            return results.SingleOrDefault();
        }

        public async Task<bool> DeleteAsync(
            int sliderId,
            CancellationToken cancellationToken = default)
        {
            await using var _context = await _contextFactory.CreateDbContextAsync(cancellationToken);
            await using var transaction =
                await _context.Database.BeginTransactionAsync(cancellationToken);

            try
            {
                var slider = await _context.EshopHomePageSliders
                    .SingleOrDefaultAsync(
                        x => x.Id == sliderId,
                        cancellationToken);

                if (slider is null)
                {
                    return false;
                }

                await RemoveImagesAsync(sliderId, cancellationToken);

                var shopRows = await _context.EshopHomePageSliderShops
                    .Where(x => x.IdSlider == sliderId)
                    .ToListAsync(cancellationToken);

                _context.EshopHomePageSliderShops.RemoveRange(shopRows);
                _context.EshopHomePageSliders.Remove(slider);

                await _context.SaveChangesAsync(cancellationToken);
                await transaction.CommitAsync(cancellationToken);

                return true;
            }
            catch
            {
                await transaction.RollbackAsync(cancellationToken);
                throw;
            }
        }

        private async Task<List<Blazor.Shop.Model.LogicalEntities.HomePageSlider>> LoadAggregatesAsync(
            IReadOnlyCollection<int> sliderIds,
            CancellationToken cancellationToken)
        {
            await using var _context = await _contextFactory.CreateDbContextAsync(cancellationToken);
            var sliders = await _context.EshopHomePageSliders
                .AsNoTracking()
                .Where(x => sliderIds.Contains(x.Id))
                .ToListAsync(cancellationToken);

            if (sliders.Count == 0)
            {
                return [];
            }

            var actualSliderIds = sliders
                .Select(x => x.Id)
                .ToList();

            var shops = await _context.EshopHomePageSliderShops
                .AsNoTracking()
                .Where(x => actualSliderIds.Contains(x.IdSlider))
                .ToListAsync(cancellationToken);

            var sliderImages = await _context.EshopHomePageSliderImages
                .AsNoTracking()
                .Where(x => actualSliderIds.Contains(x.IdSlider))
                .OrderBy(x => x.Order)
                .ToListAsync(cancellationToken);

            var imageIds = sliderImages
                .Select(x => x.IdImage)
                .Distinct()
                .ToList();

            var imageData = imageIds.Count == 0
                ? []
                : await _context.EshopEshopImageData
                    .AsNoTracking()
                    .Where(x => imageIds.Contains(x.IdImage))
                    .ToListAsync(cancellationToken);

            var languages = imageIds.Count == 0
                ? []
                : await _context.EshopHomePageSliderImageLangs
                    .AsNoTracking()
                    .Where(x => imageIds.Contains(x.IdImage))
                    .ToListAsync(cancellationToken);

            var shopBySlider = shops
                .GroupBy(x => x.IdSlider)
                .ToDictionary(x => x.Key, x => x.First());

            var dataByImage = imageData
                .GroupBy(x => x.IdImage)
                .ToDictionary(x => x.Key, x => x.First());

            var langByImage = languages
                .GroupBy(x => x.IdImage)
                .ToDictionary(x => x.Key, x => x.ToList());

            var imagesBySlider = sliderImages
                .GroupBy(x => x.IdSlider)
                .ToDictionary(x => x.Key, x => x.ToList());

            var result = new List<Blazor.Shop.Model.LogicalEntities.HomePageSlider>();

            foreach (var slider in sliders)
            {
                // The logical model requires Shop to be non-null.
                if (!shopBySlider.TryGetValue(slider.Id, out var shop))
                {
                    continue;
                }

                var logicalImages = new List<HomePageSliderImage>();

                if (imagesBySlider.TryGetValue(slider.Id, out var images))
                {
                    foreach (var sliderImage in images)
                    {
                        if (!dataByImage.TryGetValue(
                                sliderImage.IdImage,
                                out var data))
                        {
                            continue;
                        }

                        if (!langByImage.TryGetValue(
                                sliderImage.IdImage,
                                out var langs))
                        {
                            continue;
                        }

                        logicalImages.Add(new HomePageSliderImage
                        {
                            Image = sliderImage,
                            ImageData = data,
                            Langs = langs
                        });
                    }
                }

                result.Add(new Blazor.Shop.Model.LogicalEntities.HomePageSlider
                {
                    Slider = slider,
                    Shop = shop,
                    Images = logicalImages
                });
            }

            return result;
        }

        public async Task<HomePageSliderImage> AddImage(
            int sliderId,
            HomePageSliderImage logicalImage,
            CancellationToken cancellationToken = default)
        {
            await using var _context = await _contextFactory.CreateDbContextAsync(cancellationToken);

            ArgumentNullException.ThrowIfNull(logicalImage);
            ArgumentNullException.ThrowIfNull(logicalImage.Image);
            ArgumentNullException.ThrowIfNull(logicalImage.ImageData);
            ArgumentNullException.ThrowIfNull(logicalImage.Langs);

            var data = new EshopEshopImageDatum
            {
                IdImage = 0,
                Data = logicalImage.ImageData.Data,
                Path = logicalImage.ImageData.Path,
                UniqueId = Guid.NewGuid().ToString()
            };

            _context.EshopEshopImageData.Add(data);

            _context.SaveChanges();

            var storedImage = _context.EshopEshopImageData.FirstOrDefault(t => t.UniqueId == data.UniqueId);
            var imageId = storedImage.Id;
            storedImage.IdImage = storedImage.Id;
            _context.SaveChanges();

            var image = new EshopHomePageSliderImage
            {
                IdImage = imageId,
                IdSlider = sliderId,
                Order = logicalImage.Image.Order
            };

            var langs = new List<EshopHomePageSliderImageLang>();
            foreach (var language in logicalImage.Langs)
            {
                var lang = new EshopHomePageSliderImageLang
                {
                    IdImage = imageId,
                    IdLang = language.IdLang,
                    Title = language.Title,
                    Link = language.Link
                };
                _context.EshopHomePageSliderImageLangs.Add(lang);
            }
            _context.EshopHomePageSliderImages.Add(image);
            _context.SaveChanges();

            logicalImage.Image = _context.EshopHomePageSliderImages.FirstOrDefault(t => t.IdImage == imageId);
            logicalImage.ImageData = storedImage;
            logicalImage.Langs = _context.EshopHomePageSliderImageLangs.Where(t => t.IdImage == imageId).ToList();
            return logicalImage;
        }

        private async Task RemoveImagesAsync(
            int sliderId,
            CancellationToken cancellationToken)
        {
            await using var _context = await _contextFactory.CreateDbContextAsync(cancellationToken);
            var sliderImages = await _context.EshopHomePageSliderImages
                .Where(x => x.IdSlider == sliderId)
                .ToListAsync(cancellationToken);

            if (sliderImages.Count == 0)
            {
                return;
            }

            var imageIds = sliderImages
                .Select(x => x.IdImage)
                .Distinct()
                .ToList();

            var languageRows = await _context.EshopHomePageSliderImageLangs
                .Where(x => imageIds.Contains(x.IdImage))
                .ToListAsync(cancellationToken);

            var dataRows = await _context.EshopEshopImageData
                .Where(x => imageIds.Contains(x.IdImage))
                .ToListAsync(cancellationToken);

            _context.EshopHomePageSliderImageLangs.RemoveRange(languageRows);
            _context.EshopEshopImageData.RemoveRange(dataRows);
            _context.EshopHomePageSliderImages.RemoveRange(sliderImages);
            await _context.SaveChangesAsync(cancellationToken);
        }
        private static EshopHomePageSlider CopySlider(
            EshopHomePageSlider source)
        {
            return new EshopHomePageSlider
            {
                Active = source.Active,
                Hook = source.Hook,
                LazyLoad = source.LazyLoad
            };
        }

        private static EshopHomePageSliderShop CopyShop(
            EshopHomePageSliderShop source)
        {
            return new EshopHomePageSliderShop
            {
                IdShop = source.IdShop
            };
        }

        private static void ValidateAggregate(Blazor.Shop.Model.LogicalEntities.HomePageSlider aggregate)
        {
            ArgumentNullException.ThrowIfNull(aggregate.Slider);
            ArgumentNullException.ThrowIfNull(aggregate.Shop);

            if (aggregate.Shop.IdShop <= 0)
            {
                throw new ArgumentException(
                    "A valid shop ID must be specified.",
                    nameof(aggregate));
            }

            if (string.IsNullOrWhiteSpace(aggregate.Slider.Hook))
            {
                throw new ArgumentException(
                    "Slider hook must be specified.",
                    nameof(aggregate));
            }
        }
    }
}
