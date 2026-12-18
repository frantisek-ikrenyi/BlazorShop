using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;

namespace Blazor.Shop.Model.Db.Models;

public enum DbDialect { MySql, SqlServer, PostgreSQL, Oracle, SqlLite }

public sealed class DbDialectOptions
{
    public DbDialect Dialect { get; set; } 
}



public partial class EshopContext : DbContext
{
    private readonly DbDialect _dialect;


    public EshopContext(DbContextOptions<EshopContext> options, IOptions<DbDialectOptions> dialect)
        : base(options)
    {
        _dialect = dialect.Value.Dialect;
    }

    public virtual DbSet<EshopAccess> EshopAccesses { get; set; }

    public virtual DbSet<EshopAccessory> EshopAccessories { get; set; }

    public virtual DbSet<EshopAddress> EshopAddresses { get; set; }

    public virtual DbSet<EshopAddressFormat> EshopAddressFormats { get; set; }

    public virtual DbSet<EshopAdminFilter> EshopAdminFilters { get; set; }

    public virtual DbSet<EshopAlias> EshopAliases { get; set; }

    public virtual DbSet<EshopApiClient> EshopApiClients { get; set; }

    public virtual DbSet<EshopAttachment> EshopAttachments { get; set; }

    public virtual DbSet<EshopAttachmentLang> EshopAttachmentLangs { get; set; }

    public virtual DbSet<EshopAttribute> EshopAttributes { get; set; }

    public virtual DbSet<EshopAttributeGroup> EshopAttributeGroups { get; set; }

    public virtual DbSet<EshopAttributeGroupLang> EshopAttributeGroupLangs { get; set; }

    public virtual DbSet<EshopAttributeGroupShop> EshopAttributeGroupShops { get; set; }

    public virtual DbSet<EshopAttributeLang> EshopAttributeLangs { get; set; }

    public virtual DbSet<EshopAttributeShop> EshopAttributeShops { get; set; }

    public virtual DbSet<EshopAuthorizationRole> EshopAuthorizationRoles { get; set; }

    public virtual DbSet<EshopCarrier> EshopCarriers { get; set; }

    public virtual DbSet<EshopCarrierGroup> EshopCarrierGroups { get; set; }

    public virtual DbSet<EshopCarrierLang> EshopCarrierLangs { get; set; }

    public virtual DbSet<EshopCarrierShop> EshopCarrierShops { get; set; }

    public virtual DbSet<EshopCarrierTaxRulesGroupShop> EshopCarrierTaxRulesGroupShops { get; set; }

    public virtual DbSet<EshopCarrierZone> EshopCarrierZones { get; set; }

    public virtual DbSet<EshopCart> EshopCarts { get; set; }

    public virtual DbSet<EshopCartCartRule> EshopCartCartRules { get; set; }

    public virtual DbSet<EshopCartProduct> EshopCartProducts { get; set; }

    public virtual DbSet<EshopCartRule> EshopCartRules { get; set; }

    public virtual DbSet<EshopCartRuleCarrier> EshopCartRuleCarriers { get; set; }

    public virtual DbSet<EshopCartRuleCombination> EshopCartRuleCombinations { get; set; }

    public virtual DbSet<EshopCartRuleCountry> EshopCartRuleCountries { get; set; }

    public virtual DbSet<EshopCartRuleGroup> EshopCartRuleGroups { get; set; }

    public virtual DbSet<EshopCartRuleLang> EshopCartRuleLangs { get; set; }

    public virtual DbSet<EshopCartRuleProductRule> EshopCartRuleProductRules { get; set; }

    public virtual DbSet<EshopCartRuleProductRuleGroup> EshopCartRuleProductRuleGroups { get; set; }

    public virtual DbSet<EshopCartRuleProductRuleValue> EshopCartRuleProductRuleValues { get; set; }

    public virtual DbSet<EshopCartRuleShop> EshopCartRuleShops { get; set; }

    public virtual DbSet<EshopCategory> EshopCategories { get; set; }

    public virtual DbSet<EshopCategoryGroup> EshopCategoryGroups { get; set; }

    public virtual DbSet<EshopCategoryLang> EshopCategoryLangs { get; set; }

    public virtual DbSet<EshopCategoryProduct> EshopCategoryProducts { get; set; }

    public virtual DbSet<EshopCategoryShop> EshopCategoryShops { get; set; }

    public virtual DbSet<EshopCm> EshopCms { get; set; }

    public virtual DbSet<EshopCmsCategory> EshopCmsCategories { get; set; }

    public virtual DbSet<EshopCmsCategoryLang> EshopCmsCategoryLangs { get; set; }

    public virtual DbSet<EshopCmsCategoryShop> EshopCmsCategoryShops { get; set; }

    public virtual DbSet<EshopCmsLang> EshopCmsLangs { get; set; }

    public virtual DbSet<EshopCmsRole> EshopCmsRoles { get; set; }

    public virtual DbSet<EshopCmsRoleLang> EshopCmsRoleLangs { get; set; }

    public virtual DbSet<EshopCmsShop> EshopCmsShops { get; set; }

    public virtual DbSet<EshopConfiguration> EshopConfigurations { get; set; }

    public virtual DbSet<EshopConfigurationKpi> EshopConfigurationKpis { get; set; }

    public virtual DbSet<EshopConfigurationKpiLang> EshopConfigurationKpiLangs { get; set; }

    public virtual DbSet<EshopConfigurationLang> EshopConfigurationLangs { get; set; }

    public virtual DbSet<EshopConnection> EshopConnections { get; set; }

    public virtual DbSet<EshopConnectionsPage> EshopConnectionsPages { get; set; }

    public virtual DbSet<EshopConnectionsSource> EshopConnectionsSources { get; set; }

    public virtual DbSet<EshopContact> EshopContacts { get; set; }

    public virtual DbSet<EshopContactLang> EshopContactLangs { get; set; }

    public virtual DbSet<EshopContactShop> EshopContactShops { get; set; }

    public virtual DbSet<EshopCountry> EshopCountries { get; set; }

    public virtual DbSet<EshopCountryLang> EshopCountryLangs { get; set; }

    public virtual DbSet<EshopCountryShop> EshopCountryShops { get; set; }

    public virtual DbSet<EshopCurrency> EshopCurrencies { get; set; }

    public virtual DbSet<EshopCurrencyLang> EshopCurrencyLangs { get; set; }

    public virtual DbSet<EshopCurrencyShop> EshopCurrencyShops { get; set; }

    public virtual DbSet<EshopCustomer> EshopCustomers { get; set; }

    public virtual DbSet<EshopCustomerGroup> EshopCustomerGroups { get; set; }

    public virtual DbSet<EshopCustomerMessage> EshopCustomerMessages { get; set; }

    public virtual DbSet<EshopCustomerMessageSyncImap> EshopCustomerMessageSyncImaps { get; set; }

    public virtual DbSet<EshopCustomerSession> EshopCustomerSessions { get; set; }

    public virtual DbSet<EshopCustomerThread> EshopCustomerThreads { get; set; }

    public virtual DbSet<EshopCustomization> EshopCustomizations { get; set; }

    public virtual DbSet<EshopCustomizationField> EshopCustomizationFields { get; set; }

    public virtual DbSet<EshopCustomizationFieldLang> EshopCustomizationFieldLangs { get; set; }

    public virtual DbSet<EshopCustomizedDatum> EshopCustomizedData { get; set; }

    public virtual DbSet<EshopDateRange> EshopDateRanges { get; set; }

    public virtual DbSet<EshopDelivery> EshopDeliveries { get; set; }

    public virtual DbSet<EshopEmployee> EshopEmployees { get; set; }

    public virtual DbSet<EshopEmployeeSession> EshopEmployeeSessions { get; set; }

    public virtual DbSet<EshopEmployeeShop> EshopEmployeeShops { get; set; }

    public virtual DbSet<EshopEshopImageDatum> EshopEshopImageData { get; set; }

    public virtual DbSet<EshopEshopSessionUser> EshopEshopSessionUsers { get; set; }

    public virtual DbSet<EshopFeature> EshopFeatures { get; set; }

    public virtual DbSet<EshopFeatureFlag> EshopFeatureFlags { get; set; }

    public virtual DbSet<EshopFeatureLang> EshopFeatureLangs { get; set; }

    public virtual DbSet<EshopFeatureProduct> EshopFeatureProducts { get; set; }

    public virtual DbSet<EshopFeatureShop> EshopFeatureShops { get; set; }

    public virtual DbSet<EshopFeatureValue> EshopFeatureValues { get; set; }

    public virtual DbSet<EshopFeatureValueLang> EshopFeatureValueLangs { get; set; }

    public virtual DbSet<EshopGender> EshopGenders { get; set; }

    public virtual DbSet<EshopGenderLang> EshopGenderLangs { get; set; }

    public virtual DbSet<EshopGroup> EshopGroups { get; set; }

    public virtual DbSet<EshopGroupLang> EshopGroupLangs { get; set; }

    public virtual DbSet<EshopGroupReduction> EshopGroupReductions { get; set; }

    public virtual DbSet<EshopGroupShop> EshopGroupShops { get; set; }

    public virtual DbSet<EshopGuest> EshopGuests { get; set; }

    public virtual DbSet<EshopHomePageSlider> EshopHomePageSliders { get; set; }

    public virtual DbSet<EshopHomePageSliderImage> EshopHomePageSliderImages { get; set; }

    public virtual DbSet<EshopHomePageSliderImageLang> EshopHomePageSliderImageLangs { get; set; }

    public virtual DbSet<EshopHomePageSliderShop> EshopHomePageSliderShops { get; set; }
    
    public virtual DbSet<EshopHook> EshopHooks { get; set; }

    public virtual DbSet<EshopHookAlias> EshopHookAliases { get; set; }

    public virtual DbSet<EshopHookModule> EshopHookModules { get; set; }

    public virtual DbSet<EshopHookModuleException> EshopHookModuleExceptions { get; set; }

    public virtual DbSet<EshopImage> EshopImages { get; set; }

    public virtual DbSet<EshopImageLang> EshopImageLangs { get; set; }

    public virtual DbSet<EshopImageShop> EshopImageShops { get; set; }

    public virtual DbSet<EshopImageType> EshopImageTypes { get; set; }

    public virtual DbSet<EshopImportMatch> EshopImportMatches { get; set; }

    public virtual DbSet<EshopLang> EshopLangs { get; set; }

    public virtual DbSet<EshopLangShop> EshopLangShops { get; set; }

    public virtual DbSet<EshopLog> EshopLogs { get; set; }

    public virtual DbSet<EshopMail> EshopMails { get; set; }

    public virtual DbSet<EshopManufacturer> EshopManufacturers { get; set; }

    public virtual DbSet<EshopManufacturerLang> EshopManufacturerLangs { get; set; }

    public virtual DbSet<EshopManufacturerShop> EshopManufacturerShops { get; set; }

    public virtual DbSet<EshopMemcachedServer> EshopMemcachedServers { get; set; }

    public virtual DbSet<EshopMessage> EshopMessages { get; set; }

    public virtual DbSet<EshopMessageReaded> EshopMessageReadeds { get; set; }

    public virtual DbSet<EshopMetaLang> EshopMetaLangs { get; set; }

    public virtual DbSet<EshopMetum> EshopMeta { get; set; }

    public virtual DbSet<EshopModule> EshopModules { get; set; }

    public virtual DbSet<EshopModuleAccess> EshopModuleAccesses { get; set; }

    public virtual DbSet<EshopModuleCarrier> EshopModuleCarriers { get; set; }

    public virtual DbSet<EshopModuleCountry> EshopModuleCountries { get; set; }

    public virtual DbSet<EshopModuleCurrency> EshopModuleCurrencies { get; set; }

    public virtual DbSet<EshopModuleGroup> EshopModuleGroups { get; set; }

    public virtual DbSet<EshopModuleHistory> EshopModuleHistories { get; set; }

    public virtual DbSet<EshopModulePreference> EshopModulePreferences { get; set; }

    public virtual DbSet<EshopModuleShop> EshopModuleShops { get; set; }

    public virtual DbSet<EshopMutation> EshopMutations { get; set; }

    public virtual DbSet<EshopOperatingSystem> EshopOperatingSystems { get; set; }

    public virtual DbSet<EshopOrder> EshopOrders { get; set; }

    public virtual DbSet<EshopOrderCarrier> EshopOrderCarriers { get; set; }

    public virtual DbSet<EshopOrderCartRule> EshopOrderCartRules { get; set; }

    public virtual DbSet<EshopOrderDetail> EshopOrderDetails { get; set; }

    public virtual DbSet<EshopOrderDetailTax> EshopOrderDetailTaxes { get; set; }

    public virtual DbSet<EshopOrderHistory> EshopOrderHistories { get; set; }

    public virtual DbSet<EshopOrderInvoice> EshopOrderInvoices { get; set; }

    public virtual DbSet<EshopOrderInvoicePayment> EshopOrderInvoicePayments { get; set; }

    public virtual DbSet<EshopOrderInvoiceTax> EshopOrderInvoiceTaxes { get; set; }

    public virtual DbSet<EshopOrderMessage> EshopOrderMessages { get; set; }

    public virtual DbSet<EshopOrderMessageLang> EshopOrderMessageLangs { get; set; }

    public virtual DbSet<EshopOrderPayment> EshopOrderPayments { get; set; }

    public virtual DbSet<EshopOrderReturn> EshopOrderReturns { get; set; }

    public virtual DbSet<EshopOrderReturnDetail> EshopOrderReturnDetails { get; set; }

    public virtual DbSet<EshopOrderReturnState> EshopOrderReturnStates { get; set; }

    public virtual DbSet<EshopOrderReturnStateLang> EshopOrderReturnStateLangs { get; set; }

    public virtual DbSet<EshopOrderSlip> EshopOrderSlips { get; set; }

    public virtual DbSet<EshopOrderSlipDetail> EshopOrderSlipDetails { get; set; }

    public virtual DbSet<EshopOrderState> EshopOrderStates { get; set; }

    public virtual DbSet<EshopOrderStateLang> EshopOrderStateLangs { get; set; }

    public virtual DbSet<EshopPack> EshopPacks { get; set; }

    public virtual DbSet<EshopPage> EshopPages { get; set; }

    public virtual DbSet<EshopPageType> EshopPageTypes { get; set; }

    public virtual DbSet<EshopPageViewed> EshopPageVieweds { get; set; }

    public virtual DbSet<EShopProductTab> EshopProductsProductTabs { get; set; }

    public virtual DbSet<EShopProductTabLang> EshopProductTabLangs { get; set; }

    public virtual DbSet<EshopProduct> EshopProducts { get; set; }

    public virtual DbSet<EshopProductAttachment> EshopProductAttachments { get; set; }

    public virtual DbSet<EshopProductAttribute> EshopProductAttributes { get; set; }

    public virtual DbSet<EshopProductAttributeCombination> EshopProductAttributeCombinations { get; set; }

    public virtual DbSet<EshopProductAttributeImage> EshopProductAttributeImages { get; set; }

    public virtual DbSet<EshopProductAttributeLang> EshopProductAttributeLangs { get; set; }

    public virtual DbSet<EshopProductAttributeShop> EshopProductAttributeShops { get; set; }

    public virtual DbSet<EshopProductCarrier> EshopProductCarriers { get; set; }

    public virtual DbSet<EshopProductCountryTax> EshopProductCountryTaxes { get; set; }

    public virtual DbSet<EshopProductDownload> EshopProductDownloads { get; set; }

    public virtual DbSet<EshopProductGroupReductionCache> EshopProductGroupReductionCaches { get; set; }

    public virtual DbSet<EshopProductLang> EshopProductLangs { get; set; }

    public virtual DbSet<EshopProductSale> EshopProductSales { get; set; }

    public virtual DbSet<EshopProductShop> EshopProductShops { get; set; }

    public virtual DbSet<EshopProductSupplier> EshopProductSuppliers { get; set; }

    public virtual DbSet<EshopProductTag> EshopProductTags { get; set; }

    public virtual DbSet<EshopProfile> EshopProfiles { get; set; }

    public virtual DbSet<EshopProfileLang> EshopProfileLangs { get; set; }

    public virtual DbSet<EshopQuickAccess> EshopQuickAccesses { get; set; }

    public virtual DbSet<EshopQuickAccessLang> EshopQuickAccessLangs { get; set; }

    public virtual DbSet<EshopRangePrice> EshopRangePrices { get; set; }

    public virtual DbSet<EshopRangeWeight> EshopRangeWeights { get; set; }

    public virtual DbSet<EshopRequestSql> EshopRequestSqls { get; set; }

    public virtual DbSet<EshopRequiredField> EshopRequiredFields { get; set; }

    public virtual DbSet<EshopRisk> EshopRisks { get; set; }

    public virtual DbSet<EshopRiskLang> EshopRiskLangs { get; set; }

    public virtual DbSet<EshopSearchEngine> EshopSearchEngines { get; set; }

    public virtual DbSet<EshopSearchIndex> EshopSearchIndices { get; set; }

    public virtual DbSet<EshopSearchWord> EshopSearchWords { get; set; }

    public virtual DbSet<EshopShop> EshopShops { get; set; }

    public virtual DbSet<EshopShopGroup> EshopShopGroups { get; set; }

    public virtual DbSet<EshopShopUrl> EshopShopUrls { get; set; }

    public virtual DbSet<EshopSmartyCache> EshopSmartyCaches { get; set; }

    public virtual DbSet<EshopSmartyLastFlush> EshopSmartyLastFlushes { get; set; }

    public virtual DbSet<EshopSmartyLazyCache> EshopSmartyLazyCaches { get; set; }

    public virtual DbSet<EshopSpecificPrice> EshopSpecificPrices { get; set; }

    public virtual DbSet<EshopSpecificPricePriority> EshopSpecificPricePriorities { get; set; }

    public virtual DbSet<EshopSpecificPriceRule> EshopSpecificPriceRules { get; set; }

    public virtual DbSet<EshopSpecificPriceRuleCondition> EshopSpecificPriceRuleConditions { get; set; }

    public virtual DbSet<EshopSpecificPriceRuleConditionGroup> EshopSpecificPriceRuleConditionGroups { get; set; }

    public virtual DbSet<EshopState> EshopStates { get; set; }

    public virtual DbSet<EshopStock> EshopStocks { get; set; }

    public virtual DbSet<EshopStockAvailable> EshopStockAvailables { get; set; }

    public virtual DbSet<EshopStockMvt> EshopStockMvts { get; set; }

    public virtual DbSet<EshopStockMvtReason> EshopStockMvtReasons { get; set; }

    public virtual DbSet<EshopStockMvtReasonLang> EshopStockMvtReasonLangs { get; set; }

    public virtual DbSet<EshopStore> EshopStores { get; set; }

    public virtual DbSet<EshopStoreLang> EshopStoreLangs { get; set; }

    public virtual DbSet<EshopStoreShop> EshopStoreShops { get; set; }

    public virtual DbSet<EshopSupplier> EshopSuppliers { get; set; }

    public virtual DbSet<EshopSupplierLang> EshopSupplierLangs { get; set; }

    public virtual DbSet<EshopSupplierShop> EshopSupplierShops { get; set; }

    public virtual DbSet<EshopSupplyOrder> EshopSupplyOrders { get; set; }

    public virtual DbSet<EshopSupplyOrderDetail> EshopSupplyOrderDetails { get; set; }

    public virtual DbSet<EshopSupplyOrderHistory> EshopSupplyOrderHistories { get; set; }

    public virtual DbSet<EshopSupplyOrderReceiptHistory> EshopSupplyOrderReceiptHistories { get; set; }

    public virtual DbSet<EshopSupplyOrderState> EshopSupplyOrderStates { get; set; }

    public virtual DbSet<EshopSupplyOrderStateLang> EshopSupplyOrderStateLangs { get; set; }

    public virtual DbSet<EshopTab> EshopTabs { get; set; }

    public virtual DbSet<EshopTabLang> EshopTabLangs { get; set; }

    public virtual DbSet<EshopTabModulePreference> EshopTabModulePreferences { get; set; }

    public virtual DbSet<EshopTag> EshopTags { get; set; }

    public virtual DbSet<EshopTagCount> EshopTagCounts { get; set; }

    public virtual DbSet<EshopTax> EshopTaxes { get; set; }

    public virtual DbSet<EshopTaxLang> EshopTaxLangs { get; set; }

    public virtual DbSet<EshopTaxRule> EshopTaxRules { get; set; }

    public virtual DbSet<EshopTaxRulesGroup> EshopTaxRulesGroups { get; set; }

    public virtual DbSet<EshopTaxRulesGroupShop> EshopTaxRulesGroupShops { get; set; }

    public virtual DbSet<EshopTimezone> EshopTimezones { get; set; }

    public virtual DbSet<EshopTranslation> EshopTranslations { get; set; }

    public virtual DbSet<EshopWarehouse> EshopWarehouses { get; set; }

    public virtual DbSet<EshopWarehouseCarrier> EshopWarehouseCarriers { get; set; }

    public virtual DbSet<EshopWarehouseProductLocation> EshopWarehouseProductLocations { get; set; }

    public virtual DbSet<EshopWarehouseShop> EshopWarehouseShops { get; set; }

    public virtual DbSet<EshopWebBrowser> EshopWebBrowsers { get; set; }

    public virtual DbSet<EshopWebserviceAccount> EshopWebserviceAccounts { get; set; }

    public virtual DbSet<EshopWebserviceAccountShop> EshopWebserviceAccountShops { get; set; }

    public virtual DbSet<EshopWebservicePermission> EshopWebservicePermissions { get; set; }

    public virtual DbSet<EshopZone> EshopZones { get; set; }

    public virtual DbSet<EshopZoneShop> EshopZoneShops { get; set; }

    public virtual DbSet<EshopStoreWarehouse> EshopStoreWarehouses => Set<EshopStoreWarehouse>();
    public virtual DbSet<EshopStockTransfer> EshopStockTransfers => Set<EshopStockTransfer>();
    public virtual DbSet<EshopStockTransferDetail> EshopStockTransferDetails => Set<EshopStockTransferDetail>();
    public virtual DbSet<EshopStockTransferState> EshopStockTransferStates => Set<EshopStockTransferState>();
    public virtual DbSet<EshopStockTransferStateLang> EshopStockTransferStateLangs => Set<EshopStockTransferStateLang>();
    public virtual DbSet<EshopStockTransferHistory> EshopStockTransferHistories => Set<EshopStockTransferHistory>();
    public virtual DbSet<EshopStockTransferShipment> EshopStockTransferShipments => Set<EshopStockTransferShipment>();
    public virtual DbSet<EshopStockTransferShipmentDetail> EshopStockTransferShipmentDetails => Set<EshopStockTransferShipmentDetail>();
    public virtual DbSet<EshopStockTransferReceipt> EshopStockTransferReceipts => Set<EshopStockTransferReceipt>();
    public virtual DbSet<EshopStockTransferReceiptDetail> EshopStockTransferReceiptDetails => Set<EshopStockTransferReceiptDetail>();
    public virtual DbSet<EshopStockReservation> EshopStockReservations => Set<EshopStockReservation>();

    public virtual DbSet<EshopServiceType> EshopServiceTypes => Set<EshopServiceType>();
    public virtual DbSet<EshopServiceTypeLang> EshopServiceTypeLangs => Set<EshopServiceTypeLang>();
    public virtual DbSet<EshopProductService> EshopProductServices => Set<EshopProductService>();
    public virtual DbSet<EshopProductServiceLink> EshopProductServiceLinks => Set<EshopProductServiceLink>();
    public virtual DbSet<EshopProductServiceShop> EshopProductServiceShops => Set<EshopProductServiceShop>();
    public virtual DbSet<EshopCartProductService> EshopCartProductServices => Set<EshopCartProductService>();
    public virtual DbSet<EshopOrderDetailService> EshopOrderDetailServices => Set<EshopOrderDetailService>();
    public virtual DbSet<EshopProductServiceLang> EshopProductServiceLangs => Set<EshopProductServiceLang>();
    public virtual DbSet<EshopProductServicePriceRange> EshopProductServicePriceRanges => Set<EshopProductServicePriceRange>();
    public virtual DbSet<EshopOrderDetailServiceTax> EshopOrderDetailServiceTaxes => Set<EshopOrderDetailServiceTax>();
    public virtual DbSet<EshopProductWarranty> EshopProductWarranties => Set<EshopProductWarranty>();
    public virtual DbSet<EshopWarrantyClaim> EshopWarrantyClaims => Set<EshopWarrantyClaim>();


    private static void ConfigureProductServices(ModelBuilder modelBuilder)
    {

        modelBuilder.Entity<EshopCartProduct>(entity =>
        {
            entity.Property(x => x.IdCartLine).HasColumnName("id_cart_line").ValueGeneratedNever();
            entity.HasAlternateKey(x => new { x.IdCart, x.IdCartLine }).HasName("ak_svc_cart_line");
        });

        modelBuilder.Entity<EshopServiceType>(entity =>
        {
            entity.HasKey(x => x.IdServiceType).HasName("pk_svc_ty");
            entity.ToTable("eshop_service_type");
            entity.HasIndex(x => x.Code).IsUnique().HasDatabaseName("ux_svc_ty");
            entity.Property(x => x.IdServiceType).HasColumnName("id_service_type").ValueGeneratedOnAdd();
            entity.Property(x => x.Code).HasColumnName("code").HasMaxLength(64);
            entity.Property(x => x.Active).HasColumnName("active");
            entity.Property(x => x.Position).HasColumnName("position");
            entity.Property(x => x.DateAdd).HasColumnName("date_add");
            entity.Property(x => x.DateUpd).HasColumnName("date_upd");
        });

        modelBuilder.Entity<EshopServiceTypeLang>(entity =>
        {
            entity.HasKey(x => new { x.IdServiceType, x.IdLang }).HasName("pk_svc_tl");
            entity.ToTable("eshop_service_type_lang");
            entity.Property(x => x.IdServiceType).HasColumnName("id_service_type");
            entity.HasOne(x => x.ServiceType).WithMany(x => x.ServiceTypeLangs)
                .HasForeignKey(x => x.IdServiceType).OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_svc_tl_0");
            entity.Property(x => x.IdLang).HasColumnName("id_lang");
            entity.HasIndex(x => x.IdLang).HasDatabaseName("ix_svc_tl_1");
        
            entity.Property(x => x.Name).HasColumnName("name").HasMaxLength(255);
            entity.Property(x => x.Description).HasColumnName("description");
        });

        modelBuilder.Entity<EshopProductService>(entity =>
        {
            entity.HasKey(x => x.IdProductService).HasName("pk_svc_ps");
            entity.Property(x => x.IdProductService).HasColumnName("id_product_service").ValueGeneratedOnAdd();

            entity.Property(x => x.IdServiceType).HasColumnName("id_service_type");
            entity.HasIndex(x => x.IdServiceType).HasDatabaseName("ix_svc_ps_2");
            entity.HasOne(x => x.ServiceType).WithMany(x => x.ProductServices)
                .HasForeignKey(x => x.IdServiceType).OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_svc_ps_2");
            entity.Property(x => x.DurationMonths).HasColumnName("duration_months");
            entity.Property(x => x.PricingType).HasColumnName("pricing_type").HasConversion<short>();
            entity.Property(x => x.Percentage).HasColumnName("percentage").HasPrecision(10, 6);
            entity.Property(x => x.AllowStandalone).HasColumnName("allow_standalone");
            entity.Property(x => x.QuantityMode).HasColumnName("quantity_mode").HasConversion<short>();
            entity.Property(x => x.RequiresSerialNumber).HasColumnName("requires_serial_number");
            entity.Property(x => x.Active).HasColumnName("active");
            entity.Property(x => x.DateAdd).HasColumnName("date_add");
            entity.Property(x => x.DateUpd).HasColumnName("date_upd");
        });

        modelBuilder.Entity<EshopProductServiceLink>(entity =>
        {
            entity.HasKey(x => x.IdProductServiceLink).HasName("pk_svc_pl");
            entity.ToTable("eshop_product_service_link");
            entity.Property(x => x.IdProductServiceLink).HasColumnName("id_product_service_link").ValueGeneratedOnAdd();
            entity.Property(x => x.IdProduct).HasColumnName("id_product");
            entity.HasIndex(x => x.IdProduct).HasDatabaseName("ix_svc_pl_1");
            entity.HasOne(x => x.Product).WithMany()
                .HasForeignKey(x => x.IdProduct).OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_svc_pl_1");
            entity.Property(x => x.IdProductAttribute).HasColumnName("id_product_attribute");
            entity.Property(x => x.IdProductService).HasColumnName("id_product_service");
            entity.HasIndex(x => x.IdProductService).HasDatabaseName("ix_svc_pl_3");
            entity.HasOne(x => x.ProductService).WithMany(x => x.ProductServiceLinks)
                .HasForeignKey(x => x.IdProductService).OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_svc_pl_3");
            entity.Property(x => x.ExclusiveGroup).HasColumnName("exclusive_group").HasMaxLength(64);
            entity.Property(x => x.Required).HasColumnName("required");
            entity.Property(x => x.Recommended).HasColumnName("recommended");
            entity.Property(x => x.Position).HasColumnName("position");
            entity.Property(x => x.Active).HasColumnName("active");
            entity.HasIndex(x => new { x.IdProduct, x.IdProductAttribute, x.IdProductService }).IsUnique().HasDatabaseName("ux_svc_offer");
        });

        modelBuilder.Entity<EshopProductServiceShop>(entity =>
        {
            entity.HasKey(x => new { x.IdProductService, x.IdShop }).HasName("pk_svc_sh");

            entity.Property(x => x.IdProductService).HasColumnName("id_product_service");
            entity.HasOne(x => x.ProductService).WithMany(x => x.ProductServiceShops)
                .HasForeignKey(x => x.IdProductService).OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_svc_sh_0");
            entity.Property(x => x.IdShop).HasColumnName("id_shop");
            entity.HasIndex(x => x.IdShop).HasDatabaseName("ix_svc_sh_1");

            entity.Property(x => x.Active).HasColumnName("active");
            entity.Property(x => x.IdTaxRulesGroup).HasColumnName("id_tax_rules_group");
            entity.Property(x => x.Percentage).HasColumnName("percentage").HasPrecision(10, 6);
            entity.Property(x => x.Price).HasColumnName("price").HasPrecision(10, 6);
            entity.Property(x => x.MinimumProductPrice).HasColumnName("minimum_product_price").HasPrecision(20, 6);
            entity.Property(x => x.MaximumProductPrice).HasColumnName("maximum_product_price").HasPrecision(20, 6);
        });

        modelBuilder.Entity<EshopCartProductService>(entity =>
        {
            entity.HasKey(e => e.IdCartProductService)
                .HasName("pk_eshop_cart_product_service");

            entity.ToTable("eshop_cart_product_service");

            entity.HasIndex(e => e.IdCart)
                .HasDatabaseName("ix_ecps_cart");

            entity.HasIndex(e => e.IdParentCartLine)
                .HasDatabaseName("ix_ecps_parent_line");

            entity.Property(e => e.IdCartProductService)
                .HasColumnName("id_cart_product_service")
                .ValueGeneratedOnAdd();

            entity.Property(e => e.IdCart)
                .HasColumnName("id_cart")
                .HasMaxLength(255)
                .IsRequired();

            entity.Property(e => e.IdParentCartLine)
                .HasColumnName("id_parent_cart_line")
                .IsRequired();

            entity.Property(e => e.Quantity)
                .HasColumnName("quantity")
                .HasDefaultValue(1);

            entity.Property(e => e.UnitPriceTaxExcl)
                .HasColumnName("unit_price_tax_excl")
                .HasPrecision(20, 6)
                .HasDefaultValue(0m);

            entity.Property(e => e.UnitPriceTaxIncl)
                .HasColumnName("unit_price_tax_incl")
                .HasPrecision(20, 6)
                .HasDefaultValue(0m);

            entity.Property(e => e.DateAdd)
                .HasColumnName("date_add")
                .IsRequired();

            entity.Property(e => e.DateUpd)
                .HasColumnName("date_upd")
                .IsRequired();

         

            entity.HasOne(e => e.ProductServiceLink)
                .WithMany()
                .HasForeignKey("IdProductServiceLink")
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_ecps_service_link");

            entity.Property<long>("IdProductServiceLink")
                .HasColumnName("id_product_service_link")
                .IsRequired();
        });

        modelBuilder.Entity<EshopOrderDetailService>(entity =>
        {
            entity.HasKey(x => x.IdOrderDetailService).HasName("pk_svc_od");

            entity.HasIndex(x => x.IdOrderDetailServiceLine).IsUnique().HasDatabaseName("ux_svc_od");
            entity.Property(x => x.IdOrderDetailService).HasColumnName("id_order_detail_service").ValueGeneratedOnAdd();
            entity.Property(x => x.IdOrderDetailParent).HasColumnName("id_order_detail_parent");
            entity.HasIndex(x => x.IdOrderDetailParent).HasDatabaseName("ix_svc_od_1");
            entity.HasOne(x => x.OrderDetailParent).WithMany()
                .HasForeignKey(x => x.IdOrderDetailParent).OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_svc_od_1");
            entity.Property(x => x.IdOrderDetailServiceLine).HasColumnName("id_order_detail_service_line");
            entity.HasOne(x => x.OrderDetailServiceLine).WithMany()
                .HasForeignKey(x => x.IdOrderDetailServiceLine).OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_svc_od_2");
            entity.Property(x => x.IdProductService).HasColumnName("id_product_service");
            entity.HasIndex(x => x.IdProductService).HasDatabaseName("ix_svc_od_3");
            entity.HasOne(x => x.ProductService).WithMany(x => x.OrderDetailServices)
                .HasForeignKey(x => x.IdProductService).OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_svc_od_3");
            entity.Property(x => x.DurationMonths).HasColumnName("duration_months");
            entity.Property(x => x.Quantity).HasColumnName("quantity");
            entity.Property(x => x.ServiceName).HasColumnName("service_name").HasMaxLength(255);
            entity.Property(x => x.Terms).HasColumnName("terms");
            entity.Property(x => x.DateAdd).HasColumnName("date_add");
        });

        modelBuilder.Entity<EshopProductWarranty>(entity =>
        {
            entity.HasKey(x => x.IdProductWarranty).HasName("pk_svc_pw");

            entity.HasIndex(x => x.WarrantyNumber).IsUnique().HasDatabaseName("ux_svc_pw");
            entity.Property(x => x.IdProductWarranty).HasColumnName("id_product_warranty").ValueGeneratedOnAdd();
            entity.Property(x => x.IdOrderDetailService).HasColumnName("id_order_detail_service");
            entity.HasIndex(x => x.IdOrderDetailService).HasDatabaseName("ix_svc_pw_1");
            entity.HasOne(x => x.OrderDetailService).WithMany(x => x.ProductWarranties)
                .HasForeignKey(x => x.IdOrderDetailService).OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_svc_pw_1");
            entity.Property(x => x.IdOrderDetail).HasColumnName("id_order_detail");
            entity.HasIndex(x => x.IdOrderDetail).HasDatabaseName("ix_svc_pw_2");
            entity.HasOne(x => x.OrderDetail).WithMany()
                .HasForeignKey(x => x.IdOrderDetail).OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_svc_pw_2");
            entity.Property(x => x.IdCustomer).HasColumnName("id_customer");
            entity.HasIndex(x => x.IdCustomer).HasDatabaseName("ix_svc_pw_3");
            entity.HasOne(x => x.Customer).WithMany()
                .HasForeignKey(x => x.IdCustomer).OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_svc_pw_3");
            entity.Property(x => x.SerialNumber).HasColumnName("serial_number").HasMaxLength(128);
            entity.Property(x => x.WarrantyNumber).HasColumnName("warranty_number").HasMaxLength(64);
            entity.Property(x => x.WarrantyType).HasColumnName("warranty_type").HasConversion<short>();
            entity.Property(x => x.DateStart).HasColumnName("date_start");
            entity.Property(x => x.DateEnd).HasColumnName("date_end");
            entity.Property(x => x.Status).HasColumnName("status").HasConversion<short>();
            entity.Property(x => x.DateAdd).HasColumnName("date_add");
            entity.Property(x => x.DateUpd).HasColumnName("date_upd");
        });

        modelBuilder.Entity<EshopWarrantyClaim>(entity =>
        {
            entity.HasKey(x => x.IdWarrantyClaim).HasName("pk_svc_wc");

            entity.HasIndex(x => x.ClaimNumber).IsUnique().HasDatabaseName("ux_svc_wc");
            entity.Property(x => x.IdWarrantyClaim).HasColumnName("id_warranty_claim").ValueGeneratedOnAdd();
            entity.Property(x => x.IdProductWarranty).HasColumnName("id_product_warranty");
            entity.HasIndex(x => x.IdProductWarranty).HasDatabaseName("ix_svc_wc_1");
            entity.HasOne(x => x.ProductWarranty).WithMany(x => x.WarrantyClaims)
                .HasForeignKey(x => x.IdProductWarranty).OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_svc_wc_1");
            entity.Property(x => x.ClaimNumber).HasColumnName("claim_number").HasMaxLength(64);
            entity.Property(x => x.Status).HasColumnName("status").HasConversion<short>();
            entity.Property(x => x.Description).HasColumnName("description");
            entity.Property(x => x.Resolution).HasColumnName("resolution");
            entity.Property(x => x.DateSubmitted).HasColumnName("date_submitted");
            entity.Property(x => x.DateResolved).HasColumnName("date_resolved");
            entity.Property(x => x.DateAdd).HasColumnName("date_add");
            entity.Property(x => x.DateUpd).HasColumnName("date_upd");
        });

        modelBuilder.Entity<EshopOrderDetailServiceTax>(entity =>
        {
            entity.HasKey(e => new { e.IdOrderDetailService, e.IdTax })
                .HasName("pk_eshop_order_detail_service_tax");

            entity.ToTable("eshop_order_detail_service_tax");

            entity.HasIndex(e => e.IdTax)
                .HasDatabaseName("ix_eodst_tax");

            entity.Property(e => e.IdOrderDetailService)
                .HasColumnName("id_order_detail_service");

            entity.Property(e => e.IdTax)
                .HasColumnName("id_tax");

            entity.Property(e => e.Rate)
                .HasColumnName("rate")
                .HasPrecision(10, 4)
                .HasDefaultValue(0m);

            entity.Property(e => e.TaxableAmount)
                .HasColumnName("taxable_amount")
                .HasPrecision(20, 6)
                .HasDefaultValue(0m);

            entity.Property(e => e.UnitAmount)
                .HasColumnName("unit_amount")
                .HasPrecision(20, 6)
                .HasDefaultValue(0m);

            entity.Property(e => e.TotalAmount)
                .HasColumnName("total_amount")
                .HasPrecision(20, 6)
                .HasDefaultValue(0m);

            entity.Property(e => e.Position)
                .HasColumnName("position")
                .HasDefaultValue(0);

            entity.HasOne(e => e.OrderDetailService)
                .WithMany()
                .HasForeignKey(e => e.IdOrderDetailService)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("fk_eodst_order_detail_service");

            entity.HasOne(e => e.Tax)
                .WithMany()
                .HasForeignKey(e => e.IdTax)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_eodst_tax");
        });

        modelBuilder.Entity<EshopProductServiceLang>(entity =>
        {
            entity.HasKey(e => new { e.IdProductService, e.IdLang })
                .HasName("pk_eshop_product_service_lang");

            entity.ToTable("eshop_product_service_lang");

            entity.HasIndex(e => e.IdLang)
                .HasDatabaseName("ix_epsl_lang");

            entity.Property(e => e.IdProductService)
                .HasColumnName("id_product_service");

            entity.Property(e => e.IdLang)
                .HasColumnName("id_lang");

            entity.Property(e => e.Name)
                .HasColumnName("name")
                .HasMaxLength(255)
                .IsRequired();

            entity.Property(e => e.Description)
                .HasColumnName("description");

            entity.Property(e => e.DescriptionShort)
                .HasColumnName("description_short");

            entity.Property(e => e.Terms)
                .HasColumnName("terms");

            entity.HasOne(e => e.ProductService)
                .WithMany()
                .HasForeignKey(e => e.IdProductService)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("fk_epsl_product_service");
        });
    }

