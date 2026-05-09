// RTL Support provided by Credo inc (www.credo.co.il  ||   info@credo.co.il)

using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using iText.Kernel.Colors;
using iText.Kernel.Font;
using iText.Kernel.Geom;
using iText.Kernel.Pdf;
using iText.Kernel.Pdf.Canvas;
using iText.Layout;
using iText.Layout.Element;
using iText.Layout.Properties;
using iText.IO.Font;
using iText.IO.Image;
using Nop.Core;
using Nop.Core.Domain.Catalog;
using Nop.Core.Domain.Common;
using Nop.Core.Domain.Directory;
using Nop.Core.Domain.Localization;
using Nop.Core.Domain.Orders;
using Nop.Core.Domain.Shipping;
using Nop.Core.Domain.Tax;
using Nop.Core.Html;
using Nop.Services.Catalog;
using Nop.Services.Configuration;
using Nop.Services.Directory;
using Nop.Services.Helpers;
using Nop.Services.Localization;
using Nop.Services.Media;
using Nop.Services.Orders;
using Nop.Services.Payments;
using Nop.Services.Stores;

namespace Nop.Services.Common
{
    /// <summary>
    /// PDF service
    /// </summary>
    public partial class PdfService : IPdfService
    {
        #region Fields

        private readonly ILocalizationService _localizationService;
        private readonly ILanguageService _languageService;
        private readonly IWorkContext _workContext;
        private readonly IOrderService _orderService;
        private readonly IPaymentService _paymentService;
        private readonly IDateTimeHelper _dateTimeHelper;
        private readonly IPriceFormatter _priceFormatter;
        private readonly ICurrencyService _currencyService;
        private readonly IMeasureService _measureService;
        private readonly IPictureService _pictureService;
        private readonly IProductService _productService;
        private readonly IProductAttributeParser _productAttributeParser;
        private readonly IStoreService _storeService;
        private readonly IStoreContext _storeContext;
        private readonly ISettingService _settingContext;
        private readonly IAddressAttributeFormatter _addressAttributeFormatter;

        private readonly CatalogSettings _catalogSettings;
        private readonly CurrencySettings _currencySettings;
        private readonly MeasureSettings _measureSettings;
        private readonly PdfSettings _pdfSettings;
        private readonly TaxSettings _taxSettings;
        private readonly AddressSettings _addressSettings;

        #endregion

        #region Ctor

        public PdfService(ILocalizationService localizationService, 
            ILanguageService languageService,
            IWorkContext workContext,
            IOrderService orderService,
            IPaymentService paymentService,
            IDateTimeHelper dateTimeHelper,
            IPriceFormatter priceFormatter,
            ICurrencyService currencyService, 
            IMeasureService measureService,
            IPictureService pictureService,
            IProductService productService, 
            IProductAttributeParser productAttributeParser,
            IStoreService storeService,
            IStoreContext storeContext,
            ISettingService settingContext,
            IAddressAttributeFormatter addressAttributeFormatter,
            CatalogSettings catalogSettings, 
            CurrencySettings currencySettings,
            MeasureSettings measureSettings,
            PdfSettings pdfSettings,
            TaxSettings taxSettings,
            AddressSettings addressSettings)
        {
            this._localizationService = localizationService;
            this._languageService = languageService;
            this._workContext = workContext;
            this._orderService = orderService;
            this._paymentService = paymentService;
            this._dateTimeHelper = dateTimeHelper;
            this._priceFormatter = priceFormatter;
            this._currencyService = currencyService;
            this._measureService = measureService;
            this._pictureService = pictureService;
            this._productService = productService;
            this._productAttributeParser = productAttributeParser;
            this._storeService = storeService;
            this._storeContext = storeContext;
            this._settingContext = settingContext;
            this._addressAttributeFormatter = addressAttributeFormatter;
            this._currencySettings = currencySettings;
            this._catalogSettings = catalogSettings;
            this._measureSettings = measureSettings;
            this._pdfSettings = pdfSettings;
            this._taxSettings = taxSettings;
            this._addressSettings = addressSettings;
        }

        #endregion

        #region Utilities

        /// <summary>
        /// Get font
        /// </summary>
        /// <returns>Font</returns>
        protected virtual PdfFont GetFont()
        {
            //nopCommerce supports unicode characters
            //nopCommerce uses Free Serif font by default (~/App_Data/Pdf/FreeSerif.ttf file)
            //It was downloaded from http://savannah.gnu.org/projects/freefont
            return GetFont(_pdfSettings.FontFileName);
        }
        /// <summary>
        /// Get font
        /// </summary>
        /// <param name="fontFileName">Font file name</param>
        /// <returns>Font</returns>
        protected virtual PdfFont GetFont(string fontFileName)
        {
            if (fontFileName == null)
                throw new ArgumentNullException("fontFileName");

            string fontPath = System.IO.Path.Combine(CommonHelper.MapPath("~/App_Data/Pdf/"), fontFileName);
            var font = PdfFontFactory.CreateFont(fontPath, PdfEncodings.IDENTITY_H, PdfFontFactory.EmbeddingStrategy.PREFER_EMBEDDED);
            return font;
        }

        /// <summary>
        /// Get element alignment
        /// </summary>
        /// <param name="lang">Language</param>
        /// <param name="isOpposite">Is opposite?</param>
        /// <returns>Element alignment</returns>
        protected virtual TextAlignment GetAlignment(Language lang, bool isOpposite = false)
        {
            if (!isOpposite)
                return lang.Rtl ? TextAlignment.RIGHT : TextAlignment.LEFT;
            
            return lang.Rtl ? TextAlignment.LEFT : TextAlignment.RIGHT;
        }

        /// <summary>
        /// Creates a cell with text and optional styling
        /// </summary>
        protected virtual Cell CreateCell(string text, PdfFont font, float fontSize = 10f, bool bold = false, 
            Color backgroundColor = null, TextAlignment? alignment = null, bool noBorder = false)
        {
            var paragraph = new Paragraph(text ?? string.Empty).SetFont(font).SetFontSize(fontSize);
            if (bold)
                paragraph.SetBold();
            
            var cell = new Cell().Add(paragraph);
            if (backgroundColor != null)
                cell.SetBackgroundColor(backgroundColor);
            if (alignment.HasValue)
                cell.SetTextAlignment(alignment.Value);
            if (noBorder)
                cell.SetBorder(iText.Layout.Borders.Border.NO_BORDER);
            return cell;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Print an order to PDF
        /// </summary>
        /// <param name="order">Order</param>
        /// <param name="languageId">Language identifier; 0 to use a language used when placing an order</param>
        /// <param name="vendorId">Vendor identifier to limit products; 0 to to print all products. If specified, then totals won't be printed</param>
        /// <returns>A path of generated file</returns>
        public virtual string PrintOrderToPdf(Order order, int languageId = 0, int vendorId = 0)
        {
            if (order == null)
                throw new ArgumentNullException("order");

            string fileName = string.Format("order_{0}_{1}.pdf", order.OrderGuid, CommonHelper.GenerateRandomDigitCode(4));
            string filePath = System.IO.Path.Combine(CommonHelper.MapPath("~/content/files/ExportImport"), fileName);
            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                var orders = new List<Order>();
                orders.Add(order);
                PrintOrdersToPdf(fileStream, orders, languageId, vendorId);
            }
            return filePath;
        }

