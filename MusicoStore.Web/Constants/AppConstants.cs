namespace MusicoStore.Web.Constants
{
    /// <summary>
    /// Constants for TempData message keys to avoid magic strings
    /// </summary>
    public static class TempDataKeys
    {
        public const string SuccessMessage = "SuccessMessage";
        public const string ErrorMessage = "ErrorMessage";
        public const string InfoMessage = "InfoMessage";
        public const string WarningMessage = "WarningMessage";
    }

    /// <summary>
    /// Constants for common validation error messages
    /// </summary>
    public static class ValidationMessages
    {
        public const string Required = "{0} is required";
        public const string InvalidRange = "{0} must be between {1} and {2}";
        public const string InvalidLength = "{0} must be between {1} and {2} characters";
        public const string InvalidEmail = "Please enter a valid email address";
        public const string PasswordMismatch = "Passwords do not match";
    }

    /// <summary>
    /// Constants for pagination defaults
    /// </summary>
    public static class PaginationDefaults
    {
        public const int DefaultPageSize = 20;
        public const int AdminPageSize = 20;
        public const int PublicPageSize = 24;
        public const int MinPageSize = 1;
        public const int MaxPageSize = 100;
    }

    /// <summary>
    /// Constants for cache keys to avoid magic strings
    /// </summary>
    public static class CacheKeys
    {
        public const string AllCategories = "Categories_All";
        public const string ActiveCategories = "Categories_Active";
        public static string CategoryDetail(int id) => $"Category_Detail_{id}";
    }

    /// <summary>
    /// Constants for session keys
    /// </summary>
    public static class SessionKeys
    {
        public const string ShoppingCart = "ShoppingCart";
        public const string AppliedCoupon = "AppliedCoupon";
    }

    /// <summary>
    /// Constants for image settings
    /// </summary>
    public static class ImageSettings
    {
        public const long MaxFileSize = 5 * 1024 * 1024; // 5 MB
        public static readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".png", ".gif", ".webp" };
        public const string PlaceholderImage = "/images/placeholder.png";
    }
}