    private static void ConfigureStockTransfers(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<EshopStoreWarehouse>(entity =>
        {
            entity.HasKey(x => new { x.IdStore, x.IdWarehouse }).HasName("pk_st_sw");
            entity.ToTable("eshop_store_warehouse");
            entity.HasIndex(x => x.IdWarehouse).IsUnique().HasDatabaseName("ux_st_sw");
            entity.Property(x => x.IdStore).HasColumnName("id_store");
            entity.Property(x => x.IdWarehouse).HasColumnName("id_warehouse");
            entity.Property(x => x.IsDefault).HasColumnName("is_default");
            entity.Property(x => x.AllowPickup).HasColumnName("allow_pickup");
            entity.Property(x => x.AllowShipping).HasColumnName("allow_shipping");
            entity.Property(x => x.AllowPosSale).HasColumnName("allow_pos_sale");
            entity.Property(x => x.Active).HasColumnName("active");
            entity.Property(x => x.DateAdd).HasColumnName("date_add");
            entity.Property(x => x.DateUpd).HasColumnName("date_upd");
        });

        modelBuilder.Entity<EshopStockTransfer>(entity =>
        {
            entity.HasKey(x => x.IdStockTransfer).HasName("pk_st_tr");
            entity.HasIndex(x => x.Reference).IsUnique().HasDatabaseName("ux_st_tr");
            entity.Property(x => x.IdStockTransfer).HasColumnName("id_stock_transfer").ValueGeneratedOnAdd();
            entity.Property(x => x.IdWarehouseFrom).HasColumnName("id_warehouse_from");
            entity.HasIndex(x => x.IdWarehouseFrom).HasDatabaseName("ix_st_tr_1");
         
            entity.Property(x => x.IdWarehouseTo).HasColumnName("id_warehouse_to");
            entity.HasIndex(x => x.IdWarehouseTo).HasDatabaseName("ix_st_tr_2");
           
            entity.Property(x => x.IdStockTransferState).HasColumnName("id_stock_transfer_state");
            entity.HasIndex(x => x.IdStockTransferState).HasDatabaseName("ix_st_tr_3");
           
            entity.Property(x => x.IdEmployee).HasColumnName("id_employee");
            entity.HasIndex(x => x.IdEmployee).HasDatabaseName("ix_st_tr_4");
           
            entity.Property(x => x.IdEmployeeApproved).HasColumnName("id_employee_approved");
            entity.HasIndex(x => x.IdEmployeeApproved).HasDatabaseName("ix_st_tr_5");
           
            entity.Property(x => x.IdCurrency).HasColumnName("id_currency");
            entity.HasIndex(x => x.IdCurrency).HasDatabaseName("ix_st_tr_6");
           
            entity.Property(x => x.Reference).HasColumnName("reference").HasMaxLength(64);
            entity.Property(x => x.Priority).HasColumnName("priority");
            entity.Property(x => x.DateExpected).HasColumnName("date_expected");
            entity.Property(x => x.DateApproved).HasColumnName("date_approved");
            entity.Property(x => x.DateCompleted).HasColumnName("date_completed");
            entity.Property(x => x.DateCancelled).HasColumnName("date_cancelled");
            entity.Property(x => x.Note).HasColumnName("note");
            entity.Property(x => x.Version).HasColumnName("version").IsConcurrencyToken();
            entity.Property(x => x.DateAdd).HasColumnName("date_add");
            entity.Property(x => x.DateUpd).HasColumnName("date_upd");
        });

        modelBuilder.Entity<EshopStockTransferDetail>(entity =>
        {
            entity.HasKey(x => x.IdStockTransferDetail).HasName("pk_st_td");
            entity.Property(x => x.IdStockTransferDetail).HasColumnName("id_stock_transfer_detail").ValueGeneratedOnAdd();
            entity.Property(x => x.IdStockTransfer).HasColumnName("id_stock_transfer");
            entity.HasIndex(x => x.IdStockTransfer).HasDatabaseName("ix_st_td_1");
         
            entity.Property(x => x.IdProduct).HasColumnName("id_product");
            entity.HasIndex(x => x.IdProduct).HasDatabaseName("ix_st_td_2");
       
            entity.Property(x => x.IdProductAttribute).HasColumnName("id_product_attribute");
            entity.Property(x => x.Reference).HasColumnName("reference").HasMaxLength(64);
            entity.Property(x => x.ProductName).HasColumnName("product_name").HasMaxLength(255);
            entity.Property(x => x.Ean13).HasColumnName("ean13").HasMaxLength(13);
            entity.Property(x => x.Quantity).HasColumnName("quantity");
            entity.Property(x => x.QuantityApproved).HasColumnName("quantity_approved");
            entity.Property(x => x.QuantityCancelled).HasColumnName("quantity_cancelled");
            entity.Property(x => x.UnitCost).HasColumnName("unit_cost").HasPrecision(20, 6);
            entity.Property(x => x.Note).HasColumnName("note");
            entity.Property(x => x.DateAdd).HasColumnName("date_add");
            entity.Property(x => x.DateUpd).HasColumnName("date_upd");
        });

        modelBuilder.Entity<EshopStockTransferState>(entity =>
        {
            entity.HasKey(x => x.IdStockTransferState).HasName("pk_st_ts");
            entity.ToTable("eshop_stock_transfer_state");
            entity.HasIndex(x => x.Code).IsUnique().HasDatabaseName("ux_st_ts");
            entity.Property(x => x.IdStockTransferState).HasColumnName("id_stock_transfer_state").ValueGeneratedNever();
            entity.Property(x => x.Code).HasColumnName("code").HasMaxLength(50);
            entity.Property(x => x.Color).HasColumnName("color").HasMaxLength(7);
            entity.Property(x => x.Editable).HasColumnName("editable");
            entity.Property(x => x.IsFinal).HasColumnName("is_final");
            entity.Property(x => x.Active).HasColumnName("active");
            entity.Property(x => x.Position).HasColumnName("position");
            entity.HasData(
                new { IdStockTransferState = 1L, Code = "DRAFT", Color = "#9E9E9E", Editable = true, IsFinal = false, Active = true, Position = 1 },
                new { IdStockTransferState = 2L, Code = "PENDING_APPROVAL", Color = "#FF9800", Editable = false, IsFinal = false, Active = true, Position = 2 },
                new { IdStockTransferState = 3L, Code = "APPROVED", Color = "#2196F3", Editable = false, IsFinal = false, Active = true, Position = 3 },
                new { IdStockTransferState = 4L, Code = "RESERVED", Color = "#3F51B5", Editable = false, IsFinal = false, Active = true, Position = 4 },
                new { IdStockTransferState = 5L, Code = "PARTIALLY_DISPATCHED", Color = "#673AB7", Editable = false, IsFinal = false, Active = true, Position = 5 },
                new { IdStockTransferState = 6L, Code = "IN_TRANSIT", Color = "#9C27B0", Editable = false, IsFinal = false, Active = true, Position = 6 },
                new { IdStockTransferState = 7L, Code = "PARTIALLY_RECEIVED", Color = "#009688", Editable = false, IsFinal = false, Active = true, Position = 7 },
                new { IdStockTransferState = 8L, Code = "RECEIVED", Color = "#4CAF50", Editable = false, IsFinal = false, Active = true, Position = 8 },
                new { IdStockTransferState = 9L, Code = "COMPLETED", Color = "#2E7D32", Editable = false, IsFinal = true, Active = true, Position = 9 },
                new { IdStockTransferState = 10L, Code = "CANCELLED", Color = "#F44336", Editable = false, IsFinal = true, Active = true, Position = 10 },
                new { IdStockTransferState = 11L, Code = "REJECTED", Color = "#D32F2F", Editable = false, IsFinal = true, Active = true, Position = 11 },
                new { IdStockTransferState = 12L, Code = "DISCREPANCY", Color = "#FF5722", Editable = false, IsFinal = false, Active = true, Position = 12 });
        });

        modelBuilder.Entity<EshopStockTransferStateLang>(entity =>
        {
            entity.HasKey(x => new { x.IdStockTransferState, x.IdLang }).HasName("pk_st_tl");
            entity.ToTable("eshop_stock_transfer_state_lang");
            entity.Property(x => x.IdStockTransferState).HasColumnName("id_stock_transfer_state");
          
            entity.Property(x => x.IdLang).HasColumnName("id_lang");
            entity.HasIndex(x => x.IdLang).HasDatabaseName("ix_st_tl_1");
         
            entity.Property(x => x.Name).HasColumnName("name").HasMaxLength(128);
            entity.Property(x => x.Description).HasColumnName("description");
        });

        modelBuilder.Entity<EshopStockTransferHistory>(entity =>
        {
            entity.HasKey(x => x.IdStockTransferHistory).HasName("pk_st_th");
            entity.ToTable("eshop_stock_transfer_history");
            entity.Property(x => x.IdStockTransferHistory).HasColumnName("id_stock_transfer_history").ValueGeneratedOnAdd();
            entity.Property(x => x.IdStockTransfer).HasColumnName("id_stock_transfer");
            entity.HasIndex(x => x.IdStockTransfer).HasDatabaseName("ix_st_th_1");
           
            entity.Property(x => x.IdStockTransferState).HasColumnName("id_stock_transfer_state");
            entity.HasIndex(x => x.IdStockTransferState).HasDatabaseName("ix_st_th_2");
         
            entity.Property(x => x.IdEmployee).HasColumnName("id_employee");
            entity.HasIndex(x => x.IdEmployee).HasDatabaseName("ix_st_th_3");
          
            entity.Property(x => x.Note).HasColumnName("note");
            entity.Property(x => x.DateAdd).HasColumnName("date_add");
        });

        modelBuilder.Entity<EshopStockTransferShipment>(entity =>
        {
            entity.HasKey(x => x.IdStockTransferShipment).HasName("pk_st_sh");
            entity.HasIndex(x => x.Reference).IsUnique().HasDatabaseName("ux_st_sh");
            entity.Property(x => x.IdStockTransferShipment).HasColumnName("id_stock_transfer_shipment").ValueGeneratedOnAdd();
            entity.Property(x => x.IdStockTransfer).HasColumnName("id_stock_transfer");
            entity.HasIndex(x => x.IdStockTransfer).HasDatabaseName("ix_st_sh_1");
          
            entity.Property(x => x.Reference).HasColumnName("reference").HasMaxLength(64);
            entity.Property(x => x.IdEmployee).HasColumnName("id_employee");
            entity.HasIndex(x => x.IdEmployee).HasDatabaseName("ix_st_sh_3");
          
            entity.Property(x => x.IdCarrier).HasColumnName("id_carrier");
            entity.HasIndex(x => x.IdCarrier).HasDatabaseName("ix_st_sh_4");
           
            entity.Property(x => x.TrackingNumber).HasColumnName("tracking_number").HasMaxLength(128);
            entity.Property(x => x.ShippingCost).HasColumnName("shipping_cost").HasPrecision(20, 6);
            entity.Property(x => x.DateDispatched).HasColumnName("date_dispatched");
            entity.Property(x => x.DateExpected).HasColumnName("date_expected");
            entity.Property(x => x.Note).HasColumnName("note");
            entity.Property(x => x.DateAdd).HasColumnName("date_add");
        });

        modelBuilder.Entity<EshopStockTransferShipmentDetail>(entity =>
        {
            entity.HasKey(x => x.IdStockTransferShipmentDetail).HasName("pk_st_sd");
            entity.Property(x => x.IdStockTransferShipmentDetail).HasColumnName("id_stock_transfer_shipment_detail").ValueGeneratedOnAdd();
            entity.Property(x => x.IdStockTransferShipment).HasColumnName("id_stock_transfer_shipment");
            entity.HasIndex(x => x.IdStockTransferShipment).HasDatabaseName("ix_st_sd_1");
          
            entity.Property(x => x.IdStockTransferDetail).HasColumnName("id_stock_transfer_detail");
            entity.HasIndex(x => x.IdStockTransferDetail).HasDatabaseName("ix_st_sd_2");
           
            entity.Property(x => x.IdStock).HasColumnName("id_stock");
            entity.HasIndex(x => x.IdStock).HasDatabaseName("ix_st_sd_3");
          
            entity.Property(x => x.Quantity).HasColumnName("quantity");
            entity.Property(x => x.UnitCost).HasColumnName("unit_cost").HasPrecision(20, 6);
            entity.Property(x => x.BatchNumber).HasColumnName("batch_number").HasMaxLength(64);
            entity.Property(x => x.ExpiryDate).HasColumnName("expiry_date");
            entity.Property(x => x.DateAdd).HasColumnName("date_add");
        });

        modelBuilder.Entity<EshopStockTransferReceipt>(entity =>
        {
            entity.HasKey(x => x.IdStockTransferReceipt).HasName("pk_st_rc");
            entity.ToTable("eshop_stock_transfer_receipt");
            entity.HasIndex(x => x.Reference).IsUnique().HasDatabaseName("ux_st_rc");
            entity.Property(x => x.IdStockTransferReceipt).HasColumnName("id_stock_transfer_receipt").ValueGeneratedOnAdd();
            entity.Property(x => x.IdStockTransferShipment).HasColumnName("id_stock_transfer_shipment");
            entity.HasIndex(x => x.IdStockTransferShipment).HasDatabaseName("ix_st_rc_1");
           
            entity.Property(x => x.Reference).HasColumnName("reference").HasMaxLength(64);
            entity.Property(x => x.IdEmployee).HasColumnName("id_employee");
            entity.HasIndex(x => x.IdEmployee).HasDatabaseName("ix_st_rc_3");
          
            entity.Property(x => x.DateReceived).HasColumnName("date_received");
            entity.Property(x => x.Note).HasColumnName("note");
            entity.Property(x => x.DateAdd).HasColumnName("date_add");
        });

        modelBuilder.Entity<EshopStockTransferReceiptDetail>(entity =>
        {
            entity.HasKey(x => x.IdStockTransferReceiptDetail).HasName("pk_st_rd");
            entity.Property(x => x.IdStockTransferReceiptDetail).HasColumnName("id_stock_transfer_receipt_detail").ValueGeneratedOnAdd();
            entity.Property(x => x.IdStockTransferReceipt).HasColumnName("id_stock_transfer_receipt");
            entity.HasIndex(x => x.IdStockTransferReceipt).HasDatabaseName("ix_st_rd_1");
         
            entity.Property(x => x.IdStockTransferShipmentDetail).HasColumnName("id_stock_transfer_shipment_detail");
            entity.HasIndex(x => x.IdStockTransferShipmentDetail).HasDatabaseName("ix_st_rd_2");
          
            entity.Property(x => x.IdStock).HasColumnName("id_stock");
            entity.HasIndex(x => x.IdStock).HasDatabaseName("ix_st_rd_3");
          
            entity.Property(x => x.QuantityReceived).HasColumnName("quantity_received");
            entity.Property(x => x.QuantityDamaged).HasColumnName("quantity_damaged");
            entity.Property(x => x.QuantityLost).HasColumnName("quantity_lost");
            entity.Property(x => x.Note).HasColumnName("note");
            entity.Property(x => x.DateAdd).HasColumnName("date_add");
        });

        modelBuilder.Entity<EshopStockReservation>(entity =>
        {
            entity.HasKey(x => x.IdStockReservation).HasName("pk_st_rs");

            entity.Property(x => x.IdStockReservation).HasColumnName("id_stock_reservation").ValueGeneratedOnAdd();
            entity.Property(x => x.IdStock).HasColumnName("id_stock");
            entity.HasIndex(x => x.IdStock).HasDatabaseName("ix_st_rs_1");

            entity.Property(x => x.IdStockTransferDetail).HasColumnName("id_stock_transfer_detail");
            entity.HasIndex(x => x.IdStockTransferDetail).HasDatabaseName("ix_st_rs_2");
          
            entity.Property(x => x.IdOrderDetail).HasColumnName("id_order_detail");
            entity.HasIndex(x => x.IdOrderDetail).HasDatabaseName("ix_st_rs_3");
        
            entity.Property(x => x.Quantity).HasColumnName("quantity");
            entity.Property(x => x.QuantityConsumed).HasColumnName("quantity_consumed");
            entity.Property(x => x.QuantityReleased).HasColumnName("quantity_released");
            entity.Property(x => x.DateExpiration).HasColumnName("date_expiration");
            entity.Property(x => x.Version).HasColumnName("version").IsConcurrencyToken();
            entity.Property(x => x.DateAdd).HasColumnName("date_add");
            entity.Property(x => x.DateUpd).HasColumnName("date_upd");
        });

        modelBuilder.Entity<EshopProductServicePriceRange>(entity =>
        {
            entity.ToTable("eshop_product_service_price_range");

            entity.HasKey(e => e.IdProductServicePriceRange);

            entity.Property(e => e.IdProductServicePriceRange)
                .HasColumnName("id_product_service_price_range")
                .ValueGeneratedOnAdd();

            entity.Property(e => e.IdProductService)
                .HasColumnName("id_product_service");

            entity.Property(e => e.IdShop)
                .HasColumnName("id_shop");

            entity.Property(e => e.IdCurrency)
                .HasColumnName("id_currency");

            entity.Property(e => e.PriceFrom)
                .HasColumnName("price_from")
                .HasPrecision(20, 6);

            entity.Property(e => e.PriceTo)
                .HasColumnName("price_to")
                .HasPrecision(20, 6);

            entity.Property(e => e.ServicePrice)
                .HasColumnName("service_price")
                .HasPrecision(20, 6);

            entity.Property(e => e.Active)
                .HasColumnName("active");

            entity.Property(e => e.DateAdd)
                .HasColumnName("date_add");

            entity.Property(e => e.DateUpd)
                .HasColumnName("date_upd");

            entity.HasIndex(e => new
            {
                e.IdProductService,
                e.IdShop,
                e.IdCurrency,
                e.PriceFrom
            })
            .IsUnique()
            .HasDatabaseName("ux_service_price_range");

            entity.HasOne(e => e.ProductServiceShop);

            entity.HasOne(e => e.Currency)
                .WithMany()
                .HasForeignKey(e => e.IdCurrency)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_price_range_currency");
        });
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        {

            var dateTimeStr = _dialect switch
            {
                DbDialect.MySql => "CURRENT_TIMESTAMP(6)",
                DbDialect.SqlServer => "(getdate())",
                DbDialect.PostgreSQL => "timestamp without time zone",
                DbDialect.Oracle => "TIMESTAMP(6)",
                DbDialect.SqlLite => "CURRENT_TIMESTAMP",
                _ => throw new NotSupportedException()
            };

            var dateTimeType = _dialect switch
            {
                DbDialect.MySql => "datetime(6)",
                DbDialect.SqlServer => "datetime2",
                DbDialect.PostgreSQL => "timestamp without time zone",
                DbDialect.Oracle => "TIMESTAMP(7)",
                DbDialect.SqlLite => "TEXT",
                _ => throw new NotSupportedException()
            };

            var normalizedNameNotNull = _dialect switch
            {

                DbDialect.MySql => "[NormalizedName] IS NOT NULL",
                DbDialect.SqlServer => "[NormalizedName] IS NOT NULL",
                DbDialect.PostgreSQL => "\"NormalizedName\" IS NOT NULL",
                DbDialect.Oracle => "\"NormalizedName\" IS NOT NULL",
                DbDialect.SqlLite => "NormalizedName IS NOT NULL",
                _ => throw new NotSupportedException()
            };

            var normalizedUserNameNotNull = _dialect switch
            {

                DbDialect.MySql => "[NormalizedUserName] IS NOT NULL",
                DbDialect.SqlServer => "[NormalizedUserName] IS NOT NULL",
                DbDialect.PostgreSQL => "\"NormalizedUserName\" IS NOT NULL",
                DbDialect.Oracle => "\"NormalizedUserName\" IS NOT NULL",
                DbDialect.SqlLite => "NormalizedUserName IS NOT NULL",
                _ => throw new NotSupportedException()
            };


            modelBuilder.Entity<EshopAccess>(entity =>
            {
                entity.HasKey(e => new { e.IdProfile, e.IdAuthorizationRole }).HasName("PK_eshop_access_id_profile");

                entity.ToTable("eshop_access", "eshop");

                entity.HasIndex(e => e.IdProfile, "IDX_564352A15FCA037F");

                entity.HasIndex(e => e.IdAuthorizationRole, "IDX_564352A18C6DE0E5");

                entity.Property(e => e.IdProfile).HasColumnName("id_profile");
                entity.Property(e => e.IdAuthorizationRole).HasColumnName("id_authorization_role");
            });

            modelBuilder.Entity<EshopAccessory>(entity =>
            {
                entity.HasKey(e => new { e.IdProduct1, e.IdProduct2 }).HasName("PK_eshop_accessory_id_product_1");

                entity.ToTable("eshop_accessory", "eshop");

                entity.Property(e => e.IdProduct1).HasColumnName("id_product_1");
                entity.Property(e => e.IdProduct2).HasColumnName("id_product_2");
            });

            modelBuilder.Entity<EshopAddress>(entity =>
            {
                entity.HasKey(e => e.IdAddress).HasName("PK_eshop_address_id_address");

                entity.ToTable("eshop_address", "eshop");

                entity.HasIndex(e => e.IdCustomer, "address_customer");

                entity.HasIndex(e => e.IdCountry, "id_country");

                entity.HasIndex(e => e.IdManufacturer, "id_manufacturer");

                entity.HasIndex(e => e.IdState, "id_state");

                entity.HasIndex(e => e.IdSupplier, "id_supplier");

                entity.HasIndex(e => e.IdWarehouse, "id_warehouse");

                entity.Property(e => e.IdAddress).HasColumnName("id_address");
                entity.Property(e => e.Active)
                    .HasDefaultValue((byte)1)
                    .HasColumnName("active");
                entity.Property(e => e.Address1)
                    .HasMaxLength(128)
                    .HasColumnName("address1");
                entity.Property(e => e.Address2)
                    .HasMaxLength(128)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("address2");
                entity.Property(e => e.Alias)
                    .HasMaxLength(32)
                    .HasColumnName("alias");
                entity.Property(e => e.City)
                    .HasMaxLength(64)
                    .HasColumnName("city");
                entity.Property(e => e.Company)
                    .HasMaxLength(255)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("company");
                entity.Property(e => e.DateAdd)
                    .HasPrecision(0)
                    .HasColumnName("date_add");
                entity.Property(e => e.DateUpd)
                    .HasPrecision(0)
                    .HasColumnName("date_upd");
                entity.Property(e => e.Deleted).HasColumnName("deleted");
                entity.Property(e => e.Dni)
                    .HasMaxLength(16)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("dni");
                entity.Property(e => e.Firstname)
                    .HasMaxLength(255)
                    .HasColumnName("firstname");
                entity.Property(e => e.IdCountry).HasColumnName("id_country");
                entity.Property(e => e.IdCustomer).HasColumnName("id_customer");
                entity.Property(e => e.IdManufacturer).HasColumnName("id_manufacturer");
                entity.Property(e => e.IdState)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("id_state");
                entity.Property(e => e.IdSupplier).HasColumnName("id_supplier");
                entity.Property(e => e.IdWarehouse).HasColumnName("id_warehouse");
                entity.Property(e => e.Lastname)
                    .HasMaxLength(255)
                    .HasColumnName("lastname");
                entity.Property(e => e.Other).HasColumnName("other");
                entity.Property(e => e.Phone)
                    .HasMaxLength(32)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("phone");
                entity.Property(e => e.PhoneMobile)
                    .HasMaxLength(32)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("phone_mobile");
                entity.Property(e => e.Postcode)
                    .HasMaxLength(12)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("postcode");
                entity.Property(e => e.VatNumber)
                    .HasMaxLength(32)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("vat_number");
            });

            modelBuilder.Entity<EshopAddressFormat>(entity =>
            {
                entity.HasKey(e => e.IdCountry).HasName("PK_eshop_address_format_id_country");

                entity.ToTable("eshop_address_format", "eshop");

                entity.Property(e => e.IdCountry)
                    .ValueGeneratedNever()
                    .HasColumnName("id_country");
                entity.Property(e => e.Format)
                    .HasMaxLength(255)
                    .HasDefaultValue("")
                    .HasColumnName("format");
            });

            modelBuilder.Entity<EshopAdminFilter>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("PK_eshop_admin_filter_id");

                entity.ToTable("eshop_admin_filter", "eshop");

                entity.HasIndex(e => new { e.Employee, e.Shop, e.Controller, e.Action, e.FilterId }, "eshop_admin_filter$admin_filter_search_id_idx").IsUnique();

                entity.Property(e => e.Id).HasColumnName("id");
                entity.Property(e => e.Action)
                    .HasMaxLength(100)
                    .HasColumnName("action");
                entity.Property(e => e.Controller)
                    .HasMaxLength(60)
                    .HasColumnName("controller");
                entity.Property(e => e.Employee).HasColumnName("employee");
                entity.Property(e => e.Filter).HasColumnName("filter");
                entity.Property(e => e.FilterId)
                    .HasMaxLength(191)
                    .HasColumnName("filter_id");
                entity.Property(e => e.Shop).HasColumnName("shop");
            });

            modelBuilder.Entity<EshopAlias>(entity =>
            {
                entity.HasKey(e => e.IdAlias).HasName("PK_eshop_alias_id_alias");

                entity.ToTable("eshop_alias", "eshop");

                entity.HasIndex(e => e.Alias, "eshop_alias$alias").IsUnique();

                entity.Property(e => e.IdAlias).HasColumnName("id_alias");
                entity.Property(e => e.Active)
                    .HasDefaultValue((short)1)
                    .HasColumnName("active");
                entity.Property(e => e.Alias)
                    .HasMaxLength(191)
                    .HasColumnName("alias");
                entity.Property(e => e.Search)
                    .HasMaxLength(255)
                    .HasColumnName("search");
            });

            modelBuilder.Entity<EshopApiClient>(entity =>
            {
                entity.HasKey(e => e.IdApiClient).HasName("PK_eshop_api_client_id_api_client");

                entity.ToTable("eshop_api_client", "eshop");

                entity.HasIndex(e => new { e.ClientId, e.ExternalIssuer }, "eshop_api_client$api_client_client_id_idx").IsUnique();

                entity.HasIndex(e => new { e.ClientName, e.ExternalIssuer }, "eshop_api_client$api_client_client_name_idx").IsUnique();

                entity.Property(e => e.IdApiClient).HasColumnName("id_api_client");
                entity.Property(e => e.ClientId)
                    .HasMaxLength(255)
                    .HasColumnName("client_id");
                entity.Property(e => e.ClientName)
                    .HasMaxLength(255)
                    .HasColumnName("client_name");
                entity.Property(e => e.ClientSecret)
                    .HasMaxLength(255)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("client_secret");
                entity.Property(e => e.Description)
                    .HasMaxLength(255)
                    .HasDefaultValue("")
                    .HasColumnName("description");
                entity.Property(e => e.Enabled).HasColumnName("enabled");
                entity.Property(e => e.ExternalIssuer)
                    .HasMaxLength(255)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("external_issuer");
                entity.Property(e => e.Lifetime)
                    .HasDefaultValue(3600)
                    .HasColumnName("lifetime");
                entity.Property(e => e.Scopes).HasColumnName("scopes");
            });

            modelBuilder.Entity<EshopAttachment>(entity =>
            {
                entity.HasKey(e => e.IdAttachment).HasName("PK_eshop_attachment_id_attachment");

                entity.ToTable("eshop_attachment", "eshop");

                entity.Property(e => e.IdAttachment).HasColumnName("id_attachment");
                entity.Property(e => e.File)
                    .HasMaxLength(40)
                    .HasColumnName("file");
                entity.Property(e => e.FileName)
                    .HasMaxLength(255)
                    .HasColumnName("file_name");
                entity.Property(e => e.FileSize).HasColumnName("file_size");
                entity.Property(e => e.Mime)
                    .HasMaxLength(128)
                    .HasColumnName("mime");
            });

            modelBuilder.Entity<EshopAttachmentLang>(entity =>
            {
                entity.HasKey(e => new { e.IdAttachment, e.IdLang }).HasName("PK_eshop_attachment_lang_id_attachment");

                entity.ToTable("eshop_attachment_lang", "eshop");

                entity.Property(e => e.IdAttachment)
                    .ValueGeneratedOnAdd()
                    .HasColumnName("id_attachment");
                entity.Property(e => e.IdLang).HasColumnName("id_lang");
                entity.Property(e => e.Description).HasColumnName("description");
                entity.Property(e => e.Name)
                    .HasMaxLength(255)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("name");
            });

            modelBuilder.Entity<EshopAttribute>(entity =>
            {
                entity.HasKey(e => e.IdAttribute).HasName("PK_eshop_attribute_id_attribute");

                entity.ToTable("eshop_attribute", "eshop");

                entity.HasIndex(e => e.IdAttributeGroup, "attribute_group");

                entity.Property(e => e.IdAttribute).HasColumnName("id_attribute");
                entity.Property(e => e.Color)
                    .HasMaxLength(32)
                    .HasColumnName("color");
                entity.Property(e => e.IdAttributeGroup).HasColumnName("id_attribute_group");
                entity.Property(e => e.Position).HasColumnName("position");
            });

            modelBuilder.Entity<EshopAttributeGroup>(entity =>
            {
                entity.HasKey(e => e.IdAttributeGroup).HasName("PK_eshop_attribute_group_id_attribute_group");

                entity.ToTable("eshop_attribute_group", "eshop");

                entity.Property(e => e.IdAttributeGroup).HasColumnName("id_attribute_group");
                entity.Property(e => e.GroupType)
                    .HasMaxLength(255)
                    .HasColumnName("group_type");
                entity.Property(e => e.IsColorGroup).HasColumnName("is_color_group");
                entity.Property(e => e.Position).HasColumnName("position");
            });

            modelBuilder.Entity<EshopAttributeGroupLang>(entity =>
            {
                entity.HasKey(e => new { e.IdAttributeGroup, e.IdLang }).HasName("PK_eshop_attribute_group_lang_id_attribute_group");

                entity.ToTable("eshop_attribute_group_lang", "eshop");

                entity.HasIndex(e => e.IdAttributeGroup, "IDX_4653726C67A664FB");

                entity.HasIndex(e => e.IdLang, "IDX_4653726CBA299860");

                entity.Property(e => e.IdAttributeGroup).HasColumnName("id_attribute_group");
                entity.Property(e => e.IdLang).HasColumnName("id_lang");
                entity.Property(e => e.Name)
                    .HasMaxLength(128)
                    .HasColumnName("name");
                entity.Property(e => e.PublicName)
                    .HasMaxLength(64)
                    .HasColumnName("public_name");
            });

            modelBuilder.Entity<EshopAttributeGroupShop>(entity =>
            {
                entity.HasKey(e => new { e.IdAttributeGroup, e.IdShop }).HasName("PK_eshop_attribute_group_shop_id_attribute_group");

                entity.ToTable("eshop_attribute_group_shop", "eshop");

                entity.HasIndex(e => e.IdShop, "IDX_DB30BAAC274A50A0");

                entity.HasIndex(e => e.IdAttributeGroup, "IDX_DB30BAAC67A664FB");

                entity.Property(e => e.IdAttributeGroup).HasColumnName("id_attribute_group");
                entity.Property(e => e.IdShop).HasColumnName("id_shop");
            });

