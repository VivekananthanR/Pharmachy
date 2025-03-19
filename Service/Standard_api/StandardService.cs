using chc_pharma_API.Common;
using chc_pharma_API.DTO.ReqDTO;
using chc_pharma_API.DTO.ResDTO;
using chc_pharma_API.DTO.ResDTO.Token;
using chc_pharma_API.IService.IDapper;
using chc_pharma_API.IService.IStandard_api;
using chc_pharma_API.IService.IToken;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using System.Reflection.Metadata;
using System.Text;
using System.Text.Json;

namespace chc_pharma_API.Service.Standard_api
{
    public class StandardService : IStandardService
    {
        public string ErrorMessage = string.Empty;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly StandardTokenResDTO _tokenService;

        private readonly IDapperSqlService _dp;
        private readonly IConfiguration _config;

        public string EMR_db = CommonFunctions.GetConnectionString("emr");
        public string Ecom_db = CommonFunctions.GetConnectionString("ecom");

        public StandardService(IDapperSqlService dp, IConfiguration config, StandardTokenResDTO tokenService, IHttpClientFactory httpClientFactory)
        {
            _tokenService = tokenService;
            _httpClientFactory = httpClientFactory;

            _dp = dp;
            _config = config;
            EMR_db = CommonFunctions.GetConnectionString("emr");
            Ecom_db = CommonFunctions.GetConnectionString("ecom");
        }

        public async Task<ResponseDTO> GetProducts(GetProductsReqDTO obj)
        {
            string query = string.Empty;
            ErrorMessage = string.Empty;
            try
            {
                var subParameter = new
                {
                    DateFilter = "2024-12-01"
                };
                var parameter = new
                {
                    Params = subParameter
                };
                ApiObj apiObj = new ApiObj();
                apiObj.requestBody = parameter;
                apiObj.methodName = StandardAPI.processData;
                apiObj.serviceMethodName = StandardAPI.GetProducts;

                var data = await CallAPI(apiObj);
                return new ResponseDTO(data, false);
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);

        }

        public async Task<StandardResDTO> CallAPI(ApiObj obj)
        {
            string query = string.Empty;
            try
            {
                var token = _tokenService.Token;

                var client = _httpClientFactory.CreateClient();

                // Increase the timeout to 5 minutes (300 seconds)
                client.Timeout = TimeSpan.FromSeconds(600);
                var jsonRequestBody = JsonSerializer.Serialize(obj.requestBody);

                var content = new StringContent(jsonRequestBody, Encoding.UTF8, "application/json");

                client.DefaultRequestHeaders.Add("SERVICE_METHODNAME", obj.serviceMethodName);
                client.DefaultRequestHeaders.Add("AUTHORIZATION", _tokenService.Token);
                // Send a POST request
                var apiUrl = StandardAPI.url + obj.methodName; // Replace with the actual API URL
                var response = await client.PostAsync(apiUrl, content);

                if (response.IsSuccessStatusCode)
                {
                    var responseBody = await response.Content.ReadAsStringAsync();

                    // Deserialize the JSON response
                    var tokenResponse = JsonSerializer.Deserialize<StandardAPIResponse>(responseBody);


                    if (tokenResponse?.Response?.Result == ResponseMessage.WS_SUCCESS && !string.IsNullOrEmpty(tokenResponse.Response.Result))
                    {
                        return new StandardResDTO(tokenResponse.Response.Result, tokenResponse.Response.Data);
                    }

                    return new StandardResDTO(tokenResponse.Response.Result, tokenResponse.Response.FailureReason);
                }
                else
                {
                    // Handle the error response
                    var errorResponse = await response.Content.ReadAsStringAsync();
                    return new StandardResDTO();
                }

            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }

            return new StandardResDTO(ResponseMessage.WS_FAILURE, ErrorMessage);

        }

