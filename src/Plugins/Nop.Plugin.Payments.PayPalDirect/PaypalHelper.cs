using System.Collections.Generic;

namespace Nop.Plugin.Payments.PayPalDirect
{
    /// <summary>
    /// Represents paypal helper
    /// </summary>
    public class PaypalHelper
    {
        #region Constants

        /// <summary>
        /// nopCommerce partner code
        /// </summary>
        private const string BN_CODE = "nopCommerce_SP";

        #endregion

        #region Methods

        // TODO: Replace with modern PayPal REST SDK (PayPalCheckoutSdk).
        // The old PayPal SDK 1.8.0 (PayPal.Api namespace) is incompatible with .NET Core/.NET 8.
        // You need to implement PayPal API authentication using the PayPal v2 Orders/Payments REST API.
        // See: https://developer.paypal.com/docs/api/orders/v2/
        // See: https://github.com/paypal/PayPal-NET-SDK (archived) → https://github.com/paypal/Checkout-NET-SDK

        /// <summary>
        /// Get PayPal access token (stub - needs reimplementation with modern PayPal SDK)
        /// </summary>
        /// <param name="payPalDirectPaymentSettings">PayPalDirectPayment settings</param>
        /// <returns>Access token string</returns>
        public static string GetAccessToken(PayPalDirectPaymentSettings payPalDirectPaymentSettings)
        {
            // TODO: Implement OAuth2 token acquisition using HttpClient against PayPal's OAuth endpoint
            // POST https://api-m.sandbox.paypal.com/v1/oauth2/token (sandbox)
            // POST https://api-m.paypal.com/v1/oauth2/token (live)
            // with client_id and client_secret as Basic auth
            throw new System.NotImplementedException(
                "PayPal API authentication needs to be reimplemented using the modern PayPal REST API. " +
                "The old PayPal SDK 1.8.0 is not compatible with .NET 8.");
        }

        #endregion
    }
}