            modelBuilder.Entity<EshopAttributeLang>(entity =>
            {
                entity.HasKey(e => new { e.IdAttribute, e.IdLang }).HasName("PK_eshop_attribute_lang_id_attribute");

                entity.ToTable("eshop_attribute_lang", "eshop");

                entity.HasIndex(e => e.IdAttribute, "IDX_3ABE46A77A4F53DC");

                entity.HasIndex(e => e.IdLang, "IDX_3ABE46A7BA299860");

                entity.Property(e => e.IdAttribute).HasColumnName("id_attribute");
                entity.Property(e => e.IdLang).HasColumnName("id_lang");
                entity.Property(e => e.Name)
                    .HasMaxLength(128)
                    .HasColumnName("name");
            });

            modelBuilder.Entity<EshopAttributeShop>(entity =>
            {
                entity.HasKey(e => new { e.IdAttribute, e.IdShop }).HasName("PK_eshop_attribute_shop_id_attribute");

                entity.ToTable("eshop_attribute_shop", "eshop");

                entity.HasIndex(e => e.IdShop, "IDX_A7DD8E67274A50A0");

                entity.HasIndex(e => e.IdAttribute, "IDX_A7DD8E677A4F53DC");

                entity.Property(e => e.IdAttribute).HasColumnName("id_attribute");
                entity.Property(e => e.IdShop).HasColumnName("id_shop");
            });

            modelBuilder.Entity<EshopAuthorizationRole>(entity =>
            {
                entity.HasKey(e => e.IdAuthorizationRole).HasName("PK_eshop_authorization_role_id_authorization_role");

                entity.ToTable("eshop_authorization_role", "eshop");

                entity.HasIndex(e => e.Slug, "eshop_authorization_role$slug").IsUnique();

                entity.Property(e => e.IdAuthorizationRole).HasColumnName("id_authorization_role");
                entity.Property(e => e.Slug)
                    .HasMaxLength(191)
                    .HasColumnName("slug");
            });

            modelBuilder.Entity<EshopCarrier>(entity =>
            {
                entity.HasKey(e => e.IdCarrier).HasName("PK_eshop_carrier_id_carrier");

                entity.ToTable("eshop_carrier", "eshop");

                entity.HasIndex(e => new { e.Deleted, e.Active }, "deleted");

                entity.HasIndex(e => new { e.IdReference, e.Deleted, e.Active }, "reference");

                entity.Property(e => e.IdCarrier).HasColumnName("id_carrier");
                entity.Property(e => e.Active).HasColumnName("active");
                entity.Property(e => e.Deleted).HasColumnName("deleted");
                entity.Property(e => e.ExternalModuleName)
                    .HasMaxLength(64)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("external_module_name");
                entity.Property(e => e.Grade)
                    .HasDefaultValue(0)
                    .HasColumnName("grade");
                entity.Property(e => e.IdReference).HasColumnName("id_reference");
                entity.Property(e => e.IsFree).HasColumnName("is_free");
                entity.Property(e => e.IsModule).HasColumnName("is_module");
                entity.Property(e => e.MaxDepth)
                    .HasDefaultValue(0)
                    .HasColumnName("max_depth");
                entity.Property(e => e.MaxHeight)
                    .HasDefaultValue(0)
                    .HasColumnName("max_height");
                entity.Property(e => e.MaxWeight)
                    .HasDefaultValue(0.000000m)
                    .HasColumnType("decimal(20, 6)")
                    .HasColumnName("max_weight");
                entity.Property(e => e.MaxWidth)
                    .HasDefaultValue(0)
                    .HasColumnName("max_width");
                entity.Property(e => e.Name)
                    .HasMaxLength(64)
                    .HasColumnName("name");
                entity.Property(e => e.NeedRange).HasColumnName("need_range");
                entity.Property(e => e.Position).HasColumnName("position");
                entity.Property(e => e.RangeBehavior).HasColumnName("range_behavior");
                entity.Property(e => e.ShippingExternal).HasColumnName("shipping_external");
                entity.Property(e => e.ShippingHandling)
                    .HasDefaultValue((byte)1)
                    .HasColumnName("shipping_handling");
                entity.Property(e => e.ShippingMethod).HasColumnName("shipping_method");
                entity.Property(e => e.Url)
                    .HasMaxLength(255)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("url");
            });

            modelBuilder.Entity<EshopCarrierGroup>(entity =>
            {
                entity.HasKey(e => new { e.IdCarrier, e.IdGroup }).HasName("PK_eshop_carrier_group_id_carrier");

                entity.ToTable("eshop_carrier_group", "eshop");

                entity.Property(e => e.IdCarrier).HasColumnName("id_carrier");
                entity.Property(e => e.IdGroup).HasColumnName("id_group");
            });

            modelBuilder.Entity<EshopCarrierLang>(entity =>
            {
                entity.HasKey(e => new { e.IdLang, e.IdShop, e.IdCarrier }).HasName("PK_eshop_carrier_lang_id_lang");

                entity.ToTable("eshop_carrier_lang", "eshop");

                entity.Property(e => e.IdLang).HasColumnName("id_lang");
                entity.Property(e => e.IdShop)
                    .HasDefaultValue(1L)
                    .HasColumnName("id_shop");
                entity.Property(e => e.IdCarrier).HasColumnName("id_carrier");
                entity.Property(e => e.Delay)
                    .HasMaxLength(512)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("delay");
            });

            modelBuilder.Entity<EshopCarrierShop>(entity =>
            {
                entity.HasKey(e => new { e.IdCarrier, e.IdShop }).HasName("PK_eshop_carrier_shop_id_carrier");

                entity.ToTable("eshop_carrier_shop", "eshop");

                entity.HasIndex(e => e.IdShop, "id_shop");

                entity.Property(e => e.IdCarrier).HasColumnName("id_carrier");
                entity.Property(e => e.IdShop).HasColumnName("id_shop");
            });

            modelBuilder.Entity<EshopCarrierTaxRulesGroupShop>(entity =>
            {
                entity.HasKey(e => new { e.IdCarrier, e.IdTaxRulesGroup, e.IdShop }).HasName("PK_eshop_carrier_tax_rules_group_shop_id_carrier");

                entity.ToTable("eshop_carrier_tax_rules_group_shop", "eshop");

                entity.Property(e => e.IdCarrier).HasColumnName("id_carrier");
                entity.Property(e => e.IdTaxRulesGroup).HasColumnName("id_tax_rules_group");
                entity.Property(e => e.IdShop).HasColumnName("id_shop");
            });

            modelBuilder.Entity<EshopCarrierZone>(entity =>
            {
                entity.HasKey(e => new { e.IdCarrier, e.IdZone }).HasName("PK_eshop_carrier_zone_id_carrier");

                entity.ToTable("eshop_carrier_zone", "eshop");

                entity.Property(e => e.IdCarrier).HasColumnName("id_carrier");
                entity.Property(e => e.IdZone).HasColumnName("id_zone");
            });

            modelBuilder.Entity<EshopCart>(entity =>
            {
                entity.HasKey(e => e.IdCart).HasName("PK_eshop_cart_id_cart");

                entity.ToTable("eshop_cart", "eshop");

                entity.HasIndex(e => e.IdCustomer, "cart_customer");

                entity.HasIndex(e => e.IdAddressDelivery, "id_address_delivery");

                entity.HasIndex(e => e.IdAddressInvoice, "id_address_invoice");

                entity.HasIndex(e => e.IdCarrier, "id_carrier");

                entity.HasIndex(e => e.IdCurrency, "id_currency");

                entity.HasIndex(e => e.IdGuest, "id_guest");

                entity.HasIndex(e => e.IdLang, "id_lang");

                entity.HasIndex(e => new { e.IdShop, e.DateAdd }, "id_shop");

                entity.HasIndex(e => new { e.IdShop, e.DateUpd }, "id_shop_2");

                entity.HasIndex(e => e.IdShopGroup, "id_shop_group");

                entity.Property(e => e.IdCart).HasColumnName("id_cart");
                entity.Property(e => e.AllowSeperatedPackage).HasColumnName("allow_seperated_package");
                entity.Property(e => e.CheckoutSessionData).HasColumnName("checkout_session_data");
                entity.Property(e => e.DateAdd)
                    .HasPrecision(0)
                    .HasColumnName("date_add");
                entity.Property(e => e.DateUpd)
                    .HasPrecision(0)
                    .HasColumnName("date_upd");
                entity.Property(e => e.DeliveryOption).HasColumnName("delivery_option");
                entity.Property(e => e.Gift).HasColumnName("gift");
                entity.Property(e => e.GiftMessage).HasColumnName("gift_message");
                entity.Property(e => e.IdAddressDelivery).HasColumnName("id_address_delivery");
                entity.Property(e => e.IdAddressInvoice).HasColumnName("id_address_invoice");
                entity.Property(e => e.IdCarrier).HasColumnName("id_carrier");
                entity.Property(e => e.IdCurrency).HasColumnName("id_currency");
                entity.Property(e => e.IdCustomer).HasColumnName("id_customer");
                entity.Property(e => e.IdGuest).HasColumnName("id_guest");
                entity.Property(e => e.IdLang).HasColumnName("id_lang");
                entity.Property(e => e.IdShop)
                    .HasDefaultValue(1L)
                    .HasColumnName("id_shop");
                entity.Property(e => e.IdShopGroup)
                    .HasDefaultValue(1L)
                    .HasColumnName("id_shop_group");
                entity.Property(e => e.MobileTheme).HasColumnName("mobile_theme");
                entity.Property(e => e.Recyclable)
                    .HasDefaultValue((byte)1)
                    .HasColumnName("recyclable");
                entity.Property(e => e.SecureKey)
                    .HasMaxLength(32)
                    .HasDefaultValue("-1")
                    .HasColumnName("secure_key");
            });

            modelBuilder.Entity<EshopCartCartRule>(entity =>
            {
                entity.HasKey(e => new { e.IdCart, e.IdCartRule }).HasName("PK_eshop_cart_cart_rule_id_cart");

                entity.ToTable("eshop_cart_cart_rule", "eshop");

                entity.HasIndex(e => e.IdCartRule, "id_cart_rule");

                entity.Property(e => e.IdCart).HasColumnName("id_cart");
                entity.Property(e => e.IdCartRule).HasColumnName("id_cart_rule");
            });

            modelBuilder.Entity<EshopCartProduct>(entity =>
            {
                entity.HasKey(e => new { e.IdCart, e.IdProduct, e.IdProductAttribute, e.IdCustomization, e.IdAddressDelivery }).HasName("PK_eshop_cart_product_id_cart");

                entity.ToTable("eshop_cart_product", "eshop");

                entity.HasIndex(e => new { e.IdCart, e.DateAdd, e.IdProduct, e.IdProductAttribute }, "id_cart_order");

                entity.HasIndex(e => e.IdProductAttribute, "id_product_attribute");

                entity.Property(e => e.IdCart).HasColumnName("id_cart");
                entity.Property(e => e.IdProduct).HasColumnName("id_product");
                entity.Property(e => e.IdProductAttribute).HasColumnName("id_product_attribute");
                entity.Property(e => e.IdCustomization).HasColumnName("id_customization");
                entity.Property(e => e.IdAddressDelivery).HasColumnName("id_address_delivery");
                entity.Property(e => e.DateAdd)
                    .HasPrecision(0)
                    .HasColumnName("date_add");
                entity.Property(e => e.IdShop)
                    .HasDefaultValue(1L)
                    .HasColumnName("id_shop");
                entity.Property(e => e.Quantity).HasColumnName("quantity");
            });

            modelBuilder.Entity<EshopCartRule>(entity =>
            {
                entity.HasKey(e => e.IdCartRule).HasName("PK_eshop_cart_rule_id_cart_rule");

                entity.ToTable("eshop_cart_rule", "eshop");

                entity.HasIndex(e => e.DateFrom, "date_from");

                entity.HasIndex(e => e.DateTo, "date_to");

                entity.HasIndex(e => new { e.GroupRestriction, e.Active, e.DateTo }, "group_restriction");

                entity.HasIndex(e => new { e.GroupRestriction, e.Active, e.Highlight, e.DateTo }, "group_restriction_2");

                entity.HasIndex(e => new { e.IdCustomer, e.Active, e.DateTo }, "id_customer");

                entity.HasIndex(e => new { e.IdCustomer, e.Active, e.Highlight, e.DateTo }, "id_customer_2");

                entity.Property(e => e.IdCartRule).HasColumnName("id_cart_rule");
                entity.Property(e => e.Active).HasColumnName("active");
                entity.Property(e => e.CarrierRestriction).HasColumnName("carrier_restriction");
                entity.Property(e => e.CartRuleRestriction).HasColumnName("cart_rule_restriction");
                entity.Property(e => e.Code)
                    .HasMaxLength(254)
                    .HasColumnName("code");
                entity.Property(e => e.CountryRestriction).HasColumnName("country_restriction");
                entity.Property(e => e.DateAdd)
                    .HasPrecision(0)
                    .HasColumnName("date_add");
                entity.Property(e => e.DateFrom)
                    .HasPrecision(0)
                    .HasColumnName("date_from");
                entity.Property(e => e.DateTo)
                    .HasPrecision(0)
                    .HasColumnName("date_to");
                entity.Property(e => e.DateUpd)
                    .HasPrecision(0)
                    .HasColumnName("date_upd");
                entity.Property(e => e.Description).HasColumnName("description");
                entity.Property(e => e.FreeShipping).HasColumnName("free_shipping");
                entity.Property(e => e.GiftProduct).HasColumnName("gift_product");
                entity.Property(e => e.GiftProductAttribute).HasColumnName("gift_product_attribute");
                entity.Property(e => e.GroupRestriction).HasColumnName("group_restriction");
                entity.Property(e => e.Highlight).HasColumnName("highlight");
                entity.Property(e => e.IdCustomer).HasColumnName("id_customer");
                entity.Property(e => e.MinimumAmount)
                    .HasColumnType("decimal(20, 6)")
                    .HasColumnName("minimum_amount");
                entity.Property(e => e.MinimumAmountCurrency).HasColumnName("minimum_amount_currency");
                entity.Property(e => e.MinimumAmountShipping).HasColumnName("minimum_amount_shipping");
                entity.Property(e => e.MinimumAmountTax).HasColumnName("minimum_amount_tax");
                entity.Property(e => e.PartialUse).HasColumnName("partial_use");
                entity.Property(e => e.Priority)
                    .HasDefaultValue(1L)
                    .HasColumnName("priority");
                entity.Property(e => e.ProductRestriction).HasColumnName("product_restriction");
                entity.Property(e => e.Quantity).HasColumnName("quantity");
                entity.Property(e => e.QuantityPerUser).HasColumnName("quantity_per_user");
                entity.Property(e => e.ReductionAmount)
                    .HasColumnType("decimal(20, 6)")
                    .HasColumnName("reduction_amount");
                entity.Property(e => e.ReductionCurrency).HasColumnName("reduction_currency");
                entity.Property(e => e.ReductionExcludeSpecial).HasColumnName("reduction_exclude_special");
                entity.Property(e => e.ReductionPercent)
                    .HasColumnType("decimal(5, 2)")
                    .HasColumnName("reduction_percent");
                entity.Property(e => e.ReductionProduct).HasColumnName("reduction_product");
                entity.Property(e => e.ReductionTax).HasColumnName("reduction_tax");
                entity.Property(e => e.ShopRestriction).HasColumnName("shop_restriction");
            });

            modelBuilder.Entity<EshopCartRuleCarrier>(entity =>
            {
                entity.HasKey(e => new { e.IdCartRule, e.IdCarrier }).HasName("PK_eshop_cart_rule_carrier_id_cart_rule");

                entity.ToTable("eshop_cart_rule_carrier", "eshop");

                entity.Property(e => e.IdCartRule).HasColumnName("id_cart_rule");
                entity.Property(e => e.IdCarrier).HasColumnName("id_carrier");
            });

            modelBuilder.Entity<EshopCartRuleCombination>(entity =>
            {
                entity.HasKey(e => new { e.IdCartRule1, e.IdCartRule2 }).HasName("PK_eshop_cart_rule_combination_id_cart_rule_1");

                entity.ToTable("eshop_cart_rule_combination", "eshop");

                entity.HasIndex(e => e.IdCartRule1, "id_cart_rule_1");

                entity.HasIndex(e => e.IdCartRule2, "id_cart_rule_2");

                entity.Property(e => e.IdCartRule1).HasColumnName("id_cart_rule_1");
                entity.Property(e => e.IdCartRule2).HasColumnName("id_cart_rule_2");
            });

            modelBuilder.Entity<EshopCartRuleCountry>(entity =>
            {
                entity.HasKey(e => new { e.IdCartRule, e.IdCountry }).HasName("PK_eshop_cart_rule_country_id_cart_rule");

                entity.ToTable("eshop_cart_rule_country", "eshop");

                entity.Property(e => e.IdCartRule).HasColumnName("id_cart_rule");
                entity.Property(e => e.IdCountry).HasColumnName("id_country");
            });

            modelBuilder.Entity<EshopCartRuleGroup>(entity =>
            {
                entity.HasKey(e => new { e.IdCartRule, e.IdGroup }).HasName("PK_eshop_cart_rule_group_id_cart_rule");

                entity.ToTable("eshop_cart_rule_group", "eshop");

                entity.Property(e => e.IdCartRule).HasColumnName("id_cart_rule");
                entity.Property(e => e.IdGroup).HasColumnName("id_group");
            });

            modelBuilder.Entity<EshopCartRuleLang>(entity =>
            {
                entity.HasKey(e => new { e.IdCartRule, e.IdLang }).HasName("PK_eshop_cart_rule_lang_id_cart_rule");

                entity.ToTable("eshop_cart_rule_lang", "eshop");

                entity.Property(e => e.IdCartRule).HasColumnName("id_cart_rule");
                entity.Property(e => e.IdLang).HasColumnName("id_lang");
                entity.Property(e => e.Name)
                    .HasMaxLength(254)
                    .HasColumnName("name");
            });

            modelBuilder.Entity<EshopCartRuleProductRule>(entity =>
            {
                entity.HasKey(e => e.IdProductRule).HasName("PK_eshop_cart_rule_product_rule_id_product_rule");

                entity.ToTable("eshop_cart_rule_product_rule", "eshop");

                entity.Property(e => e.IdProductRule).HasColumnName("id_product_rule");
                entity.Property(e => e.IdProductRuleGroup).HasColumnName("id_product_rule_group");
                entity.Property(e => e.Type)
                    .HasMaxLength(13)
                    .HasColumnName("type");
            });

            modelBuilder.Entity<EshopCartRuleProductRuleGroup>(entity =>
            {
                entity.HasKey(e => e.IdProductRuleGroup).HasName("PK_eshop_cart_rule_product_rule_group_id_product_rule_group");

                entity.ToTable("eshop_cart_rule_product_rule_group", "eshop");

                entity.Property(e => e.IdProductRuleGroup).HasColumnName("id_product_rule_group");
                entity.Property(e => e.IdCartRule).HasColumnName("id_cart_rule");
                entity.Property(e => e.Quantity)
                    .HasDefaultValue(1L)
                    .HasColumnName("quantity");
            });

            modelBuilder.Entity<EshopCartRuleProductRuleValue>(entity =>
            {
                entity.HasKey(e => new { e.IdProductRule, e.IdItem }).HasName("PK_eshop_cart_rule_product_rule_value_id_product_rule");

                entity.ToTable("eshop_cart_rule_product_rule_value", "eshop");

                entity.Property(e => e.IdProductRule).HasColumnName("id_product_rule");
                entity.Property(e => e.IdItem).HasColumnName("id_item");
            });

            modelBuilder.Entity<EshopCartRuleShop>(entity =>
            {
                entity.HasKey(e => new { e.IdCartRule, e.IdShop }).HasName("PK_eshop_cart_rule_shop_id_cart_rule");

                entity.ToTable("eshop_cart_rule_shop", "eshop");

                entity.Property(e => e.IdCartRule).HasColumnName("id_cart_rule");
                entity.Property(e => e.IdShop).HasColumnName("id_shop");
            });

            modelBuilder.Entity<EshopCategory>(entity =>
            {
                entity.HasKey(e => e.IdCategory).HasName("PK_eshop_category_id_category");

                entity.ToTable("eshop_category", "eshop");

                entity.HasIndex(e => new { e.Active, e.Nleft }, "activenleft");

                entity.HasIndex(e => new { e.Active, e.Nright }, "activenright");

                entity.HasIndex(e => e.IdParent, "category_parent");

                entity.HasIndex(e => e.LevelDepth, "level_depth");

                entity.HasIndex(e => new { e.Nleft, e.Nright, e.Active }, "nleftrightactive");

                entity.HasIndex(e => e.Nright, "nright");

                entity.Property(e => e.IdCategory).HasColumnName("id_category");
                entity.Property(e => e.Active).HasColumnName("active");
                entity.Property(e => e.DateAdd)
                    .HasPrecision(0)
                    .HasColumnName("date_add");
                entity.Property(e => e.DateUpd)
                    .HasPrecision(0)
                    .HasColumnName("date_upd");
                entity.Property(e => e.IdParent).HasColumnName("id_parent");
                entity.Property(e => e.IdShopDefault)
                    .HasDefaultValue(1L)
                    .HasColumnName("id_shop_default");
                entity.Property(e => e.IdTypeRedirected).HasColumnName("id_type_redirected");
                entity.Property(e => e.IsRootCategory).HasColumnName("is_root_category");
                entity.Property(e => e.LevelDepth).HasColumnName("level_depth");
                entity.Property(e => e.Nleft).HasColumnName("nleft");
                entity.Property(e => e.Nright).HasColumnName("nright");
                entity.Property(e => e.Position).HasColumnName("position");
                entity.Property(e => e.RedirectType)
                    .HasMaxLength(3)
                    .HasDefaultValue("301")
                    .HasColumnName("redirect_type");
            });

            modelBuilder.Entity<EshopCategoryGroup>(entity =>
            {
                entity.HasKey(e => new { e.IdCategory, e.IdGroup }).HasName("PK_eshop_category_group_id_category");

                entity.ToTable("eshop_category_group", "eshop");

                entity.HasIndex(e => e.IdCategory, "id_category");

                entity.HasIndex(e => e.IdGroup, "id_group");

                entity.Property(e => e.IdCategory).HasColumnName("id_category");
                entity.Property(e => e.IdGroup).HasColumnName("id_group");
            });

            modelBuilder.Entity<EshopCategoryLang>(entity =>
            {
                entity.HasKey(e => new { e.IdCategory, e.IdShop, e.IdLang }).HasName("PK_eshop_category_lang_id_category");

                entity.ToTable("eshop_category_lang", "eshop");

                entity.HasIndex(e => e.Name, "category_name");

                entity.Property(e => e.IdCategory).HasColumnName("id_category");
                entity.Property(e => e.IdShop)
                    .HasDefaultValue(1L)
                    .HasColumnName("id_shop");
                entity.Property(e => e.IdLang).HasColumnName("id_lang");
                entity.Property(e => e.AdditionalDescription).HasColumnName("additional_description");
                entity.Property(e => e.Description).HasColumnName("description");
                entity.Property(e => e.LinkRewrite)
                    .HasMaxLength(128)
                    .HasColumnName("link_rewrite");
                entity.Property(e => e.MetaDescription)
                    .HasMaxLength(512)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("meta_description");
                entity.Property(e => e.MetaTitle)
                    .HasMaxLength(255)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("meta_title");
                entity.Property(e => e.Name)
                    .HasMaxLength(128)
                    .HasColumnName("name");
            });

            modelBuilder.Entity<EshopCategoryProduct>(entity =>
            {
                entity.HasKey(e => new { e.IdCategory, e.IdProduct }).HasName("PK_eshop_category_product_id_category");

                entity.ToTable("eshop_category_product", "eshop");

                entity.HasIndex(e => new { e.IdCategory, e.Position }, "id_category");

                entity.HasIndex(e => e.IdProduct, "id_product");

                entity.Property(e => e.IdCategory).HasColumnName("id_category");
                entity.Property(e => e.IdProduct).HasColumnName("id_product");
                entity.Property(e => e.Position).HasColumnName("position");
            });

            modelBuilder.Entity<EshopCategoryShop>(entity =>
            {
                entity.HasKey(e => new { e.IdCategory, e.IdShop }).HasName("PK_eshop_category_shop_id_category");

                entity.ToTable("eshop_category_shop", "eshop");

                entity.Property(e => e.IdCategory).HasColumnName("id_category");
                entity.Property(e => e.IdShop).HasColumnName("id_shop");
                entity.Property(e => e.Position).HasColumnName("position");
            });

            modelBuilder.Entity<EshopCm>(entity =>
            {
                entity.HasKey(e => e.IdCms).HasName("PK_eshop_cms_id_cms");

                entity.ToTable("eshop_cms", "eshop");

                entity.Property(e => e.IdCms).HasColumnName("id_cms");
                entity.Property(e => e.Active).HasColumnName("active");
                entity.Property(e => e.IdCmsCategory).HasColumnName("id_cms_category");
                entity.Property(e => e.Indexation)
                    .HasDefaultValue((byte)1)
                    .HasColumnName("indexation");
                entity.Property(e => e.Position).HasColumnName("position");
            });

            modelBuilder.Entity<EshopCmsCategory>(entity =>
            {
                entity.HasKey(e => e.IdCmsCategory).HasName("PK_eshop_cms_category_id_cms_category");

                entity.ToTable("eshop_cms_category", "eshop");

                entity.HasIndex(e => e.IdParent, "category_parent");

                entity.Property(e => e.IdCmsCategory).HasColumnName("id_cms_category");
                entity.Property(e => e.Active).HasColumnName("active");
                entity.Property(e => e.DateAdd)
                    .HasPrecision(0)
                    .HasColumnName("date_add");
                entity.Property(e => e.DateUpd)
                    .HasPrecision(0)
                    .HasColumnName("date_upd");
                entity.Property(e => e.IdParent).HasColumnName("id_parent");
                entity.Property(e => e.LevelDepth).HasColumnName("level_depth");
                entity.Property(e => e.Position).HasColumnName("position");
            });

            modelBuilder.Entity<EshopCmsCategoryLang>(entity =>
            {
                entity.HasKey(e => new { e.IdCmsCategory, e.IdShop, e.IdLang }).HasName("PK_eshop_cms_category_lang_id_cms_category");

                entity.ToTable("eshop_cms_category_lang", "eshop");

                entity.HasIndex(e => e.Name, "category_name");

                entity.Property(e => e.IdCmsCategory).HasColumnName("id_cms_category");
                entity.Property(e => e.IdShop)
                    .HasDefaultValue(1L)
                    .HasColumnName("id_shop");
                entity.Property(e => e.IdLang).HasColumnName("id_lang");
                entity.Property(e => e.Description).HasColumnName("description");
                entity.Property(e => e.LinkRewrite)
                    .HasMaxLength(128)
                    .HasColumnName("link_rewrite");
                entity.Property(e => e.MetaDescription)
                    .HasMaxLength(512)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("meta_description");
                entity.Property(e => e.MetaTitle)
                    .HasMaxLength(255)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("meta_title");
                entity.Property(e => e.Name)
                    .HasMaxLength(128)
                    .HasColumnName("name");
            });

            modelBuilder.Entity<EshopCmsCategoryShop>(entity =>
            {
                entity.HasKey(e => new { e.IdCmsCategory, e.IdShop }).HasName("PK_eshop_cms_category_shop_id_cms_category");

                entity.ToTable("eshop_cms_category_shop", "eshop");

                entity.HasIndex(e => e.IdShop, "id_shop");

                entity.Property(e => e.IdCmsCategory)
                    .ValueGeneratedOnAdd()
                    .HasColumnName("id_cms_category");
                entity.Property(e => e.IdShop).HasColumnName("id_shop");
            });

            modelBuilder.Entity<EshopCmsLang>(entity =>
            {
                entity.HasKey(e => new { e.IdCms, e.IdShop, e.IdLang }).HasName("PK_eshop_cms_lang_id_cms");

                entity.ToTable("eshop_cms_lang", "eshop");

                entity.Property(e => e.IdCms).HasColumnName("id_cms");
                entity.Property(e => e.IdShop)
                    .HasDefaultValue(1L)
                    .HasColumnName("id_shop");
                entity.Property(e => e.IdLang).HasColumnName("id_lang");
                entity.Property(e => e.Content).HasColumnName("content");
                entity.Property(e => e.HeadSeoTitle)
                    .HasMaxLength(255)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("head_seo_title");
                entity.Property(e => e.LinkRewrite)
                    .HasMaxLength(128)
                    .HasColumnName("link_rewrite");
                entity.Property(e => e.MetaDescription)
                    .HasMaxLength(512)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("meta_description");
                entity.Property(e => e.MetaTitle)
                    .HasMaxLength(255)
                    .HasColumnName("meta_title");
            });

            modelBuilder.Entity<EshopCmsRole>(entity =>
            {
                entity.HasKey(e => new { e.IdCmsRole, e.IdCms }).HasName("PK_eshop_cms_role_id_cms_role");

                entity.ToTable("eshop_cms_role", "eshop");

                entity.HasIndex(e => e.Name, "eshop_cms_role$name").IsUnique();

                entity.Property(e => e.IdCmsRole)
                    .ValueGeneratedOnAdd()
                    .HasColumnName("id_cms_role");
                entity.Property(e => e.IdCms).HasColumnName("id_cms");
                entity.Property(e => e.Name)
                    .HasMaxLength(50)
                    .HasColumnName("name");
            });

            modelBuilder.Entity<EshopCmsRoleLang>(entity =>
            {
                entity.HasKey(e => new { e.IdCmsRole, e.IdLang, e.IdShop }).HasName("PK_eshop_cms_role_lang_id_cms_role");

                entity.ToTable("eshop_cms_role_lang", "eshop");

                entity.Property(e => e.IdCmsRole).HasColumnName("id_cms_role");
                entity.Property(e => e.IdLang).HasColumnName("id_lang");
                entity.Property(e => e.IdShop).HasColumnName("id_shop");
                entity.Property(e => e.Name)
                    .HasMaxLength(128)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("name");
            });

            modelBuilder.Entity<EshopCmsShop>(entity =>
            {
                entity.HasKey(e => new { e.IdCms, e.IdShop }).HasName("PK_eshop_cms_shop_id_cms");

                entity.ToTable("eshop_cms_shop", "eshop");

                entity.HasIndex(e => e.IdShop, "id_shop");

                entity.Property(e => e.IdCms).HasColumnName("id_cms");
                entity.Property(e => e.IdShop).HasColumnName("id_shop");
            });

            modelBuilder.Entity<EshopConfiguration>(entity =>
            {
                entity.HasKey(e => e.IdConfiguration).HasName("PK_eshop_configuration_id_configuration");

                entity.ToTable("eshop_configuration", "eshop");

                entity.HasIndex(e => e.IdShop, "id_shop");

                entity.HasIndex(e => e.IdShopGroup, "id_shop_group");

                entity.HasIndex(e => e.Name, "name");

                entity.Property(e => e.IdConfiguration).HasColumnName("id_configuration");
                entity.Property(e => e.DateAdd)
                    .HasPrecision(0)
                    .HasColumnName("date_add");
                entity.Property(e => e.DateUpd)
                    .HasPrecision(0)
                    .HasColumnName("date_upd");
                entity.Property(e => e.IdShop)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("id_shop");
                entity.Property(e => e.IdShopGroup)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("id_shop_group");
                entity.Property(e => e.Name)
                    .HasMaxLength(254)
                    .HasColumnName("name");
                entity.Property(e => e.Value).HasColumnName("value");
            });

            modelBuilder.Entity<EshopConfigurationKpi>(entity =>
            {
                entity.HasKey(e => e.IdConfigurationKpi).HasName("PK_eshop_configuration_kpi_id_configuration_kpi");

                entity.ToTable("eshop_configuration_kpi", "eshop");

                entity.HasIndex(e => e.IdShop, "id_shop");

                entity.HasIndex(e => e.IdShopGroup, "id_shop_group");

                entity.HasIndex(e => e.Name, "name");

                entity.Property(e => e.IdConfigurationKpi).HasColumnName("id_configuration_kpi");
                entity.Property(e => e.DateAdd)
                    .HasPrecision(0)
                    .HasColumnName("date_add");
                entity.Property(e => e.DateUpd)
                    .HasPrecision(0)
                    .HasColumnName("date_upd");
                entity.Property(e => e.IdShop)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("id_shop");
                entity.Property(e => e.IdShopGroup)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("id_shop_group");
                entity.Property(e => e.Name)
                    .HasMaxLength(64)
                    .HasColumnName("name");
                entity.Property(e => e.Value).HasColumnName("value");
            });

            modelBuilder.Entity<EshopConfigurationKpiLang>(entity =>
            {
                entity.HasKey(e => new { e.IdConfigurationKpi, e.IdLang }).HasName("PK_eshop_configuration_kpi_lang_id_configuration_kpi");

                entity.ToTable("eshop_configuration_kpi_lang", "eshop");

                entity.Property(e => e.IdConfigurationKpi).HasColumnName("id_configuration_kpi");
                entity.Property(e => e.IdLang).HasColumnName("id_lang");
                entity.Property(e => e.DateUpd)
                    .HasPrecision(0)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("date_upd");
                entity.Property(e => e.Value).HasColumnName("value");
            });

            modelBuilder.Entity<EshopConfigurationLang>(entity =>
            {
                entity.HasKey(e => new { e.IdConfiguration, e.IdLang }).HasName("PK_eshop_configuration_lang_id_configuration");

                entity.ToTable("eshop_configuration_lang", "eshop");

                entity.Property(e => e.IdConfiguration).HasColumnName("id_configuration");
                entity.Property(e => e.IdLang).HasColumnName("id_lang");
                entity.Property(e => e.DateUpd)
                    .HasPrecision(0)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("date_upd");
                entity.Property(e => e.Value).HasColumnName("value");
            });

            modelBuilder.Entity<EshopConnection>(entity =>
            {
                entity.HasKey(e => e.IdConnections).HasName("PK_eshop_connections_id_connections");

                entity.ToTable("eshop_connections", "eshop");

                entity.HasIndex(e => e.DateAdd, "date_add");

                entity.HasIndex(e => e.IdGuest, "id_guest");

                entity.HasIndex(e => e.IdPage, "id_page");

                entity.Property(e => e.IdConnections).HasColumnName("id_connections");
                entity.Property(e => e.DateAdd)
                    .HasPrecision(0)
                    .HasColumnName("date_add");
                entity.Property(e => e.HttpReferer)
                    .HasMaxLength(255)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("http_referer");
                entity.Property(e => e.IdGuest).HasColumnName("id_guest");
                entity.Property(e => e.IdPage).HasColumnName("id_page");
                entity.Property(e => e.IdShop)
                    .HasDefaultValue(1L)
                    .HasColumnName("id_shop");
                entity.Property(e => e.IdShopGroup)
                    .HasDefaultValue(1L)
                    .HasColumnName("id_shop_group");
                entity.Property(e => e.IpAddress)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("ip_address");
            });

            modelBuilder.Entity<EshopConnectionsPage>(entity =>
            {
                entity.HasKey(e => new { e.IdConnections, e.IdPage, e.TimeStart }).HasName("PK_eshop_connections_page_id_connections");

                entity.ToTable("eshop_connections_page", "eshop");

                entity.Property(e => e.IdConnections).HasColumnName("id_connections");
                entity.Property(e => e.IdPage).HasColumnName("id_page");
                entity.Property(e => e.TimeStart)
                    .HasPrecision(0)
                    .HasColumnName("time_start");
                entity.Property(e => e.TimeEnd)
                    .HasPrecision(0)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("time_end");
            });

