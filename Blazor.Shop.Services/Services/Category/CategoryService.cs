using Blazor.Shop.Model.Db.Models;
using Blazor.Shop.Model.LogicalEntities;
using Blazor.Shop.Services.Interfaces.Category;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Blazor.Shop.Services.Services.Category
{
    public class CategoryService : ICategoryService
    {
        private readonly IDbContextFactory<EshopContext> _contextFactory;

        public CategoryService(IDbContextFactory<EshopContext> contextFactory)
        {
            _contextFactory = contextFactory;
        }

       

        public async Task<IEnumerable<Blazor.Shop.Model.LogicalEntities.Category>> GetCategories(CancellationToken cancellationToken = default)
        {
            await using var dbContext = await _contextFactory.CreateDbContextAsync(cancellationToken);

            var categories = new List<Blazor.Shop.Model.LogicalEntities.Category>();     
            var cats = await dbContext.EshopCategories.Where(t => t.Active == 1 && t.IdParent != 0).ToListAsync();
            var catLangs = await dbContext.EshopCategoryLangs.ToListAsync();
            var catShops = await dbContext.EshopCategoryShops.ToListAsync();
            var groups = await dbContext.EshopCategoryGroups.ToListAsync();

            foreach (var c in cats)
            {

                Blazor.Shop.Model.LogicalEntities.Category cat = new Model.LogicalEntities.Category();
                cat.CategoryInfo = c;
                cat.CategoryLangs = catLangs.Where(t => t.IdCategory == c.IdCategory).ToList();
                cat.CategoryShops = catShops.Where(t => t.IdCategory == c.IdCategory).ToList();
                cat.GroupInfos = groups.Where(t => t.IdCategory == c.IdCategory).ToList();
                categories.Add(cat);
            }
            
            return categories;
        }

        public async Task<Model.LogicalEntities.Category> GetEmptyRootCategory(CancellationToken cancellationToken = default)
        {
            Model.LogicalEntities.Category category = new();
            category.CategoryInfo = new();
            category.CategoryInfo.RedirectType = "";
            category.CategoryInfo.Active = 1;
            category.CategoryInfo.DateAdd = DateTime.Now;
            category.CategoryInfo.DateUpd = DateTime.Now;
            category.CategoryInfo.IsRootCategory = 1;

            category.CategoryShops = new List<EshopCategoryShop>();
            category.CategoryLangs = new List<EshopCategoryLang>();
            category.GroupInfos = new List<EshopCategoryGroup>();
            return category;
        }

        public async Task<Model.LogicalEntities.Category> GetEmptyCategory(CancellationToken cancellationToken = default)
        {
            Model.LogicalEntities.Category category = new();
            category.CategoryInfo = new();
            category.CategoryInfo.RedirectType = "";
            category.CategoryInfo.Active = 1;
            category.CategoryInfo.DateAdd = DateTime.Now;
            category.CategoryInfo.DateUpd = DateTime.Now;
            category.CategoryInfo.IsRootCategory = 0;
            
            category.CategoryShops = new List<EshopCategoryShop>();
            category.CategoryLangs = new List<EshopCategoryLang>();
            category.GroupInfos = new List<EshopCategoryGroup>();
            return category;
        }

        public async Task<Model.LogicalEntities.Category> GetCategory(long id, CancellationToken cancellationToken = default)
        {
            await using var dbContext = await _contextFactory.CreateDbContextAsync(cancellationToken);
            Model.LogicalEntities.Category category = new();
            var cat = await dbContext.EshopCategories.FirstOrDefaultAsync(t => t.IdCategory == id);
            var catLang = await dbContext.EshopCategoryLangs.Where(t => t.IdCategory == id).ToListAsync();
            var catShop = await dbContext.EshopCategoryShops.Where(t => t.IdCategory == id).ToListAsync();
            var group = await dbContext.EshopCategoryGroups.Where(t => t.IdCategory == id).ToListAsync();
            
            if(cat == null)
            {
                return category;
            }

            category.CategoryInfo = cat;
            category.CategoryLangs = catLang;
            category.CategoryShops = catShop;
            category.GroupInfos = group;
            return category;
        }


        public async Task<bool> AddCategory(Model.LogicalEntities.Category category, CancellationToken cancellationToken = default)
        {
            await using var dbContext = await _contextFactory.CreateDbContextAsync(cancellationToken);
            var cat = dbContext.EshopCategories.Add(category.CategoryInfo);
            dbContext.EshopCategoryLangs.AddRange(category.CategoryLangs);
            dbContext.EshopCategoryShops.AddRange(category.CategoryShops);
            dbContext.EshopCategoryGroups.AddRange(category.GroupInfos);
            await dbContext.SaveChangesAsync();
            return true;
        }

        public async Task<bool> SaveCategory(Model.LogicalEntities.Category category, CancellationToken cancellationToken = default)
        {
            await using var dbContext = await _contextFactory.CreateDbContextAsync(cancellationToken);
            if (category.CategoryInfo.IdCategory == 0)
            {
                var dbCategory = dbContext.EshopCategories.Add(category.CategoryInfo);
                await dbContext.SaveChangesAsync();
                foreach (var uiItem in category.CategoryLangs)
                {
                    uiItem.IdCategory = category.CategoryInfo.IdCategory;
                    dbContext.EshopCategoryLangs.Add(uiItem);
                }
                await dbContext.SaveChangesAsync();
                foreach (var uiItem in category.GroupInfos)
                {
                    uiItem.IdCategory = category.CategoryInfo.IdCategory;
                    dbContext.EshopCategoryGroups.Add(uiItem);
                }
                await dbContext.SaveChangesAsync();
                foreach (var uiItem in category.CategoryShops)
                {
                    uiItem.IdCategory = (int)category.CategoryInfo.IdCategory;
                    dbContext.EshopCategoryShops.Add(uiItem);
                }
                await dbContext.SaveChangesAsync();
                return true;
            }

            var cat = await dbContext.EshopCategories.FirstOrDefaultAsync(t => t.IdCategory == category.CategoryInfo.IdCategory);
            
            if(cat == null)
            {
                return false;
            }

            var catLang = await dbContext.EshopCategoryLangs.Where(t => t.IdCategory == category.CategoryInfo.IdCategory).ToListAsync();
            var catShop = await dbContext.EshopCategoryShops.Where(t => t.IdCategory == category.CategoryInfo.IdCategory).ToListAsync();
            var group = await dbContext.EshopCategoryGroups.Where(t => t.IdCategory == category.CategoryInfo.IdCategory).ToListAsync();

            cat.IsRootCategory = category.CategoryInfo.IsRootCategory;
            cat.DateUpd = category.CategoryInfo.DateUpd;
            cat.LevelDepth = category.CategoryInfo.LevelDepth;
            cat.Active = category.CategoryInfo.Active;
            cat.DateAdd = category.CategoryInfo.DateAdd;
            cat.IdParent = category.CategoryInfo.IdParent;
            cat.IdShopDefault = category.CategoryInfo.IdShopDefault;
            cat.IdTypeRedirected = category.CategoryInfo.IdTypeRedirected;
            cat.Nleft = category.CategoryInfo.Nleft;
            cat.Nright = category.CategoryInfo.Nright;
            cat.Position = category.CategoryInfo.Position;
            cat.RedirectType = category.CategoryInfo.RedirectType;


            foreach (var item in catLang)
            {
                var uiItem = category.CategoryLangs.FirstOrDefault(t => t.IdLang == item.IdLang && t.IdShop == item.IdShop);
                if(uiItem != null)
                {
                    item.LinkRewrite = uiItem.LinkRewrite;
                    item.AdditionalDescription = uiItem.AdditionalDescription;
                    item.Description = uiItem.Description;
                    item.MetaDescription = uiItem.MetaDescription;
                    item.MetaTitle = uiItem.MetaTitle;
                    item.Name = uiItem.Name;
                }
            }
            foreach(var item in group)
            {
                if(category.GroupInfos.FirstOrDefault(t=>t.IdGroup == item.IdGroup) == null)
                {
                    dbContext.EshopCategoryGroups.Remove(item);
                }
            }

            foreach(var grp in category.GroupInfos) 
            {
                if(await dbContext.EshopCategoryGroups.FirstOrDefaultAsync(t=>t.IdGroup == grp.IdGroup && t.IdCategory == grp.IdCategory) == null)
                {
                    dbContext.EshopCategoryGroups.Add(grp);
                }
            }


            foreach (var item in catShop)
            {
                var uiItem = category.CategoryShops.FirstOrDefault(t => t.IdShop == item.IdShop);
                if(uiItem != null)
                {
                    item.Position = uiItem.Position;
                }
            }

            dbContext.SaveChanges();
            return true;   
        }

        public async Task<bool> DeleteCategory(long id, CancellationToken cancellationToken = default)
        {
            await using var dbContext = await _contextFactory.CreateDbContextAsync(cancellationToken);
            var cat = await dbContext.EshopCategories.FirstOrDefaultAsync(t => t.IdCategory == id);
            var catLang = await dbContext.EshopCategoryLangs.FirstOrDefaultAsync(t => t.IdCategory == id);
            var catShop = await dbContext.EshopCategoryShops.FirstOrDefaultAsync(t => t.IdCategory == id);
            var group = await dbContext.EshopCategoryGroups.FirstOrDefaultAsync(t => t.IdCategory == id);
            if(cat != null)
            {
                cat.Active = 0;
            }
            await dbContext.SaveChangesAsync();
            return true;
        }
    }
}

