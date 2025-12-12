using System.Globalization;

namespace MusicoStore.Web.Helpers
{
    /// <summary>
    /// Provides currency formatting functionality based on configured settings.
    /// </summary>
    public interface ICurrencyFormatter
    {
        string FormatCurrency(decimal amount);
        string FormatCurrency(decimal? amount);
        string GetCurrencySymbol();
    }

    /// <summary>
    /// Default implementation of currency formatter using configured culture and symbol.
    /// </summary>
    public class CurrencyFormatter : ICurrencyFormatter
    {
        private readonly string _currencySymbol;
        private readonly CultureInfo _culture;

        public CurrencyFormatter(string currencySymbol, CultureInfo culture)
        {
            _currencySymbol = currencySymbol ?? throw new ArgumentNullException(nameof(currencySymbol));
            _culture = culture ?? throw new ArgumentNullException(nameof(culture));
        }

        public string FormatCurrency(decimal amount)
        {
            return $"{amount.ToString("N2", _culture)} {_currencySymbol}";
        }

        public string FormatCurrency(decimal? amount)
        {
            return amount.HasValue
                ? FormatCurrency(amount.Value)
                : $"0.00 {_currencySymbol}";
        }

        public string GetCurrencySymbol()
        {
            return _currencySymbol;
        }
    }

    /// <summary>
    /// Extension methods for decimal currency formatting.
    /// </summary>
    public static class CurrencyExtensions
    {
        private static ICurrencyFormatter? _formatter;

        /// <summary>
        /// Initializes the currency formatter. Called once at application startup.
        /// </summary>
        public static void Initialize(ICurrencyFormatter formatter)
        {
            _formatter = formatter ?? throw new ArgumentNullException(nameof(formatter));
        }

        /// <summary>
        /// Formats a decimal amount as currency using the configured formatter.
        /// </summary>
        public static string FormatCurrency(this decimal amount)
        {
            if (_formatter == null)
            {
                throw new InvalidOperationException("CurrencyExtensions must be initialized before use.");
            }
            return _formatter.FormatCurrency(amount);
        }

        /// <summary>
        /// Formats a nullable decimal amount as currency using the configured formatter.
        /// </summary>
        public static string FormatCurrency(this decimal? amount)
        {
            if (_formatter == null)
            {
                throw new InvalidOperationException("CurrencyExtensions must be initialized before use.");
            }
            return _formatter.FormatCurrency(amount);
        }

        /// <summary>
        /// Gets the configured currency symbol.
        /// </summary>
        public static string GetCurrencySymbol()
        {
            if (_formatter == null)
            {
                throw new InvalidOperationException("CurrencyExtensions must be initialized before use.");
            }
            return _formatter.GetCurrencySymbol();
        }
    }
}