            modelBuilder.Entity<EshopConnectionsSource>(entity =>
            {
                entity.HasKey(e => e.IdConnectionsSource).HasName("PK_eshop_connections_source_id_connections_source");

                entity.ToTable("eshop_connections_source", "eshop");

                entity.HasIndex(e => e.IdConnections, "connections");

                entity.HasIndex(e => e.HttpReferer, "http_referer");

                entity.HasIndex(e => e.DateAdd, "orderby");

                entity.HasIndex(e => e.RequestUri, "request_uri");

                entity.Property(e => e.IdConnectionsSource).HasColumnName("id_connections_source");
                entity.Property(e => e.DateAdd)
                    .HasPrecision(0)
                    .HasColumnName("date_add");
                entity.Property(e => e.HttpReferer)
                    .HasMaxLength(255)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("http_referer");
                entity.Property(e => e.IdConnections).HasColumnName("id_connections");
                entity.Property(e => e.Keywords)
                    .HasMaxLength(255)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("keywords");
                entity.Property(e => e.RequestUri)
                    .HasMaxLength(255)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("request_uri");
            });

            modelBuilder.Entity<EshopContact>(entity =>
            {
                entity.HasKey(e => e.IdContact).HasName("PK_eshop_contact_id_contact");

                entity.ToTable("eshop_contact", "eshop");

                entity.Property(e => e.IdContact).HasColumnName("id_contact");
                entity.Property(e => e.CustomerService).HasColumnName("customer_service");
                entity.Property(e => e.Email)
                    .HasMaxLength(255)
                    .HasColumnName("email");
                entity.Property(e => e.Position).HasColumnName("position");
            });

            modelBuilder.Entity<EshopContactLang>(entity =>
            {
                entity.HasKey(e => new { e.IdContact, e.IdLang }).HasName("PK_eshop_contact_lang_id_contact");

                entity.ToTable("eshop_contact_lang", "eshop");

                entity.Property(e => e.IdContact).HasColumnName("id_contact");
                entity.Property(e => e.IdLang).HasColumnName("id_lang");
                entity.Property(e => e.Description).HasColumnName("description");
                entity.Property(e => e.Name)
                    .HasMaxLength(255)
                    .HasColumnName("name");
            });

            modelBuilder.Entity<EshopContactShop>(entity =>
            {
                entity.HasKey(e => new { e.IdContact, e.IdShop }).HasName("PK_eshop_contact_shop_id_contact");

                entity.ToTable("eshop_contact_shop", "eshop");

                entity.HasIndex(e => e.IdShop, "id_shop");

                entity.Property(e => e.IdContact).HasColumnName("id_contact");
                entity.Property(e => e.IdShop).HasColumnName("id_shop");
            });

            modelBuilder.Entity<EshopCountry>(entity =>
            {
                entity.HasKey(e => e.IdCountry).HasName("PK_eshop_country_id_country");

                entity.ToTable("eshop_country", "eshop");

                entity.HasIndex(e => e.IdZone, "country_");

                entity.HasIndex(e => e.IsoCode, "country_iso_code");

                entity.Property(e => e.IdCountry).HasColumnName("id_country");
                entity.Property(e => e.Active).HasColumnName("active");
                entity.Property(e => e.CallPrefix).HasColumnName("call_prefix");
                entity.Property(e => e.ContainsStates).HasColumnName("contains_states");
                entity.Property(e => e.DisplayTaxLabel).HasColumnName("display_tax_label");
                entity.Property(e => e.IdCurrency).HasColumnName("id_currency");
                entity.Property(e => e.IdZone).HasColumnName("id_zone");
                entity.Property(e => e.IsoCode)
                    .HasMaxLength(3)
                    .HasColumnName("iso_code");
                entity.Property(e => e.NeedIdentificationNumber).HasColumnName("need_identification_number");
                entity.Property(e => e.NeedZipCode)
                    .HasDefaultValue((short)1)
                    .HasColumnName("need_zip_code");
                entity.Property(e => e.ZipCodeFormat)
                    .HasMaxLength(12)
                    .HasDefaultValue("")
                    .HasColumnName("zip_code_format");
            });

            modelBuilder.Entity<EshopCountryLang>(entity =>
            {
                entity.HasKey(e => new { e.IdCountry, e.IdLang }).HasName("PK_eshop_country_lang_id_country");

                entity.ToTable("eshop_country_lang", "eshop");

                entity.Property(e => e.IdCountry).HasColumnName("id_country");
                entity.Property(e => e.IdLang).HasColumnName("id_lang");
                entity.Property(e => e.Name)
                    .HasMaxLength(64)
                    .HasColumnName("name");
            });

            modelBuilder.Entity<EshopCountryShop>(entity =>
            {
                entity.HasKey(e => new { e.IdCountry, e.IdShop }).HasName("PK_eshop_country_shop_id_country");

                entity.ToTable("eshop_country_shop", "eshop");

                entity.HasIndex(e => e.IdShop, "id_shop");

                entity.Property(e => e.IdCountry).HasColumnName("id_country");
                entity.Property(e => e.IdShop).HasColumnName("id_shop");
            });

            modelBuilder.Entity<EshopCurrency>(entity =>
            {
                entity.HasKey(e => e.IdCurrency).HasName("PK_eshop_currency_id_currency");

                entity.ToTable("eshop_currency", "eshop");

                entity.HasIndex(e => e.IsoCode, "currency_iso_code");

                entity.Property(e => e.IdCurrency).HasColumnName("id_currency");
                entity.Property(e => e.Active)
                    .HasDefaultValue((byte)1)
                    .HasColumnName("active");
                entity.Property(e => e.ConversionRate)
                    .HasColumnType("decimal(13, 6)")
                    .HasColumnName("conversion_rate");
                entity.Property(e => e.Deleted).HasColumnName("deleted");
                entity.Property(e => e.IsoCode)
                    .HasMaxLength(3)
                    .HasDefaultValue("0")
                    .HasColumnName("iso_code");
                entity.Property(e => e.Modified).HasColumnName("modified");
                entity.Property(e => e.Name)
                    .HasMaxLength(64)
                    .HasColumnName("name");
                entity.Property(e => e.NumericIsoCode)
                    .HasMaxLength(3)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("numeric_iso_code");
                entity.Property(e => e.Precision)
                    .HasDefaultValue(6)
                    .HasColumnName("precision");
                entity.Property(e => e.Unofficial).HasColumnName("unofficial");
            });

            modelBuilder.Entity<EshopCurrencyLang>(entity =>
            {
                entity.HasKey(e => new { e.IdCurrency, e.IdLang }).HasName("PK_eshop_currency_lang_id_currency");

                entity.ToTable("eshop_currency_lang", "eshop");

                entity.Property(e => e.IdCurrency).HasColumnName("id_currency");
                entity.Property(e => e.IdLang).HasColumnName("id_lang");
                entity.Property(e => e.Name)
                    .HasMaxLength(255)
                    .HasColumnName("name");
                entity.Property(e => e.Pattern)
                    .HasMaxLength(255)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("pattern");
                entity.Property(e => e.Symbol)
                    .HasMaxLength(255)
                    .HasColumnName("symbol");
            });

            modelBuilder.Entity<EshopCurrencyShop>(entity =>
            {
                entity.HasKey(e => new { e.IdCurrency, e.IdShop }).HasName("PK_eshop_currency_shop_id_currency");

                entity.ToTable("eshop_currency_shop", "eshop");

                entity.HasIndex(e => e.IdShop, "id_shop");

                entity.Property(e => e.IdCurrency).HasColumnName("id_currency");
                entity.Property(e => e.IdShop).HasColumnName("id_shop");
                entity.Property(e => e.ConversionRate)
                    .HasColumnType("decimal(13, 6)")
                    .HasColumnName("conversion_rate");
            });

            modelBuilder.Entity<EshopCustomer>(entity =>
            {
                entity.HasKey(e => e.IdCustomer).HasName("PK_eshop_customer_id_customer");

                entity.ToTable("eshop_customer", "eshop");

                entity.Property(e => e.IdCustomer).HasColumnName("id_customer");
                entity.Property(e => e.Active).HasColumnName("active");
                entity.Property(e => e.Ape)
                    .HasMaxLength(6)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("ape");
                entity.Property(e => e.AspNetUserId)
                    .HasMaxLength(450)
                    .HasColumnName("asp_net_user_id");
                entity.Property(e => e.Birthday)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("birthday");
                entity.Property(e => e.Company)
                    .HasMaxLength(255)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("company");
                entity.Property(e => e.DateAdd)
                    .HasPrecision(0)
                    .HasColumnName("date_add");
                entity.Property(e => e.DateUpd)
                    .HasPrecision(0)
                    .HasColumnName("date_upd");
                entity.Property(e => e.Deleted).HasColumnName("deleted");
                entity.Property(e => e.Email)
                    .HasMaxLength(255)
                    .HasColumnName("email");
                entity.Property(e => e.Firstname)
                    .HasMaxLength(255)
                    .HasColumnName("firstname");
                entity.Property(e => e.IdDefaultGroup)
                    .HasDefaultValue(1L)
                    .HasColumnName("id_default_group");
                entity.Property(e => e.IdGender).HasColumnName("id_gender");
                entity.Property(e => e.IdLang)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("id_lang");
                entity.Property(e => e.IdRisk)
                    .HasDefaultValue(1L)
                    .HasColumnName("id_risk");
                entity.Property(e => e.IdShop)
                    .HasDefaultValue(1L)
                    .HasColumnName("id_shop");
                entity.Property(e => e.IdShopGroup)
                    .HasDefaultValue(1L)
                    .HasColumnName("id_shop_group");
                entity.Property(e => e.IpRegistrationNewsletter)
                    .HasMaxLength(15)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("ip_registration_newsletter");
                entity.Property(e => e.IsGuest).HasColumnName("is_guest");
                entity.Property(e => e.LastPasswdGen)
                   .HasDefaultValueSql(dateTimeStr)
                    .HasColumnType(dateTimeType)
                    .HasColumnName("last_passwd_gen");
                entity.Property(e => e.Lastname)
                    .HasMaxLength(255)
                    .HasColumnName("lastname");
                entity.Property(e => e.MaxPaymentDays)
                    .HasDefaultValue(60L)
                    .HasColumnName("max_payment_days");
                entity.Property(e => e.Newsletter).HasColumnName("newsletter");
                entity.Property(e => e.NewsletterDateAdd)
                    .HasPrecision(0)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("newsletter_date_add");
                entity.Property(e => e.Note).HasColumnName("note");
                entity.Property(e => e.Optin).HasColumnName("optin");
                entity.Property(e => e.OutstandingAllowAmount)
                    .HasColumnType("decimal(20, 6)")
                    .HasColumnName("outstanding_allow_amount");
                entity.Property(e => e.Passwd)
                    .HasMaxLength(255)
                    .HasColumnName("passwd");
                entity.Property(e => e.ResetPasswordToken)
                    .HasMaxLength(40)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("reset_password_token");
                entity.Property(e => e.ResetPasswordValidity)
                    .HasPrecision(0)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("reset_password_validity");
                entity.Property(e => e.SecureKey)
                    .HasMaxLength(32)
                    .HasDefaultValue("-1")
                    .HasColumnName("secure_key");
                entity.Property(e => e.ShowPublicPrices).HasColumnName("show_public_prices");
                entity.Property(e => e.Siret)
                    .HasMaxLength(14)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("siret");
                entity.Property(e => e.Website)
                    .HasMaxLength(128)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("website");
            });

            modelBuilder.Entity<EshopCustomerGroup>(entity =>
            {
                entity.HasKey(e => new { e.IdCustomer, e.IdGroup }).HasName("PK_eshop_customer_group_id_customer");

                entity.ToTable("eshop_customer_group", "eshop");

                entity.HasIndex(e => e.IdGroup, "customer_login");

                entity.HasIndex(e => e.IdCustomer, "id_customer");

                entity.Property(e => e.IdCustomer).HasColumnName("id_customer");
                entity.Property(e => e.IdGroup).HasColumnName("id_group");
            });

            modelBuilder.Entity<EshopCustomerMessage>(entity =>
            {
                entity.HasKey(e => e.IdCustomerMessage).HasName("PK_eshop_customer_message_id_customer_message");

                entity.ToTable("eshop_customer_message", "eshop");

                entity.HasIndex(e => e.IdCustomerThread, "id_customer_thread");

                entity.HasIndex(e => e.IdEmployee, "id_employee");

                entity.HasIndex(e => e.IdProduct, "id_product");

                entity.Property(e => e.IdCustomerMessage).HasColumnName("id_customer_message");
                entity.Property(e => e.DateAdd)
                    .HasPrecision(0)
                    .HasColumnName("date_add");
                entity.Property(e => e.DateUpd)
                    .HasPrecision(0)
                    .HasColumnName("date_upd");
                entity.Property(e => e.FileName)
                    .HasMaxLength(18)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("file_name");
                entity.Property(e => e.IdCustomerThread)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("id_customer_thread");
                entity.Property(e => e.IdEmployee)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("id_employee");
                entity.Property(e => e.IdProduct)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("id_product");
                entity.Property(e => e.IpAddress)
                    .HasMaxLength(16)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("ip_address");
                entity.Property(e => e.Message).HasColumnName("message");
                entity.Property(e => e.Private).HasColumnName("private");
                entity.Property(e => e.Read).HasColumnName("read");
                entity.Property(e => e.UserAgent)
                    .HasMaxLength(128)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("user_agent");
            });

            modelBuilder.Entity<EshopCustomerMessageSyncImap>(entity =>
            {
                entity
                    .HasNoKey()
                    .ToTable("eshop_customer_message_sync_imap", "eshop");

                entity.HasIndex(e => e.Md5Header, "md5_header_index");

                entity.Property(e => e.Md5Header)
                    .HasMaxLength(32)
                    .HasColumnName("md5_header");
            });

            modelBuilder.Entity<EshopCustomerSession>(entity =>
            {
                entity.HasKey(e => e.IdCustomerSession).HasName("PK_eshop_customer_session_id_customer_session");

                entity.ToTable("eshop_customer_session", "eshop");

                entity.Property(e => e.IdCustomerSession).HasColumnName("id_customer_session");
                entity.Property(e => e.DateAdd)
                    .HasPrecision(0)
                    .HasColumnName("date_add");
                entity.Property(e => e.DateUpd)
                    .HasPrecision(0)
                    .HasColumnName("date_upd");
                entity.Property(e => e.IdCustomer)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("id_customer");
                entity.Property(e => e.Token)
                    .HasMaxLength(40)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("token");
            });

            modelBuilder.Entity<EshopCustomerThread>(entity =>
            {
                entity.HasKey(e => e.IdCustomerThread).HasName("PK_eshop_customer_thread_id_customer_thread");

                entity.ToTable("eshop_customer_thread", "eshop");

                entity.HasIndex(e => e.IdContact, "id_contact");

                entity.HasIndex(e => e.IdCustomer, "id_customer");

                entity.HasIndex(e => e.IdLang, "id_lang");

                entity.HasIndex(e => e.IdOrder, "id_order");

                entity.HasIndex(e => e.IdProduct, "id_product");

                entity.HasIndex(e => e.IdShop, "id_shop");

                entity.Property(e => e.IdCustomerThread).HasColumnName("id_customer_thread");
                entity.Property(e => e.DateAdd)
                    .HasPrecision(0)
                    .HasColumnName("date_add");
                entity.Property(e => e.DateUpd)
                    .HasPrecision(0)
                    .HasColumnName("date_upd");
                entity.Property(e => e.Email)
                    .HasMaxLength(255)
                    .HasColumnName("email");
                entity.Property(e => e.IdContact).HasColumnName("id_contact");
                entity.Property(e => e.IdCustomer)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("id_customer");
                entity.Property(e => e.IdLang).HasColumnName("id_lang");
                entity.Property(e => e.IdOrder)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("id_order");
                entity.Property(e => e.IdProduct)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("id_product");
                entity.Property(e => e.IdShop)
                    .HasDefaultValue(1L)
                    .HasColumnName("id_shop");
                entity.Property(e => e.Status)
                    .HasMaxLength(8)
                    .HasDefaultValue("open")
                    .HasColumnName("status");
                entity.Property(e => e.Token)
                    .HasMaxLength(12)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("token");
            });

            modelBuilder.Entity<EshopCustomization>(entity =>
            {
                entity.HasKey(e => new { e.IdCustomization, e.IdCart, e.IdProduct, e.IdAddressDelivery }).HasName("PK_eshop_customization_id_customization");

                entity.ToTable("eshop_customization", "eshop");

                entity.HasIndex(e => new { e.IdCart, e.IdProduct, e.IdProductAttribute }, "id_cart_product");

                entity.HasIndex(e => e.IdProductAttribute, "id_product_attribute");

                entity.Property(e => e.IdCustomization)
                    .ValueGeneratedOnAdd()
                    .HasColumnName("id_customization");
                entity.Property(e => e.IdCart).HasColumnName("id_cart");
                entity.Property(e => e.IdProduct).HasColumnName("id_product");
                entity.Property(e => e.IdAddressDelivery).HasColumnName("id_address_delivery");
                entity.Property(e => e.IdProductAttribute).HasColumnName("id_product_attribute");
                entity.Property(e => e.InCart).HasColumnName("in_cart");
                entity.Property(e => e.Quantity).HasColumnName("quantity");
                entity.Property(e => e.QuantityRefunded).HasColumnName("quantity_refunded");
                entity.Property(e => e.QuantityReturned).HasColumnName("quantity_returned");
            });

            modelBuilder.Entity<EshopCustomizationField>(entity =>
            {
                entity.HasKey(e => e.IdCustomizationField).HasName("PK_eshop_customization_field_id_customization_field");

                entity.ToTable("eshop_customization_field", "eshop");

                entity.HasIndex(e => e.IdProduct, "id_product");

                entity.Property(e => e.IdCustomizationField).HasColumnName("id_customization_field");
                entity.Property(e => e.IdProduct).HasColumnName("id_product");
                entity.Property(e => e.IsDeleted).HasColumnName("is_deleted");
                entity.Property(e => e.IsModule).HasColumnName("is_module");
                entity.Property(e => e.Required).HasColumnName("required");
                entity.Property(e => e.Type).HasColumnName("type");
            });

            modelBuilder.Entity<EshopCustomizationFieldLang>(entity =>
            {
                entity.HasKey(e => new { e.IdCustomizationField, e.IdLang, e.IdShop }).HasName("PK_eshop_customization_field_lang_id_customization_field");

                entity.ToTable("eshop_customization_field_lang", "eshop");

                entity.Property(e => e.IdCustomizationField).HasColumnName("id_customization_field");
                entity.Property(e => e.IdLang).HasColumnName("id_lang");
                entity.Property(e => e.IdShop)
                    .HasDefaultValue(1L)
                    .HasColumnName("id_shop");
                entity.Property(e => e.Name)
                    .HasMaxLength(255)
                    .HasColumnName("name");
            });

            modelBuilder.Entity<EshopCustomizedDatum>(entity =>
            {
                entity.HasKey(e => new { e.IdCustomization, e.Type, e.Index }).HasName("PK_eshop_customized_data_id_customization");

                entity.ToTable("eshop_customized_data", "eshop");

                entity.Property(e => e.IdCustomization).HasColumnName("id_customization");
                entity.Property(e => e.Type).HasColumnName("type");
                entity.Property(e => e.Index).HasColumnName("index");
                entity.Property(e => e.IdModule).HasColumnName("id_module");
                entity.Property(e => e.Price)
                    .HasColumnType("decimal(20, 6)")
                    .HasColumnName("price");
                entity.Property(e => e.Value)
                    .HasMaxLength(1024)
                    .HasColumnName("value");
                entity.Property(e => e.Weight)
                    .HasColumnType("decimal(20, 6)")
                    .HasColumnName("weight");
            });

            modelBuilder.Entity<EshopDateRange>(entity =>
            {
                entity.HasKey(e => e.IdDateRange).HasName("PK_eshop_date_range_id_date_range");

                entity.ToTable("eshop_date_range", "eshop");

                entity.Property(e => e.IdDateRange).HasColumnName("id_date_range");
                entity.Property(e => e.TimeEnd)
                    .HasPrecision(0)
                    .HasColumnName("time_end");
                entity.Property(e => e.TimeStart)
                    .HasPrecision(0)
                    .HasColumnName("time_start");
            });

            modelBuilder.Entity<EshopDelivery>(entity =>
            {
                entity.HasKey(e => e.IdDelivery).HasName("PK_eshop_delivery_id_delivery");

                entity.ToTable("eshop_delivery", "eshop");

                entity.HasIndex(e => new { e.IdCarrier, e.IdZone }, "id_carrier");

                entity.HasIndex(e => e.IdRangePrice, "id_range_price");

                entity.HasIndex(e => e.IdRangeWeight, "id_range_weight");

                entity.HasIndex(e => e.IdZone, "id_zone");

                entity.Property(e => e.IdDelivery).HasColumnName("id_delivery");
                entity.Property(e => e.IdCarrier).HasColumnName("id_carrier");
                entity.Property(e => e.IdRangePrice)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("id_range_price");
                entity.Property(e => e.IdRangeWeight)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("id_range_weight");
                entity.Property(e => e.IdShop)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("id_shop");
                entity.Property(e => e.IdShopGroup)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("id_shop_group");
                entity.Property(e => e.IdZone).HasColumnName("id_zone");
                entity.Property(e => e.Price)
                    .HasColumnType("decimal(20, 6)")
                    .HasColumnName("price");
            });

            modelBuilder.Entity<EshopEmployee>(entity =>
            {
                entity.HasKey(e => e.IdEmployee).HasName("PK_eshop_employee_id_employee");

                entity.ToTable("eshop_employee", "eshop");

                entity.HasIndex(e => e.IdLang, "IDX_1D8DF9EBBA299860");

                entity.HasIndex(e => new { e.Email, e.Passwd }, "employee_login");

                entity.HasIndex(e => new { e.IdEmployee, e.Passwd }, "id_employee_passwd");

                entity.HasIndex(e => e.IdProfile, "id_profile");

                entity.Property(e => e.IdEmployee).HasColumnName("id_employee");
                entity.Property(e => e.Active).HasColumnName("active");
                entity.Property(e => e.BoColor)
                    .HasMaxLength(32)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("bo_color");
                entity.Property(e => e.BoCss)
                    .HasMaxLength(64)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("bo_css");
                entity.Property(e => e.BoMenu)
                    .HasDefaultValue((short)1)
                    .HasColumnName("bo_menu");
                entity.Property(e => e.BoTheme)
                    .HasMaxLength(32)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("bo_theme");
                entity.Property(e => e.BoWidth).HasColumnName("bo_width");
                entity.Property(e => e.DefaultTab).HasColumnName("default_tab");
                entity.Property(e => e.Email)
                    .HasMaxLength(255)
                    .HasColumnName("email");
                entity.Property(e => e.Firstname)
                    .HasMaxLength(255)
                    .HasColumnName("firstname");
                entity.Property(e => e.HasEnabledGravatar).HasColumnName("has_enabled_gravatar");
                entity.Property(e => e.IdLang).HasColumnName("id_lang");
                entity.Property(e => e.IdLastCustomer).HasColumnName("id_last_customer");
                entity.Property(e => e.IdLastCustomerMessage).HasColumnName("id_last_customer_message");
                entity.Property(e => e.IdLastOrder).HasColumnName("id_last_order");
                entity.Property(e => e.IdProfile).HasColumnName("id_profile");
                entity.Property(e => e.LastConnectionDate)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("last_connection_date");
                entity.Property(e => e.LastPasswdGen)
                   .HasDefaultValueSql(dateTimeStr)
                    .HasColumnType(dateTimeType)
                    .HasColumnName("last_passwd_gen");
                entity.Property(e => e.Lastname)
                    .HasMaxLength(255)
                    .HasColumnName("lastname");
                entity.Property(e => e.Optin)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("optin");
                entity.Property(e => e.Passwd)
                    .HasMaxLength(255)
                    .HasColumnName("passwd");
                entity.Property(e => e.PreselectDateRange)
                    .HasMaxLength(32)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("preselect_date_range");
                entity.Property(e => e.ResetPasswordToken)
                    .HasMaxLength(40)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("reset_password_token");
                entity.Property(e => e.ResetPasswordValidity)
                    .HasPrecision(0)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("reset_password_validity");
                entity.Property(e => e.StatsCompareFrom)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("stats_compare_from");
                entity.Property(e => e.StatsCompareOption)
                    .HasDefaultValue(1L)
                    .HasColumnName("stats_compare_option");
                entity.Property(e => e.StatsCompareTo)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("stats_compare_to");
                entity.Property(e => e.StatsDateFrom)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("stats_date_from");
                entity.Property(e => e.StatsDateTo)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("stats_date_to");
            });

            modelBuilder.Entity<EshopEmployeeSession>(entity =>
            {
                entity.HasKey(e => e.IdEmployeeSession).HasName("PK_eshop_employee_session_id_employee_session");

                entity.ToTable("eshop_employee_session", "eshop");

                entity.HasIndex(e => e.IdEmployee, "IDX_B10E26A1D449934");

                entity.Property(e => e.IdEmployeeSession).HasColumnName("id_employee_session");
                entity.Property(e => e.DateAdd)
                    .HasPrecision(0)
                    .HasColumnName("date_add");
                entity.Property(e => e.DateUpd)
                    .HasPrecision(0)
                    .HasColumnName("date_upd");
                entity.Property(e => e.IdEmployee)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("id_employee");
                entity.Property(e => e.Token)
                    .HasMaxLength(40)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("token");
            });

            modelBuilder.Entity<EshopEmployeeShop>(entity =>
            {
                entity.HasKey(e => new { e.IdEmployee, e.IdShop }).HasName("PK_eshop_employee_shop_id_employee");

                entity.ToTable("eshop_employee_shop", "eshop");

                entity.HasIndex(e => e.IdShop, "id_shop");

                entity.Property(e => e.IdEmployee).HasColumnName("id_employee");
                entity.Property(e => e.IdShop).HasColumnName("id_shop");
            });

            modelBuilder.Entity<EshopEshopImageDatum>(entity =>
            {
                entity.HasKey(e => new { e.Id }).HasName("PK_eshop_eshop_image_datum_id");
                entity.ToTable("eshop.eshop_image_data", "eshop");

                entity.Property(e => e.Data).HasColumnName("data");
                entity.Property(e => e.IdImage).HasColumnName("id_image");
            });

            modelBuilder.Entity<EshopEshopSessionUser>(entity =>
            {
                entity.ToTable("eshop.eshop_session_user");

                entity.Property(e => e.SessionId).HasMaxLength(450);
                entity.Property(e => e.UserId).HasMaxLength(450);
            });

            modelBuilder.Entity<EshopFeature>(entity =>
            {
                entity.HasKey(e => e.IdFeature).HasName("PK_eshop_feature_id_feature");

                entity.ToTable("eshop_feature", "eshop");

                entity.Property(e => e.IdFeature).HasColumnName("id_feature");
                entity.Property(e => e.Position).HasColumnName("position");
            });

            modelBuilder.Entity<EshopFeatureFlag>(entity =>
            {
                entity.HasKey(e => e.IdFeatureFlag).HasName("PK_eshop_feature_flag_id_feature_flag");

                entity.ToTable("eshop_feature_flag", "eshop");

                entity.HasIndex(e => e.Name, "eshop_feature_flag$UNIQ_91700F175E237E06").IsUnique();

                entity.Property(e => e.IdFeatureFlag).HasColumnName("id_feature_flag");
                entity.Property(e => e.DescriptionDomain)
                    .HasMaxLength(255)
                    .HasDefaultValue("")
                    .HasColumnName("description_domain");
                entity.Property(e => e.DescriptionWording)
                    .HasMaxLength(191)
                    .HasDefaultValue("")
                    .HasColumnName("description_wording");
                entity.Property(e => e.LabelDomain)
                    .HasMaxLength(255)
                    .HasDefaultValue("")
                    .HasColumnName("label_domain");
                entity.Property(e => e.LabelWording)
                    .HasMaxLength(191)
                    .HasDefaultValue("")
                    .HasColumnName("label_wording");
                entity.Property(e => e.Name)
                    .HasMaxLength(191)
                    .HasColumnName("name");
                entity.Property(e => e.Stability)
                    .HasMaxLength(64)
                    .HasDefaultValue("beta")
                    .HasColumnName("stability");
                entity.Property(e => e.State).HasColumnName("state");
                entity.Property(e => e.Type)
                    .HasMaxLength(64)
                    .HasDefaultValue("env,dotenv,db")
                    .HasColumnName("type");
            });

            modelBuilder.Entity<EshopFeatureLang>(entity =>
            {
                entity.HasKey(e => new { e.IdFeature, e.IdLang }).HasName("PK_eshop_feature_lang_id_feature");

                entity.ToTable("eshop_feature_lang", "eshop");

                entity.HasIndex(e => new { e.IdLang, e.Name }, "id_lang");

                entity.Property(e => e.IdFeature).HasColumnName("id_feature");
                entity.Property(e => e.IdLang).HasColumnName("id_lang");
                entity.Property(e => e.Name)
                    .HasMaxLength(128)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("name");
            });

            modelBuilder.Entity<EshopFeatureProduct>(entity =>
            {
                entity.HasKey(e => new { e.IdFeature, e.IdProduct, e.IdFeatureValue }).HasName("PK_eshop_feature_product_id_feature");

                entity.ToTable("eshop_feature_product", "eshop");

                entity.HasIndex(e => e.IdFeatureValue, "id_feature_value");

                entity.HasIndex(e => e.IdProduct, "id_product");

                entity.Property(e => e.IdFeature).HasColumnName("id_feature");
                entity.Property(e => e.IdProduct).HasColumnName("id_product");
                entity.Property(e => e.IdFeatureValue).HasColumnName("id_feature_value");
            });

            modelBuilder.Entity<EshopFeatureShop>(entity =>
            {
                entity.HasKey(e => new { e.IdFeature, e.IdShop }).HasName("PK_eshop_feature_shop_id_feature");

                entity.ToTable("eshop_feature_shop", "eshop");

                entity.HasIndex(e => e.IdShop, "id_shop");

                entity.Property(e => e.IdFeature).HasColumnName("id_feature");
                entity.Property(e => e.IdShop).HasColumnName("id_shop");
            });

            modelBuilder.Entity<EshopFeatureValue>(entity =>
            {
                entity.HasKey(e => e.IdFeatureValue).HasName("PK_eshop_feature_value_id_feature_value");

                entity.ToTable("eshop_feature_value", "eshop");

                entity.HasIndex(e => e.IdFeature, "feature");

                entity.Property(e => e.IdFeatureValue).HasColumnName("id_feature_value");
                entity.Property(e => e.Custom)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("custom");
                entity.Property(e => e.IdFeature).HasColumnName("id_feature");
                entity.Property(e => e.Position).HasColumnName("position");
            });

            modelBuilder.Entity<EshopFeatureValueLang>(entity =>
            {
                entity.HasKey(e => new { e.IdFeatureValue, e.IdLang }).HasName("PK_eshop_feature_value_lang_id_feature_value");

                entity.ToTable("eshop_feature_value_lang", "eshop");

                entity.Property(e => e.IdFeatureValue).HasColumnName("id_feature_value");
                entity.Property(e => e.IdLang).HasColumnName("id_lang");
                entity.Property(e => e.Value)
                    .HasMaxLength(255)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("value");
            });

            modelBuilder.Entity<EshopGender>(entity =>
            {
                entity.HasKey(e => e.IdGender).HasName("PK_eshop_gender_id_gender");

                entity.ToTable("eshop_gender", "eshop");

                entity.Property(e => e.IdGender).HasColumnName("id_gender");
                entity.Property(e => e.Type).HasColumnName("type");
            });

            modelBuilder.Entity<EshopGenderLang>(entity =>
            {
                entity.HasKey(e => new { e.IdGender, e.IdLang }).HasName("PK_eshop_gender_lang_id_gender");

                entity.ToTable("eshop_gender_lang", "eshop");

                entity.HasIndex(e => e.IdGender, "id_gender");

                entity.Property(e => e.IdGender).HasColumnName("id_gender");
                entity.Property(e => e.IdLang).HasColumnName("id_lang");
                entity.Property(e => e.Name)
                    .HasMaxLength(20)
                    .HasColumnName("name");
            });

            modelBuilder.Entity<EshopGroup>(entity =>
            {
                entity.HasKey(e => e.IdGroup).HasName("PK_eshop_group_id_group");

                entity.ToTable("eshop_group", "eshop");

                entity.Property(e => e.IdGroup).HasColumnName("id_group");
                entity.Property(e => e.DateAdd)
                    .HasPrecision(0)
                    .HasColumnName("date_add");
                entity.Property(e => e.DateUpd)
                    .HasPrecision(0)
                    .HasColumnName("date_upd");
                entity.Property(e => e.PriceDisplayMethod).HasColumnName("price_display_method");
                entity.Property(e => e.Reduction)
                    .HasColumnType("decimal(5, 2)")
                    .HasColumnName("reduction");
                entity.Property(e => e.ShowPrices)
                    .HasDefaultValue((byte)1)
                    .HasColumnName("show_prices");
            });

            modelBuilder.Entity<EshopGroupLang>(entity =>
            {
                entity.HasKey(e => new { e.IdGroup, e.IdLang }).HasName("PK_eshop_group_lang_id_group");

                entity.ToTable("eshop_group_lang", "eshop");

                entity.Property(e => e.IdGroup).HasColumnName("id_group");
                entity.Property(e => e.IdLang).HasColumnName("id_lang");
                entity.Property(e => e.Name)
                    .HasMaxLength(32)
                    .HasColumnName("name");
            });

            modelBuilder.Entity<EshopGroupReduction>(entity =>
            {
                entity.HasKey(e => e.IdGroupReduction).HasName("PK_eshop_group_reduction_id_group_reduction");

                entity.ToTable("eshop_group_reduction", "eshop");

                entity.HasIndex(e => new { e.IdGroup, e.IdCategory }, "eshop_group_reduction$id_group").IsUnique();

                entity.Property(e => e.IdGroupReduction).HasColumnName("id_group_reduction");
                entity.Property(e => e.IdCategory).HasColumnName("id_category");
                entity.Property(e => e.IdGroup).HasColumnName("id_group");
                entity.Property(e => e.Reduction)
                    .HasColumnType("decimal(5, 4)")
                    .HasColumnName("reduction");
            });

            modelBuilder.Entity<EshopGroupShop>(entity =>
            {
                entity.HasKey(e => new { e.IdGroup, e.IdShop }).HasName("PK_eshop_group_shop_id_group");

                entity.ToTable("eshop_group_shop", "eshop");

                entity.HasIndex(e => e.IdShop, "id_shop");

                entity.Property(e => e.IdGroup).HasColumnName("id_group");
                entity.Property(e => e.IdShop).HasColumnName("id_shop");
            });

            modelBuilder.Entity<EshopGuest>(entity =>
            {
                entity.HasKey(e => e.IdGuest).HasName("PK_eshop_guest_id_guest");

                entity.ToTable("eshop_guest", "eshop");

                entity.HasIndex(e => e.IdCustomer, "id_customer");

                entity.HasIndex(e => e.IdOperatingSystem, "id_operating_system");

                entity.HasIndex(e => e.IdWebBrowser, "id_web_browser");

                entity.Property(e => e.IdGuest).HasColumnName("id_guest");
                entity.Property(e => e.AcceptLanguage)
                    .HasMaxLength(8)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("accept_language");
                entity.Property(e => e.AdobeDirector)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("adobe_director");
                entity.Property(e => e.AdobeFlash)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("adobe_flash");
                entity.Property(e => e.AppleQuicktime)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("apple_quicktime");
                entity.Property(e => e.IdCustomer)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("id_customer");
                entity.Property(e => e.IdOperatingSystem)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("id_operating_system");
                entity.Property(e => e.IdWebBrowser)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("id_web_browser");
                entity.Property(e => e.Javascript)
                    .HasDefaultValue((short)0)
                    .HasColumnName("javascript");
                entity.Property(e => e.MobileTheme).HasColumnName("mobile_theme");
                entity.Property(e => e.RealPlayer)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("real_player");
                entity.Property(e => e.ScreenColor)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("screen_color");
                entity.Property(e => e.ScreenResolutionX)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("screen_resolution_x");
                entity.Property(e => e.ScreenResolutionY)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("screen_resolution_y");
                entity.Property(e => e.SunJava)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("sun_java");
                entity.Property(e => e.WindowsMedia)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("windows_media");
            });

