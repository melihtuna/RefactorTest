namespace RefactorTest.Core.Common;

public static class BusinessConstants
{
    public const string DefaultCurrency = "USD";
    public const string PremiumTier = "PREMIUM";
    public const string StandardTier = "STANDARD";
    public const decimal BaseProcessingFee = 0.029m;
    public const decimal FlatFee = 0.30m;
    public const int MaxRetryAttempts = 3;
    public const string ReportPrefix = "RPT";
    public const string PaymentPrefix = "PAY";
    public const int CacheExpirySeconds = 300;
    public const string UsCountry = "US";
    public const string EuRegion = "EU";
    public const decimal HighValueThreshold = 1000m;
    public const decimal VipDiscountRate = 0.05m;
    public const string LogCategoryOrders = "Orders";
    public const string LogCategoryPayments = "Payments";
    public const string LogCategoryReports = "Reports";
}