        public async Task<ResponseDTO> AddProducts()
        {
            string query = string.Empty;
            ErrorMessage = string.Empty;
            try
            {
                var subParameter = new
                {
                    DateFilter = "2024-12-01"
                };
                var parameter = new
                {
                    Params = subParameter
                };
                ApiObj apiObj = new ApiObj();
                apiObj.requestBody = parameter;
                apiObj.methodName = StandardAPI.processData;
                apiObj.serviceMethodName = StandardAPI.GetProducts;

                var data = await CallAPI(apiObj);
                if (data != null)
                {
                    if (data.Data is JsonElement dataElement && dataElement.TryGetProperty("Product", out JsonElement productElement))
                    {
                        // Deserialize the Product property into a raw list of JSON objects
                        try
                        {
                            // Deserialize into a temporary list of dictionaries for flexible type handling
                            var rawProductList = JsonSerializer.Deserialize<List<Dictionary<string, JsonElement>>>(productElement.GetRawText());

                            if (rawProductList != null)
                            {
                                // Convert the raw data into strongly-typed DTO objects
                                var productList = rawProductList.Select(item => new ProductList2ResDTO
                                {
                                    ProductCode = item.TryGetValue("ProductCode", out var productCodeElement) &&
                                                  long.TryParse(productCodeElement.GetString(), out var productCode)
                                        ? productCode
                                        : 0,

                                    ProductName = item.TryGetValue("ProductName", out var productNameElement)
                                        ? productNameElement.GetString()
                                        : string.Empty,

                                    ProductFullName = item.TryGetValue("ProductFullName", out var productFullNameElement)
                                        ? productFullNameElement.GetString()
                                        : string.Empty,

                                    AlternateProductCode = item.TryGetValue("AlternateProductCode", out var AlternateProductCode)
                                        ? AlternateProductCode.GetString()
                                        : string.Empty,

                                    UnitDescription = item.TryGetValue("UnitDescription", out var UnitDescription)
                                        ? UnitDescription.GetString()
                                        : string.Empty,

                                    EANCode = item.TryGetValue("EANCode", out var EANCode)
                                        ? EANCode.GetString()
                                        : string.Empty,

                                    SeasonCode = item.TryGetValue("SeasonCode", out var SeasonCode)
                                        ? SeasonCode.GetString()
                                        : string.Empty,

                                    SeasonDescription = item.TryGetValue("SeasonDescription", out var SeasonDescription)
                                        ? SeasonDescription.GetString()
                                        : string.Empty,

                                    ColorCode = item.TryGetValue("ColorCode", out var ColorCode)
                                        ? ColorCode.GetString()
                                        : string.Empty,

                                    ColorName = item.TryGetValue("ColorName", out var ColorName)
                                        ? ColorName.GetString()
                                        : string.Empty,

                                    SizeCode = item.TryGetValue("SizeCode", out var SizeCode)
                                        ? SizeCode.GetString()
                                        : string.Empty,

                                    SizeDescription = item.TryGetValue("SizeDescription", out var SizeDescription)
                                        ? SizeDescription.GetString()
                                        : string.Empty,

                                    ToonLabelCode = item.TryGetValue("ToonLabelCode", out var ToonLabelCode)
                                        ? ToonLabelCode.GetString()
                                        : string.Empty,

                                    ToonLabelDescription = item.TryGetValue("ToonLabelDescription", out var ToonLabelDescription)
                                        ? ToonLabelDescription.GetString()
                                        : string.Empty,

                                    ManufacturerCode = item.TryGetValue("ManufacturerCode", out var ManufacturerCode)
                                        ? ManufacturerCode.GetString()
                                        : string.Empty,

                                    ManufacturerName = item.TryGetValue("ManufacturerName", out var ManufacturerName)
                                        ? ManufacturerName.GetString()
                                        : string.Empty,

                                    ManufacturerCountryCode = item.TryGetValue("ManufacturerCountryCode", out var ManufacturerCountryCode)
                                        ? ManufacturerCountryCode.GetString()
                                        : string.Empty,

                                    ManufacturerCountryName = item.TryGetValue("ManufacturerCountryName", out var ManufacturerCountryName)
                                        ? ManufacturerCountryName.GetString()
                                        : string.Empty,

                                    DepartmentCode = item.TryGetValue("DepartmentCode", out var DepartmentCode)
                                        ? DepartmentCode.GetString()
                                        : string.Empty,

                                    DepartmentName = item.TryGetValue("DepartmentName", out var DepartmentName)
                                        ? DepartmentName.GetString()
                                        : string.Empty,

                                    DeptAltCode = item.TryGetValue("DeptAltCode", out var DeptAltCode)
                                        ? DeptAltCode.GetString()
                                        : string.Empty,

                                    DeptShortName = item.TryGetValue("DeptShortName", out var DeptShortName)
                                        ? DeptShortName.GetString()
                                        : string.Empty,

                                    ClassCode = item.TryGetValue("ClassCode", out var ClassCode)
                                        ? ClassCode.GetString()
                                        : string.Empty,


                                    ClassName = item.TryGetValue("ClassName", out var ClassName)
                                        ? ClassName.GetString()
                                        : string.Empty,

                                    category_id = item.TryGetValue("ClassAltCode", out var ClassAltCode)
                                        ? ClassAltCode.GetString() == null ? null : Convert.ToInt64(ClassAltCode.GetString())
                                        : null,

                                    ClassShortName = item.TryGetValue("ClassShortName", out var ClassShortName)
                                        ? ClassShortName.GetString()
                                        : string.Empty,

                                    SubClassCode = item.TryGetValue("SubClassCode", out var SubClassCode)
                                        ? SubClassCode.GetString()
                                        : string.Empty,

                                    SubClassName = item.TryGetValue("SubClassName", out var SubClassName)
                                        ? SubClassName.GetString()
                                        : string.Empty,

                                    sub_category_id = item.TryGetValue("SubClassAltCode", out var SubClassAltCode)
                                        ? SubClassAltCode.GetString() == null ? null : Convert.ToInt64(SubClassAltCode.GetString())
                                        : null,

                                    SubClassShortName = item.TryGetValue("SubClassShortName", out var SubClassShortName)
                                        ? SubClassShortName.GetString()
                                        : string.Empty,

                                    BrandCode = item.TryGetValue("BrandCode", out var BrandCodeElement) &&
                                                  long.TryParse(BrandCodeElement.GetString(), out var BrandCode)
                                        ? BrandCode
                                        : 0,

                                    BrandName = item.TryGetValue("BrandName", out var BrandName)
                                        ? BrandName.GetString()
                                        : string.Empty,


                                    AlternateBrandCode = item.TryGetValue("AlternateBrandCode", out var AlternateBrandCode)
                                        ? AlternateBrandCode.GetString()
                                        : string.Empty,

                                    BrandShortName = item.TryGetValue("BrandShortName", out var BrandShortName)
                                        ? BrandShortName.GetString()
                                        : string.Empty,

                                    ArticleCode = item.TryGetValue("ArticleCode", out var ArticleCode)
                                        ? ArticleCode.GetString()
                                        : string.Empty,

                                    ArticleDescription = item.TryGetValue("ArticleDescription", out var ArticleDescription)
                                        ? ArticleDescription.GetString()
                                        : string.Empty,

                                    ArticleNumber = item.TryGetValue("ArticleNumber", out var ArticleNumber)
                                        ? ArticleNumber.GetString()
                                        : string.Empty,

                                    HSNCode = item.TryGetValue("HSNCode", out var HSNCode)
                                        ? HSNCode.GetString()
                                        : string.Empty,

                                    HSNDescription = item.TryGetValue("HSNDescription", out var HSNDescription)
                                        ? HSNDescription.GetString()
                                        : string.Empty,

                                    EffectiveTaxPercentage = item.TryGetValue("EffectiveTaxPercentage", out var EffectiveTaxPercentageElement) &&
                                                  double.TryParse(EffectiveTaxPercentageElement.GetString(), out var EffectiveTaxPercentage)
                                        ? EffectiveTaxPercentage
                                        : 0,


                                    CentralSalesTax = item.TryGetValue("CentralSalesTax", out var CentralSalesTaxElement) &&
                                                  double.TryParse(CentralSalesTaxElement.GetString(), out var CentralSalesTax)
                                        ? CentralSalesTax
                                        : 0,


                                    LocalSalesTax = item.TryGetValue("LocalSalesTax", out var LocalSalesTaxElement) &&
                                                  double.TryParse(LocalSalesTaxElement.GetString(), out var LocalSalesTax)
                                        ? LocalSalesTax
                                        : 0,


                                    TaxDescription = item.TryGetValue("TaxDescription", out var TaxDescription)
                                        ? TaxDescription.GetString()
                                        : string.Empty,

                                    SalesPrice = item.TryGetValue("SalesPrice", out var SalesPriceElement) &&
                                                  double.TryParse(SalesPriceElement.GetString(), out var SalesPrice)
                                        ? SalesPrice
                                        : 0,

                                    MRP = item.TryGetValue("MRP", out var MRPElement) &&
                                                  double.TryParse(MRPElement.GetString(), out var MRP)
                                        ? MRP
                                        : 0,

                                    ActiveStatus = item.TryGetValue("ActiveStatus", out var ActiveStatusElement) &&
                                                  bool.TryParse(ActiveStatusElement.GetString(), out var ActiveStatus)
                                        ? ActiveStatus
                                        : false,

                                    CreatedOn = item.TryGetValue("CreatedOn", out var CreatedOnElement) &&
                                                  DateTime.TryParse(CreatedOnElement.GetString(), out var CreatedOn)
                                        ? CreatedOn
                                        : null,

                                    ModifiedOn = item.TryGetValue("ModifiedOn", out var ModifiedOnElement) &&
                                                  DateTime.TryParse(ModifiedOnElement.GetString(), out var ModifiedOn)
                                        ? ModifiedOn
                                        : null,

                                    TaxCategoryCode = item.TryGetValue("TaxCategoryCode", out var TaxCategoryCode)
                                        ? TaxCategoryCode.GetString()
                                        : string.Empty,


                                    WebActiveStatus = item.TryGetValue("WebActiveStatus", out var WebActiveStatusElement) &&
                                                  bool.TryParse(WebActiveStatusElement.GetString(), out var WebActiveStatus)
                                        ? WebActiveStatus
                                        : false,

                                    SaleUnit = item.TryGetValue("SaleUnit", out var SaleUnitElement) &&
                                                  double.TryParse(SaleUnitElement.GetString(), out var SaleUnit)
                                        ? SaleUnit
                                        : 0,

                                    PurchaseUnit = item.TryGetValue("PurchaseUnit", out var PurchaseUnitElement) &&
                                                  double.TryParse(PurchaseUnitElement.GetString(), out var PurchaseUnit)
                                        ? PurchaseUnit
                                        : 0,

                                    ScheduleCode = item.TryGetValue("ScheduleCode", out var ScheduleCode)
                                        ? ScheduleCode.GetString()
                                        : string.Empty,

                                    ScheduleTypeCode = item.TryGetValue("ScheduleTypeCode", out var ScheduleTypeCode)
                                        ? ScheduleTypeCode.GetString()
                                        : string.Empty,

                                    ScheduleTypeDescription = item.TryGetValue("ScheduleTypeDescription", out var ScheduleTypeDescription)
                                        ? ScheduleTypeDescription.GetString()
                                        : string.Empty,

                                    CombinationCode = item.TryGetValue("CombinationCode", out var CombinationCode)
                                        ? CombinationCode.GetString()
                                        : string.Empty,

                                    CombinationName = item.TryGetValue("CombinationName", out var CombinationName)
                                        ? CombinationName.GetString()
                                        : string.Empty,

                                    PackageInformation = item.TryGetValue("PackageInformation", out var PackageInformation)
                                        ? PackageInformation.GetString()
                                        : string.Empty,

                                    HasMultipleUnits = item.TryGetValue("HasMultipleUnits", out var HasMultipleUnits)
                                        ? HasMultipleUnits.GetString()
                                        : string.Empty,

                                    PriceUOMCode = item.TryGetValue("PriceUOMCode", out var PriceUOMCode)
                                        ? PriceUOMCode.GetString()
                                        : string.Empty,

                                    PriceUOMDescription = item.TryGetValue("PriceUOMDescription", out var PriceUOMDescription)
                                        ? PriceUOMDescription.GetString()
                                        : string.Empty,

                                    StockUOMCode = item.TryGetValue("StockUOMCode", out var StockUOMCode)
                                        ? StockUOMCode.GetString()
                                        : string.Empty,

                                    UOMDescription = item.TryGetValue("UOMDescription", out var UOMDescription)
                                        ? UOMDescription.GetString()
                                        : string.Empty,

                                    WebSalesPrice = item.TryGetValue("WebSalesPrice", out var WebSalesPriceElement) &&
                                                  double.TryParse(WebSalesPriceElement.GetString(), out var WebSalesPrice)
                                        ? WebSalesPrice
                                        : 0,

                                    WebMRP = item.TryGetValue("WebMRP", out var WebMRPElement) &&
                                                  double.TryParse(WebMRPElement.GetString(), out var WebMRP)
                                        ? WebMRP
                                        : 0,

                                    ProtectedProduct = item.TryGetValue("ProtectedProduct", out var ProtectedProduct)
                                        ? ProtectedProduct.GetString()
                                        : string.Empty,

                                    DefaultDiscountPercentage = item.TryGetValue("DefaultDiscountPercentage", out var DefaultDiscountPercentageElement) &&
                double.TryParse(DefaultDiscountPercentageElement.GetString(), out var DefaultDiscountPercentage)
      ? DefaultDiscountPercentage
      : 0,

                                }).OrderBy(x => x.ProductCode).ToList();

                                query = $@"TRUNCATE TABLE {Tbl.product};";
                                int ab = await _dp.Execute(query, null, Ecom_db);

                                if (ab < 0)
                                {
                                    query = ProductList2ResDTO.product_insert();
                                    int a = await _dp.Execute(query, productList, Ecom_db);
                                    if (a > 0)
                                    {
                                        #region update Inventory amount

                                        GetInventoryReqDTO obj = new GetInventoryReqDTO();
                                        obj.Location = "2";
                                        await GetInventory(obj);

                                        #endregion

                                        return new ResponseDTO(true, ResponseMessage.Updated_Successfully);
                                    }
                                }
                                return new ResponseDTO(false, ResponseMessage.Failed);
                            }
                        }
                        catch (JsonException ex)
                        {
                            // Log and handle JSON deserialization errors
                            CommonFunctions.ILoging($@"Insert Error {DateTime.Now}", ex.ToString());
                            Console.WriteLine($"Error during deserialization: {ex.Message}");
                        }
                    }
                }

                // Return an empty response if no valid product data is found
                return new ResponseDTO(null, false);

            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging($@"Insert Error {DateTime.Now}", ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }


        public async Task<StandardResDTO> SearchCustomer(SearchCustomerReqDTO obj)
        {
            string query = string.Empty;
            ErrorMessage = string.Empty;
            try
            {
                var parameter = new
                {
                    Params = obj
                };
                ApiObj apiObj = new ApiObj();
                apiObj.requestBody = parameter;
                apiObj.methodName = StandardAPI.processData;
                apiObj.serviceMethodName = StandardAPI.SearchCustomer;

                var data = await CallAPI(apiObj);
                if (data != null && data.Result == ResponseMessage.WS_SUCCESS)
                {
                    var Data = JsonSerializer.Deserialize<StandardAPIResponse>(data.Data);
                    if (Data != null)
                    {
                        if (data.Data is JsonElement dataElement && dataElement.TryGetProperty("Customer", out JsonElement Customer))
                        {
                            data.Data = Customer;
                        }
                    }
                }
                return data;

            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new StandardResDTO(ResponseMessage.WS_FAILURE, ResponseMessage.Failed);
        }

        public async Task<ResponseDTO> GetInventory(GetInventoryReqDTO obj)
        {
            string query = string.Empty;
            ErrorMessage = string.Empty;
            try
            {
                var parameter = new
                {
                    Params = obj
                };

                ApiObj apiObj = new ApiObj();
                apiObj.requestBody = parameter;
                apiObj.methodName = StandardAPI.processData;
                apiObj.serviceMethodName = StandardAPI.GetInventory;

                var data = await CallAPI(apiObj);
                if (data != null)
                {

                    if (data?.Data is JsonElement root &&
                        root.TryGetProperty("Inventory", out JsonElement inventory) &&
                        inventory.TryGetProperty("Items", out JsonElement items) &&
                        items.TryGetProperty("Item", out JsonElement item))
                    {
                        var rawProductList = JsonSerializer.Deserialize<List<Dictionary<string, JsonElement>>>(item.GetRawText());

                        if (rawProductList != null)
                        {

                            if (rawProductList != null)
                            {
                                // Convert the raw data into strongly-typed DTO objects
                                var InventoryProductList = rawProductList.Select(item => new GetInventoryResDTO
                                {
                                    ProductCode = item.TryGetValue("ProductCode", out var productCodeElement) &&
                                                  long.TryParse(productCodeElement.GetString(), out var productCode)
                                                    ? productCode
                                                    : 0,
                                    MRP = item.TryGetValue("MRP", out var MRPElement) &&
                                           double.TryParse(MRPElement.GetString(), out var MRP)
                                             ? MRP
                                             : 0,
                                    SalesPrice = item.TryGetValue("SalesPrice", out var SalesPriceElement) &&
                                                  double.TryParse(SalesPriceElement.GetString(), out var SalesPrice)
                                                    ? SalesPrice
                                                    : 0,

                                    SaleUnit = item.TryGetValue("SaleUnit", out var SaleUnitElement) &&
                                               double.TryParse(SaleUnitElement.GetString(), out var SaleUnit)
                                                 ? SaleUnit
                                                 : 0,
                                    LastModifiedOn = item.TryGetValue("LastModifiedOn", out var LastModifiedOnElement) &&
                                                      DateTime.TryParse(LastModifiedOnElement.GetString(), out var LastModifiedOn)
                                                    ? LastModifiedOn
                                                    : null,
                                    PerUnitSalesPrice = item.TryGetValue("PerUnitSalesPrice", out var PerUnitSalesPriceElement) &&
                                                          double.TryParse(PerUnitSalesPriceElement.GetString(), out var PerUnitSalesPrice)
                                                            ? PerUnitSalesPrice
                                                            : 0,


                                }).OrderBy(x => x.ProductCode).ToList();

                                if (InventoryProductList.Count() > 0)
                                {
                                    query = GetInventoryReqDTO.product_updateInventory();
                                    int a = await _dp.Execute(query, InventoryProductList, Ecom_db);
                                    if (a > 0)
                                    {
                                        return new ResponseDTO(true, ResponseMessage.Updated_Successfully);
                                    }
                                }
                            }


                        }
                    }


                }

            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }




        public async Task<StandardResDTO> AddCustomer(Customer obj)
        {
            string query = string.Empty;
            ErrorMessage = string.Empty;
            try
            {
                var parameter = new
                {
                    Customer = obj
                };

                ApiObj apiObj = new ApiObj();
                apiObj.requestBody = parameter;
                apiObj.methodName = StandardAPI.processData;
                apiObj.serviceMethodName = StandardAPI.AddCustomer;

                var data = await CallAPI(apiObj);
                if (data != null && data.Result == ResponseMessage.WS_SUCCESS)
                {
                    //var Data = JsonSerializer.Deserialize<object>(data.Data);
                    if (data.Data is JsonElement dataElement && dataElement.TryGetProperty("CustomerCode", out var CustomerCode))
                    {
                        data.Data = CustomerCode;
                    }
                }
                return data;

            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new StandardResDTO(ResponseMessage.WS_FAILURE, ResponseMessage.Failed);
        }
    }

    public class StandardAPIResponse
    {
        public StandardResDTO Response { get; set; }
    }


    public class ApiObj
    {
        public object requestBody { get; set; }
        public string methodName { get; set; } = null;
        public string serviceMethodName = null;
    }

}