            modelBuilder.Entity<EshopHook>(entity =>
            {
                entity.HasKey(e => e.IdHook).HasName("PK_eshop_hook_id_hook");

                entity.ToTable("eshop_hook", "eshop");

                entity.HasIndex(e => e.Name, "eshop_hook$hook_name").IsUnique();

                entity.Property(e => e.IdHook).HasColumnName("id_hook");
                entity.Property(e => e.Active)
                    .HasDefaultValue((byte)1)
                    .HasColumnName("active");
                entity.Property(e => e.Description).HasColumnName("description");
                entity.Property(e => e.Name)
                    .HasMaxLength(191)
                    .HasColumnName("name");
                entity.Property(e => e.Position)
                    .HasDefaultValue((short)1)
                    .HasColumnName("position");
                entity.Property(e => e.Title)
                    .HasMaxLength(255)
                    .HasColumnName("title");
            });

            modelBuilder.Entity<EshopHookAlias>(entity =>
            {
                entity.HasKey(e => e.IdHookAlias).HasName("PK_eshop_hook_alias_id_hook_alias");

                entity.ToTable("eshop_hook_alias", "eshop");

                entity.HasIndex(e => e.Alias, "eshop_hook_alias$alias").IsUnique();

                entity.Property(e => e.IdHookAlias).HasColumnName("id_hook_alias");
                entity.Property(e => e.Alias)
                    .HasMaxLength(191)
                    .HasColumnName("alias");
                entity.Property(e => e.Name)
                    .HasMaxLength(191)
                    .HasColumnName("name");
            });

            modelBuilder.Entity<EshopHookModule>(entity =>
            {
                entity.HasKey(e => new { e.IdModule, e.IdHook, e.IdShop }).HasName("PK_eshop_hook_module_id_module");

                entity.ToTable("eshop_hook_module", "eshop");

                entity.HasIndex(e => e.IdHook, "id_hook");

                entity.HasIndex(e => e.IdModule, "id_module");

                entity.HasIndex(e => new { e.IdShop, e.Position }, "position");

                entity.Property(e => e.IdModule).HasColumnName("id_module");
                entity.Property(e => e.IdHook).HasColumnName("id_hook");
                entity.Property(e => e.IdShop)
                    .HasDefaultValue(1L)
                    .HasColumnName("id_shop");
                entity.Property(e => e.Position).HasColumnName("position");
            });

            modelBuilder.Entity<EshopHookModuleException>(entity =>
            {
                entity.HasKey(e => e.IdHookModuleExceptions).HasName("PK_eshop_hook_module_exceptions_id_hook_module_exceptions");

                entity.ToTable("eshop_hook_module_exceptions", "eshop");

                entity.HasIndex(e => e.IdHook, "id_hook");

                entity.HasIndex(e => e.IdModule, "id_module");

                entity.Property(e => e.IdHookModuleExceptions).HasColumnName("id_hook_module_exceptions");
                entity.Property(e => e.FileName)
                    .HasMaxLength(255)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("file_name");
                entity.Property(e => e.IdHook).HasColumnName("id_hook");
                entity.Property(e => e.IdModule).HasColumnName("id_module");
                entity.Property(e => e.IdShop)
                    .HasDefaultValue(1L)
                    .HasColumnName("id_shop");
            });

            modelBuilder.Entity<EshopImage>(entity =>
            {
                entity.HasKey(e => e.IdImage).HasName("PK_eshop_image_id_image");

                entity.ToTable("eshop_image", "eshop");

                entity.HasIndex(e => new { e.IdProduct, e.Cover }, "eshop_image$id_product_cover").IsUnique();

                entity.HasIndex(e => new { e.IdImage, e.IdProduct, e.Cover }, "eshop_image$idx_product_image").IsUnique();

                entity.HasIndex(e => e.IdProduct, "image_product");

                entity.Property(e => e.IdImage).HasColumnName("id_image");
                entity.Property(e => e.Cover)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("cover");
                entity.Property(e => e.IdProduct).HasColumnName("id_product");
                entity.Property(e => e.Position).HasColumnName("position");
            });

            modelBuilder.Entity<EshopImageLang>(entity =>
            {
                entity.HasKey(e => new { e.IdImage, e.IdLang }).HasName("PK_eshop_image_lang_id_image");

                entity.ToTable("eshop_image_lang", "eshop");

                entity.HasIndex(e => e.IdImage, "id_image");

                entity.Property(e => e.IdImage).HasColumnName("id_image");
                entity.Property(e => e.IdLang).HasColumnName("id_lang");
                entity.Property(e => e.Legend)
                    .HasMaxLength(128)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("legend");
            });

            modelBuilder.Entity<EshopImageShop>(entity =>
            {
                entity.HasKey(e => new { e.IdImage, e.IdShop }).HasName("PK_eshop_image_shop_id_image");

                entity.ToTable("eshop_image_shop", "eshop");

                entity.HasIndex(e => new { e.IdProduct, e.IdShop, e.Cover }, "eshop_image_shop$id_product").IsUnique();

                entity.HasIndex(e => e.IdShop, "id_shop");

                entity.Property(e => e.IdImage).HasColumnName("id_image");
                entity.Property(e => e.IdShop).HasColumnName("id_shop");
                entity.Property(e => e.Cover)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("cover");
                entity.Property(e => e.IdProduct).HasColumnName("id_product");
            });

            modelBuilder.Entity<EshopImageType>(entity =>
            {
                entity.HasKey(e => e.IdImageType).HasName("PK_eshop_image_type_id_image_type");

                entity.ToTable("eshop_image_type", "eshop");

                entity.HasIndex(e => new { e.Name, e.ThemeName }, "eshop_image_type$UNIQ_907C95215E237E0614E48A3B").IsUnique();

                entity.Property(e => e.IdImageType).HasColumnName("id_image_type");
                entity.Property(e => e.Categories)
                    .HasDefaultValue((short)1)
                    .HasColumnName("categories");
                entity.Property(e => e.Height).HasColumnName("height");
                entity.Property(e => e.Manufacturers)
                    .HasDefaultValue((short)1)
                    .HasColumnName("manufacturers");
                entity.Property(e => e.Name)
                    .HasMaxLength(64)
                    .HasColumnName("name");
                entity.Property(e => e.Products)
                    .HasDefaultValue((short)1)
                    .HasColumnName("products");
                entity.Property(e => e.Stores)
                    .HasDefaultValue((short)1)
                    .HasColumnName("stores");
                entity.Property(e => e.Suppliers)
                    .HasDefaultValue((short)1)
                    .HasColumnName("suppliers");
                entity.Property(e => e.ThemeName)
                    .HasMaxLength(255)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("theme_name");
                entity.Property(e => e.Width).HasColumnName("width");
            });

            modelBuilder.Entity<EshopImportMatch>(entity =>
            {
                entity.HasKey(e => e.IdImportMatch).HasName("PK_eshop_import_match_id_import_match");

                entity.ToTable("eshop_import_match", "eshop");

                entity.Property(e => e.IdImportMatch).HasColumnName("id_import_match");
                entity.Property(e => e.Match).HasColumnName("match");
                entity.Property(e => e.Name)
                    .HasMaxLength(32)
                    .HasColumnName("name");
                entity.Property(e => e.Skip).HasColumnName("skip");
            });

            modelBuilder.Entity<EshopLang>(entity =>
            {
                entity.HasKey(e => e.IdLang).HasName("PK_eshop_lang_id_lang");

                entity.ToTable("eshop_lang", "eshop");

                entity.Property(e => e.IdLang).HasColumnName("id_lang");
                entity.Property(e => e.Active).HasColumnName("active");
                entity.Property(e => e.DateFormatFull)
                    .HasMaxLength(32)
                    .HasColumnName("date_format_full");
                entity.Property(e => e.DateFormatLite)
                    .HasMaxLength(32)
                    .HasColumnName("date_format_lite");
                entity.Property(e => e.IsRtl).HasColumnName("is_rtl");
                entity.Property(e => e.IsoCode)
                    .HasMaxLength(2)
                    .HasColumnName("iso_code");
                entity.Property(e => e.LanguageCode)
                    .HasMaxLength(5)
                    .HasColumnName("language_code");
                entity.Property(e => e.Locale)
                    .HasMaxLength(5)
                    .HasColumnName("locale");
                entity.Property(e => e.Name)
                    .HasMaxLength(32)
                    .HasColumnName("name");
            });

            modelBuilder.Entity<EshopLangShop>(entity =>
            {
                entity.HasKey(e => new { e.IdLang, e.IdShop }).HasName("PK_eshop_lang_shop_id_lang");

                entity.ToTable("eshop_lang_shop", "eshop");

                entity.HasIndex(e => e.IdShop, "IDX_2F43BFC7274A50A0");

                entity.HasIndex(e => e.IdLang, "IDX_2F43BFC7BA299860");

                entity.Property(e => e.IdLang).HasColumnName("id_lang");
                entity.Property(e => e.IdShop).HasColumnName("id_shop");
            });

            modelBuilder.Entity<EshopLog>(entity =>
            {
                entity.HasKey(e => e.IdLog).HasName("PK_eshop_log_id_log");

                entity.ToTable("eshop_log", "eshop");

                entity.Property(e => e.IdLog).HasColumnName("id_log");
                entity.Property(e => e.DateAdd)
                    .HasPrecision(0)
                    .HasColumnName("date_add");
                entity.Property(e => e.DateUpd)
                    .HasPrecision(0)
                    .HasColumnName("date_upd");
                entity.Property(e => e.ErrorCode)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("error_code");
                entity.Property(e => e.IdEmployee)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("id_employee");
                entity.Property(e => e.IdLang)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("id_lang");
                entity.Property(e => e.IdShop)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("id_shop");
                entity.Property(e => e.IdShopGroup)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("id_shop_group");
                entity.Property(e => e.InAllShops).HasColumnName("in_all_shops");
                entity.Property(e => e.Message).HasColumnName("message");
                entity.Property(e => e.ObjectId)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("object_id");
                entity.Property(e => e.ObjectType)
                    .HasMaxLength(32)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("object_type");
                entity.Property(e => e.Severity).HasColumnName("severity");
            });

            modelBuilder.Entity<EshopMail>(entity =>
            {
                entity.HasKey(e => e.IdMail).HasName("PK_eshop_mail_id_mail");

                entity.ToTable("eshop_mail", "eshop");

                entity.HasIndex(e => e.Recipient, "recipient");

                entity.Property(e => e.IdMail).HasColumnName("id_mail");
                entity.Property(e => e.DateAdd)
                   .HasDefaultValueSql(dateTimeStr)
                    .HasColumnType(dateTimeType)
                    .HasColumnName("date_add");
                entity.Property(e => e.IdLang).HasColumnName("id_lang");
                entity.Property(e => e.Recipient)
                    .HasMaxLength(255)
                    .HasColumnName("recipient");
                entity.Property(e => e.Subject)
                    .HasMaxLength(255)
                    .HasColumnName("subject");
                entity.Property(e => e.Template)
                    .HasMaxLength(62)
                    .HasColumnName("template");
            });

            modelBuilder.Entity<EshopManufacturer>(entity =>
            {
                entity.HasKey(e => e.IdManufacturer).HasName("PK_eshop_manufacturer_id_manufacturer");

                entity.ToTable("eshop_manufacturer", "eshop");

                entity.Property(e => e.IdManufacturer).HasColumnName("id_manufacturer");
                entity.Property(e => e.Active).HasColumnName("active");
                entity.Property(e => e.DateAdd)
                    .HasPrecision(0)
                    .HasColumnName("date_add");
                entity.Property(e => e.DateUpd)
                    .HasPrecision(0)
                    .HasColumnName("date_upd");
                entity.Property(e => e.Name)
                    .HasMaxLength(64)
                    .HasColumnName("name");
            });

            modelBuilder.Entity<EshopManufacturerLang>(entity =>
            {
                entity.HasKey(e => new { e.IdManufacturer, e.IdLang }).HasName("PK_eshop_manufacturer_lang_id_manufacturer");

                entity.ToTable("eshop_manufacturer_lang", "eshop");

                entity.Property(e => e.IdManufacturer).HasColumnName("id_manufacturer");
                entity.Property(e => e.IdLang).HasColumnName("id_lang");
                entity.Property(e => e.Description).HasColumnName("description");
                entity.Property(e => e.MetaDescription)
                    .HasMaxLength(512)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("meta_description");
                entity.Property(e => e.MetaTitle)
                    .HasMaxLength(255)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("meta_title");
                entity.Property(e => e.ShortDescription).HasColumnName("short_description");
            });

            modelBuilder.Entity<EshopManufacturerShop>(entity =>
            {
                entity.HasKey(e => new { e.IdManufacturer, e.IdShop }).HasName("PK_eshop_manufacturer_shop_id_manufacturer");

                entity.ToTable("eshop_manufacturer_shop", "eshop");

                entity.HasIndex(e => e.IdShop, "id_shop");

                entity.Property(e => e.IdManufacturer).HasColumnName("id_manufacturer");
                entity.Property(e => e.IdShop).HasColumnName("id_shop");
            });

            modelBuilder.Entity<EshopMemcachedServer>(entity =>
            {
                entity.HasKey(e => e.IdMemcachedServer).HasName("PK_eshop_memcached_servers_id_memcached_server");

                entity.ToTable("eshop_memcached_servers", "eshop");

                entity.Property(e => e.IdMemcachedServer).HasColumnName("id_memcached_server");
                entity.Property(e => e.Ip)
                    .HasMaxLength(254)
                    .HasColumnName("ip");
                entity.Property(e => e.Port).HasColumnName("port");
                entity.Property(e => e.Weight).HasColumnName("weight");
            });

            modelBuilder.Entity<EshopMessage>(entity =>
            {
                entity.HasKey(e => e.IdMessage).HasName("PK_eshop_message_id_message");

                entity.ToTable("eshop_message", "eshop");

                entity.HasIndex(e => e.IdCart, "id_cart");

                entity.HasIndex(e => e.IdCustomer, "id_customer");

                entity.HasIndex(e => e.IdEmployee, "id_employee");

                entity.HasIndex(e => e.IdOrder, "message_order");

                entity.Property(e => e.IdMessage).HasColumnName("id_message");
                entity.Property(e => e.DateAdd)
                    .HasPrecision(0)
                    .HasColumnName("date_add");
                entity.Property(e => e.IdCart)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("id_cart");
                entity.Property(e => e.IdCustomer).HasColumnName("id_customer");
                entity.Property(e => e.IdEmployee)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("id_employee");
                entity.Property(e => e.IdOrder).HasColumnName("id_order");
                entity.Property(e => e.Message).HasColumnName("message");
                entity.Property(e => e.Private)
                    .HasDefaultValue((byte)1)
                    .HasColumnName("private");
            });

            modelBuilder.Entity<EshopMessageReaded>(entity =>
            {
                entity.HasKey(e => new { e.IdMessage, e.IdEmployee }).HasName("PK_eshop_message_readed_id_message");

                entity.ToTable("eshop_message_readed", "eshop");

                entity.Property(e => e.IdMessage).HasColumnName("id_message");
                entity.Property(e => e.IdEmployee).HasColumnName("id_employee");
                entity.Property(e => e.DateAdd)
                    .HasPrecision(0)
                    .HasColumnName("date_add");
            });

            modelBuilder.Entity<EshopMetaLang>(entity =>
            {
                entity.HasKey(e => new { e.IdMeta, e.IdShop, e.IdLang }).HasName("PK_eshop_meta_lang_id_meta");

                entity.ToTable("eshop_meta_lang", "eshop");

                entity.HasIndex(e => e.IdLang, "id_lang");

                entity.HasIndex(e => e.IdShop, "id_shop");

                entity.Property(e => e.IdMeta).HasColumnName("id_meta");
                entity.Property(e => e.IdShop)
                    .HasDefaultValue(1L)
                    .HasColumnName("id_shop");
                entity.Property(e => e.IdLang).HasColumnName("id_lang");
                entity.Property(e => e.Description)
                    .HasMaxLength(255)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("description");
                entity.Property(e => e.Title)
                    .HasMaxLength(128)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("title");
                entity.Property(e => e.UrlRewrite)
                    .HasMaxLength(255)
                    .HasColumnName("url_rewrite");
            });

            modelBuilder.Entity<EshopMetum>(entity =>
            {
                entity.HasKey(e => e.IdMeta).HasName("PK_eshop_meta_id_meta");

                entity.ToTable("eshop_meta", "eshop");

                entity.HasIndex(e => e.Page, "eshop_meta$page").IsUnique();

                entity.Property(e => e.IdMeta).HasColumnName("id_meta");
                entity.Property(e => e.Configurable)
                    .HasDefaultValue((byte)1)
                    .HasColumnName("configurable");
                entity.Property(e => e.Page)
                    .HasMaxLength(64)
                    .HasColumnName("page");
            });

            modelBuilder.Entity<EshopModule>(entity =>
            {
                entity.HasKey(e => e.IdModule).HasName("PK_eshop_module_id_module");

                entity.ToTable("eshop_module", "eshop");

                entity.HasIndex(e => e.Name, "eshop_module$name_UNIQUE").IsUnique();

                entity.HasIndex(e => e.Name, "name");

                entity.Property(e => e.IdModule).HasColumnName("id_module");
                entity.Property(e => e.Active).HasColumnName("active");
                entity.Property(e => e.Name)
                    .HasMaxLength(64)
                    .HasColumnName("name");
                entity.Property(e => e.Version)
                    .HasMaxLength(8)
                    .HasColumnName("version");
            });

            modelBuilder.Entity<EshopModuleAccess>(entity =>
            {
                entity.HasKey(e => new { e.IdProfile, e.IdAuthorizationRole }).HasName("PK_eshop_module_access_id_profile");

                entity.ToTable("eshop_module_access", "eshop");

                entity.Property(e => e.IdProfile).HasColumnName("id_profile");
                entity.Property(e => e.IdAuthorizationRole).HasColumnName("id_authorization_role");
            });

            modelBuilder.Entity<EshopModuleCarrier>(entity =>
            {
                entity.HasKey(e => new { e.IdModule, e.IdShop, e.IdReference }).HasName("PK_eshop_module_carrier_id_module");

                entity.ToTable("eshop_module_carrier", "eshop");

                entity.Property(e => e.IdModule).HasColumnName("id_module");
                entity.Property(e => e.IdShop)
                    .HasDefaultValue(1L)
                    .HasColumnName("id_shop");
                entity.Property(e => e.IdReference).HasColumnName("id_reference");
            });

            modelBuilder.Entity<EshopModuleCountry>(entity =>
            {
                entity.HasKey(e => new { e.IdModule, e.IdShop, e.IdCountry }).HasName("PK_eshop_module_country_id_module");

                entity.ToTable("eshop_module_country", "eshop");

                entity.Property(e => e.IdModule).HasColumnName("id_module");
                entity.Property(e => e.IdShop)
                    .HasDefaultValue(1L)
                    .HasColumnName("id_shop");
                entity.Property(e => e.IdCountry).HasColumnName("id_country");
            });

            modelBuilder.Entity<EshopModuleCurrency>(entity =>
            {
                entity.HasKey(e => new { e.IdModule, e.IdShop, e.IdCurrency }).HasName("PK_eshop_module_currency_id_module");

                entity.ToTable("eshop_module_currency", "eshop");

                entity.HasIndex(e => e.IdModule, "id_module");

                entity.Property(e => e.IdModule).HasColumnName("id_module");
                entity.Property(e => e.IdShop)
                    .HasDefaultValue(1L)
                    .HasColumnName("id_shop");
                entity.Property(e => e.IdCurrency).HasColumnName("id_currency");
            });

            modelBuilder.Entity<EshopModuleGroup>(entity =>
            {
                entity.HasKey(e => new { e.IdModule, e.IdShop, e.IdGroup }).HasName("PK_eshop_module_group_id_module");

                entity.ToTable("eshop_module_group", "eshop");

                entity.Property(e => e.IdModule).HasColumnName("id_module");
                entity.Property(e => e.IdShop)
                    .HasDefaultValue(1L)
                    .HasColumnName("id_shop");
                entity.Property(e => e.IdGroup).HasColumnName("id_group");
            });

            modelBuilder.Entity<EshopModuleHistory>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("PK_eshop_module_history_id");

                entity.ToTable("eshop_module_history", "eshop");