        /// <summary>
        /// Print orders to PDF
        /// </summary>
        /// <param name="stream">Stream</param>
        /// <param name="orders">Orders</param>
        /// <param name="languageId">Language identifier; 0 to use a language used when placing an order</param>
        /// <param name="vendorId">Vendor identifier to limit products; 0 to to print all products. If specified, then totals won't be printed</param>
        public virtual void PrintOrdersToPdf(Stream stream, IList<Order> orders, int languageId = 0, int vendorId = 0)
        {
            if (stream == null)
                throw new ArgumentNullException("stream");

            if (orders == null)
                throw new ArgumentNullException("orders");

            var pageSize = PageSize.A4;

            if (_pdfSettings.LetterPageSizeEnabled)
            {
                pageSize = PageSize.LETTER;
            }

            var pdfWriter = new PdfWriter(stream);
            var pdfDoc = new PdfDocument(pdfWriter);
            pdfDoc.SetDefaultPageSize(pageSize);
            var doc = new Document(pdfDoc);

            //fonts
            var pdfFont = GetFont();

            int ordCount = orders.Count;
            int ordNum = 0;

            foreach (var order in orders)
            {
                //by default _pdfSettings contains settings for the current active store
                //and we need PdfSettings for the store which was used to place an order
                //so let's load it based on a store of the current order
                var pdfSettingsByStore = _settingContext.LoadSetting<PdfSettings>(order.StoreId);


                var lang = _languageService.GetLanguageById(languageId == 0 ? order.CustomerLanguageId : languageId);
                if (lang == null || !lang.Published)
                    lang = _workContext.WorkingLanguage;

                #region Header

                //logo
                var logoPicture = _pictureService.GetPictureById(pdfSettingsByStore.LogoPictureId);
                var logoExists = logoPicture != null;

                //header
                var headerTable = new Table(logoExists ? 2 : 1).UseAllAvailableWidth();
                if (logoExists)
                {
                    if (lang.Rtl)
                        headerTable.SetWidth(UnitValue.CreatePercentValue(100));
                    else
                        headerTable.SetWidth(UnitValue.CreatePercentValue(100));
                }

                //store info
                var store = _storeService.GetStoreById(order.StoreId) ?? _storeContext.CurrentStore;

                var headerText = new Paragraph()
                    .SetFont(pdfFont)
                    .SetFontSize(10);
                headerText.Add(new Text(String.Format(_localizationService.GetResource("PDFInvoice.Order#", lang.Id), order.CustomOrderNumber)).SetBold().SetFontSize(14));
                headerText.Add("\n");
                headerText.Add(new Text(store.Url.Trim(new[] { '/' })));
                headerText.Add("\n");
                headerText.Add(new Text(String.Format(_localizationService.GetResource("PDFInvoice.OrderDate", lang.Id), _dateTimeHelper.ConvertToUserTime(order.CreatedOnUtc, DateTimeKind.Utc).ToString("D", new CultureInfo(lang.LanguageCulture)))));
                headerText.Add("\n\n");

                var cellHeader = new Cell().Add(headerText).SetBorder(iText.Layout.Borders.Border.NO_BORDER);
                headerTable.AddCell(cellHeader);

                //logo               
                if (logoExists)
                {
                    var logoFilePath = _pictureService.GetThumbLocalPath(logoPicture, 0, false);
                    var logoImage = ImageDataFactory.Create(logoFilePath);
                    var logo = new iText.Layout.Element.Image(logoImage).ScaleToFit(65f, 65f);
                    
                    var cellLogo = new Cell().Add(logo).SetBorder(iText.Layout.Borders.Border.NO_BORDER);
                    cellLogo.SetTextAlignment(GetAlignment(lang, true));
                    headerTable.AddCell(cellLogo);
                }
                doc.Add(headerTable);

                #endregion

                #region Addresses

                var addressTable = new Table(2).UseAllAvailableWidth();

                //billing info
                var billingParagraph = new Paragraph().SetFont(pdfFont).SetFontSize(10);
                billingParagraph.Add(new Text(_localizationService.GetResource("PDFInvoice.BillingInformation", lang.Id)).SetBold().SetFontSize(12));
                billingParagraph.Add("\n");

                if (_addressSettings.CompanyEnabled && !String.IsNullOrEmpty(order.BillingAddress.Company))
                    billingParagraph.Add("   " + String.Format(_localizationService.GetResource("PDFInvoice.Company", lang.Id), order.BillingAddress.Company) + "\n");

                billingParagraph.Add("   " + String.Format(_localizationService.GetResource("PDFInvoice.Name", lang.Id), order.BillingAddress.FirstName + " " + order.BillingAddress.LastName) + "\n");
                if (_addressSettings.PhoneEnabled)
                    billingParagraph.Add("   " + String.Format(_localizationService.GetResource("PDFInvoice.Phone", lang.Id), order.BillingAddress.PhoneNumber) + "\n");
                if (_addressSettings.FaxEnabled && !String.IsNullOrEmpty(order.BillingAddress.FaxNumber))
                    billingParagraph.Add("   " + String.Format(_localizationService.GetResource("PDFInvoice.Fax", lang.Id), order.BillingAddress.FaxNumber) + "\n");
                if (_addressSettings.StreetAddressEnabled)
                    billingParagraph.Add("   " + String.Format(_localizationService.GetResource("PDFInvoice.Address", lang.Id), order.BillingAddress.Address1) + "\n");
                if (_addressSettings.StreetAddress2Enabled && !String.IsNullOrEmpty(order.BillingAddress.Address2))
                    billingParagraph.Add("   " + String.Format(_localizationService.GetResource("PDFInvoice.Address2", lang.Id), order.BillingAddress.Address2) + "\n");
                if (_addressSettings.CityEnabled || _addressSettings.StateProvinceEnabled || _addressSettings.ZipPostalCodeEnabled)
                    billingParagraph.Add("   " + String.Format("{0}, {1} {2}", order.BillingAddress.City, order.BillingAddress.StateProvince != null ? order.BillingAddress.StateProvince.GetLocalized(x => x.Name, lang.Id) : "", order.BillingAddress.ZipPostalCode) + "\n");
                if (_addressSettings.CountryEnabled && order.BillingAddress.Country != null)
                    billingParagraph.Add("   " + order.BillingAddress.Country.GetLocalized(x => x.Name, lang.Id) + "\n");

                //VAT number
                if (!String.IsNullOrEmpty(order.VatNumber))
                    billingParagraph.Add("   " + String.Format(_localizationService.GetResource("PDFInvoice.VATNumber", lang.Id), order.VatNumber) + "\n");

                //custom attributes
                var customBillingAddressAttributes = _addressAttributeFormatter.FormatAttributes(order.BillingAddress.CustomAttributes);
                if (!String.IsNullOrEmpty(customBillingAddressAttributes))
                {
                    billingParagraph.Add("   " + HtmlHelper.ConvertHtmlToPlainText(customBillingAddressAttributes, true, true) + "\n");
                }

                //vendors payment details
                if (vendorId == 0)
                {
                    //payment method
                    var paymentMethod = _paymentService.LoadPaymentMethodBySystemName(order.PaymentMethodSystemName);
                    string paymentMethodStr = paymentMethod != null ? paymentMethod.GetLocalizedFriendlyName(_localizationService, lang.Id) : order.PaymentMethodSystemName;
                    if (!String.IsNullOrEmpty(paymentMethodStr))
                    {
                        billingParagraph.Add("\n");
                        billingParagraph.Add("   " + String.Format(_localizationService.GetResource("PDFInvoice.PaymentMethod", lang.Id), paymentMethodStr) + "\n");
                    }

                    //custom values
                    var customValues = order.DeserializeCustomValues();
                    if (customValues != null)
                    {
                        foreach (var item in customValues)
                        {
                            billingParagraph.Add("\n");
                            billingParagraph.Add("   " + item.Key + ": " + item.Value + "\n");
                        }
                    }
                }

                var billingCell = new Cell().Add(billingParagraph).SetBorder(iText.Layout.Borders.Border.NO_BORDER);
                addressTable.AddCell(billingCell);

                //shipping info
                var shippingParagraph = new Paragraph().SetFont(pdfFont).SetFontSize(10);

                if (order.ShippingStatus != ShippingStatus.ShippingNotRequired)
                {
                    if (!order.PickUpInStore)
                    {
                        if (order.ShippingAddress == null)
                            throw new NopException(string.Format("Shipping is required, but address is not available. Order ID = {0}", order.Id));

                        shippingParagraph.Add(new Text(_localizationService.GetResource("PDFInvoice.ShippingInformation", lang.Id)).SetBold().SetFontSize(12));
                        shippingParagraph.Add("\n");
                        if (!String.IsNullOrEmpty(order.ShippingAddress.Company))
                            shippingParagraph.Add("   " + String.Format(_localizationService.GetResource("PDFInvoice.Company", lang.Id), order.ShippingAddress.Company) + "\n");
                        shippingParagraph.Add("   " + String.Format(_localizationService.GetResource("PDFInvoice.Name", lang.Id), order.ShippingAddress.FirstName + " " + order.ShippingAddress.LastName) + "\n");
                        if (_addressSettings.PhoneEnabled)
                            shippingParagraph.Add("   " + String.Format(_localizationService.GetResource("PDFInvoice.Phone", lang.Id), order.ShippingAddress.PhoneNumber) + "\n");
                        if (_addressSettings.FaxEnabled && !String.IsNullOrEmpty(order.ShippingAddress.FaxNumber))
                            shippingParagraph.Add("   " + String.Format(_localizationService.GetResource("PDFInvoice.Fax", lang.Id), order.ShippingAddress.FaxNumber) + "\n");
                        if (_addressSettings.StreetAddressEnabled)
                            shippingParagraph.Add("   " + String.Format(_localizationService.GetResource("PDFInvoice.Address", lang.Id), order.ShippingAddress.Address1) + "\n");
                        if (_addressSettings.StreetAddress2Enabled && !String.IsNullOrEmpty(order.ShippingAddress.Address2))
                            shippingParagraph.Add("   " + String.Format(_localizationService.GetResource("PDFInvoice.Address2", lang.Id), order.ShippingAddress.Address2) + "\n");
                        if (_addressSettings.CityEnabled || _addressSettings.StateProvinceEnabled || _addressSettings.ZipPostalCodeEnabled)
                            shippingParagraph.Add("   " + String.Format("{0}, {1} {2}", order.ShippingAddress.City, order.ShippingAddress.StateProvince != null ? order.ShippingAddress.StateProvince.GetLocalized(x => x.Name, lang.Id) : "", order.ShippingAddress.ZipPostalCode) + "\n");
                        if (_addressSettings.CountryEnabled && order.ShippingAddress.Country != null)
                            shippingParagraph.Add("   " + order.ShippingAddress.Country.GetLocalized(x => x.Name, lang.Id) + "\n");
                        //custom attributes
                        var customShippingAddressAttributes = _addressAttributeFormatter.FormatAttributes(order.ShippingAddress.CustomAttributes);
                        if (!String.IsNullOrEmpty(customShippingAddressAttributes))
                        {
                            shippingParagraph.Add("   " + HtmlHelper.ConvertHtmlToPlainText(customShippingAddressAttributes, true, true) + "\n");
                        }
                        shippingParagraph.Add("\n");
                    }
                    else if (order.PickupAddress != null)
                    {
                        shippingParagraph.Add(new Text(_localizationService.GetResource("PDFInvoice.Pickup", lang.Id)).SetBold().SetFontSize(12));
                        shippingParagraph.Add("\n");
                        if (!string.IsNullOrEmpty(order.PickupAddress.Address1))
                            shippingParagraph.Add(string.Format("   {0}", string.Format(_localizationService.GetResource("PDFInvoice.Address", lang.Id), order.PickupAddress.Address1)) + "\n");
                        if (!string.IsNullOrEmpty(order.PickupAddress.City))
                            shippingParagraph.Add(string.Format("   {0}", order.PickupAddress.City) + "\n");
                        if (order.PickupAddress.Country != null)
                            shippingParagraph.Add(string.Format("   {0}", order.PickupAddress.Country.GetLocalized(x => x.Name, lang.Id)) + "\n");
                        if (!string.IsNullOrEmpty(order.PickupAddress.ZipPostalCode))
                            shippingParagraph.Add(string.Format("   {0}", order.PickupAddress.ZipPostalCode) + "\n");
                        shippingParagraph.Add("\n");
                    }
                    shippingParagraph.Add("   " + String.Format(_localizationService.GetResource("PDFInvoice.ShippingMethod", lang.Id), order.ShippingMethod) + "\n");
                }

                var shippingCell = new Cell().Add(shippingParagraph).SetBorder(iText.Layout.Borders.Border.NO_BORDER);
                addressTable.AddCell(shippingCell);

                doc.Add(addressTable);
                doc.Add(new Paragraph(" "));

                #endregion

                #region Products

                //products
                doc.Add(new Paragraph(_localizationService.GetResource("PDFInvoice.Product(s)", lang.Id)).SetFont(pdfFont).SetBold().SetFontSize(12));
                doc.Add(new Paragraph(" "));

                var orderItems = order.OrderItems;

                var numColumns = _catalogSettings.ShowSkuOnProductDetailsPage ? 5 : 4;
                var productsTable = new Table(numColumns).UseAllAvailableWidth();

                //product name
                productsTable.AddHeaderCell(CreateCell(_localizationService.GetResource("PDFInvoice.ProductName", lang.Id), pdfFont, backgroundColor: ColorConstants.LIGHT_GRAY, alignment: TextAlignment.CENTER));

                //SKU
                if (_catalogSettings.ShowSkuOnProductDetailsPage)
                {
                    productsTable.AddHeaderCell(CreateCell(_localizationService.GetResource("PDFInvoice.SKU", lang.Id), pdfFont, backgroundColor: ColorConstants.LIGHT_GRAY, alignment: TextAlignment.CENTER));
                }

                //price
                productsTable.AddHeaderCell(CreateCell(_localizationService.GetResource("PDFInvoice.ProductPrice", lang.Id), pdfFont, backgroundColor: ColorConstants.LIGHT_GRAY, alignment: TextAlignment.CENTER));

                //qty
                productsTable.AddHeaderCell(CreateCell(_localizationService.GetResource("PDFInvoice.ProductQuantity", lang.Id), pdfFont, backgroundColor: ColorConstants.LIGHT_GRAY, alignment: TextAlignment.CENTER));

                //total
                productsTable.AddHeaderCell(CreateCell(_localizationService.GetResource("PDFInvoice.ProductTotal", lang.Id), pdfFont, backgroundColor: ColorConstants.LIGHT_GRAY, alignment: TextAlignment.CENTER));

                foreach (var orderItem in orderItems)
                {
                    var p = orderItem.Product;

                    //a vendor should have access only to his products
                    if (vendorId > 0 && p.VendorId != vendorId)
                        continue;

                    //product name
                    string name = p.GetLocalized(x => x.Name, lang.Id);
                    var productCell = new Cell();
                    productCell.Add(new Paragraph(name).SetFont(pdfFont).SetFontSize(10));
                    //attributes
                    if (!String.IsNullOrEmpty(orderItem.AttributeDescription))
                    {
                        productCell.Add(new Paragraph(HtmlHelper.ConvertHtmlToPlainText(orderItem.AttributeDescription, true, true)).SetFont(pdfFont).SetFontSize(9).SetItalic());
                    }
                    //rental info
                    if (orderItem.Product.IsRental)
                    {
                        var rentalStartDate = orderItem.RentalStartDateUtc.HasValue ? orderItem.Product.FormatRentalDate(orderItem.RentalStartDateUtc.Value) : "";
                        var rentalEndDate = orderItem.RentalEndDateUtc.HasValue ? orderItem.Product.FormatRentalDate(orderItem.RentalEndDateUtc.Value) : "";
                        var rentalInfo = string.Format(_localizationService.GetResource("Order.Rental.FormattedDate"),
                            rentalStartDate, rentalEndDate);
                        productCell.Add(new Paragraph(rentalInfo).SetFont(pdfFont).SetFontSize(9).SetItalic());
                    }
                    productsTable.AddCell(productCell);

                    //SKU
                    if (_catalogSettings.ShowSkuOnProductDetailsPage)
                    {
                        var sku = p.FormatSku(orderItem.AttributesXml, _productAttributeParser);
                        productsTable.AddCell(CreateCell(sku ?? String.Empty, pdfFont, alignment: TextAlignment.CENTER));
                    }

                    //price
                    string unitPrice;
                    if (order.CustomerTaxDisplayType == TaxDisplayType.IncludingTax)
                    {
                        var unitPriceInclTaxInCustomerCurrency = _currencyService.ConvertCurrency(orderItem.UnitPriceInclTax, order.CurrencyRate);
                        unitPrice = _priceFormatter.FormatPrice(unitPriceInclTaxInCustomerCurrency, true, order.CustomerCurrencyCode, lang, true);
                    }
                    else
                    {
                        var unitPriceExclTaxInCustomerCurrency = _currencyService.ConvertCurrency(orderItem.UnitPriceExclTax, order.CurrencyRate);
                        unitPrice = _priceFormatter.FormatPrice(unitPriceExclTaxInCustomerCurrency, true, order.CustomerCurrencyCode, lang, false);
                    }
                    productsTable.AddCell(CreateCell(unitPrice, pdfFont, alignment: TextAlignment.LEFT));

                    //qty
                    productsTable.AddCell(CreateCell(orderItem.Quantity.ToString(), pdfFont, alignment: TextAlignment.LEFT));

                    //total
                    string subTotal;
                    if (order.CustomerTaxDisplayType == TaxDisplayType.IncludingTax)
                    {
                        var priceInclTaxInCustomerCurrency = _currencyService.ConvertCurrency(orderItem.PriceInclTax, order.CurrencyRate);
                        subTotal = _priceFormatter.FormatPrice(priceInclTaxInCustomerCurrency, true, order.CustomerCurrencyCode, lang, true);
                    }
                    else
                    {
                        var priceExclTaxInCustomerCurrency = _currencyService.ConvertCurrency(orderItem.PriceExclTax, order.CurrencyRate);
                        subTotal = _priceFormatter.FormatPrice(priceExclTaxInCustomerCurrency, true, order.CustomerCurrencyCode, lang, false);
                    }
                    productsTable.AddCell(CreateCell(subTotal, pdfFont, alignment: TextAlignment.LEFT));
                }
                doc.Add(productsTable);

                #endregion

                #region Checkout attributes

                //vendors cannot see checkout attributes
                if (vendorId == 0 && !String.IsNullOrEmpty(order.CheckoutAttributeDescription))
                {
                    doc.Add(new Paragraph(" "));
                    string attributes = HtmlHelper.ConvertHtmlToPlainText(order.CheckoutAttributeDescription, true, true);
                    doc.Add(new Paragraph(attributes).SetFont(pdfFont).SetFontSize(10).SetTextAlignment(TextAlignment.RIGHT));
                }

                #endregion

                #region Totals

                //vendors cannot see totals
                if (vendorId == 0)
                {
                    var totalsTable = new Table(1).UseAllAvailableWidth();

                    //order subtotal
                    if (order.CustomerTaxDisplayType == TaxDisplayType.IncludingTax && !_taxSettings.ForceTaxExclusionFromOrderSubtotal)
                    {
                        var orderSubtotalInclTaxInCustomerCurrency = _currencyService.ConvertCurrency(order.OrderSubtotalInclTax, order.CurrencyRate);
                        string orderSubtotalInclTaxStr = _priceFormatter.FormatPrice(orderSubtotalInclTaxInCustomerCurrency, true, order.CustomerCurrencyCode, lang, true);
                        totalsTable.AddCell(CreateCell(String.Format("{0} {1}", _localizationService.GetResource("PDFInvoice.Sub-Total", lang.Id), orderSubtotalInclTaxStr), pdfFont, alignment: TextAlignment.RIGHT, noBorder: true));
                    }
                    else
                    {
                        var orderSubtotalExclTaxInCustomerCurrency = _currencyService.ConvertCurrency(order.OrderSubtotalExclTax, order.CurrencyRate);
                        string orderSubtotalExclTaxStr = _priceFormatter.FormatPrice(orderSubtotalExclTaxInCustomerCurrency, true, order.CustomerCurrencyCode, lang, false);
                        totalsTable.AddCell(CreateCell(String.Format("{0} {1}", _localizationService.GetResource("PDFInvoice.Sub-Total", lang.Id), orderSubtotalExclTaxStr), pdfFont, alignment: TextAlignment.RIGHT, noBorder: true));
                    }

                    //discount (applied to order subtotal)
                    if (order.OrderSubTotalDiscountExclTax > decimal.Zero)
                    {
                        if (order.CustomerTaxDisplayType == TaxDisplayType.IncludingTax && !_taxSettings.ForceTaxExclusionFromOrderSubtotal)
                        {
                            var orderSubTotalDiscountInclTaxInCustomerCurrency = _currencyService.ConvertCurrency(order.OrderSubTotalDiscountInclTax, order.CurrencyRate);
                            string orderSubTotalDiscountInCustomerCurrencyStr = _priceFormatter.FormatPrice(-orderSubTotalDiscountInclTaxInCustomerCurrency, true, order.CustomerCurrencyCode, lang, true);
                            totalsTable.AddCell(CreateCell(String.Format("{0} {1}", _localizationService.GetResource("PDFInvoice.Discount", lang.Id), orderSubTotalDiscountInCustomerCurrencyStr), pdfFont, alignment: TextAlignment.RIGHT, noBorder: true));
                        }
                        else
                        {
                            var orderSubTotalDiscountExclTaxInCustomerCurrency = _currencyService.ConvertCurrency(order.OrderSubTotalDiscountExclTax, order.CurrencyRate);
                            string orderSubTotalDiscountInCustomerCurrencyStr = _priceFormatter.FormatPrice(-orderSubTotalDiscountExclTaxInCustomerCurrency, true, order.CustomerCurrencyCode, lang, false);
                            totalsTable.AddCell(CreateCell(String.Format("{0} {1}", _localizationService.GetResource("PDFInvoice.Discount", lang.Id), orderSubTotalDiscountInCustomerCurrencyStr), pdfFont, alignment: TextAlignment.RIGHT, noBorder: true));
                        }
                    }

                    //shipping
                    if (order.ShippingStatus != ShippingStatus.ShippingNotRequired)
                    {
                        if (order.CustomerTaxDisplayType == TaxDisplayType.IncludingTax)
                        {
                            var orderShippingInclTaxInCustomerCurrency = _currencyService.ConvertCurrency(order.OrderShippingInclTax, order.CurrencyRate);
                            string orderShippingInclTaxStr = _priceFormatter.FormatShippingPrice(orderShippingInclTaxInCustomerCurrency, true, order.CustomerCurrencyCode, lang, true);
                            totalsTable.AddCell(CreateCell(String.Format("{0} {1}", _localizationService.GetResource("PDFInvoice.Shipping", lang.Id), orderShippingInclTaxStr), pdfFont, alignment: TextAlignment.RIGHT, noBorder: true));
                        }
                        else
                        {
                            var orderShippingExclTaxInCustomerCurrency = _currencyService.ConvertCurrency(order.OrderShippingExclTax, order.CurrencyRate);
                            string orderShippingExclTaxStr = _priceFormatter.FormatShippingPrice(orderShippingExclTaxInCustomerCurrency, true, order.CustomerCurrencyCode, lang, false);
                            totalsTable.AddCell(CreateCell(String.Format("{0} {1}", _localizationService.GetResource("PDFInvoice.Shipping", lang.Id), orderShippingExclTaxStr), pdfFont, alignment: TextAlignment.RIGHT, noBorder: true));
                        }
                    }

                    //payment fee
                    if (order.PaymentMethodAdditionalFeeExclTax > decimal.Zero)
                    {
                        if (order.CustomerTaxDisplayType == TaxDisplayType.IncludingTax)
                        {
                            var paymentMethodAdditionalFeeInclTaxInCustomerCurrency = _currencyService.ConvertCurrency(order.PaymentMethodAdditionalFeeInclTax, order.CurrencyRate);
                            string paymentMethodAdditionalFeeInclTaxStr = _priceFormatter.FormatPaymentMethodAdditionalFee(paymentMethodAdditionalFeeInclTaxInCustomerCurrency, true, order.CustomerCurrencyCode, lang, true);
                            totalsTable.AddCell(CreateCell(String.Format("{0} {1}", _localizationService.GetResource("PDFInvoice.PaymentMethodAdditionalFee", lang.Id), paymentMethodAdditionalFeeInclTaxStr), pdfFont, alignment: TextAlignment.RIGHT, noBorder: true));
                        }
                        else
                        {
                            var paymentMethodAdditionalFeeExclTaxInCustomerCurrency = _currencyService.ConvertCurrency(order.PaymentMethodAdditionalFeeExclTax, order.CurrencyRate);
                            string paymentMethodAdditionalFeeExclTaxStr = _priceFormatter.FormatPaymentMethodAdditionalFee(paymentMethodAdditionalFeeExclTaxInCustomerCurrency, true, order.CustomerCurrencyCode, lang, false);
                            totalsTable.AddCell(CreateCell(String.Format("{0} {1}", _localizationService.GetResource("PDFInvoice.PaymentMethodAdditionalFee", lang.Id), paymentMethodAdditionalFeeExclTaxStr), pdfFont, alignment: TextAlignment.RIGHT, noBorder: true));
                        }
                    }

                    //tax
                    string taxStr = string.Empty;
                    var taxRates = new SortedDictionary<decimal, decimal>();
                    bool displayTax = true;
                    bool displayTaxRates = true;
                    if (_taxSettings.HideTaxInOrderSummary && order.CustomerTaxDisplayType == TaxDisplayType.IncludingTax)
                    {
                        displayTax = false;
                    }
                    else
                    {
                        if (order.OrderTax == 0 && _taxSettings.HideZeroTax)
                        {
                            displayTax = false;
                            displayTaxRates = false;
                        }
                        else
                        {
                            taxRates = order.TaxRatesDictionary;

                            displayTaxRates = _taxSettings.DisplayTaxRates && taxRates.Any();
                            displayTax = !displayTaxRates;

                            var orderTaxInCustomerCurrency = _currencyService.ConvertCurrency(order.OrderTax, order.CurrencyRate);
                            taxStr = _priceFormatter.FormatPrice(orderTaxInCustomerCurrency, true, order.CustomerCurrencyCode, false, lang);
                        }
                    }
                    if (displayTax)
                    {
                        totalsTable.AddCell(CreateCell(String.Format("{0} {1}", _localizationService.GetResource("PDFInvoice.Tax", lang.Id), taxStr), pdfFont, alignment: TextAlignment.RIGHT, noBorder: true));
                    }
                    if (displayTaxRates)
                    {
                        foreach (var item in taxRates)
                        {
                            string taxRate = String.Format(_localizationService.GetResource("PDFInvoice.TaxRate", lang.Id), _priceFormatter.FormatTaxRate(item.Key));
                            string taxValue = _priceFormatter.FormatPrice(_currencyService.ConvertCurrency(item.Value, order.CurrencyRate), true, order.CustomerCurrencyCode, false, lang);
                            totalsTable.AddCell(CreateCell(String.Format("{0} {1}", taxRate, taxValue), pdfFont, alignment: TextAlignment.RIGHT, noBorder: true));
                        }
                    }

                    //discount (applied to order total)
                    if (order.OrderDiscount > decimal.Zero)
                    {
                        var orderDiscountInCustomerCurrency = _currencyService.ConvertCurrency(order.OrderDiscount, order.CurrencyRate);
                        string orderDiscountInCustomerCurrencyStr = _priceFormatter.FormatPrice(-orderDiscountInCustomerCurrency, true, order.CustomerCurrencyCode, false, lang);
                        totalsTable.AddCell(CreateCell(String.Format("{0} {1}", _localizationService.GetResource("PDFInvoice.Discount", lang.Id), orderDiscountInCustomerCurrencyStr), pdfFont, alignment: TextAlignment.RIGHT, noBorder: true));
                    }

                    //gift cards
                    foreach (var gcuh in order.GiftCardUsageHistory)
                    {
                        string gcTitle = string.Format(_localizationService.GetResource("PDFInvoice.GiftCardInfo", lang.Id), gcuh.GiftCard.GiftCardCouponCode);
                        string gcAmountStr = _priceFormatter.FormatPrice(-(_currencyService.ConvertCurrency(gcuh.UsedValue, order.CurrencyRate)), true, order.CustomerCurrencyCode, false, lang);
                        totalsTable.AddCell(CreateCell(String.Format("{0} {1}", gcTitle, gcAmountStr), pdfFont, alignment: TextAlignment.RIGHT, noBorder: true));
                    }

                    //reward points
                    if (order.RedeemedRewardPointsEntry != null)
                    {
                        string rpTitle = string.Format(_localizationService.GetResource("PDFInvoice.RewardPoints", lang.Id), -order.RedeemedRewardPointsEntry.Points);
                        string rpAmount = _priceFormatter.FormatPrice(-(_currencyService.ConvertCurrency(order.RedeemedRewardPointsEntry.UsedAmount, order.CurrencyRate)), true, order.CustomerCurrencyCode, false, lang);
                        totalsTable.AddCell(CreateCell(String.Format("{0} {1}", rpTitle, rpAmount), pdfFont, alignment: TextAlignment.RIGHT, noBorder: true));
                    }

                    //order total
                    var orderTotalInCustomerCurrency = _currencyService.ConvertCurrency(order.OrderTotal, order.CurrencyRate);
                    string orderTotalStr = _priceFormatter.FormatPrice(orderTotalInCustomerCurrency, true, order.CustomerCurrencyCode, false, lang);
                    totalsTable.AddCell(CreateCell(String.Format("{0} {1}", _localizationService.GetResource("PDFInvoice.OrderTotal", lang.Id), orderTotalStr), pdfFont, bold: true, alignment: TextAlignment.RIGHT, noBorder: true));

                    doc.Add(totalsTable);
                }

                #endregion

                #region Order notes

                if (pdfSettingsByStore.RenderOrderNotes)
                {
                    var orderNotes = order.OrderNotes
                        .Where(on => on.DisplayToCustomer)
                        .OrderByDescending(on => on.CreatedOnUtc)
                        .ToList();
                    if (orderNotes.Any())
                    {
                        doc.Add(new Paragraph(_localizationService.GetResource("PDFInvoice.OrderNotes", lang.Id)).SetFont(pdfFont).SetBold().SetFontSize(12));
                        doc.Add(new Paragraph(" "));

                        var notesTable = new Table(2).UseAllAvailableWidth();

                        //created on
                        notesTable.AddHeaderCell(CreateCell(_localizationService.GetResource("PDFInvoice.OrderNotes.CreatedOn", lang.Id), pdfFont, backgroundColor: ColorConstants.LIGHT_GRAY, alignment: TextAlignment.CENTER));

                        //note
                        notesTable.AddHeaderCell(CreateCell(_localizationService.GetResource("PDFInvoice.OrderNotes.Note", lang.Id), pdfFont, backgroundColor: ColorConstants.LIGHT_GRAY, alignment: TextAlignment.CENTER));

                        foreach (var orderNote in orderNotes)
                        {
                            notesTable.AddCell(CreateCell(_dateTimeHelper.ConvertToUserTime(orderNote.CreatedOnUtc, DateTimeKind.Utc).ToString(), pdfFont, alignment: TextAlignment.LEFT));
                            notesTable.AddCell(CreateCell(HtmlHelper.ConvertHtmlToPlainText(orderNote.FormatOrderNoteText(), true, true), pdfFont, alignment: TextAlignment.LEFT));
                        }
                        doc.Add(notesTable);
                    }
                }

                #endregion

                #region Footer

                if (!String.IsNullOrEmpty(pdfSettingsByStore.InvoiceFooterTextColumn1) || !String.IsNullOrEmpty(pdfSettingsByStore.InvoiceFooterTextColumn2))
                {
                    var column1Lines = String.IsNullOrEmpty(pdfSettingsByStore.InvoiceFooterTextColumn1) ?
                        new List<string>() :
                        pdfSettingsByStore.InvoiceFooterTextColumn1
                        .Split(new[] { Environment.NewLine }, StringSplitOptions.RemoveEmptyEntries)
                        .ToList();
                    var column2Lines = String.IsNullOrEmpty(pdfSettingsByStore.InvoiceFooterTextColumn2) ?
                        new List<string>() :
                        pdfSettingsByStore.InvoiceFooterTextColumn2
                        .Split(new[] { Environment.NewLine }, StringSplitOptions.RemoveEmptyEntries)
                        .ToList();
                    if (column1Lines.Any() || column2Lines.Any())
                    {
                        doc.Add(new Paragraph(" "));
                        var footerTable = new Table(2).UseAllAvailableWidth();

                        //column 1
                        var col1Paragraph = new Paragraph().SetFont(pdfFont).SetFontSize(8);
                        foreach (var footerLine in column1Lines)
                        {
                            col1Paragraph.Add(footerLine + "\n");
                        }
                        footerTable.AddCell(new Cell().Add(col1Paragraph).SetBorder(iText.Layout.Borders.Border.NO_BORDER));

                        //column 2
                        var col2Paragraph = new Paragraph().SetFont(pdfFont).SetFontSize(8);
                        foreach (var footerLine in column2Lines)
                        {
                            col2Paragraph.Add(footerLine + "\n");
                        }
                        footerTable.AddCell(new Cell().Add(col2Paragraph).SetBorder(iText.Layout.Borders.Border.NO_BORDER));

                        doc.Add(footerTable);
                    }
                }

                #endregion

                ordNum++;
                if (ordNum < ordCount)
                {
                    doc.Add(new AreaBreak(AreaBreakType.NEXT_PAGE));
                }
            }
            doc.Close();
        }
        
