namespace Blazor.Shop.Model.Db.Models;

public enum ServicePricingType : short
{
    FixedPrice = 1, PercentageOfProductPrice = 2, PriceRange = 3, CustomCalculation = 4
}

public enum ServiceQuantityMode : short
{
    PerProductUnit = 1, PerCartLine = 2, PerOrder = 3, CustomerDefined = 4
}

public enum WarrantyType : short { Standard = 1, Extended = 2 }
public enum WarrantyStatus : short { Pending = 1, Active = 2, Expired = 3, Cancelled = 4 }
public enum WarrantyClaimStatus : short
{
    Submitted = 1, UnderReview = 2, Approved = 3, Rejected = 4, Resolved = 5, Withdrawn = 6
}