                entity.Property(e => e.Id).HasColumnName("id");
                entity.Property(e => e.DateAdd)
                    .HasPrecision(0)
                    .HasColumnName("date_add");
                entity.Property(e => e.DateUpd)
                    .HasPrecision(0)
                    .HasColumnName("date_upd");
                entity.Property(e => e.IdEmployee).HasColumnName("id_employee");
                entity.Property(e => e.IdModule).HasColumnName("id_module");
            });

            modelBuilder.Entity<EshopModulePreference>(entity =>
            {
                entity.HasKey(e => e.IdModulePreference).HasName("PK_eshop_module_preference_id_module_preference");

                entity.ToTable("eshop_module_preference", "eshop");

                entity.HasIndex(e => new { e.IdEmployee, e.Module }, "eshop_module_preference$employee_module").IsUnique();

                entity.Property(e => e.IdModulePreference).HasColumnName("id_module_preference");
                entity.Property(e => e.Favorite)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("favorite");
                entity.Property(e => e.IdEmployee).HasColumnName("id_employee");
                entity.Property(e => e.Interest)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("interest");
                entity.Property(e => e.Module)
                    .HasMaxLength(191)
                    .HasColumnName("module");
            });

            modelBuilder.Entity<EshopModuleShop>(entity =>
            {
                entity.HasKey(e => new { e.IdModule, e.IdShop }).HasName("PK_eshop_module_shop_id_module");

                entity.ToTable("eshop_module_shop", "eshop");

                entity.HasIndex(e => e.IdShop, "id_shop");

                entity.Property(e => e.IdModule).HasColumnName("id_module");
                entity.Property(e => e.IdShop).HasColumnName("id_shop");
                entity.Property(e => e.EnableDevice)
                    .HasDefaultValue((short)7)
                    .HasColumnName("enable_device");
            });

            modelBuilder.Entity<EshopMutation>(entity =>
            {
                entity.HasKey(e => e.IdMutation).HasName("PK_eshop_mutation_id_mutation");

                entity.ToTable("eshop_mutation", "eshop");

                entity.Property(e => e.IdMutation).HasColumnName("id_mutation");
                entity.Property(e => e.DateAdd)
                    .HasPrecision(0)
                    .HasColumnName("date_add");
                entity.Property(e => e.MutationAction)
                    .HasMaxLength(6)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("mutation_action");
                entity.Property(e => e.MutationDetails)
                    .HasMaxLength(255)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("mutation_details");
                entity.Property(e => e.MutationRowId).HasColumnName("mutation_row_id");
                entity.Property(e => e.MutationTable)
                    .HasMaxLength(255)
                    .HasColumnName("mutation_table");
                entity.Property(e => e.MutatorIdentifier)
                    .HasMaxLength(255)
                    .HasColumnName("mutator_identifier");
                entity.Property(e => e.MutatorType)
                    .HasMaxLength(10)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("mutator_type");
            });

            modelBuilder.Entity<EshopOperatingSystem>(entity =>
            {
                entity.HasKey(e => e.IdOperatingSystem).HasName("PK_eshop_operating_system_id_operating_system");

                entity.ToTable("eshop_operating_system", "eshop");

                entity.Property(e => e.IdOperatingSystem).HasColumnName("id_operating_system");
                entity.Property(e => e.Name)
                    .HasMaxLength(64)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("name");
            });

            modelBuilder.Entity<EshopOrder>(entity =>
            {
                entity.HasKey(e => e.IdOrder).HasName("PK_eshop_orders_id_order");

                entity.ToTable("eshop_orders", "eshop");

                entity.Property(e => e.IdOrder).HasColumnName("id_order");
                entity.Property(e => e.CarrierTaxRate)
                    .HasColumnType("decimal(10, 3)")
                    .HasColumnName("carrier_tax_rate");
                entity.Property(e => e.ConversionRate)
                    .HasDefaultValue(1.000000m)
                    .HasColumnType("decimal(13, 6)")
                    .HasColumnName("conversion_rate");
                entity.Property(e => e.CurrentState).HasColumnName("current_state");
                entity.Property(e => e.DateAdd)
                    .HasPrecision(0)
                    .HasColumnName("date_add");
                entity.Property(e => e.DateUpd)
                    .HasPrecision(0)
                    .HasColumnName("date_upd");
                entity.Property(e => e.DeliveryDate)
                    .HasPrecision(0)
                    .HasColumnName("delivery_date");
                entity.Property(e => e.DeliveryNumber).HasColumnName("delivery_number");
                entity.Property(e => e.Gift).HasColumnName("gift");
                entity.Property(e => e.GiftMessage).HasColumnName("gift_message");
                entity.Property(e => e.GwSessionId)
                    .HasMaxLength(450)
                    .HasColumnName("gw_session_id");
                entity.Property(e => e.IdAddressDelivery).HasColumnName("id_address_delivery");
                entity.Property(e => e.IdAddressInvoice).HasColumnName("id_address_invoice");
                entity.Property(e => e.IdCarrier).HasColumnName("id_carrier");
                entity.Property(e => e.IdCart).HasColumnName("id_cart");
                entity.Property(e => e.IdCurrency).HasColumnName("id_currency");
                entity.Property(e => e.IdCustomer).HasColumnName("id_customer");
                entity.Property(e => e.IdLang).HasColumnName("id_lang");
                entity.Property(e => e.IdShop)
                    .HasDefaultValue(1L)
                    .HasColumnName("id_shop");
                entity.Property(e => e.IdShopGroup)
                    .HasDefaultValue(1L)
                    .HasColumnName("id_shop_group");
                entity.Property(e => e.InvoiceDate)
                    .HasPrecision(0)
                    .HasColumnName("invoice_date");
                entity.Property(e => e.InvoiceNumber).HasColumnName("invoice_number");
                entity.Property(e => e.MobileTheme).HasColumnName("mobile_theme");
                entity.Property(e => e.Module)
                    .HasMaxLength(255)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("module");
                entity.Property(e => e.Note).HasColumnName("note");
                entity.Property(e => e.Payment)
                    .HasMaxLength(255)
                    .HasColumnName("payment");
                entity.Property(e => e.Recyclable).HasColumnName("recyclable");
                entity.Property(e => e.Reference)
                    .HasMaxLength(255)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("reference");
                entity.Property(e => e.RoundMode)
                    .HasDefaultValue((short)2)
                    .HasColumnName("round_mode");
                entity.Property(e => e.RoundType)
                    .HasDefaultValue((short)1)
                    .HasColumnName("round_type");
                entity.Property(e => e.SecureKey)
                    .HasMaxLength(32)
                    .HasDefaultValue("-1")
                    .HasColumnName("secure_key");
                entity.Property(e => e.SessionId)
                    .HasMaxLength(450)
                    .HasColumnName("session_id");
                entity.Property(e => e.TotalDiscounts)
                    .HasColumnType("decimal(20, 6)")
                    .HasColumnName("total_discounts");
                entity.Property(e => e.TotalDiscountsTaxExcl)
                    .HasColumnType("decimal(20, 6)")
                    .HasColumnName("total_discounts_tax_excl");
                entity.Property(e => e.TotalDiscountsTaxIncl)
                    .HasColumnType("decimal(20, 6)")
                    .HasColumnName("total_discounts_tax_incl");
                entity.Property(e => e.TotalPaid)
                    .HasColumnType("decimal(20, 6)")
                    .HasColumnName("total_paid");
                entity.Property(e => e.TotalPaidReal)
                    .HasColumnType("decimal(20, 6)")
                    .HasColumnName("total_paid_real");
                entity.Property(e => e.TotalPaidTaxExcl)
                    .HasColumnType("decimal(20, 6)")
                    .HasColumnName("total_paid_tax_excl");
                entity.Property(e => e.TotalPaidTaxIncl)
                    .HasColumnType("decimal(20, 6)")
                    .HasColumnName("total_paid_tax_incl");
                entity.Property(e => e.TotalProducts)
                    .HasColumnType("decimal(20, 6)")
                    .HasColumnName("total_products");
                entity.Property(e => e.TotalProductsWt)
                    .HasColumnType("decimal(20, 6)")
                    .HasColumnName("total_products_wt");
                entity.Property(e => e.TotalShipping)
                    .HasColumnType("decimal(20, 6)")
                    .HasColumnName("total_shipping");
                entity.Property(e => e.TotalShippingTaxExcl)
                    .HasColumnType("decimal(20, 6)")
                    .HasColumnName("total_shipping_tax_excl");
                entity.Property(e => e.TotalShippingTaxIncl)
                    .HasColumnType("decimal(20, 6)")
                    .HasColumnName("total_shipping_tax_incl");
                entity.Property(e => e.TotalWrapping)
                    .HasColumnType("decimal(20, 6)")
                    .HasColumnName("total_wrapping");
                entity.Property(e => e.TotalWrappingTaxExcl)
                    .HasColumnType("decimal(20, 6)")
                    .HasColumnName("total_wrapping_tax_excl");
                entity.Property(e => e.TotalWrappingTaxIncl)
                    .HasColumnType("decimal(20, 6)")
                    .HasColumnName("total_wrapping_tax_incl");
                entity.Property(e => e.Valid).HasColumnName("valid");
            });

            modelBuilder.Entity<EshopOrderCarrier>(entity =>
            {
                entity.HasKey(e => e.IdOrderCarrier).HasName("PK_eshop_order_carrier_id_order_carrier");

                entity.ToTable("eshop_order_carrier", "eshop");

                entity.HasIndex(e => e.IdCarrier, "id_carrier");

                entity.HasIndex(e => e.IdOrder, "id_order");

                entity.HasIndex(e => e.IdOrderInvoice, "id_order_invoice");

                entity.Property(e => e.IdOrderCarrier).HasColumnName("id_order_carrier");
                entity.Property(e => e.DateAdd)
                    .HasPrecision(0)
                    .HasColumnName("date_add");
                entity.Property(e => e.IdCarrier).HasColumnName("id_carrier");
                entity.Property(e => e.IdOrder).HasColumnName("id_order");
                entity.Property(e => e.IdOrderInvoice)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("id_order_invoice");
                entity.Property(e => e.ShippingCostTaxExcl)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnType("decimal(20, 6)")
                    .HasColumnName("shipping_cost_tax_excl");
                entity.Property(e => e.ShippingCostTaxIncl)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnType("decimal(20, 6)")
                    .HasColumnName("shipping_cost_tax_incl");
                entity.Property(e => e.TrackingNumber)
                    .HasMaxLength(64)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("tracking_number");
                entity.Property(e => e.Weight)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnType("decimal(20, 6)")
                    .HasColumnName("weight");
            });

            modelBuilder.Entity<EshopOrderCartRule>(entity =>
            {
                entity.HasKey(e => e.IdOrderCartRule).HasName("PK_eshop_order_cart_rule_id_order_cart_rule");

                entity.ToTable("eshop_order_cart_rule", "eshop");

                entity.HasIndex(e => e.IdCartRule, "id_cart_rule");

                entity.HasIndex(e => e.IdOrder, "id_order");

                entity.Property(e => e.IdOrderCartRule).HasColumnName("id_order_cart_rule");
                entity.Property(e => e.Deleted).HasColumnName("deleted");
                entity.Property(e => e.FreeShipping).HasColumnName("free_shipping");
                entity.Property(e => e.IdCartRule).HasColumnName("id_cart_rule");
                entity.Property(e => e.IdOrder).HasColumnName("id_order");
                entity.Property(e => e.IdOrderInvoice)
                    .HasDefaultValue(0L)
                    .HasColumnName("id_order_invoice");
                entity.Property(e => e.Name)
                    .HasMaxLength(254)
                    .HasColumnName("name");
                entity.Property(e => e.Value)
                    .HasColumnType("decimal(20, 6)")
                    .HasColumnName("value");
                entity.Property(e => e.ValueTaxExcl)
                    .HasColumnType("decimal(20, 6)")
                    .HasColumnName("value_tax_excl");
            });

            modelBuilder.Entity<EshopOrderDetail>(entity =>
            {
                entity.HasKey(e => e.IdOrderDetail).HasName("PK_eshop_order_detail_id_order_detail");

                entity.ToTable("eshop_order_detail", "eshop");

                entity.HasIndex(e => new { e.IdOrder, e.IdOrderDetail }, "id_order_id_order_detail");

                entity.HasIndex(e => e.IdTaxRulesGroup, "id_tax_rules_group");

                entity.HasIndex(e => e.IdOrder, "order_detail_order");

                entity.HasIndex(e => e.ProductAttributeId, "product_attribute_id");

                entity.HasIndex(e => new { e.ProductId, e.ProductAttributeId }, "product_id");

                entity.Property(e => e.IdOrderDetail).HasColumnName("id_order_detail");
                entity.Property(e => e.DiscountQuantityApplied).HasColumnName("discount_quantity_applied");
                entity.Property(e => e.DownloadDeadline)
                    .HasPrecision(0)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("download_deadline");
                entity.Property(e => e.DownloadHash)
                    .HasMaxLength(255)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("download_hash");
                entity.Property(e => e.DownloadNb)
                    .HasDefaultValue(0L)
                    .HasColumnName("download_nb");
                entity.Property(e => e.Ecotax)
                    .HasColumnType("decimal(17, 6)")
                    .HasColumnName("ecotax");
                entity.Property(e => e.EcotaxTaxRate)
                    .HasColumnType("decimal(5, 3)")
                    .HasColumnName("ecotax_tax_rate");
                entity.Property(e => e.GroupReduction)
                    .HasColumnType("decimal(5, 2)")
                    .HasColumnName("group_reduction");
                entity.Property(e => e.IdCustomization)
                    .HasDefaultValue(0L)
                    .HasColumnName("id_customization");
                entity.Property(e => e.IdOrder).HasColumnName("id_order");
                entity.Property(e => e.IdOrderInvoice)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("id_order_invoice");
                entity.Property(e => e.IdShop).HasColumnName("id_shop");
                entity.Property(e => e.IdTaxRulesGroup)
                    .HasDefaultValue(0L)
                    .HasColumnName("id_tax_rules_group");
                entity.Property(e => e.IdWarehouse)
                    .HasDefaultValue(0L)
                    .HasColumnName("id_warehouse");
                entity.Property(e => e.OriginalProductPrice)
                    .HasColumnType("decimal(20, 6)")
                    .HasColumnName("original_product_price");
                entity.Property(e => e.OriginalWholesalePrice)
                    .HasColumnType("decimal(20, 6)")
                    .HasColumnName("original_wholesale_price");
                entity.Property(e => e.ProductAttributeId)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("product_attribute_id");
                entity.Property(e => e.ProductEan13)
                    .HasMaxLength(20)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("product_ean13");
                entity.Property(e => e.ProductId).HasColumnName("product_id");
                entity.Property(e => e.ProductIsbn)
                    .HasMaxLength(32)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("product_isbn");
                entity.Property(e => e.ProductMpn)
                    .HasMaxLength(40)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("product_mpn");
                entity.Property(e => e.ProductName).HasColumnName("product_name");
                entity.Property(e => e.ProductPrice)
                    .HasColumnType("decimal(20, 6)")
                    .HasColumnName("product_price");
                entity.Property(e => e.ProductQuantity).HasColumnName("product_quantity");
                entity.Property(e => e.ProductQuantityDiscount)
                    .HasColumnType("decimal(20, 6)")
                    .HasColumnName("product_quantity_discount");
                entity.Property(e => e.ProductQuantityInStock).HasColumnName("product_quantity_in_stock");
                entity.Property(e => e.ProductQuantityRefunded).HasColumnName("product_quantity_refunded");
                entity.Property(e => e.ProductQuantityReinjected).HasColumnName("product_quantity_reinjected");
                entity.Property(e => e.ProductQuantityReturn).HasColumnName("product_quantity_return");
                entity.Property(e => e.ProductReference)
                    .HasMaxLength(64)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("product_reference");
                entity.Property(e => e.ProductSupplierReference)
                    .HasMaxLength(64)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("product_supplier_reference");
                entity.Property(e => e.ProductUpc)
                    .HasMaxLength(12)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("product_upc");
                entity.Property(e => e.ProductWeight)
                    .HasColumnType("decimal(20, 6)")
                    .HasColumnName("product_weight");
                entity.Property(e => e.PurchaseSupplierPrice)
                    .HasColumnType("decimal(20, 6)")
                    .HasColumnName("purchase_supplier_price");
                entity.Property(e => e.ReductionAmount)
                    .HasColumnType("decimal(20, 6)")
                    .HasColumnName("reduction_amount");
                entity.Property(e => e.ReductionAmountTaxExcl)
                    .HasColumnType("decimal(20, 6)")
                    .HasColumnName("reduction_amount_tax_excl");
                entity.Property(e => e.ReductionAmountTaxIncl)
                    .HasColumnType("decimal(20, 6)")
                    .HasColumnName("reduction_amount_tax_incl");
                entity.Property(e => e.ReductionPercent)
                    .HasColumnType("decimal(5, 2)")
                    .HasColumnName("reduction_percent");
                entity.Property(e => e.TaxComputationMethod).HasColumnName("tax_computation_method");
                entity.Property(e => e.TaxName)
                    .HasMaxLength(16)
                    .HasColumnName("tax_name");
                entity.Property(e => e.TaxRate)
                    .HasColumnType("decimal(10, 3)")
                    .HasColumnName("tax_rate");
                entity.Property(e => e.TotalPriceTaxExcl)
                    .HasColumnType("decimal(20, 6)")
                    .HasColumnName("total_price_tax_excl");
                entity.Property(e => e.TotalPriceTaxIncl)
                    .HasColumnType("decimal(20, 6)")
                    .HasColumnName("total_price_tax_incl");
                entity.Property(e => e.TotalRefundedTaxExcl)
                    .HasColumnType("decimal(20, 6)")
                    .HasColumnName("total_refunded_tax_excl");
                entity.Property(e => e.TotalRefundedTaxIncl)
                    .HasColumnType("decimal(20, 6)")
                    .HasColumnName("total_refunded_tax_incl");
                entity.Property(e => e.TotalShippingPriceTaxExcl)
                    .HasColumnType("decimal(20, 6)")
                    .HasColumnName("total_shipping_price_tax_excl");
                entity.Property(e => e.TotalShippingPriceTaxIncl)
                    .HasColumnType("decimal(20, 6)")
                    .HasColumnName("total_shipping_price_tax_incl");
                entity.Property(e => e.UnitPriceTaxExcl)
                    .HasColumnType("decimal(20, 6)")
                    .HasColumnName("unit_price_tax_excl");
                entity.Property(e => e.UnitPriceTaxIncl)
                    .HasColumnType("decimal(20, 6)")
                    .HasColumnName("unit_price_tax_incl");
            });

            modelBuilder.Entity<EshopOrderDetailTax>(entity =>
            {
                entity
                    .HasNoKey()
                    .ToTable("eshop_order_detail_tax", "eshop");

                entity.HasIndex(e => e.IdOrderDetail, "id_order_detail");

                entity.HasIndex(e => e.IdTax, "id_tax_eshop_order_detail_tax");

                entity.Property(e => e.IdOrderDetail).HasColumnName("id_order_detail");
                entity.Property(e => e.IdTax).HasColumnName("id_tax");
                entity.Property(e => e.TotalAmount)
                    .HasColumnType("decimal(16, 6)")
                    .HasColumnName("total_amount");
                entity.Property(e => e.UnitAmount)
                    .HasColumnType("decimal(16, 6)")
                    .HasColumnName("unit_amount");
            });

            modelBuilder.Entity<EshopOrderHistory>(entity =>
            {
                entity.HasKey(e => e.IdOrderHistory).HasName("PK_eshop_order_history_id_order_history");

                entity.ToTable("eshop_order_history", "eshop");

                entity.HasIndex(e => e.IdEmployee, "id_employee");

                entity.HasIndex(e => e.IdOrderState, "id_order_state");

                entity.HasIndex(e => e.IdOrder, "order_history_order");

                entity.Property(e => e.IdOrderHistory).HasColumnName("id_order_history");
                entity.Property(e => e.DateAdd)
                    .HasPrecision(0)
                    .HasColumnName("date_add");
                entity.Property(e => e.IdEmployee).HasColumnName("id_employee");
                entity.Property(e => e.IdOrder).HasColumnName("id_order");
                entity.Property(e => e.IdOrderState).HasColumnName("id_order_state");
            });

            modelBuilder.Entity<EshopOrderInvoice>(entity =>
            {
                entity.HasKey(e => e.IdOrderInvoice).HasName("PK_eshop_order_invoice_id_order_invoice");

                entity.ToTable("eshop_order_invoice", "eshop");

                entity.HasIndex(e => e.IdOrder, "id_order");

                entity.Property(e => e.IdOrderInvoice).HasColumnName("id_order_invoice");
                entity.Property(e => e.DateAdd)
                    .HasPrecision(0)
                    .HasColumnName("date_add");
                entity.Property(e => e.DeliveryDate)
                    .HasPrecision(0)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("delivery_date");
                entity.Property(e => e.DeliveryNumber).HasColumnName("delivery_number");
                entity.Property(e => e.IdOrder).HasColumnName("id_order");
                entity.Property(e => e.Note).HasColumnName("note");
                entity.Property(e => e.Number).HasColumnName("number");
                entity.Property(e => e.ShippingTaxComputationMethod).HasColumnName("shipping_tax_computation_method");
                entity.Property(e => e.ShopAddress).HasColumnName("shop_address");
                entity.Property(e => e.TotalDiscountTaxExcl)
                    .HasColumnType("decimal(20, 6)")
                    .HasColumnName("total_discount_tax_excl");
                entity.Property(e => e.TotalDiscountTaxIncl)
                    .HasColumnType("decimal(20, 6)")
                    .HasColumnName("total_discount_tax_incl");
                entity.Property(e => e.TotalPaidTaxExcl)
                    .HasColumnType("decimal(20, 6)")
                    .HasColumnName("total_paid_tax_excl");
                entity.Property(e => e.TotalPaidTaxIncl)
                    .HasColumnType("decimal(20, 6)")
                    .HasColumnName("total_paid_tax_incl");
                entity.Property(e => e.TotalProducts)
                    .HasColumnType("decimal(20, 6)")
                    .HasColumnName("total_products");
                entity.Property(e => e.TotalProductsWt)
                    .HasColumnType("decimal(20, 6)")
                    .HasColumnName("total_products_wt");
                entity.Property(e => e.TotalShippingTaxExcl)
                    .HasColumnType("decimal(20, 6)")
                    .HasColumnName("total_shipping_tax_excl");
                entity.Property(e => e.TotalShippingTaxIncl)
                    .HasColumnType("decimal(20, 6)")
                    .HasColumnName("total_shipping_tax_incl");
                entity.Property(e => e.TotalWrappingTaxExcl)
                    .HasColumnType("decimal(20, 6)")
                    .HasColumnName("total_wrapping_tax_excl");
                entity.Property(e => e.TotalWrappingTaxIncl)
                    .HasColumnType("decimal(20, 6)")
                    .HasColumnName("total_wrapping_tax_incl");
            });

            modelBuilder.Entity<EshopOrderInvoicePayment>(entity =>
            {
                entity.HasKey(e => new { e.IdOrderInvoice, e.IdOrderPayment }).HasName("PK_eshop_order_invoice_payment_id_order_invoice");

                entity.ToTable("eshop_order_invoice_payment", "eshop");

                entity.HasIndex(e => e.IdOrder, "id_order");

                entity.HasIndex(e => e.IdOrderPayment, "order_payment");

                entity.Property(e => e.IdOrderInvoice).HasColumnName("id_order_invoice");
                entity.Property(e => e.IdOrderPayment).HasColumnName("id_order_payment");
                entity.Property(e => e.IdOrder).HasColumnName("id_order");
            });

            modelBuilder.Entity<EshopOrderInvoiceTax>(entity =>
            {
                entity
                    .HasNoKey()
                    .ToTable("eshop_order_invoice_tax", "eshop");

                entity.HasIndex(e => e.IdTax, "id_tax_eshop_order_invoice_tax");

                entity.Property(e => e.Amount)
                    .HasColumnType("decimal(10, 6)")
                    .HasColumnName("amount");
                entity.Property(e => e.IdOrderInvoice).HasColumnName("id_order_invoice");
                entity.Property(e => e.IdTax).HasColumnName("id_tax");
                entity.Property(e => e.Type)
                    .HasMaxLength(15)
                    .HasColumnName("type");
            });

            modelBuilder.Entity<EshopOrderMessage>(entity =>
            {
                entity.HasKey(e => e.IdOrderMessage).HasName("PK_eshop_order_message_id_order_message");

                entity.ToTable("eshop_order_message", "eshop");

                entity.Property(e => e.IdOrderMessage).HasColumnName("id_order_message");
                entity.Property(e => e.DateAdd)
                    .HasPrecision(0)
                    .HasColumnName("date_add");
            });

            modelBuilder.Entity<EshopOrderMessageLang>(entity =>
            {
                entity.HasKey(e => new { e.IdOrderMessage, e.IdLang }).HasName("PK_eshop_order_message_lang_id_order_message");

                entity.ToTable("eshop_order_message_lang", "eshop");

                entity.Property(e => e.IdOrderMessage).HasColumnName("id_order_message");
                entity.Property(e => e.IdLang).HasColumnName("id_lang");
                entity.Property(e => e.Message).HasColumnName("message");
                entity.Property(e => e.Name)
                    .HasMaxLength(128)
                    .HasColumnName("name");
            });

            modelBuilder.Entity<EshopOrderPayment>(entity =>
            {
                entity.HasKey(e => e.IdOrderPayment).HasName("PK_eshop_order_payment_id_order_payment");

                entity.ToTable("eshop_order_payment", "eshop");

                entity.HasIndex(e => e.OrderReference, "order_reference");

                entity.Property(e => e.IdOrderPayment).HasColumnName("id_order_payment");
                entity.Property(e => e.Amount)
                    .HasColumnType("decimal(20, 6)")
                    .HasColumnName("amount");
                entity.Property(e => e.CardBrand)
                    .HasMaxLength(254)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("card_brand");
                entity.Property(e => e.CardExpiration)
                    .HasMaxLength(7)
                    .HasDefaultValueSql("(NULL)")
                    .IsFixedLength()
                    .HasColumnName("card_expiration");
                entity.Property(e => e.CardHolder)
                    .HasMaxLength(254)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("card_holder");
                entity.Property(e => e.CardNumber)
                    .HasMaxLength(254)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("card_number");
                entity.Property(e => e.ConversionRate)
                    .HasDefaultValue(1.000000m)
                    .HasColumnType("decimal(13, 6)")
                    .HasColumnName("conversion_rate");
                entity.Property(e => e.DateAdd)
                    .HasPrecision(0)
                    .HasColumnName("date_add");
                entity.Property(e => e.IdCurrency).HasColumnName("id_currency");
                entity.Property(e => e.IdEmployee)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("id_employee");
                entity.Property(e => e.OrderReference)
                    .HasMaxLength(255)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("order_reference");
                entity.Property(e => e.PaymentMethod)
                    .HasMaxLength(255)
                    .HasColumnName("payment_method");
                entity.Property(e => e.TransactionId)
                    .HasMaxLength(254)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("transaction_id");
            });

            modelBuilder.Entity<EshopOrderReturn>(entity =>
            {
                entity.HasKey(e => e.IdOrderReturn).HasName("PK_eshop_order_return_id_order_return");

                entity.ToTable("eshop_order_return", "eshop");

                entity.HasIndex(e => e.IdOrder, "id_order");

                entity.HasIndex(e => e.IdCustomer, "order_return_customer");

                entity.Property(e => e.IdOrderReturn).HasColumnName("id_order_return");
                entity.Property(e => e.DateAdd)
                    .HasPrecision(0)
                    .HasColumnName("date_add");
                entity.Property(e => e.DateUpd)
                    .HasPrecision(0)
                    .HasColumnName("date_upd");
                entity.Property(e => e.IdCustomer).HasColumnName("id_customer");
                entity.Property(e => e.IdOrder).HasColumnName("id_order");
                entity.Property(e => e.Question).HasColumnName("question");
                entity.Property(e => e.State)
                    .HasDefaultValue((byte)1)
                    .HasColumnName("state");
            });

            modelBuilder.Entity<EshopOrderReturnDetail>(entity =>
            {
                entity.HasKey(e => new { e.IdOrderReturn, e.IdOrderDetail, e.IdCustomization }).HasName("PK_eshop_order_return_detail_id_order_return");

                entity.ToTable("eshop_order_return_detail", "eshop");

                entity.Property(e => e.IdOrderReturn).HasColumnName("id_order_return");
                entity.Property(e => e.IdOrderDetail).HasColumnName("id_order_detail");
                entity.Property(e => e.IdCustomization).HasColumnName("id_customization");
                entity.Property(e => e.ProductQuantity).HasColumnName("product_quantity");
            });

            modelBuilder.Entity<EshopOrderReturnState>(entity =>
            {
                entity.HasKey(e => e.IdOrderReturnState).HasName("PK_eshop_order_return_state_id_order_return_state");

                entity.ToTable("eshop_order_return_state", "eshop");

                entity.Property(e => e.IdOrderReturnState).HasColumnName("id_order_return_state");
                entity.Property(e => e.Color)
                    .HasMaxLength(32)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("color");
            });

            modelBuilder.Entity<EshopOrderReturnStateLang>(entity =>
            {
                entity.HasKey(e => new { e.IdOrderReturnState, e.IdLang }).HasName("PK_eshop_order_return_state_lang_id_order_return_state");

                entity.ToTable("eshop_order_return_state_lang", "eshop");

                entity.Property(e => e.IdOrderReturnState).HasColumnName("id_order_return_state");
                entity.Property(e => e.IdLang).HasColumnName("id_lang");
                entity.Property(e => e.Name)
                    .HasMaxLength(64)
                    .HasColumnName("name");
            });

            modelBuilder.Entity<EshopOrderSlip>(entity =>
            {
                entity.HasKey(e => e.IdOrderSlip).HasName("PK_eshop_order_slip_id_order_slip");

                entity.ToTable("eshop_order_slip", "eshop");

                entity.HasIndex(e => e.IdOrder, "id_order");

                entity.HasIndex(e => e.IdCustomer, "order_slip_customer");

                entity.Property(e => e.IdOrderSlip).HasColumnName("id_order_slip");
                entity.Property(e => e.Amount)
                    .HasColumnType("decimal(20, 6)")
                    .HasColumnName("amount");
                entity.Property(e => e.ConversionRate)
                    .HasDefaultValue(1.000000m)
                    .HasColumnType("decimal(13, 6)")
                    .HasColumnName("conversion_rate");
                entity.Property(e => e.DateAdd)
                    .HasPrecision(0)
                    .HasColumnName("date_add");
                entity.Property(e => e.DateUpd)
                    .HasPrecision(0)
                    .HasColumnName("date_upd");
                entity.Property(e => e.IdCustomer).HasColumnName("id_customer");
                entity.Property(e => e.IdOrder).HasColumnName("id_order");
                entity.Property(e => e.OrderSlipType).HasColumnName("order_slip_type");
                entity.Property(e => e.Partial).HasColumnName("partial");
                entity.Property(e => e.ShippingCost).HasColumnName("shipping_cost");
                entity.Property(e => e.ShippingCostAmount)
                    .HasColumnType("decimal(20, 6)")
                    .HasColumnName("shipping_cost_amount");
                entity.Property(e => e.TotalProductsTaxExcl)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnType("decimal(20, 6)")
                    .HasColumnName("total_products_tax_excl");
                entity.Property(e => e.TotalProductsTaxIncl)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnType("decimal(20, 6)")
                    .HasColumnName("total_products_tax_incl");
                entity.Property(e => e.TotalShippingTaxExcl)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnType("decimal(20, 6)")
                    .HasColumnName("total_shipping_tax_excl");
                entity.Property(e => e.TotalShippingTaxIncl)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnType("decimal(20, 6)")
                    .HasColumnName("total_shipping_tax_incl");
            });

            modelBuilder.Entity<EshopOrderSlipDetail>(entity =>
            {
                entity.HasKey(e => new { e.IdOrderSlip, e.IdOrderDetail }).HasName("PK_eshop_order_slip_detail_id_order_slip");

                entity.ToTable("eshop_order_slip_detail", "eshop");

                entity.Property(e => e.IdOrderSlip).HasColumnName("id_order_slip");
                entity.Property(e => e.IdOrderDetail).HasColumnName("id_order_detail");
                entity.Property(e => e.AmountTaxExcl)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnType("decimal(20, 6)")
                    .HasColumnName("amount_tax_excl");
                entity.Property(e => e.AmountTaxIncl)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnType("decimal(20, 6)")
                    .HasColumnName("amount_tax_incl");
                entity.Property(e => e.ProductQuantity).HasColumnName("product_quantity");
                entity.Property(e => e.TotalPriceTaxExcl)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnType("decimal(20, 6)")
                    .HasColumnName("total_price_tax_excl");
                entity.Property(e => e.TotalPriceTaxIncl)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnType("decimal(20, 6)")
                    .HasColumnName("total_price_tax_incl");
                entity.Property(e => e.UnitPriceTaxExcl)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnType("decimal(20, 6)")
                    .HasColumnName("unit_price_tax_excl");
                entity.Property(e => e.UnitPriceTaxIncl)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnType("decimal(20, 6)")
                    .HasColumnName("unit_price_tax_incl");
            });

            modelBuilder.Entity<EshopOrderState>(entity =>
            {
                entity.HasKey(e => e.IdOrderState).HasName("PK_eshop_order_state_id_order_state");

                entity.ToTable("eshop_order_state", "eshop");

                entity.HasIndex(e => e.ModuleName, "module_name");

                entity.Property(e => e.IdOrderState).HasColumnName("id_order_state");
                entity.Property(e => e.Color)
                    .HasMaxLength(32)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("color");
                entity.Property(e => e.Deleted).HasColumnName("deleted");
                entity.Property(e => e.Delivery).HasColumnName("delivery");
                entity.Property(e => e.Hidden).HasColumnName("hidden");
                entity.Property(e => e.Invoice)
                    .HasDefaultValue((byte)0)
                    .HasColumnName("invoice");
                entity.Property(e => e.Logable).HasColumnName("logable");
                entity.Property(e => e.ModuleName)
                    .HasMaxLength(255)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("module_name");
                entity.Property(e => e.Paid).HasColumnName("paid");
                entity.Property(e => e.PdfDelivery).HasColumnName("pdf_delivery");
                entity.Property(e => e.PdfInvoice).HasColumnName("pdf_invoice");
                entity.Property(e => e.SendEmail).HasColumnName("send_email");
                entity.Property(e => e.Shipped).HasColumnName("shipped");
                entity.Property(e => e.Unremovable).HasColumnName("unremovable");
            });

            modelBuilder.Entity<EshopOrderStateLang>(entity =>
            {
                entity.HasKey(e => new { e.IdOrderState, e.IdLang }).HasName("PK_eshop_order_state_lang_id_order_state");

                entity.ToTable("eshop_order_state_lang", "eshop");

                entity.Property(e => e.IdOrderState).HasColumnName("id_order_state");
                entity.Property(e => e.IdLang).HasColumnName("id_lang");
                entity.Property(e => e.Name)
                    .HasMaxLength(64)
                    .HasColumnName("name");
                entity.Property(e => e.Template)
                    .HasMaxLength(64)
                    .HasColumnName("template");
            });

            modelBuilder.Entity<EshopPack>(entity =>
            {
                entity.HasKey(e => new { e.IdProductPack, e.IdProductItem, e.IdProductAttributeItem }).HasName("PK_eshop_pack_id_product_pack");

                entity.ToTable("eshop_pack", "eshop");

                entity.HasIndex(e => new { e.IdProductItem, e.IdProductAttributeItem }, "product_item");

                entity.Property(e => e.IdProductPack).HasColumnName("id_product_pack");
                entity.Property(e => e.IdProductItem).HasColumnName("id_product_item");
                entity.Property(e => e.IdProductAttributeItem).HasColumnName("id_product_attribute_item");
                entity.Property(e => e.Quantity)
                    .HasDefaultValue(1L)
                    .HasColumnName("quantity");
            });

            modelBuilder.Entity<EshopPage>(entity =>
            {
                entity.HasKey(e => e.IdPage).HasName("PK_eshop_page_id_page");

                entity.ToTable("eshop_page", "eshop");

                entity.HasIndex(e => e.IdObject, "id_object");

                entity.HasIndex(e => e.IdPageType, "id_page_type");

                entity.Property(e => e.IdPage).HasColumnName("id_page");
                entity.Property(e => e.IdObject)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("id_object");
                entity.Property(e => e.IdPageType).HasColumnName("id_page_type");
            });

            modelBuilder.Entity<EshopPageType>(entity =>
            {
                entity.HasKey(e => e.IdPageType).HasName("PK_eshop_page_type_id_page_type");

                entity.ToTable("eshop_page_type", "eshop");

                entity.HasIndex(e => e.Name, "name");

                entity.Property(e => e.IdPageType).HasColumnName("id_page_type");
                entity.Property(e => e.Name)
                    .HasMaxLength(255)
                    .HasColumnName("name");
            });

            modelBuilder.Entity<EshopPageViewed>(entity =>
            {
                entity.HasKey(e => new { e.IdPage, e.IdDateRange, e.IdShop }).HasName("PK_eshop_page_viewed_id_page");

                entity.ToTable("eshop_page_viewed", "eshop");

                entity.Property(e => e.IdPage).HasColumnName("id_page");
                entity.Property(e => e.IdDateRange).HasColumnName("id_date_range");
                entity.Property(e => e.IdShop)
                    .HasDefaultValue(1L)
                    .HasColumnName("id_shop");
                entity.Property(e => e.Counter).HasColumnName("counter");
                entity.Property(e => e.IdShopGroup)
                    .HasDefaultValue(1L)
                    .HasColumnName("id_shop_group");
            });

            modelBuilder.Entity<EshopProduct>(entity =>
            {
                entity.HasKey(e => e.IdProduct).HasName("PK_eshop_product_id_product");

                entity.ToTable("eshop_product", "eshop");

                entity.HasIndex(e => e.DateAdd, "date_add");

                entity.HasIndex(e => e.IdCategoryDefault, "id_category_default");

                entity.HasIndex(e => e.Indexed, "indexed");

                entity.HasIndex(e => new { e.IdManufacturer, e.IdProduct }, "product_manufacturer");

                entity.HasIndex(e => e.IdSupplier, "product_supplier");

                entity.HasIndex(e => e.Reference, "reference_idx");

                entity.HasIndex(e => new { e.State, e.DateUpd }, "state");

                entity.HasIndex(e => e.SupplierReference, "supplier_reference_idx");

                entity.Property(e => e.IdProduct).HasColumnName("id_product");
                entity.Property(e => e.Active).HasColumnName("active");
                entity.Property(e => e.AdditionalDeliveryTimes)
                    .HasDefaultValue((byte)1)
                    .HasColumnName("additional_delivery_times");
                entity.Property(e => e.AdditionalShippingCost)
                    .HasColumnType("decimal(20, 6)")
                    .HasColumnName("additional_shipping_cost");
                entity.Property(e => e.AdvancedStockManagement).HasColumnName("advanced_stock_management");
                entity.Property(e => e.AvailableDate)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("available_date");
                entity.Property(e => e.AvailableForOrder)
                    .HasDefaultValue((short)1)
                    .HasColumnName("available_for_order");
                entity.Property(e => e.CacheDefaultAttribute)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("cache_default_attribute");
                entity.Property(e => e.CacheHasAttachments).HasColumnName("cache_has_attachments");
                entity.Property(e => e.CacheIsPack).HasColumnName("cache_is_pack");
                entity.Property(e => e.Condition)
                    .HasMaxLength(11)
                    .HasDefaultValue("new")
                    .HasColumnName("condition");
                entity.Property(e => e.Customizable).HasColumnName("customizable");
                entity.Property(e => e.DateAdd)
                    .HasPrecision(0)
                    .HasColumnName("date_add");
                entity.Property(e => e.DateUpd)
                    .HasPrecision(0)
                    .HasColumnName("date_upd");
                entity.Property(e => e.Depth)
                    .HasColumnType("decimal(20, 6)")
                    .HasColumnName("depth");
                entity.Property(e => e.Ean13)
                    .HasMaxLength(20)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("ean13");
                entity.Property(e => e.Ecotax)
                    .HasColumnType("decimal(17, 6)")
                    .HasColumnName("ecotax");
                entity.Property(e => e.Height)
                    .HasColumnType("decimal(20, 6)")
                    .HasColumnName("height");
                entity.Property(e => e.IdCategoryDefault)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("id_category_default");
                entity.Property(e => e.IdManufacturer)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("id_manufacturer");
                entity.Property(e => e.IdShopDefault)
                    .HasDefaultValue(1L)
                    .HasColumnName("id_shop_default");
                entity.Property(e => e.IdSupplier)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("id_supplier");
                entity.Property(e => e.IdTaxRulesGroup).HasColumnName("id_tax_rules_group");
                entity.Property(e => e.IdTypeRedirected).HasColumnName("id_type_redirected");
                entity.Property(e => e.Indexed).HasColumnName("indexed");
                entity.Property(e => e.IsVirtual).HasColumnName("is_virtual");
                entity.Property(e => e.Isbn)
                    .HasMaxLength(32)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("isbn");
                entity.Property(e => e.Location)
                    .HasMaxLength(255)
                    .HasDefaultValue("")
                    .HasColumnName("location");
                entity.Property(e => e.LowStockAlert).HasColumnName("low_stock_alert");
                entity.Property(e => e.LowStockThreshold)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("low_stock_threshold");
                entity.Property(e => e.MinimalQuantity)
                    .HasDefaultValue(1L)
                    .HasColumnName("minimal_quantity");
                entity.Property(e => e.Mpn)
                    .HasMaxLength(40)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("mpn");
                entity.Property(e => e.OnSale).HasColumnName("on_sale");
                entity.Property(e => e.OnlineOnly).HasColumnName("online_only");
                entity.Property(e => e.OutOfStock)
                    .HasDefaultValue(2L)
                    .HasColumnName("out_of_stock");
                entity.Property(e => e.PackStockType)
                    .HasDefaultValue(3L)
                    .HasColumnName("pack_stock_type");
                entity.Property(e => e.Price)
                    .HasColumnType("decimal(20, 6)")
                    .HasColumnName("price");
                entity.Property(e => e.ProductType)
                    .HasMaxLength(12)
                    .HasDefaultValue("")
                    .HasColumnName("product_type");
                entity.Property(e => e.Quantity).HasColumnName("quantity");
                entity.Property(e => e.QuantityDiscount)
                    .HasDefaultValue((short)0)
                    .HasColumnName("quantity_discount");
                entity.Property(e => e.RedirectType)
                    .HasMaxLength(13)
                    .HasDefaultValue("default")
                    .HasColumnName("redirect_type");
                entity.Property(e => e.Reference)
                    .HasMaxLength(64)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("reference");
                entity.Property(e => e.ShowCondition).HasColumnName("show_condition");
                entity.Property(e => e.ShowPrice)
                    .HasDefaultValue((short)1)
                    .HasColumnName("show_price");
                entity.Property(e => e.State)
                    .HasDefaultValue(1L)
                    .HasColumnName("state");
                entity.Property(e => e.SupplierReference)
                    .HasMaxLength(64)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("supplier_reference");
                entity.Property(e => e.TextFields).HasColumnName("text_fields");
                entity.Property(e => e.UnitPrice)
                    .HasColumnType("decimal(20, 6)")
                    .HasColumnName("unit_price");
                entity.Property(e => e.UnitPriceRatio)
                    .HasColumnType("decimal(20, 6)")
                    .HasColumnName("unit_price_ratio");
                entity.Property(e => e.Unity)
                    .HasMaxLength(255)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("unity");
                entity.Property(e => e.Upc)
                    .HasMaxLength(12)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("upc");
                entity.Property(e => e.UploadableFiles).HasColumnName("uploadable_files");
                entity.Property(e => e.Visibility)
                    .HasMaxLength(7)
                    .HasDefaultValue("both")
                    .HasColumnName("visibility");
                entity.Property(e => e.Weight)
                    .HasColumnType("decimal(20, 6)")
                    .HasColumnName("weight");
                entity.Property(e => e.WholesalePrice)
                    .HasColumnType("decimal(20, 6)")
                    .HasColumnName("wholesale_price");
                entity.Property(e => e.Width)
                    .HasColumnType("decimal(20, 6)")
                    .HasColumnName("width");
            });

            modelBuilder.Entity<EshopProductAttachment>(entity =>
            {
                entity.HasKey(e => new { e.IdProduct, e.IdAttachment }).HasName("PK_eshop_product_attachment_id_product");

                entity.ToTable("eshop_product_attachment", "eshop");

                entity.Property(e => e.IdProduct).HasColumnName("id_product");
                entity.Property(e => e.IdAttachment).HasColumnName("id_attachment");
            });

            modelBuilder.Entity<EshopProductAttribute>(entity =>
            {
                entity.HasKey(e => e.IdProductAttribute).HasName("PK_eshop_product_attribute_id_product_attribute");

                entity.ToTable("eshop_product_attribute", "eshop");

                entity.HasIndex(e => new { e.IdProduct, e.DefaultOn }, "eshop_product_attribute$product_default").IsUnique();

                entity.HasIndex(e => new { e.IdProductAttribute, e.IdProduct }, "id_product_id_product_attribute");

                entity.HasIndex(e => e.IdProduct, "product_attribute_product");

                entity.HasIndex(e => e.Reference, "reference");

                entity.HasIndex(e => e.SupplierReference, "supplier_reference");

                entity.Property(e => e.IdProductAttribute).HasColumnName("id_product_attribute");
                entity.Property(e => e.AvailableDate)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("available_date");
                entity.Property(e => e.DefaultOn)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("default_on");
                entity.Property(e => e.Ean13)
                    .HasMaxLength(20)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("ean13");
                entity.Property(e => e.Ecotax)
                    .HasColumnType("decimal(17, 6)")
                    .HasColumnName("ecotax");
                entity.Property(e => e.IdProduct).HasColumnName("id_product");
                entity.Property(e => e.Isbn)
                    .HasMaxLength(32)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("isbn");
                entity.Property(e => e.LowStockAlert).HasColumnName("low_stock_alert");
                entity.Property(e => e.LowStockThreshold)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("low_stock_threshold");
                entity.Property(e => e.MinimalQuantity)
                    .HasDefaultValue(1L)
                    .HasColumnName("minimal_quantity");
                entity.Property(e => e.Mpn)
                    .HasMaxLength(40)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("mpn");
                entity.Property(e => e.Price)
                    .HasColumnType("decimal(20, 6)")
                    .HasColumnName("price");
                entity.Property(e => e.Reference)
                    .HasMaxLength(64)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("reference");
                entity.Property(e => e.SupplierReference)
                    .HasMaxLength(64)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("supplier_reference");
                entity.Property(e => e.UnitPriceImpact)
                    .HasColumnType("decimal(20, 6)")
                    .HasColumnName("unit_price_impact");
                entity.Property(e => e.Upc)
                    .HasMaxLength(12)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("upc");
                entity.Property(e => e.Weight)
                    .HasColumnType("decimal(20, 6)")
                    .HasColumnName("weight");
                entity.Property(e => e.WholesalePrice)
                    .HasColumnType("decimal(20, 6)")
                    .HasColumnName("wholesale_price");
            });

            modelBuilder.Entity<EshopProductAttributeCombination>(entity =>
            {
                entity.HasKey(e => new { e.IdAttribute, e.IdProductAttribute }).HasName("PK_eshop_product_attribute_combination_id_attribute");

                entity.ToTable("eshop_product_attribute_combination", "eshop");

                entity.HasIndex(e => e.IdProductAttribute, "id_product_attribute");

                entity.Property(e => e.IdAttribute).HasColumnName("id_attribute");
                entity.Property(e => e.IdProductAttribute).HasColumnName("id_product_attribute");
            });

            modelBuilder.Entity<EshopProductAttributeImage>(entity =>
            {
                entity.HasKey(e => new { e.IdProductAttribute, e.IdImage }).HasName("PK_eshop_product_attribute_image_id_product_attribute");

                entity.ToTable("eshop_product_attribute_image", "eshop");

                entity.HasIndex(e => e.IdImage, "id_image");

                entity.Property(e => e.IdProductAttribute).HasColumnName("id_product_attribute");
                entity.Property(e => e.IdImage).HasColumnName("id_image");
            });

            modelBuilder.Entity<EshopProductAttributeLang>(entity =>
            {
                entity.HasKey(e => new { e.IdProductAttribute, e.IdLang }).HasName("PK_eshop_product_attribute_lang_id_product_attribute");

                entity.ToTable("eshop_product_attribute_lang", "eshop");

                entity.Property(e => e.IdProductAttribute).HasColumnName("id_product_attribute");
                entity.Property(e => e.IdLang).HasColumnName("id_lang");
                entity.Property(e => e.AvailableLater)
                    .HasMaxLength(255)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("available_later");
                entity.Property(e => e.AvailableNow)
                    .HasMaxLength(255)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("available_now");
            });

            modelBuilder.Entity<EshopProductAttributeShop>(entity =>
            {
                entity.HasKey(e => new { e.IdProductAttribute, e.IdShop }).HasName("PK_eshop_product_attribute_shop_id_product_attribute");

                entity.ToTable("eshop_product_attribute_shop", "eshop");

                entity.HasIndex(e => new { e.IdProduct, e.IdShop, e.DefaultOn }, "eshop_product_attribute_shop$id_product").IsUnique();

                entity.Property(e => e.IdProductAttribute).HasColumnName("id_product_attribute");
                entity.Property(e => e.IdShop).HasColumnName("id_shop");
                entity.Property(e => e.AvailableDate)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("available_date");
                entity.Property(e => e.DefaultOn)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("default_on");
                entity.Property(e => e.Ecotax)
                    .HasColumnType("decimal(17, 6)")
                    .HasColumnName("ecotax");
                entity.Property(e => e.IdProduct).HasColumnName("id_product");
                entity.Property(e => e.LowStockAlert).HasColumnName("low_stock_alert");
                entity.Property(e => e.LowStockThreshold)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("low_stock_threshold");
                entity.Property(e => e.MinimalQuantity)
                    .HasDefaultValue(1L)
                    .HasColumnName("minimal_quantity");
                entity.Property(e => e.Price)
                    .HasColumnType("decimal(20, 6)")
                    .HasColumnName("price");
                entity.Property(e => e.UnitPriceImpact)
                    .HasColumnType("decimal(20, 6)")
                    .HasColumnName("unit_price_impact");
                entity.Property(e => e.Weight)
                    .HasColumnType("decimal(20, 6)")
                    .HasColumnName("weight");
                entity.Property(e => e.WholesalePrice)
                    .HasColumnType("decimal(20, 6)")
                    .HasColumnName("wholesale_price");
            });

            modelBuilder.Entity<EshopProductCarrier>(entity =>
            {
                entity.HasKey(e => new { e.IdProduct, e.IdCarrierReference, e.IdShop }).HasName("PK_eshop_product_carrier_id_product");

                entity.ToTable("eshop_product_carrier", "eshop");

                entity.Property(e => e.IdProduct).HasColumnName("id_product");
                entity.Property(e => e.IdCarrierReference).HasColumnName("id_carrier_reference");
                entity.Property(e => e.IdShop).HasColumnName("id_shop");
            });

            modelBuilder.Entity<EshopProductCountryTax>(entity =>
            {
                entity.HasKey(e => new { e.IdProduct, e.IdCountry }).HasName("PK_eshop_product_country_tax_id_product");

                entity.ToTable("eshop_product_country_tax", "eshop");

                entity.Property(e => e.IdProduct).HasColumnName("id_product");
                entity.Property(e => e.IdCountry).HasColumnName("id_country");
                entity.Property(e => e.IdTax).HasColumnName("id_tax");
            });

            modelBuilder.Entity<EshopProductDownload>(entity =>
            {
                entity.HasKey(e => e.IdProductDownload).HasName("PK_eshop_product_download_id_product_download");

                entity.ToTable("eshop_product_download", "eshop");

                entity.HasIndex(e => e.IdProduct, "eshop_product_download$id_product").IsUnique();

                entity.HasIndex(e => new { e.IdProduct, e.Active }, "product_active");

                entity.Property(e => e.IdProductDownload).HasColumnName("id_product_download");
                entity.Property(e => e.Active)
                    .HasDefaultValue((byte)1)
                    .HasColumnName("active");
                entity.Property(e => e.DateAdd)
                    .HasPrecision(0)
                    .HasColumnName("date_add");
                entity.Property(e => e.DateExpiration)
                    .HasPrecision(0)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("date_expiration");
                entity.Property(e => e.DisplayFilename)
                    .HasMaxLength(255)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("display_filename");
                entity.Property(e => e.Filename)
                    .HasMaxLength(255)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("filename");
                entity.Property(e => e.IdProduct).HasColumnName("id_product");
                entity.Property(e => e.IsShareable).HasColumnName("is_shareable");
                entity.Property(e => e.NbDaysAccessible)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("nb_days_accessible");
                entity.Property(e => e.NbDownloadable)
                    .HasDefaultValue(1L)
                    .HasColumnName("nb_downloadable");
            });

            modelBuilder.Entity<EshopProductGroupReductionCache>(entity =>
            {
                entity.HasKey(e => new { e.IdProduct, e.IdGroup }).HasName("PK_eshop_product_group_reduction_cache_id_product");

                entity.ToTable("eshop_product_group_reduction_cache", "eshop");

                entity.Property(e => e.IdProduct).HasColumnName("id_product");
                entity.Property(e => e.IdGroup).HasColumnName("id_group");
                entity.Property(e => e.Reduction)
                    .HasColumnType("decimal(5, 4)")
                    .HasColumnName("reduction");
            });

            modelBuilder.Entity<EshopProductLang>(entity =>
            {
                entity.HasKey(e => new { e.IdProduct, e.IdShop, e.IdLang }).HasName("PK_eshop_product_lang_id_product");

                entity.ToTable("eshop_product_lang", "eshop");

                entity.HasIndex(e => e.IdLang, "id_lang");

                entity.HasIndex(e => e.Name, "name");

                entity.Property(e => e.IdProduct).HasColumnName("id_product");
                entity.Property(e => e.IdShop)
                    .HasDefaultValue(1L)
                    .HasColumnName("id_shop");
                entity.Property(e => e.IdLang).HasColumnName("id_lang");
                entity.Property(e => e.AvailableLater)
                    .HasMaxLength(255)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("available_later");
                entity.Property(e => e.AvailableNow)
                    .HasMaxLength(255)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("available_now");
                entity.Property(e => e.DeliveryInStock)
                    .HasMaxLength(255)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("delivery_in_stock");
                entity.Property(e => e.DeliveryOutStock)
                    .HasMaxLength(255)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("delivery_out_stock");
                entity.Property(e => e.Description).HasColumnName("description");
                entity.Property(e => e.DescriptionShort).HasColumnName("description_short");
                entity.Property(e => e.LinkRewrite)
                    .HasMaxLength(128)
                    .HasColumnName("link_rewrite");
                entity.Property(e => e.MetaDescription)
                    .HasMaxLength(512)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("meta_description");
                entity.Property(e => e.MetaTitle)
                    .HasMaxLength(128)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("meta_title");
                entity.Property(e => e.Name)
                    .HasMaxLength(128)
                    .HasColumnName("name");
            });

            modelBuilder.Entity<EshopProductSale>(entity =>
            {
                entity.HasKey(e => e.IdProduct).HasName("PK_eshop_product_sale_id_product");

                entity.ToTable("eshop_product_sale", "eshop");

                entity.HasIndex(e => e.Quantity, "quantity");

                entity.Property(e => e.IdProduct)
                    .ValueGeneratedNever()
                    .HasColumnName("id_product");
                entity.Property(e => e.DateUpd)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("date_upd");
                entity.Property(e => e.Quantity).HasColumnName("quantity");
                entity.Property(e => e.SaleNbr).HasColumnName("sale_nbr");
            });

            modelBuilder.Entity<EshopProductShop>(entity =>
            {
                entity.HasKey(e => new { e.IdProduct, e.IdShop }).HasName("PK_eshop_product_shop_id_product");

                entity.ToTable("eshop_product_shop", "eshop");

                entity.HasIndex(e => new { e.DateAdd, e.Active, e.Visibility }, "date_add");

                entity.HasIndex(e => e.IdCategoryDefault, "id_category_default");

                entity.HasIndex(e => new { e.Indexed, e.Active, e.IdProduct }, "indexed");

                entity.HasIndex(e => new { e.IdShop, e.IdTaxRulesGroup }, "shop_tax");

                entity.Property(e => e.IdProduct).HasColumnName("id_product");
                entity.Property(e => e.IdShop).HasColumnName("id_shop");
                entity.Property(e => e.Active).HasColumnName("active");
                entity.Property(e => e.AdditionalShippingCost)
                    .HasColumnType("decimal(20, 6)")
                    .HasColumnName("additional_shipping_cost");
                entity.Property(e => e.AdvancedStockManagement).HasColumnName("advanced_stock_management");
                entity.Property(e => e.AvailableDate)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("available_date");
                entity.Property(e => e.AvailableForOrder)
                    .HasDefaultValue((short)1)
                    .HasColumnName("available_for_order");
                entity.Property(e => e.CacheDefaultAttribute)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("cache_default_attribute");
                entity.Property(e => e.Condition)
                    .HasMaxLength(11)
                    .HasDefaultValue("new")
                    .HasColumnName("condition");
                entity.Property(e => e.Customizable).HasColumnName("customizable");
                entity.Property(e => e.DateAdd)
                    .HasPrecision(0)
                    .HasColumnName("date_add");
                entity.Property(e => e.DateUpd)
                    .HasPrecision(0)
                    .HasColumnName("date_upd");
                entity.Property(e => e.Ecotax)
                    .HasColumnType("decimal(17, 6)")
                    .HasColumnName("ecotax");
                entity.Property(e => e.IdCategoryDefault)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("id_category_default");
                entity.Property(e => e.IdTaxRulesGroup).HasColumnName("id_tax_rules_group");
                entity.Property(e => e.IdTypeRedirected).HasColumnName("id_type_redirected");
                entity.Property(e => e.Indexed).HasColumnName("indexed");
                entity.Property(e => e.LowStockAlert).HasColumnName("low_stock_alert");
                entity.Property(e => e.LowStockThreshold)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("low_stock_threshold");
                entity.Property(e => e.MinimalQuantity)
                    .HasDefaultValue(1L)
                    .HasColumnName("minimal_quantity");
                entity.Property(e => e.OnSale).HasColumnName("on_sale");
                entity.Property(e => e.OnlineOnly).HasColumnName("online_only");
                entity.Property(e => e.PackStockType)
                    .HasDefaultValue(3L)
                    .HasColumnName("pack_stock_type");
                entity.Property(e => e.Price)
                    .HasColumnType("decimal(20, 6)")
                    .HasColumnName("price");
                entity.Property(e => e.RedirectType)
                    .HasMaxLength(13)
                    .HasDefaultValue("default")
                    .HasColumnName("redirect_type");
                entity.Property(e => e.ShowCondition)
                    .HasDefaultValue((short)1)
                    .HasColumnName("show_condition");
                entity.Property(e => e.ShowPrice)
                    .HasDefaultValue((short)1)
                    .HasColumnName("show_price");
                entity.Property(e => e.TextFields).HasColumnName("text_fields");
                entity.Property(e => e.UnitPrice)
                    .HasColumnType("decimal(20, 6)")
                    .HasColumnName("unit_price");
                entity.Property(e => e.UnitPriceRatio)
                    .HasColumnType("decimal(20, 6)")
                    .HasColumnName("unit_price_ratio");
                entity.Property(e => e.Unity)
                    .HasMaxLength(255)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("unity");
                entity.Property(e => e.UploadableFiles).HasColumnName("uploadable_files");
                entity.Property(e => e.Visibility)
                    .HasMaxLength(7)
                    .HasDefaultValue("both")
                    .HasColumnName("visibility");
                entity.Property(e => e.WholesalePrice)
                    .HasColumnType("decimal(20, 6)")
                    .HasColumnName("wholesale_price");
            });

            modelBuilder.Entity<EshopProductSupplier>(entity =>
            {
                entity.HasKey(e => e.IdProductSupplier).HasName("PK_eshop_product_supplier_id_product_supplier");

                entity.ToTable("eshop_product_supplier", "eshop");

                entity.HasIndex(e => new { e.IdProduct, e.IdProductAttribute, e.IdSupplier }, "eshop_product_supplier$id_product").IsUnique();

                entity.HasIndex(e => new { e.IdSupplier, e.IdProduct }, "id_supplier");

                entity.Property(e => e.IdProductSupplier).HasColumnName("id_product_supplier");
                entity.Property(e => e.IdCurrency).HasColumnName("id_currency");
                entity.Property(e => e.IdProduct).HasColumnName("id_product");
                entity.Property(e => e.IdProductAttribute).HasColumnName("id_product_attribute");
                entity.Property(e => e.IdSupplier).HasColumnName("id_supplier");
                entity.Property(e => e.ProductSupplierPriceTe)
                    .HasColumnType("decimal(20, 6)")
                    .HasColumnName("product_supplier_price_te");
                entity.Property(e => e.ProductSupplierReference)
                    .HasMaxLength(64)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("product_supplier_reference");
            });

            modelBuilder.Entity<EshopProductTag>(entity =>
            {
                entity.HasKey(e => new { e.IdProduct, e.IdTag }).HasName("PK_eshop_product_tag_id_product");

                entity.ToTable("eshop_product_tag", "eshop");

                entity.HasIndex(e => new { e.IdLang, e.IdTag }, "id_lang");

                entity.HasIndex(e => e.IdTag, "id_tag");

                entity.Property(e => e.IdProduct).HasColumnName("id_product");
                entity.Property(e => e.IdTag).HasColumnName("id_tag");
                entity.Property(e => e.IdLang).HasColumnName("id_lang");
            });

            modelBuilder.Entity<EshopProfile>(entity =>
            {
                entity.HasKey(e => e.IdProfile).HasName("PK_eshop_profile_id_profile");

                entity.ToTable("eshop_profile", "eshop");

                entity.Property(e => e.IdProfile).HasColumnName("id_profile");
            });

            modelBuilder.Entity<EshopProfileLang>(entity =>
            {
                entity.HasKey(e => new { e.IdProfile, e.IdLang }).HasName("PK_eshop_profile_lang_id_profile");

                entity.ToTable("eshop_profile_lang", "eshop");

                entity.Property(e => e.IdProfile).HasColumnName("id_profile");
                entity.Property(e => e.IdLang).HasColumnName("id_lang");
                entity.Property(e => e.Name)
                    .HasMaxLength(128)
                    .HasColumnName("name");
            });

            modelBuilder.Entity<EshopQuickAccess>(entity =>
            {
                entity.HasKey(e => e.IdQuickAccess).HasName("PK_eshop_quick_access_id_quick_access");

                entity.ToTable("eshop_quick_access", "eshop");

                entity.Property(e => e.IdQuickAccess).HasColumnName("id_quick_access");
                entity.Property(e => e.Link)
                    .HasMaxLength(255)
                    .HasColumnName("link");
                entity.Property(e => e.NewWindow).HasColumnName("new_window");
            });

            modelBuilder.Entity<EshopQuickAccessLang>(entity =>
            {
                entity.HasKey(e => new { e.IdQuickAccess, e.IdLang }).HasName("PK_eshop_quick_access_lang_id_quick_access");

                entity.ToTable("eshop_quick_access_lang", "eshop");

                entity.Property(e => e.IdQuickAccess).HasColumnName("id_quick_access");
                entity.Property(e => e.IdLang).HasColumnName("id_lang");
                entity.Property(e => e.Name)
                    .HasMaxLength(32)
                    .HasColumnName("name");
            });

            modelBuilder.Entity<EshopRangePrice>(entity =>
            {
                entity.HasKey(e => e.IdRangePrice).HasName("PK_eshop_range_price_id_range_price");

                entity.ToTable("eshop_range_price", "eshop");

                entity.HasIndex(e => new { e.IdCarrier, e.Delimiter1, e.Delimiter2 }, "eshop_range_price$id_carrier").IsUnique();

                entity.Property(e => e.IdRangePrice).HasColumnName("id_range_price");
                entity.Property(e => e.Delimiter1)
                    .HasColumnType("decimal(20, 6)")
                    .HasColumnName("delimiter1");
                entity.Property(e => e.Delimiter2)
                    .HasColumnType("decimal(20, 6)")
                    .HasColumnName("delimiter2");
                entity.Property(e => e.IdCarrier).HasColumnName("id_carrier");
            });

            modelBuilder.Entity<EshopRangeWeight>(entity =>
            {
                entity.HasKey(e => e.IdRangeWeight).HasName("PK_eshop_range_weight_id_range_weight");

                entity.ToTable("eshop_range_weight", "eshop");

                entity.HasIndex(e => new { e.IdCarrier, e.Delimiter1, e.Delimiter2 }, "eshop_range_weight$id_carrier").IsUnique();

                entity.Property(e => e.IdRangeWeight).HasColumnName("id_range_weight");
                entity.Property(e => e.Delimiter1)
                    .HasColumnType("decimal(20, 6)")
                    .HasColumnName("delimiter1");
                entity.Property(e => e.Delimiter2)
                    .HasColumnType("decimal(20, 6)")
                    .HasColumnName("delimiter2");
                entity.Property(e => e.IdCarrier).HasColumnName("id_carrier");
            });

            modelBuilder.Entity<EshopRequestSql>(entity =>
            {
                entity.HasKey(e => e.IdRequestSql).HasName("PK_eshop_request_sql_id_request_sql");

                entity.ToTable("eshop_request_sql", "eshop");

                entity.Property(e => e.IdRequestSql).HasColumnName("id_request_sql");
                entity.Property(e => e.Name)
                    .HasMaxLength(200)
                    .HasColumnName("name");
                entity.Property(e => e.Sql).HasColumnName("sql");
            });

            modelBuilder.Entity<EshopRequiredField>(entity =>
            {
                entity.HasKey(e => e.IdRequiredField).HasName("PK_eshop_required_field_id_required_field");

                entity.ToTable("eshop_required_field", "eshop");

                entity.HasIndex(e => e.ObjectName, "object_name");

                entity.Property(e => e.IdRequiredField).HasColumnName("id_required_field");
                entity.Property(e => e.FieldName)
                    .HasMaxLength(32)
                    .HasColumnName("field_name");
                entity.Property(e => e.ObjectName)
                    .HasMaxLength(32)
                    .HasColumnName("object_name");
            });

            modelBuilder.Entity<EshopRisk>(entity =>
            {
                entity.HasKey(e => e.IdRisk).HasName("PK_eshop_risk_id_risk");

                entity.ToTable("eshop_risk", "eshop");

                entity.Property(e => e.IdRisk).HasColumnName("id_risk");
                entity.Property(e => e.Color)
                    .HasMaxLength(32)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("color");
                entity.Property(e => e.Percent).HasColumnName("percent");
            });

            modelBuilder.Entity<EshopRiskLang>(entity =>
            {
                entity.HasKey(e => new { e.IdRisk, e.IdLang }).HasName("PK_eshop_risk_lang_id_risk");

                entity.ToTable("eshop_risk_lang", "eshop");

                entity.HasIndex(e => e.IdRisk, "id_risk");

                entity.Property(e => e.IdRisk).HasColumnName("id_risk");
                entity.Property(e => e.IdLang).HasColumnName("id_lang");
                entity.Property(e => e.Name)
                    .HasMaxLength(20)
                    .HasColumnName("name");
            });

            modelBuilder.Entity<EshopSearchEngine>(entity =>
            {
                entity.HasKey(e => e.IdSearchEngine).HasName("PK_eshop_search_engine_id_search_engine");

                entity.ToTable("eshop_search_engine", "eshop");

                entity.Property(e => e.IdSearchEngine).HasColumnName("id_search_engine");
                entity.Property(e => e.Getvar)
                    .HasMaxLength(16)
                    .HasColumnName("getvar");
                entity.Property(e => e.Server)
                    .HasMaxLength(64)
                    .HasColumnName("server");
            });

            modelBuilder.Entity<EshopSearchIndex>(entity =>
            {
                entity.HasKey(e => new { e.IdWord, e.IdProduct }).HasName("PK_eshop_search_index_id_word");

                entity.ToTable("eshop_search_index", "eshop");

                entity.HasIndex(e => new { e.IdProduct, e.Weight }, "id_product");

                entity.Property(e => e.IdWord).HasColumnName("id_word");
                entity.Property(e => e.IdProduct).HasColumnName("id_product");
                entity.Property(e => e.Weight)
                    .HasDefaultValue(1)
                    .HasColumnName("weight");
            });

            modelBuilder.Entity<EshopSearchWord>(entity =>
            {
                entity.HasKey(e => e.IdWord).HasName("PK_eshop_search_word_id_word");

                entity.ToTable("eshop_search_word", "eshop");

                entity.HasIndex(e => new { e.IdLang, e.IdShop, e.Word }, "eshop_search_word$id_lang").IsUnique();

                entity.Property(e => e.IdWord).HasColumnName("id_word");
                entity.Property(e => e.IdLang).HasColumnName("id_lang");
                entity.Property(e => e.IdShop)
                    .HasDefaultValue(1L)
                    .HasColumnName("id_shop");
                entity.Property(e => e.Word)
                    .HasMaxLength(30)
                    .HasColumnName("word");
            });

            modelBuilder.Entity<EshopShop>(entity =>
            {
                entity.HasKey(e => e.IdShop).HasName("PK_eshop_shop_id_shop");

                entity.ToTable("eshop_shop", "eshop");

                entity.HasIndex(e => e.IdShopGroup, "IDX_CBDFBB9EF5C9E40");

                entity.Property(e => e.IdShop).HasColumnName("id_shop");
                entity.Property(e => e.Active).HasColumnName("active");
                entity.Property(e => e.Color)
                    .HasMaxLength(50)
                    .HasColumnName("color");
                entity.Property(e => e.Deleted).HasColumnName("deleted");
                entity.Property(e => e.IdCategory).HasColumnName("id_category");
                entity.Property(e => e.IdShopGroup).HasColumnName("id_shop_group");
                entity.Property(e => e.Name)
                    .HasMaxLength(64)
                    .HasColumnName("name");
                entity.Property(e => e.ThemeName)
                    .HasMaxLength(255)
                    .HasColumnName("theme_name");
            });

            modelBuilder.Entity<EshopShopGroup>(entity =>
            {
                entity.HasKey(e => e.IdShopGroup).HasName("PK_eshop_shop_group_id_shop_group");

                entity.ToTable("eshop_shop_group", "eshop");

                entity.Property(e => e.IdShopGroup).HasColumnName("id_shop_group");
                entity.Property(e => e.Active).HasColumnName("active");
                entity.Property(e => e.Color)
                    .HasMaxLength(50)
                    .HasColumnName("color");
                entity.Property(e => e.Deleted).HasColumnName("deleted");
                entity.Property(e => e.Name)
                    .HasMaxLength(64)
                    .HasColumnName("name");
                entity.Property(e => e.ShareCustomer).HasColumnName("share_customer");
                entity.Property(e => e.ShareOrder).HasColumnName("share_order");
                entity.Property(e => e.ShareStock).HasColumnName("share_stock");
            });

            modelBuilder.Entity<EshopShopUrl>(entity =>
            {
                entity.HasKey(e => e.IdShopUrl).HasName("PK_eshop_shop_url_id_shop_url");

                entity.ToTable("eshop_shop_url", "eshop");

                entity.HasIndex(e => e.IdShop, "IDX_279F19DA274A50A0");

                entity.HasIndex(e => new { e.Domain, e.PhysicalUri, e.VirtualUri }, "eshop_shop_url$full_shop_url").IsUnique();

                entity.HasIndex(e => new { e.DomainSsl, e.PhysicalUri, e.VirtualUri }, "eshop_shop_url$full_shop_url_ssl").IsUnique();

                entity.HasIndex(e => new { e.IdShop, e.Main }, "id_shop");

                entity.Property(e => e.IdShopUrl).HasColumnName("id_shop_url");
                entity.Property(e => e.Active).HasColumnName("active");
                entity.Property(e => e.Domain)
                    .HasMaxLength(255)
                    .HasColumnName("domain");
                entity.Property(e => e.DomainSsl)
                    .HasMaxLength(255)
                    .HasColumnName("domain_ssl");
                entity.Property(e => e.IdShop).HasColumnName("id_shop");
                entity.Property(e => e.Main).HasColumnName("main");
                entity.Property(e => e.PhysicalUri)
                    .HasMaxLength(64)
                    .HasColumnName("physical_uri");
                entity.Property(e => e.VirtualUri)
                    .HasMaxLength(64)
                    .HasColumnName("virtual_uri");
            });

            modelBuilder.Entity<EshopSmartyCache>(entity =>
            {
                entity.HasKey(e => e.IdSmartyCache).HasName("PK_eshop_smarty_cache_id_smarty_cache");

                entity.ToTable("eshop_smarty_cache", "eshop");

                entity.HasIndex(e => e.CacheId, "cache_id");

                entity.HasIndex(e => e.Modified, "modified");

                entity.HasIndex(e => e.Name, "name");

                entity.Property(e => e.IdSmartyCache)
                    .HasMaxLength(40)
                    .IsFixedLength()
                    .HasColumnName("id_smarty_cache");
                entity.Property(e => e.CacheId)
                    .HasMaxLength(254)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("cache_id");
                entity.Property(e => e.Content).HasColumnName("content");
                entity.Property(e => e.Modified)
                   .HasDefaultValueSql(dateTimeStr)
                    .HasColumnType(dateTimeType)
                    .HasColumnName("modified");
                entity.Property(e => e.Name)
                    .HasMaxLength(40)
                    .IsFixedLength()
                    .HasColumnName("name");
            });

            modelBuilder.Entity<EshopSmartyLastFlush>(entity =>
            {
                entity.HasKey(e => e.Type).HasName("PK_eshop_smarty_last_flush_type");

                entity.ToTable("eshop_smarty_last_flush", "eshop");

                entity.Property(e => e.Type)
                    .HasMaxLength(8)
                    .HasColumnName("type");
                entity.Property(e => e.LastFlush)
                    .HasPrecision(0)
                   .HasDefaultValueSql(dateTimeStr)
                    .HasColumnName("last_flush");
            });

            modelBuilder.Entity<EshopSmartyLazyCache>(entity =>
            {
                entity.HasKey(e => new { e.TemplateHash, e.CacheId, e.CompileId }).HasName("PK_eshop_smarty_lazy_cache_template_hash");

                entity.ToTable("eshop_smarty_lazy_cache", "eshop");

                entity.Property(e => e.TemplateHash)
                    .HasMaxLength(32)
                    .HasDefaultValue("")
                    .HasColumnName("template_hash");
                entity.Property(e => e.CacheId)
                    .HasMaxLength(191)
                    .HasDefaultValue("")
                    .HasColumnName("cache_id");
                entity.Property(e => e.CompileId)
                    .HasMaxLength(32)
                    .HasDefaultValue("")
                    .HasColumnName("compile_id");
                entity.Property(e => e.Filepath)
                    .HasMaxLength(255)
                    .HasDefaultValue("")
                    .HasColumnName("filepath");
                entity.Property(e => e.LastUpdate)
                    .HasPrecision(0)
                    .HasDefaultValueSql(dateTimeStr)
                    .HasColumnName("last_update");
            });

            modelBuilder.Entity<EshopSpecificPrice>(entity =>
            {
                entity.HasKey(e => e.IdSpecificPrice).HasName("PK_eshop_specific_price_id_specific_price");

                entity.ToTable("eshop_specific_price", "eshop");

                entity.HasIndex(e => new { e.IdProduct, e.IdProductAttribute, e.IdCustomer, e.IdCart, e.From, e.To, e.IdShop, e.IdShopGroup, e.IdCurrency, e.IdCountry, e.IdGroup, e.FromQuantity, e.IdSpecificPriceRule }, "eshop_specific_price$id_product_2").IsUnique();

                entity.HasIndex(e => e.From, "from");

                entity.HasIndex(e => e.FromQuantity, "from_quantity");

                entity.HasIndex(e => e.IdCart, "id_cart");

                entity.HasIndex(e => e.IdCustomer, "id_customer");

                entity.HasIndex(e => new { e.IdProduct, e.IdShop, e.IdCurrency, e.IdCountry, e.IdGroup, e.IdCustomer, e.FromQuantity, e.From, e.To }, "id_product");

                entity.HasIndex(e => e.IdProductAttribute, "id_product_attribute");

                entity.HasIndex(e => e.IdShop, "id_shop");

                entity.HasIndex(e => e.IdSpecificPriceRule, "id_specific_price_rule");

                entity.HasIndex(e => e.To, "to");

                entity.Property(e => e.IdSpecificPrice).HasColumnName("id_specific_price");
                entity.Property(e => e.From)
                    .HasPrecision(0)
                    .HasColumnName("from");
                entity.Property(e => e.FromQuantity).HasColumnName("from_quantity");
                entity.Property(e => e.IdCart).HasColumnName("id_cart");
                entity.Property(e => e.IdCountry).HasColumnName("id_country");
                entity.Property(e => e.IdCurrency).HasColumnName("id_currency");
                entity.Property(e => e.IdCustomer).HasColumnName("id_customer");
                entity.Property(e => e.IdGroup).HasColumnName("id_group");
                entity.Property(e => e.IdProduct).HasColumnName("id_product");
                entity.Property(e => e.IdProductAttribute).HasColumnName("id_product_attribute");
                entity.Property(e => e.IdShop)
                    .HasDefaultValue(1L)
                    .HasColumnName("id_shop");
                entity.Property(e => e.IdShopGroup).HasColumnName("id_shop_group");
                entity.Property(e => e.IdSpecificPriceRule).HasColumnName("id_specific_price_rule");
                entity.Property(e => e.Price)
                    .HasColumnType("decimal(20, 6)")
                    .HasColumnName("price");
                entity.Property(e => e.Reduction)
                    .HasColumnType("decimal(20, 6)")
                    .HasColumnName("reduction");
                entity.Property(e => e.ReductionTax)
                    .HasDefaultValue((short)1)
                    .HasColumnName("reduction_tax");
                entity.Property(e => e.ReductionType)
                    .HasMaxLength(10)
                    .HasColumnName("reduction_type");
                entity.Property(e => e.To)
                    .HasPrecision(0)
                    .HasColumnName("to");
            });

            modelBuilder.Entity<EshopSpecificPricePriority>(entity =>
            {
                entity.HasKey(e => new { e.IdSpecificPricePriority, e.IdProduct }).HasName("PK_eshop_specific_price_priority_id_specific_price_priority");

                entity.ToTable("eshop_specific_price_priority", "eshop");

                entity.HasIndex(e => e.IdProduct, "eshop_specific_price_priority$id_product").IsUnique();

                entity.Property(e => e.IdSpecificPricePriority)
                    .ValueGeneratedOnAdd()
                    .HasColumnName("id_specific_price_priority");
                entity.Property(e => e.IdProduct).HasColumnName("id_product");
                entity.Property(e => e.Priority)
                    .HasMaxLength(80)
                    .HasColumnName("priority");
            });

            modelBuilder.Entity<EshopSpecificPriceRule>(entity =>
            {
                entity.HasKey(e => e.IdSpecificPriceRule).HasName("PK_eshop_specific_price_rule_id_specific_price_rule");

                entity.ToTable("eshop_specific_price_rule", "eshop");

                entity.HasIndex(e => new { e.IdShop, e.IdCurrency, e.IdCountry, e.IdGroup, e.FromQuantity, e.From, e.To }, "id_product");

                entity.Property(e => e.IdSpecificPriceRule).HasColumnName("id_specific_price_rule");
                entity.Property(e => e.From)
                    .HasPrecision(0)
                    .HasColumnName("from");
                entity.Property(e => e.FromQuantity).HasColumnName("from_quantity");
                entity.Property(e => e.IdCountry).HasColumnName("id_country");
                entity.Property(e => e.IdCurrency).HasColumnName("id_currency");
                entity.Property(e => e.IdGroup).HasColumnName("id_group");
                entity.Property(e => e.IdShop)
                    .HasDefaultValue(1L)
                    .HasColumnName("id_shop");
                entity.Property(e => e.Name)
                    .HasMaxLength(255)
                    .HasColumnName("name");
                entity.Property(e => e.Price)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnType("decimal(20, 6)")
                    .HasColumnName("price");
                entity.Property(e => e.Reduction)
                    .HasColumnType("decimal(20, 6)")
                    .HasColumnName("reduction");
                entity.Property(e => e.ReductionTax)
                    .HasDefaultValue((short)1)
                    .HasColumnName("reduction_tax");
                entity.Property(e => e.ReductionType)
                    .HasMaxLength(10)
                    .HasColumnName("reduction_type");
                entity.Property(e => e.To)
                    .HasPrecision(0)
                    .HasColumnName("to");
            });

            modelBuilder.Entity<EshopSpecificPriceRuleCondition>(entity =>
            {
                entity.HasKey(e => e.IdSpecificPriceRuleCondition).HasName("PK_eshop_specific_price_rule_condition_id_specific_price_rule_condition");

                entity.ToTable("eshop_specific_price_rule_condition", "eshop");

                entity.HasIndex(e => e.IdSpecificPriceRuleConditionGroup, "id_specific_price_rule_condition_group");

                entity.Property(e => e.IdSpecificPriceRuleCondition).HasColumnName("id_specific_price_rule_condition");
                entity.Property(e => e.IdSpecificPriceRuleConditionGroup).HasColumnName("id_specific_price_rule_condition_group");
                entity.Property(e => e.Type)
                    .HasMaxLength(255)
                    .HasColumnName("type");
                entity.Property(e => e.Value)
                    .HasMaxLength(255)
                    .HasColumnName("value");
            });

            modelBuilder.Entity<EshopSpecificPriceRuleConditionGroup>(entity =>
            {
                entity.HasKey(e => new { e.IdSpecificPriceRuleConditionGroup, e.IdSpecificPriceRule }).HasName("PK_eshop_specific_price_rule_condition_group_id_specific_price_rule_condition_group");

                entity.ToTable("eshop_specific_price_rule_condition_group", "eshop");

                entity.Property(e => e.IdSpecificPriceRuleConditionGroup)
                    .ValueGeneratedOnAdd()
                    .HasColumnName("id_specific_price_rule_condition_group");
                entity.Property(e => e.IdSpecificPriceRule).HasColumnName("id_specific_price_rule");
            });

            modelBuilder.Entity<EshopState>(entity =>
            {
                entity.HasKey(e => e.IdState).HasName("PK_eshop_state_id_state");

                entity.ToTable("eshop_state", "eshop");

                entity.HasIndex(e => e.IdCountry, "id_country");

                entity.HasIndex(e => e.IdZone, "id_zone");

                entity.HasIndex(e => e.Name, "name");

                entity.Property(e => e.IdState).HasColumnName("id_state");
                entity.Property(e => e.Active).HasColumnName("active");
                entity.Property(e => e.IdCountry).HasColumnName("id_country");
                entity.Property(e => e.IdZone).HasColumnName("id_zone");
                entity.Property(e => e.IsoCode)
                    .HasMaxLength(7)
                    .HasColumnName("iso_code");
                entity.Property(e => e.Name)
                    .HasMaxLength(80)
                    .HasColumnName("name");
                entity.Property(e => e.TaxBehavior).HasColumnName("tax_behavior");
            });

            modelBuilder.Entity<EshopStock>(entity =>
            {
                entity.HasKey(e => e.IdStock).HasName("PK_eshop_stock_id_stock");

                entity.ToTable("eshop_stock", "eshop");

                entity.HasIndex(e => e.IdProduct, "id_product");

                entity.HasIndex(e => e.IdProductAttribute, "id_product_attribute");

                entity.HasIndex(e => e.IdWarehouse, "id_warehouse");

                entity.Property(e => e.IdStock).HasColumnName("id_stock");
                entity.Property(e => e.Ean13)
                    .HasMaxLength(20)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("ean13");
                entity.Property(e => e.IdProduct).HasColumnName("id_product");
                entity.Property(e => e.IdProductAttribute).HasColumnName("id_product_attribute");
                entity.Property(e => e.IdWarehouse).HasColumnName("id_warehouse");
                entity.Property(e => e.Isbn)
                    .HasMaxLength(32)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("isbn");
                entity.Property(e => e.Mpn)
                    .HasMaxLength(40)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("mpn");
                entity.Property(e => e.PhysicalQuantity).HasColumnName("physical_quantity");
                entity.Property(e => e.PriceTe)
                    .HasDefaultValue(0.000000m)
                    .HasColumnType("decimal(20, 6)")
                    .HasColumnName("price_te");
                entity.Property(e => e.Reference)
                    .HasMaxLength(64)
                    .HasColumnName("reference");
                entity.Property(e => e.Upc)
                    .HasMaxLength(12)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("upc");
                entity.Property(e => e.UsableQuantity).HasColumnName("usable_quantity");
            });

            modelBuilder.Entity<EshopStockAvailable>(entity =>
            {
                entity.HasKey(e => e.IdStockAvailable).HasName("PK_eshop_stock_available_id_stock_available");

                entity.ToTable("eshop_stock_available", "eshop");

                entity.HasIndex(e => new { e.IdProduct, e.IdProductAttribute, e.IdShop, e.IdShopGroup }, "eshop_stock_available$product_sqlstock").IsUnique();

                entity.HasIndex(e => e.IdProduct, "id_product");

                entity.HasIndex(e => e.IdProductAttribute, "id_product_attribute");

                entity.HasIndex(e => e.IdShop, "id_shop");

                entity.HasIndex(e => e.IdShopGroup, "id_shop_group");

                entity.Property(e => e.IdStockAvailable).HasColumnName("id_stock_available");
                entity.Property(e => e.DependsOnStock).HasColumnName("depends_on_stock");
                entity.Property(e => e.IdProduct).HasColumnName("id_product");
                entity.Property(e => e.IdProductAttribute).HasColumnName("id_product_attribute");
                entity.Property(e => e.IdShop).HasColumnName("id_shop");
                entity.Property(e => e.IdShopGroup).HasColumnName("id_shop_group");
                entity.Property(e => e.Location)
                    .HasMaxLength(255)
                    .HasDefaultValue("")
                    .HasColumnName("location");
                entity.Property(e => e.OutOfStock).HasColumnName("out_of_stock");
                entity.Property(e => e.PhysicalQuantity).HasColumnName("physical_quantity");
                entity.Property(e => e.Quantity).HasColumnName("quantity");
                entity.Property(e => e.ReservedQuantity).HasColumnName("reserved_quantity");
            });

            modelBuilder.Entity<EshopStockMvt>(entity =>
            {
                entity.HasKey(e => e.IdStockMvt).HasName("PK_eshop_stock_mvt_id_stock_mvt");

                entity.ToTable("eshop_stock_mvt", "eshop");

                entity.HasIndex(e => e.IdStock, "id_stock");

                entity.HasIndex(e => e.IdStockMvtReason, "id_stock_mvt_reason");

                entity.Property(e => e.IdStockMvt).HasColumnName("id_stock_mvt");
                entity.Property(e => e.CurrentWa)
                    .HasDefaultValue(0.000000m)
                    .HasColumnType("decimal(20, 6)")
                    .HasColumnName("current_wa");
                entity.Property(e => e.DateAdd)
                    .HasPrecision(0)
                    .HasColumnName("date_add");
                entity.Property(e => e.EmployeeFirstname)
                    .HasMaxLength(255)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("employee_firstname");
                entity.Property(e => e.EmployeeLastname)
                    .HasMaxLength(255)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("employee_lastname");
                entity.Property(e => e.IdEmployee).HasColumnName("id_employee");
                entity.Property(e => e.IdOrder)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("id_order");
                entity.Property(e => e.IdStock).HasColumnName("id_stock");
                entity.Property(e => e.IdStockMvtReason).HasColumnName("id_stock_mvt_reason");
                entity.Property(e => e.IdSupplyOrder)
                    .HasDefaultValue(0)
                    .HasColumnName("id_supply_order");
                entity.Property(e => e.LastWa)
                    .HasDefaultValue(0.000000m)
                    .HasColumnType("decimal(20, 6)")
                    .HasColumnName("last_wa");
                entity.Property(e => e.PhysicalQuantity).HasColumnName("physical_quantity");
                entity.Property(e => e.PriceTe)
                    .HasDefaultValue(0.000000m)
                    .HasColumnType("decimal(20, 6)")
                    .HasColumnName("price_te");
                entity.Property(e => e.Referer)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("referer");
                entity.Property(e => e.Sign)
                    .HasDefaultValue((short)1)
                    .HasColumnName("sign");
                entity.Property(e=>e.IdStockTransferShipmentDetail)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("id_stock_transfer_shipment_detail");
                entity.Property(e => e.IdStockTransferReceiptDetail)
                   .HasDefaultValueSql("(NULL)")
                   .HasColumnName("id_stock_transfer_receipt_detail");
                entity.Property(e => e.IdStockReservation)
                   .HasDefaultValueSql("(NULL)")
                   .HasColumnName("id_stock_reservation");
            });

            modelBuilder.Entity<EshopStockMvtReason>(entity =>
            {
                entity.HasKey(e => e.IdStockMvtReason).HasName("PK_eshop_stock_mvt_reason_id_stock_mvt_reason");

                entity.ToTable("eshop_stock_mvt_reason", "eshop");

                entity.Property(e => e.IdStockMvtReason).HasColumnName("id_stock_mvt_reason");
                entity.Property(e => e.DateAdd)
                    .HasPrecision(0)
                    .HasColumnName("date_add");
                entity.Property(e => e.DateUpd)
                    .HasPrecision(0)
                    .HasColumnName("date_upd");
                entity.Property(e => e.Deleted).HasColumnName("deleted");
                entity.Property(e => e.Sign)
                    .HasDefaultValue((short)1)
                    .HasColumnName("sign");
            });

            modelBuilder.Entity<EshopStockMvtReasonLang>(entity =>
            {
                entity.HasKey(e => new { e.IdStockMvtReason, e.IdLang }).HasName("PK_eshop_stock_mvt_reason_lang_id_stock_mvt_reason");

                entity.ToTable("eshop_stock_mvt_reason_lang", "eshop");

                entity.Property(e => e.IdStockMvtReason).HasColumnName("id_stock_mvt_reason");
                entity.Property(e => e.IdLang).HasColumnName("id_lang");
                entity.Property(e => e.Name)
                    .HasMaxLength(255)
                    .HasColumnName("name");
            });

            modelBuilder.Entity<EshopStore>(entity =>
            {
                entity.HasKey(e => e.IdStore).HasName("PK_eshop_store_id_store");

                entity.ToTable("eshop_store", "eshop");

                entity.Property(e => e.IdStore).HasColumnName("id_store");
                entity.Property(e => e.Active).HasColumnName("active");
                entity.Property(e => e.City)
                    .HasMaxLength(64)
                    .HasColumnName("city");
                entity.Property(e => e.DateAdd)
                    .HasPrecision(0)
                    .HasColumnName("date_add");
                entity.Property(e => e.DateUpd)
                    .HasPrecision(0)
                    .HasColumnName("date_upd");
                entity.Property(e => e.Email)
                    .HasMaxLength(255)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("email");
                entity.Property(e => e.Fax)
                    .HasMaxLength(16)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("fax");
                entity.Property(e => e.IdCountry).HasColumnName("id_country");
                entity.Property(e => e.IdState)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("id_state");
                entity.Property(e => e.Latitude)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnType("decimal(13, 8)")
                    .HasColumnName("latitude");
                entity.Property(e => e.Longitude)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnType("decimal(13, 8)")
                    .HasColumnName("longitude");
                entity.Property(e => e.Phone)
                    .HasMaxLength(16)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("phone");
                entity.Property(e => e.Postcode)
                    .HasMaxLength(12)
                    .HasColumnName("postcode");
            });

            modelBuilder.Entity<EshopStoreLang>(entity =>
            {
                entity.HasKey(e => new { e.IdStore, e.IdLang }).HasName("PK_eshop_store_lang_id_store");

                entity.ToTable("eshop_store_lang", "eshop");

                entity.Property(e => e.IdStore).HasColumnName("id_store");
                entity.Property(e => e.IdLang).HasColumnName("id_lang");
                entity.Property(e => e.Address1)
                    .HasMaxLength(255)
                    .HasColumnName("address1");
                entity.Property(e => e.Address2)
                    .HasMaxLength(255)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("address2");
                entity.Property(e => e.Hours).HasColumnName("hours");
                entity.Property(e => e.Name)
                    .HasMaxLength(255)
                    .HasColumnName("name");
                entity.Property(e => e.Note).HasColumnName("note");
            });

            modelBuilder.Entity<EshopStoreShop>(entity =>
            {
                entity.HasKey(e => new { e.IdStore, e.IdShop }).HasName("PK_eshop_store_shop_id_store");

                entity.ToTable("eshop_store_shop", "eshop");

                entity.HasIndex(e => e.IdShop, "id_shop");

                entity.Property(e => e.IdStore).HasColumnName("id_store");
                entity.Property(e => e.IdShop).HasColumnName("id_shop");
            });

            modelBuilder.Entity<EshopSupplier>(entity =>
            {
                entity.HasKey(e => e.IdSupplier).HasName("PK_eshop_supplier_id_supplier");

                entity.ToTable("eshop_supplier", "eshop");

                entity.Property(e => e.IdSupplier).HasColumnName("id_supplier");
                entity.Property(e => e.Active).HasColumnName("active");
                entity.Property(e => e.DateAdd)
                    .HasPrecision(0)
                    .HasColumnName("date_add");
                entity.Property(e => e.DateUpd)
                    .HasPrecision(0)
                    .HasColumnName("date_upd");
                entity.Property(e => e.Name)
                    .HasMaxLength(64)
                    .HasColumnName("name");
            });

            modelBuilder.Entity<EshopSupplierLang>(entity =>
            {
                entity.HasKey(e => new { e.IdSupplier, e.IdLang }).HasName("PK_eshop_supplier_lang_id_supplier");

                entity.ToTable("eshop_supplier_lang", "eshop");

                entity.Property(e => e.IdSupplier).HasColumnName("id_supplier");
                entity.Property(e => e.IdLang).HasColumnName("id_lang");
                entity.Property(e => e.Description).HasColumnName("description");
                entity.Property(e => e.MetaDescription)
                    .HasMaxLength(512)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("meta_description");
                entity.Property(e => e.MetaTitle)
                    .HasMaxLength(255)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("meta_title");
            });

            modelBuilder.Entity<EshopSupplierShop>(entity =>
            {
                entity.HasKey(e => new { e.IdSupplier, e.IdShop }).HasName("PK_eshop_supplier_shop_id_supplier");

                entity.ToTable("eshop_supplier_shop", "eshop");

                entity.HasIndex(e => e.IdShop, "id_shop");

                entity.Property(e => e.IdSupplier).HasColumnName("id_supplier");
                entity.Property(e => e.IdShop).HasColumnName("id_shop");
            });

            modelBuilder.Entity<EshopSupplyOrder>(entity =>
            {
                entity.HasKey(e => e.IdSupplyOrder).HasName("PK_eshop_supply_order_id_supply_order");

                entity.ToTable("eshop_supply_order", "eshop");

                entity.HasIndex(e => e.IdSupplier, "id_supplier");

                entity.HasIndex(e => e.IdWarehouse, "id_warehouse");

                entity.HasIndex(e => e.Reference, "reference");

                entity.Property(e => e.IdSupplyOrder).HasColumnName("id_supply_order");
                entity.Property(e => e.DateAdd)
                    .HasPrecision(0)
                    .HasColumnName("date_add");
                entity.Property(e => e.DateDeliveryExpected)
                    .HasPrecision(0)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("date_delivery_expected");
                entity.Property(e => e.DateUpd)
                    .HasPrecision(0)
                    .HasColumnName("date_upd");
                entity.Property(e => e.DiscountRate)
                    .HasDefaultValue(0.000000m)
                    .HasColumnType("decimal(20, 6)")
                    .HasColumnName("discount_rate");
                entity.Property(e => e.DiscountValueTe)
                    .HasDefaultValue(0.000000m)
                    .HasColumnType("decimal(20, 6)")
                    .HasColumnName("discount_value_te");
                entity.Property(e => e.IdCurrency).HasColumnName("id_currency");
                entity.Property(e => e.IdLang).HasColumnName("id_lang");
                entity.Property(e => e.IdRefCurrency).HasColumnName("id_ref_currency");
                entity.Property(e => e.IdSupplier).HasColumnName("id_supplier");
                entity.Property(e => e.IdSupplyOrderState).HasColumnName("id_supply_order_state");
                entity.Property(e => e.IdWarehouse).HasColumnName("id_warehouse");
                entity.Property(e => e.IsTemplate)
                    .HasDefaultValue((short)0)
                    .HasColumnName("is_template");
                entity.Property(e => e.Reference)
                    .HasMaxLength(64)
                    .HasColumnName("reference");
                entity.Property(e => e.SupplierName)
                    .HasMaxLength(64)
                    .HasColumnName("supplier_name");
                entity.Property(e => e.TotalTax)
                    .HasDefaultValue(0.000000m)
                    .HasColumnType("decimal(20, 6)")
                    .HasColumnName("total_tax");
                entity.Property(e => e.TotalTe)
                    .HasDefaultValue(0.000000m)
                    .HasColumnType("decimal(20, 6)")
                    .HasColumnName("total_te");
                entity.Property(e => e.TotalTi)
                    .HasDefaultValue(0.000000m)
                    .HasColumnType("decimal(20, 6)")
                    .HasColumnName("total_ti");
                entity.Property(e => e.TotalWithDiscountTe)
                    .HasDefaultValue(0.000000m)
                    .HasColumnType("decimal(20, 6)")
                    .HasColumnName("total_with_discount_te");
            });

            modelBuilder.Entity<EshopSupplyOrderDetail>(entity =>
            {
                entity.HasKey(e => e.IdSupplyOrderDetail).HasName("PK_eshop_supply_order_detail_id_supply_order_detail");

                entity.ToTable("eshop_supply_order_detail", "eshop");

                entity.HasIndex(e => e.IdProductAttribute, "id_product_attribute");

                entity.HasIndex(e => new { e.IdProduct, e.IdProductAttribute }, "id_product_product_attribute");

                entity.HasIndex(e => new { e.IdSupplyOrder, e.IdProduct }, "id_supply_order");

                entity.Property(e => e.IdSupplyOrderDetail).HasColumnName("id_supply_order_detail");
                entity.Property(e => e.DiscountRate)
                    .HasDefaultValue(0.000000m)
                    .HasColumnType("decimal(20, 6)")
                    .HasColumnName("discount_rate");
                entity.Property(e => e.DiscountValueTe)
                    .HasDefaultValue(0.000000m)
                    .HasColumnType("decimal(20, 6)")
                    .HasColumnName("discount_value_te");
                entity.Property(e => e.Ean13)
                    .HasMaxLength(20)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("ean13");
                entity.Property(e => e.ExchangeRate)
                    .HasDefaultValue(0.000000m)
                    .HasColumnType("decimal(20, 6)")
                    .HasColumnName("exchange_rate");
                entity.Property(e => e.IdCurrency).HasColumnName("id_currency");
                entity.Property(e => e.IdProduct).HasColumnName("id_product");
                entity.Property(e => e.IdProductAttribute).HasColumnName("id_product_attribute");
                entity.Property(e => e.IdSupplyOrder).HasColumnName("id_supply_order");
                entity.Property(e => e.Isbn)
                    .HasMaxLength(32)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("isbn");
                entity.Property(e => e.Mpn)
                    .HasMaxLength(40)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("mpn");
                entity.Property(e => e.Name)
                    .HasMaxLength(128)
                    .HasColumnName("name");
                entity.Property(e => e.PriceTe)
                    .HasDefaultValue(0.000000m)
                    .HasColumnType("decimal(20, 6)")
                    .HasColumnName("price_te");
                entity.Property(e => e.PriceTi)
                    .HasDefaultValue(0.000000m)
                    .HasColumnType("decimal(20, 6)")
                    .HasColumnName("price_ti");
                entity.Property(e => e.PriceWithDiscountTe)
                    .HasDefaultValue(0.000000m)
                    .HasColumnType("decimal(20, 6)")
                    .HasColumnName("price_with_discount_te");
                entity.Property(e => e.PriceWithOrderDiscountTe)
                    .HasDefaultValue(0.000000m)
                    .HasColumnType("decimal(20, 6)")
                    .HasColumnName("price_with_order_discount_te");
                entity.Property(e => e.QuantityExpected).HasColumnName("quantity_expected");
                entity.Property(e => e.QuantityReceived).HasColumnName("quantity_received");
                entity.Property(e => e.Reference)
                    .HasMaxLength(64)
                    .HasColumnName("reference");
                entity.Property(e => e.SupplierReference)
                    .HasMaxLength(64)
                    .HasColumnName("supplier_reference");
                entity.Property(e => e.TaxRate)
                    .HasDefaultValue(0.000000m)
                    .HasColumnType("decimal(20, 6)")
                    .HasColumnName("tax_rate");
                entity.Property(e => e.TaxValue)
                    .HasDefaultValue(0.000000m)
                    .HasColumnType("decimal(20, 6)")
                    .HasColumnName("tax_value");
                entity.Property(e => e.TaxValueWithOrderDiscount)
                    .HasDefaultValue(0.000000m)
                    .HasColumnType("decimal(20, 6)")
                    .HasColumnName("tax_value_with_order_discount");
                entity.Property(e => e.UnitPriceTe)
                    .HasDefaultValue(0.000000m)
                    .HasColumnType("decimal(20, 6)")
                    .HasColumnName("unit_price_te");
                entity.Property(e => e.Upc)
                    .HasMaxLength(12)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("upc");
            });

            modelBuilder.Entity<EshopSupplyOrderHistory>(entity =>
            {
                entity.HasKey(e => e.IdSupplyOrderHistory).HasName("PK_eshop_supply_order_history_id_supply_order_history");

                entity.ToTable("eshop_supply_order_history", "eshop");

                entity.HasIndex(e => e.IdEmployee, "id_employee");

                entity.HasIndex(e => e.IdState, "id_state");

                entity.HasIndex(e => e.IdSupplyOrder, "id_supply_order");

                entity.Property(e => e.IdSupplyOrderHistory).HasColumnName("id_supply_order_history");
                entity.Property(e => e.DateAdd)
                    .HasPrecision(0)
                    .HasColumnName("date_add");
                entity.Property(e => e.EmployeeFirstname)
                    .HasMaxLength(255)
                    .HasDefaultValue("")
                    .HasColumnName("employee_firstname");
                entity.Property(e => e.EmployeeLastname)
                    .HasMaxLength(255)
                    .HasDefaultValue("")
                    .HasColumnName("employee_lastname");
                entity.Property(e => e.IdEmployee).HasColumnName("id_employee");
                entity.Property(e => e.IdState).HasColumnName("id_state");
                entity.Property(e => e.IdSupplyOrder).HasColumnName("id_supply_order");
            });

            modelBuilder.Entity<EshopSupplyOrderReceiptHistory>(entity =>
            {
                entity.HasKey(e => e.IdSupplyOrderReceiptHistory).HasName("PK_eshop_supply_order_receipt_history_id_supply_order_receipt_history");

                entity.ToTable("eshop_supply_order_receipt_history", "eshop");

                entity.HasIndex(e => e.IdSupplyOrderDetail, "id_supply_order_detail");

                entity.HasIndex(e => e.IdSupplyOrderState, "id_supply_order_state");

                entity.Property(e => e.IdSupplyOrderReceiptHistory).HasColumnName("id_supply_order_receipt_history");
                entity.Property(e => e.DateAdd)
                    .HasPrecision(0)
                    .HasColumnName("date_add");
                entity.Property(e => e.EmployeeFirstname)
                    .HasMaxLength(255)
                    .HasDefaultValue("")
                    .HasColumnName("employee_firstname");
                entity.Property(e => e.EmployeeLastname)
                    .HasMaxLength(255)
                    .HasDefaultValue("")
                    .HasColumnName("employee_lastname");
                entity.Property(e => e.IdEmployee).HasColumnName("id_employee");
                entity.Property(e => e.IdSupplyOrderDetail).HasColumnName("id_supply_order_detail");
                entity.Property(e => e.IdSupplyOrderState).HasColumnName("id_supply_order_state");
                entity.Property(e => e.Quantity).HasColumnName("quantity");
            });

            modelBuilder.Entity<EshopSupplyOrderState>(entity =>
            {
                entity.HasKey(e => e.IdSupplyOrderState).HasName("PK_eshop_supply_order_state_id_supply_order_state");

                entity.ToTable("eshop_supply_order_state", "eshop");

                entity.Property(e => e.IdSupplyOrderState).HasColumnName("id_supply_order_state");
                entity.Property(e => e.Color)
                    .HasMaxLength(32)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("color");
                entity.Property(e => e.DeliveryNote).HasColumnName("delivery_note");
                entity.Property(e => e.Editable).HasColumnName("editable");
                entity.Property(e => e.Enclosed).HasColumnName("enclosed");
                entity.Property(e => e.PendingReceipt).HasColumnName("pending_receipt");
                entity.Property(e => e.ReceiptState).HasColumnName("receipt_state");
            });

            modelBuilder.Entity<EshopSupplyOrderStateLang>(entity =>
            {
                entity.HasKey(e => new { e.IdSupplyOrderState, e.IdLang }).HasName("PK_eshop_supply_order_state_lang_id_supply_order_state");

                entity.ToTable("eshop_supply_order_state_lang", "eshop");

                entity.Property(e => e.IdSupplyOrderState).HasColumnName("id_supply_order_state");
                entity.Property(e => e.IdLang).HasColumnName("id_lang");
                entity.Property(e => e.Name)
                    .HasMaxLength(128)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("name");
            });

            modelBuilder.Entity<EshopTab>(entity =>
            {
                entity.HasKey(e => e.IdTab).HasName("PK_eshop_tab_id_tab");

                entity.ToTable("eshop_tab", "eshop");

                entity.Property(e => e.IdTab).HasColumnName("id_tab");
                entity.Property(e => e.Active).HasColumnName("active");
                entity.Property(e => e.ClassName)
                    .HasMaxLength(64)
                    .HasColumnName("class_name");
                entity.Property(e => e.Enabled).HasColumnName("enabled");
                entity.Property(e => e.Icon)
                    .HasMaxLength(32)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("icon");
                entity.Property(e => e.IdParent).HasColumnName("id_parent");
                entity.Property(e => e.Module)
                    .HasMaxLength(64)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("module");
                entity.Property(e => e.Position).HasColumnName("position");
                entity.Property(e => e.RouteName)
                    .HasMaxLength(256)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("route_name");
                entity.Property(e => e.Wording)
                    .HasMaxLength(255)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("wording");
                entity.Property(e => e.WordingDomain)
                    .HasMaxLength(255)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("wording_domain");
            });

            modelBuilder.Entity<EshopTabLang>(entity =>
            {
                entity.HasKey(e => new { e.IdTab, e.IdLang }).HasName("PK_eshop_tab_lang_id_tab");

                entity.ToTable("eshop_tab_lang", "eshop");

                entity.HasIndex(e => e.IdLang, "IDX_CFD9262DBA299860");

                entity.HasIndex(e => e.IdTab, "IDX_CFD9262DED47AB56");

                entity.Property(e => e.IdTab).HasColumnName("id_tab");
                entity.Property(e => e.IdLang).HasColumnName("id_lang");
                entity.Property(e => e.Name)
                    .HasMaxLength(128)
                    .HasColumnName("name");
            });

            modelBuilder.Entity<EshopTabModulePreference>(entity =>
            {
                entity.HasKey(e => e.IdTabModulePreference).HasName("PK_eshop_tab_module_preference_id_tab_module_preference");

                entity.ToTable("eshop_tab_module_preference", "eshop");

                entity.HasIndex(e => new { e.IdEmployee, e.IdTab, e.Module }, "eshop_tab_module_preference$employee_module").IsUnique();

                entity.Property(e => e.IdTabModulePreference).HasColumnName("id_tab_module_preference");
                entity.Property(e => e.IdEmployee).HasColumnName("id_employee");
                entity.Property(e => e.IdTab).HasColumnName("id_tab");
                entity.Property(e => e.Module)
                    .HasMaxLength(191)
                    .HasColumnName("module");
            });

            modelBuilder.Entity<EshopTag>(entity =>
            {
                entity.HasKey(e => e.IdTag).HasName("PK_eshop_tag_id_tag");

                entity.ToTable("eshop_tag", "eshop");

                entity.HasIndex(e => e.IdLang, "id_lang");

                entity.HasIndex(e => e.Name, "tag_name");

                entity.Property(e => e.IdTag).HasColumnName("id_tag");
                entity.Property(e => e.IdLang).HasColumnName("id_lang");
                entity.Property(e => e.Name)
                    .HasMaxLength(32)
                    .HasColumnName("name");
            });

            modelBuilder.Entity<EshopTagCount>(entity =>
            {
                entity.HasKey(e => new { e.IdGroup, e.IdTag }).HasName("PK_eshop_tag_count_id_group");

                entity.ToTable("eshop_tag_count", "eshop");

                entity.HasIndex(e => new { e.IdGroup, e.IdLang, e.IdShop, e.Counter }, "id_group");

                entity.Property(e => e.IdGroup).HasColumnName("id_group");
                entity.Property(e => e.IdTag).HasColumnName("id_tag");
                entity.Property(e => e.Counter).HasColumnName("counter");
                entity.Property(e => e.IdLang).HasColumnName("id_lang");
                entity.Property(e => e.IdShop).HasColumnName("id_shop");
            });

            modelBuilder.Entity<EshopTax>(entity =>
            {
                entity.HasKey(e => e.IdTax).HasName("PK_eshop_tax_id_tax");

                entity.ToTable("eshop_tax", "eshop");

                entity.Property(e => e.IdTax).HasColumnName("id_tax");
                entity.Property(e => e.Active)
                    .HasDefaultValue((byte)1)
                    .HasColumnName("active");
                entity.Property(e => e.Deleted).HasColumnName("deleted");
                entity.Property(e => e.Rate)
                    .HasColumnType("decimal(10, 3)")
                    .HasColumnName("rate");
            });

            modelBuilder.Entity<EshopTaxLang>(entity =>
            {
                entity.HasKey(e => new { e.IdTax, e.IdLang }).HasName("PK_eshop_tax_lang_id_tax");

                entity.ToTable("eshop_tax_lang", "eshop");

                entity.Property(e => e.IdTax).HasColumnName("id_tax");
                entity.Property(e => e.IdLang).HasColumnName("id_lang");
                entity.Property(e => e.Name)
                    .HasMaxLength(32)
                    .HasColumnName("name");
            });

            modelBuilder.Entity<EshopTaxRule>(entity =>
            {
                entity.HasKey(e => e.IdTaxRule).HasName("PK_eshop_tax_rule_id_tax_rule");

                entity.ToTable("eshop_tax_rule", "eshop");

                entity.HasIndex(e => new { e.IdTaxRulesGroup, e.IdCountry, e.IdState, e.ZipcodeFrom }, "category_getproducts");

                entity.HasIndex(e => e.IdTax, "id_tax_eshop_tax_rule");

                entity.HasIndex(e => e.IdTaxRulesGroup, "id_tax_rules_group");

                entity.Property(e => e.IdTaxRule).HasColumnName("id_tax_rule");
                entity.Property(e => e.Behavior).HasColumnName("behavior");
                entity.Property(e => e.Description)
                    .HasMaxLength(100)
                    .HasColumnName("description");
                entity.Property(e => e.IdCountry).HasColumnName("id_country");
                entity.Property(e => e.IdState).HasColumnName("id_state");
                entity.Property(e => e.IdTax).HasColumnName("id_tax");
                entity.Property(e => e.IdTaxRulesGroup).HasColumnName("id_tax_rules_group");
                entity.Property(e => e.ZipcodeFrom)
                    .HasMaxLength(12)
                    .HasColumnName("zipcode_from");
                entity.Property(e => e.ZipcodeTo)
                    .HasMaxLength(12)
                    .HasColumnName("zipcode_to");
            });

            modelBuilder.Entity<EshopTaxRulesGroup>(entity =>
            {
                entity.HasKey(e => e.IdTaxRulesGroup).HasName("PK_eshop_tax_rules_group_id_tax_rules_group");

                entity.ToTable("eshop_tax_rules_group", "eshop");

                entity.Property(e => e.IdTaxRulesGroup).HasColumnName("id_tax_rules_group");
                entity.Property(e => e.Active).HasColumnName("active");
                entity.Property(e => e.DateAdd)
                    .HasPrecision(0)
                    .HasColumnName("date_add");
                entity.Property(e => e.DateUpd)
                    .HasPrecision(0)
                    .HasColumnName("date_upd");
                entity.Property(e => e.Deleted).HasColumnName("deleted");
                entity.Property(e => e.Name)
                    .HasMaxLength(64)
                    .HasColumnName("name");
            });

            modelBuilder.Entity<EshopTaxRulesGroupShop>(entity =>
            {
                entity.HasKey(e => new { e.IdTaxRulesGroup, e.IdShop }).HasName("PK_eshop_tax_rules_group_shop_id_tax_rules_group");

                entity.ToTable("eshop_tax_rules_group_shop", "eshop");

                entity.HasIndex(e => e.IdShop, "id_shop");

                entity.Property(e => e.IdTaxRulesGroup).HasColumnName("id_tax_rules_group");
                entity.Property(e => e.IdShop).HasColumnName("id_shop");
            });

            modelBuilder.Entity<EshopTimezone>(entity =>
            {
                entity.HasKey(e => e.IdTimezone).HasName("PK_eshop_timezone_id_timezone");

                entity.ToTable("eshop_timezone", "eshop");

                entity.Property(e => e.IdTimezone).HasColumnName("id_timezone");
                entity.Property(e => e.Name)
                    .HasMaxLength(32)
                    .HasColumnName("name");
            });

            modelBuilder.Entity<EshopTranslation>(entity =>
            {
                entity.HasKey(e => e.IdTranslation).HasName("PK_eshop_translation_id_translation");

                entity.ToTable("eshop_translation", "eshop");

                entity.HasIndex(e => e.IdLang, "IDX_ADEBEB36BA299860");

                entity.HasIndex(e => e.Domain, "key");

                entity.Property(e => e.IdTranslation).HasColumnName("id_translation");
                entity.Property(e => e.Domain)
                    .HasMaxLength(80)
                    .HasColumnName("domain");
                entity.Property(e => e.IdLang).HasColumnName("id_lang");
                entity.Property(e => e.Key).HasColumnName("key");
                entity.Property(e => e.Theme)
                    .HasMaxLength(32)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("theme");
                entity.Property(e => e.Translation).HasColumnName("translation");
            });

            modelBuilder.Entity<EshopWarehouse>(entity =>
            {
                entity.HasKey(e => e.IdWarehouse).HasName("PK_eshop_warehouse_id_warehouse");

                entity.ToTable("eshop_warehouse", "eshop");

                entity.Property(e => e.IdWarehouse).HasColumnName("id_warehouse");
                entity.Property(e => e.Deleted).HasColumnName("deleted");
                entity.Property(e => e.IdAddress).HasColumnName("id_address");
                entity.Property(e => e.IdCurrency).HasColumnName("id_currency");
                entity.Property(e => e.IdEmployee).HasColumnName("id_employee");
                entity.Property(e => e.ManagementType)
                    .HasMaxLength(4)
                    .HasDefaultValue("WA")
                    .HasColumnName("management_type");
                entity.Property(e => e.Name)
                    .HasMaxLength(45)
                    .HasColumnName("name");
                entity.Property(e => e.Reference)
                    .HasMaxLength(64)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("reference");
            });

            modelBuilder.Entity<EshopWarehouseCarrier>(entity =>
            {
                entity.HasKey(e => new { e.IdWarehouse, e.IdCarrier }).HasName("PK_eshop_warehouse_carrier_id_warehouse");

                entity.ToTable("eshop_warehouse_carrier", "eshop");

                entity.HasIndex(e => e.IdCarrier, "id_carrier");

                entity.HasIndex(e => e.IdWarehouse, "id_warehouse");

                entity.Property(e => e.IdWarehouse).HasColumnName("id_warehouse");
                entity.Property(e => e.IdCarrier).HasColumnName("id_carrier");
            });

            modelBuilder.Entity<EshopWarehouseProductLocation>(entity =>
            {
                entity.HasKey(e => e.IdWarehouseProductLocation).HasName("PK_eshop_warehouse_product_location_id_warehouse_product_location");

                entity.ToTable("eshop_warehouse_product_location", "eshop");

                entity.HasIndex(e => new { e.IdProduct, e.IdProductAttribute, e.IdWarehouse }, "eshop_warehouse_product_location$id_product").IsUnique();

                entity.Property(e => e.IdWarehouseProductLocation).HasColumnName("id_warehouse_product_location");
                entity.Property(e => e.IdProduct).HasColumnName("id_product");
                entity.Property(e => e.IdProductAttribute).HasColumnName("id_product_attribute");
                entity.Property(e => e.IdWarehouse).HasColumnName("id_warehouse");
                entity.Property(e => e.Location)
                    .HasMaxLength(64)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("location");
            });

            modelBuilder.Entity<EshopWarehouseShop>(entity =>
            {
                entity.HasKey(e => new { e.IdWarehouse, e.IdShop }).HasName("PK_eshop_warehouse_shop_id_warehouse");

                entity.ToTable("eshop_warehouse_shop", "eshop");

                entity.HasIndex(e => e.IdShop, "id_shop");

                entity.HasIndex(e => e.IdWarehouse, "id_warehouse");

                entity.Property(e => e.IdWarehouse).HasColumnName("id_warehouse");
                entity.Property(e => e.IdShop).HasColumnName("id_shop");
            });

            modelBuilder.Entity<EshopWebBrowser>(entity =>
            {
                entity.HasKey(e => e.IdWebBrowser).HasName("PK_eshop_web_browser_id_web_browser");

                entity.ToTable("eshop_web_browser", "eshop");

                entity.Property(e => e.IdWebBrowser).HasColumnName("id_web_browser");
                entity.Property(e => e.Name)
                    .HasMaxLength(64)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("name");
            });

            modelBuilder.Entity<EshopWebserviceAccount>(entity =>
            {
                entity.HasKey(e => e.IdWebserviceAccount).HasName("PK_eshop_webservice_account_id_webservice_account");

                entity.ToTable("eshop_webservice_account", "eshop");

                entity.HasIndex(e => e.Key, "key");

                entity.Property(e => e.IdWebserviceAccount).HasColumnName("id_webservice_account");
                entity.Property(e => e.Active).HasColumnName("active");
                entity.Property(e => e.ClassName)
                    .HasMaxLength(50)
                    .HasDefaultValue("WebserviceRequest")
                    .HasColumnName("class_name");
                entity.Property(e => e.Description).HasColumnName("description");
                entity.Property(e => e.IsModule).HasColumnName("is_module");
                entity.Property(e => e.Key)
                    .HasMaxLength(32)
                    .HasColumnName("key");
                entity.Property(e => e.ModuleName)
                    .HasMaxLength(50)
                    .HasDefaultValueSql("(NULL)")
                    .HasColumnName("module_name");
            });

            modelBuilder.Entity<EshopWebserviceAccountShop>(entity =>
            {
                entity.HasKey(e => new { e.IdWebserviceAccount, e.IdShop }).HasName("PK_eshop_webservice_account_shop_id_webservice_account");

                entity.ToTable("eshop_webservice_account_shop", "eshop");

                entity.HasIndex(e => e.IdShop, "id_shop");

                entity.Property(e => e.IdWebserviceAccount).HasColumnName("id_webservice_account");
                entity.Property(e => e.IdShop).HasColumnName("id_shop");
            });

            modelBuilder.Entity<EshopWebservicePermission>(entity =>
            {
                entity.HasKey(e => e.IdWebservicePermission).HasName("PK_eshop_webservice_permission_id_webservice_permission");

                entity.ToTable("eshop_webservice_permission", "eshop");

                entity.HasIndex(e => new { e.Resource, e.Method, e.IdWebserviceAccount }, "eshop_webservice_permission$resource_2").IsUnique();

                entity.HasIndex(e => e.IdWebserviceAccount, "id_webservice_account");

                entity.HasIndex(e => e.Method, "method");

                entity.HasIndex(e => e.Resource, "resource");

                entity.Property(e => e.IdWebservicePermission).HasColumnName("id_webservice_permission");
                entity.Property(e => e.IdWebserviceAccount).HasColumnName("id_webservice_account");
                entity.Property(e => e.Method)
                    .HasMaxLength(6)
                    .HasColumnName("method");
                entity.Property(e => e.Resource)
                    .HasMaxLength(50)
                    .HasColumnName("resource");
            });

            modelBuilder.Entity<EshopZone>(entity =>
            {
                entity.HasKey(e => e.IdZone).HasName("PK_eshop_zone_id_zone");

                entity.ToTable("eshop_zone", "eshop");

                entity.Property(e => e.IdZone).HasColumnName("id_zone");
                entity.Property(e => e.Active).HasColumnName("active");
                entity.Property(e => e.Name)
                    .HasMaxLength(64)
                    .HasColumnName("name");
            });

            modelBuilder.Entity<EshopZoneShop>(entity =>
            {
                entity.HasKey(e => new { e.IdZone, e.IdShop }).HasName("PK_eshop_zone_shop_id_zone");

                entity.ToTable("eshop_zone_shop", "eshop");

                entity.HasIndex(e => e.IdShop, "id_shop");

                entity.Property(e => e.IdZone).HasColumnName("id_zone");
                entity.Property(e => e.IdShop).HasColumnName("id_shop");
            });

            ConfigureStockTransfers(modelBuilder);
            ConfigureProductServices(modelBuilder);
            OnModelCreatingPartial(modelBuilder);
        }
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