        /// <summary>
        /// Print packaging slips to PDF
        /// </summary>
        /// <param name="stream">Stream</param>
        /// <param name="shipments">Shipments</param>
        /// <param name="languageId">Language identifier; 0 to use a language used when placing an order</param>
        public virtual void PrintPackagingSlipsToPdf(Stream stream, IList<Shipment> shipments, int languageId = 0)
        {
            if (stream == null)
                throw new ArgumentNullException("stream");

            if (shipments == null)
                throw new ArgumentNullException("shipments");

            var pageSize = PageSize.A4;

            if (_pdfSettings.LetterPageSizeEnabled)
            {
                pageSize = PageSize.LETTER;
            }

            var pdfWriter = new PdfWriter(stream);
            var pdfDoc = new PdfDocument(pdfWriter);
            pdfDoc.SetDefaultPageSize(pageSize);
            var doc = new Document(pdfDoc);

            //fonts
            var pdfFont = GetFont();

            int shipmentCount = shipments.Count;
            int shipmentNum = 0;

            foreach (var shipment in shipments)
            {
                var order = shipment.Order;

                var lang = _languageService.GetLanguageById(languageId == 0 ? order.CustomerLanguageId : languageId);
                if (lang == null || !lang.Published)
                    lang = _workContext.WorkingLanguage;

                var addressParagraph = new Paragraph().SetFont(pdfFont).SetFontSize(10);

                addressParagraph.Add(new Text(String.Format(_localizationService.GetResource("PDFPackagingSlip.Shipment", lang.Id), shipment.Id)).SetBold().SetFontSize(12));
                addressParagraph.Add("\n");
                addressParagraph.Add(new Text(String.Format(_localizationService.GetResource("PDFPackagingSlip.Order", lang.Id), order.CustomOrderNumber)).SetBold().SetFontSize(12));
                addressParagraph.Add("\n");

                if (!order.PickUpInStore)
                {
                    if (order.ShippingAddress == null)
                        throw new NopException(string.Format("Shipping is required, but address is not available. Order ID = {0}", order.Id));

                    if (_addressSettings.CompanyEnabled && !String.IsNullOrEmpty(order.ShippingAddress.Company))
                        addressParagraph.Add(String.Format(_localizationService.GetResource("PDFPackagingSlip.Company", lang.Id), order.ShippingAddress.Company) + "\n");

                    addressParagraph.Add(String.Format(_localizationService.GetResource("PDFPackagingSlip.Name", lang.Id), order.ShippingAddress.FirstName + " " + order.ShippingAddress.LastName) + "\n");
                    if (_addressSettings.PhoneEnabled)
                        addressParagraph.Add(String.Format(_localizationService.GetResource("PDFPackagingSlip.Phone", lang.Id), order.ShippingAddress.PhoneNumber) + "\n");
                    if (_addressSettings.StreetAddressEnabled)
                        addressParagraph.Add(String.Format(_localizationService.GetResource("PDFPackagingSlip.Address", lang.Id), order.ShippingAddress.Address1) + "\n");

                    if (_addressSettings.StreetAddress2Enabled && !String.IsNullOrEmpty(order.ShippingAddress.Address2))
                        addressParagraph.Add(String.Format(_localizationService.GetResource("PDFPackagingSlip.Address2", lang.Id), order.ShippingAddress.Address2) + "\n");

                    if (_addressSettings.CityEnabled || _addressSettings.StateProvinceEnabled || _addressSettings.ZipPostalCodeEnabled)
                        addressParagraph.Add(String.Format("{0}, {1} {2}", order.ShippingAddress.City, order.ShippingAddress.StateProvince != null
                                        ? order.ShippingAddress.StateProvince.GetLocalized(x => x.Name, lang.Id)
                                        : "", order.ShippingAddress.ZipPostalCode) + "\n");

                    if (_addressSettings.CountryEnabled && order.ShippingAddress.Country != null)
                        addressParagraph.Add(order.ShippingAddress.Country.GetLocalized(x => x.Name, lang.Id) + "\n");

                    //custom attributes
                    var customShippingAddressAttributes = _addressAttributeFormatter.FormatAttributes(order.ShippingAddress.CustomAttributes);
                    if (!String.IsNullOrEmpty(customShippingAddressAttributes))
                    {
                        addressParagraph.Add(HtmlHelper.ConvertHtmlToPlainText(customShippingAddressAttributes, true, true) + "\n");
                    }
                }
                else if (order.PickupAddress != null)
                {
                    addressParagraph.Add(new Text(_localizationService.GetResource("PDFInvoice.Pickup", lang.Id)).SetBold());
                    addressParagraph.Add("\n");
                    if (!string.IsNullOrEmpty(order.PickupAddress.Address1))
                        addressParagraph.Add(string.Format("   {0}", string.Format(_localizationService.GetResource("PDFInvoice.Address", lang.Id), order.PickupAddress.Address1)) + "\n");
                    if (!string.IsNullOrEmpty(order.PickupAddress.City))
                        addressParagraph.Add(string.Format("   {0}", order.PickupAddress.City) + "\n");
                    if (order.PickupAddress.Country != null)
                        addressParagraph.Add(string.Format("   {0}", order.PickupAddress.Country.GetLocalized(x => x.Name, lang.Id)) + "\n");
                    if (!string.IsNullOrEmpty(order.PickupAddress.ZipPostalCode))
                        addressParagraph.Add(string.Format("   {0}", order.PickupAddress.ZipPostalCode) + "\n");
                    addressParagraph.Add("\n");
                }
                
                addressParagraph.Add("\n");
                addressParagraph.Add(String.Format(_localizationService.GetResource("PDFPackagingSlip.ShippingMethod", lang.Id), order.ShippingMethod) + "\n");
                
                doc.Add(addressParagraph);
                doc.Add(new Paragraph(" "));

                var productsTable = new Table(3).UseAllAvailableWidth();

                //product name
                productsTable.AddHeaderCell(CreateCell(_localizationService.GetResource("PDFPackagingSlip.ProductName", lang.Id), pdfFont, backgroundColor: ColorConstants.LIGHT_GRAY, alignment: TextAlignment.CENTER));

                //SKU
                productsTable.AddHeaderCell(CreateCell(_localizationService.GetResource("PDFPackagingSlip.SKU", lang.Id), pdfFont, backgroundColor: ColorConstants.LIGHT_GRAY, alignment: TextAlignment.CENTER));

                //qty
                productsTable.AddHeaderCell(CreateCell(_localizationService.GetResource("PDFPackagingSlip.QTY", lang.Id), pdfFont, backgroundColor: ColorConstants.LIGHT_GRAY, alignment: TextAlignment.CENTER));

                foreach (var si in shipment.ShipmentItems)
                {
                    //product name
                    var orderItem = _orderService.GetOrderItemById(si.OrderItemId);
                    if (orderItem == null)
                        continue;

                    var p = orderItem.Product;
                    string name = p.GetLocalized(x => x.Name, lang.Id);
                    
                    var productCell = new Cell();
                    productCell.Add(new Paragraph(name).SetFont(pdfFont).SetFontSize(10));
                    //attributes
                    if (!String.IsNullOrEmpty(orderItem.AttributeDescription))
                    {
                        productCell.Add(new Paragraph(HtmlHelper.ConvertHtmlToPlainText(orderItem.AttributeDescription, true, true)).SetFont(pdfFont).SetFontSize(9).SetItalic());
                    }
                    //rental info
                    if (orderItem.Product.IsRental)
                    {
                        var rentalStartDate = orderItem.RentalStartDateUtc.HasValue ? orderItem.Product.FormatRentalDate(orderItem.RentalStartDateUtc.Value) : "";
                        var rentalEndDate = orderItem.RentalEndDateUtc.HasValue ? orderItem.Product.FormatRentalDate(orderItem.RentalEndDateUtc.Value) : "";
                        var rentalInfo = string.Format(_localizationService.GetResource("Order.Rental.FormattedDate"),
                            rentalStartDate, rentalEndDate);
                        productCell.Add(new Paragraph(rentalInfo).SetFont(pdfFont).SetFontSize(9).SetItalic());
                    }
                    productsTable.AddCell(productCell);

                    //SKU
                    var sku = p.FormatSku(orderItem.AttributesXml, _productAttributeParser);
                    productsTable.AddCell(CreateCell(sku ?? String.Empty, pdfFont, alignment: TextAlignment.CENTER));

                    //qty
                    productsTable.AddCell(CreateCell(si.Quantity.ToString(), pdfFont, alignment: TextAlignment.CENTER));
                }
                doc.Add(productsTable);

                shipmentNum++;
                if (shipmentNum < shipmentCount)
                {
                    doc.Add(new AreaBreak(AreaBreakType.NEXT_PAGE));
                }
            }

            doc.Close();
        }

