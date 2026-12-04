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
            var cats = dbContext.EshopCategories.Where(t => t.Active == 1 && t.IdParent != 0).ToList();
            var catLangs = dbContext.EshopCategoryLangs.ToList();
            var catShops = dbContext.EshopCategoryShops.ToList();
            var groups = dbContext.EshopCategoryGroups.ToList();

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
            var cat = dbContext.EshopCategories.FirstOrDefault(t => t.IdCategory == id);
            var catLang = dbContext.EshopCategoryLangs.Where(t => t.IdCategory == id).ToList();
            var catShop = dbContext.EshopCategoryShops.Where(t => t.IdCategory == id).ToList();
            var group = dbContext.EshopCategoryGroups.Where(t => t.IdCategory == id).ToList();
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
            dbContext.SaveChanges();
            return true;
        }

        public async Task<bool> SaveCategory(Model.LogicalEntities.Category category, CancellationToken cancellationToken = default)
        {
            await using var dbContext = await _contextFactory.CreateDbContextAsync(cancellationToken);
            if (category.CategoryInfo.IdCategory == 0)
            {
                var dbCategory = dbContext.EshopCategories.Add(category.CategoryInfo);
                dbContext.SaveChanges();
                foreach (var uiItem in category.CategoryLangs)
                {
                    uiItem.IdCategory = category.CategoryInfo.IdCategory;
                    dbContext.EshopCategoryLangs.Add(uiItem);
                }
                dbContext.SaveChanges();
                foreach (var uiItem in category.GroupInfos)
                {
                    uiItem.IdCategory = category.CategoryInfo.IdCategory;
                    dbContext.EshopCategoryGroups.Add(uiItem);
                }
                dbContext.SaveChanges();
                foreach (var uiItem in category.CategoryShops)
                {
                    uiItem.IdCategory = (int)category.CategoryInfo.IdCategory;
                    dbContext.EshopCategoryShops.Add(uiItem);
                }
                dbContext.SaveChanges();
                return true;
            }

            var cat = dbContext.EshopCategories.FirstOrDefault(t => t.IdCategory == category.CategoryInfo.IdCategory);
            var catLang = dbContext.EshopCategoryLangs.Where(t => t.IdCategory == category.CategoryInfo.IdCategory).ToList();
            var catShop = dbContext.EshopCategoryShops.Where(t => t.IdCategory == category.CategoryInfo.IdCategory).ToList();
            var group = dbContext.EshopCategoryGroups.Where(t => t.IdCategory == category.CategoryInfo.IdCategory).ToList();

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
                item.LinkRewrite = uiItem.LinkRewrite;
                item.AdditionalDescription = uiItem.AdditionalDescription;
                item.Description = uiItem.Description;
                item.MetaDescription = uiItem.MetaDescription;
                item.MetaTitle = uiItem.MetaTitle;
                item.Name = uiItem.Name;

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
                if(dbContext.EshopCategoryGroups.FirstOrDefault(t=>t.IdGroup == grp.IdGroup && t.IdCategory == grp.IdCategory) == null)
                {
                    dbContext.EshopCategoryGroups.Add(grp);
                }
            }


            foreach (var item in catShop)
            {
                var uiItem = category.CategoryShops.FirstOrDefault(t => t.IdShop == item.IdShop);
                item.Position = uiItem.Position;
            }

            dbContext.SaveChanges();
            return true;   
        }

        public async Task<bool> DeleteCategory(long id, CancellationToken cancellationToken = default)
        {
            await using var dbContext = await _contextFactory.CreateDbContextAsync(cancellationToken);
            var cat = dbContext.EshopCategories.FirstOrDefault(t => t.IdCategory == id);
            var catLang = dbContext.EshopCategoryLangs.FirstOrDefault(t => t.IdCategory == id);
            var catShop = dbContext.EshopCategoryShops.FirstOrDefault(t => t.IdCategory == id);
            var group = dbContext.EshopCategoryGroups.FirstOrDefault(t => t.IdCategory == id);

            cat.Active = 0;
            dbContext.SaveChanges();
            return true;
        }
    }
}

