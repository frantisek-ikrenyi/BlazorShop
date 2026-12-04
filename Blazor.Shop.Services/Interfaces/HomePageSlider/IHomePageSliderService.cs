using Blazor.Shop.Model.LogicalEntities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Blazor.Shop.Services.Interfaces.HomePageSlider
{
    public interface IHomePageSliderService
    {
        Task<Blazor.Shop.Model.LogicalEntities.HomePageSlider> InsertAsync(
        Blazor.Shop.Model.LogicalEntities.HomePageSlider slider,
        CancellationToken cancellationToken = default);

        Task<Blazor.Shop.Model.LogicalEntities.HomePageSlider> UpdateAsync(
            Blazor.Shop.Model.LogicalEntities.HomePageSlider slider,
            CancellationToken cancellationToken = default);

        Task<List<Blazor.Shop.Model.LogicalEntities.HomePageSlider>> GetByShopIdAsync(
            int shopId,
            CancellationToken cancellationToken = default);

        Task<Blazor.Shop.Model.LogicalEntities.HomePageSlider?> GetByIdAsync(
            int sliderId,
            CancellationToken cancellationToken = default);

        Task<bool> DeleteAsync(
            int sliderId,
            CancellationToken cancellationToken = default);

        Task<HomePageSliderImage> AddImage(
            int sliderId,
            HomePageSliderImage logicalImage,
            CancellationToken cancellationToken = default);
    }
}