        /// <summary>
        /// Print products to PDF
        /// </summary>
        /// <param name="stream">Stream</param>
        /// <param name="products">Products</param>
        public virtual void PrintProductsToPdf(Stream stream, IList<Product> products)
        {
            if (stream == null)
                throw new ArgumentNullException("stream");

            if (products == null)
                throw new ArgumentNullException("products");

            var lang = _workContext.WorkingLanguage;

            var pageSize = PageSize.A4;

            if (_pdfSettings.LetterPageSizeEnabled)
            {
                pageSize = PageSize.LETTER;
            }

            var pdfWriter = new PdfWriter(stream);
            var pdfDoc = new PdfDocument(pdfWriter);
            pdfDoc.SetDefaultPageSize(pageSize);
            var doc = new Document(pdfDoc);

            //fonts
            var pdfFont = GetFont();

            int productNumber = 1;
            int prodCount = products.Count;

            foreach (var product in products)
            {
                string productName = product.GetLocalized(x => x.Name, lang.Id);
                string productDescription = product.GetLocalized(x => x.FullDescription, lang.Id);

                doc.Add(new Paragraph(String.Format("{0}. {1}", productNumber, productName)).SetFont(pdfFont).SetBold().SetFontSize(12));
                doc.Add(new Paragraph(" "));
                doc.Add(new Paragraph(HtmlHelper.StripTags(HtmlHelper.ConvertHtmlToPlainText(productDescription, decode: true))).SetFont(pdfFont).SetFontSize(10));
                doc.Add(new Paragraph(" "));

                if (product.ProductType == ProductType.SimpleProduct)
                {
                    //simple product
                    var priceStr = string.Format("{0} {1}", product.Price.ToString("0.00"), _currencyService.GetCurrencyById(_currencySettings.PrimaryStoreCurrencyId).CurrencyCode);
                    if (product.IsRental)
                        priceStr = _priceFormatter.FormatRentalProductPeriod(product, priceStr);
                    doc.Add(new Paragraph(String.Format("{0}: {1}", _localizationService.GetResource("PDFProductCatalog.Price", lang.Id), priceStr)).SetFont(pdfFont).SetFontSize(10));
                    doc.Add(new Paragraph(String.Format("{0}: {1}", _localizationService.GetResource("PDFProductCatalog.SKU", lang.Id), product.Sku)).SetFont(pdfFont).SetFontSize(10));

                    if (product.IsShipEnabled && product.Weight > Decimal.Zero)
                        doc.Add(new Paragraph(String.Format("{0}: {1} {2}", _localizationService.GetResource("PDFProductCatalog.Weight", lang.Id), product.Weight.ToString("0.00"), _measureService.GetMeasureWeightById(_measureSettings.BaseWeightId).Name)).SetFont(pdfFont).SetFontSize(10));

                    if (product.ManageInventoryMethod == ManageInventoryMethod.ManageStock)
                        doc.Add(new Paragraph(String.Format("{0}: {1}", _localizationService.GetResource("PDFProductCatalog.StockQuantity", lang.Id), product.GetTotalStockQuantity())).SetFont(pdfFont).SetFontSize(10));

                    doc.Add(new Paragraph(" "));
                }
                var pictures = _pictureService.GetPicturesByProductId(product.Id);
                if (pictures.Any())
                {
                    var imageTable = new Table(2).UseAllAvailableWidth();

                    foreach (var pic in pictures)
                    {
                        var picBinary = _pictureService.LoadPictureBinary(pic);
                        if (picBinary != null && picBinary.Length > 0)
                        {
                            var pictureLocalPath = _pictureService.GetThumbLocalPath(pic, 200, false);
                            var imageData = ImageDataFactory.Create(pictureLocalPath);
                            var image = new iText.Layout.Element.Image(imageData).ScaleToFit(200, 200);
                            var imageCell = new Cell().Add(image).SetBorder(iText.Layout.Borders.Border.NO_BORDER);
                            imageTable.AddCell(imageCell);
                        }
                    }

                    if (pictures.Count % 2 > 0)
                    {
                        var emptyCell = new Cell().Add(new Paragraph(" ")).SetBorder(iText.Layout.Borders.Border.NO_BORDER);
                        imageTable.AddCell(emptyCell);
                    }

                    doc.Add(imageTable);
                    doc.Add(new Paragraph(" "));
                }


                if (product.ProductType == ProductType.GroupedProduct)
                {
                    //grouped product. render its associated products
                    int pvNum = 1;
                    foreach (var associatedProduct in _productService.GetAssociatedProducts(product.Id, showHidden: true))
                    {
                        doc.Add(new Paragraph(String.Format("{0}-{1}. {2}", productNumber, pvNum, associatedProduct.GetLocalized(x => x.Name, lang.Id))).SetFont(pdfFont).SetFontSize(10));
                        doc.Add(new Paragraph(" "));

                        doc.Add(new Paragraph(String.Format("{0}: {1} {2}", _localizationService.GetResource("PDFProductCatalog.Price", lang.Id), associatedProduct.Price.ToString("0.00"), _currencyService.GetCurrencyById(_currencySettings.PrimaryStoreCurrencyId).CurrencyCode)).SetFont(pdfFont).SetFontSize(10));
                        doc.Add(new Paragraph(String.Format("{0}: {1}", _localizationService.GetResource("PDFProductCatalog.SKU", lang.Id), associatedProduct.Sku)).SetFont(pdfFont).SetFontSize(10));

                        if (associatedProduct.IsShipEnabled && associatedProduct.Weight > Decimal.Zero)
                            doc.Add(new Paragraph(String.Format("{0}: {1} {2}", _localizationService.GetResource("PDFProductCatalog.Weight", lang.Id), associatedProduct.Weight.ToString("0.00"), _measureService.GetMeasureWeightById(_measureSettings.BaseWeightId).Name)).SetFont(pdfFont).SetFontSize(10));

                        if (associatedProduct.ManageInventoryMethod == ManageInventoryMethod.ManageStock)
                            doc.Add(new Paragraph(String.Format("{0}: {1}", _localizationService.GetResource("PDFProductCatalog.StockQuantity", lang.Id), associatedProduct.GetTotalStockQuantity())).SetFont(pdfFont).SetFontSize(10));

                        doc.Add(new Paragraph(" "));

                        pvNum++;
                    }
                }

                productNumber++;

                if (productNumber <= prodCount)
                {
                    doc.Add(new AreaBreak(AreaBreakType.NEXT_PAGE));
                }
            }

            doc.Close();
        }

        #endregion
    }
}
