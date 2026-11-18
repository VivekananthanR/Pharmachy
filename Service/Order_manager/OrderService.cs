using chc_pharma_API.Common;
using chc_pharma_API.Controllers.Common_manager;
using chc_pharma_API.DTO.ReqDTO;
using chc_pharma_API.DTO.ResDTO;
using chc_pharma_API.IService.ICommon_manager;
using chc_pharma_API.IService.IDapper;
using chc_pharma_API.IService.IHome_manager;
using chc_pharma_API.IService.IOrder_manager;
using chc_pharma_API.IService.IStandard_api;
using System.Text.RegularExpressions;


namespace chc_pharma_API.Service.Order_manager
{
    public class OrderService : IOrderService
    {
        private readonly IDapperSqlService _dp;
        private readonly IConfiguration _config;
        private readonly IStandardService _standardService;
        private readonly IPaymentService _paymentService;
        private readonly IHomeService _homeService;
        private readonly IHelperService _helperService;
        private readonly IFirebaseNotificationService _firebaseService;
        private readonly IDeviceTokenService _deviceTokenService;

        private readonly IQikberrychatService _iqberrychatService;
        public string ErrorMessage = string.Empty;
        public string EMR_db = CommonFunctions.GetConnectionString("emr");
        public string Ecom_db = CommonFunctions.GetConnectionString("ecom");

        public OrderService(IDapperSqlService dp, IConfiguration config, IStandardService standardService, IHomeService homeService, IPaymentService paymentService, IQikberrychatService iqberrychatService, IHelperService helperService, IFirebaseNotificationService firebaseService, IDeviceTokenService deviceTokenService)
        {
            _dp = dp;
            _config = config;
            _standardService = standardService;
            _homeService = homeService;
            _paymentService = paymentService;
            _iqberrychatService = iqberrychatService;
            _firebaseService = firebaseService;


            EMR_db = CommonFunctions.GetConnectionString("emr");
            Ecom_db = CommonFunctions.GetConnectionString("ecom");
            _helperService = helperService;
            _deviceTokenService = deviceTokenService;
        }

        public async Task<ResponseDTO> AddUpdateCart(CardReqDTO obj, List<CardReqDTO> objList)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            int changed = 0;
            try
            {

                if (objList != null && objList.Count() > 0)
                {
                    foreach (var item in objList)
                    {
                        changed = await AddUpdateCate(item);
                    }
                }
                else
                {
                    changed = await AddUpdateCate(obj);
                }

                return new ResponseDTO(changed > 0, changed > 0 ? ResponseMessage.Updated_Successfully : ResponseMessage.Failed);
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }


        public async Task<int> AddUpdateCate(CardReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                query = CardReqDTO.cart_check_select();
                var data = (await _dp.SelectQuery<CardReqDTO>(query, obj, Ecom_db)).FirstOrDefault();
                if (data != null)
                {
                    obj.cart_id = data.cart_id;
                    if (obj.quantity > 0)
                    {
                        query = CardReqDTO.cart_update();
                    }
                    else
                    {
                        query = CardReqDTO.cart_delete();
                    }
                }
                else
                {
                    if (obj.quantity > 0)
                    {
                        query = CardReqDTO.cart_insert();
                    }
                }
                return await _dp.Execute(query, obj, Ecom_db);
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return 0;
        }

        public async Task<ResponseDTO> AddUpdateDeliveryDetails(DeliveryReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            int changed = 0;
            try
            {
                if (obj.delivery_id == 0) query = DeliveryReqDTO.delivery_details_insert();
                else query = DeliveryReqDTO.delivery_details_update();
                changed = await _dp.Execute(query, obj, Ecom_db);

                return new ResponseDTO(changed > 0, changed > 0 ? (obj.delivery_id == 0 ? ResponseMessage.Saved_Successfully : ResponseMessage.Updated_Successfully) : ResponseMessage.Failed);
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }

        public async Task<ResponseDTO> AddUpdateReviews(ReviewReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            int changed = 0;
            try
            {
                query = ReviewReqDTO.tbl_review_select();
                if ((await _dp.SelectQuery<dynamic>(query, obj, Ecom_db)).Any())
                {
                    query = ReviewReqDTO.review_update();
                }
                else
                {
                    query = ReviewReqDTO.review_insert();
                }

                changed = await _dp.Execute(query, obj, Ecom_db);

                return new ResponseDTO(changed > 0, changed > 0 ? (obj.review_id == 0 ? ResponseMessage.Saved_Successfully : ResponseMessage.Updated_Successfully) : ResponseMessage.Failed);
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }

        public async Task<ResponseDTO> GetCartList(long patient_id)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                query = CardReqDTO.cart_select();
                var data = (await _dp.SelectQuery<CardReqDTO>(query, new { patient_id = patient_id }, Ecom_db)).ToList();
                if (data.Count > 0)
                {
                    foreach (var item in data)
                    {
                        GetProductListReqDTO obj = new GetProductListReqDTO();
                        obj.ProductCode = item.ProductCode;
                        item.ProductList = await _homeService.GetProductListObj(obj);
                    }
                }
                return new ResponseDTO(data);
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(patient_id, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }

        public async Task<ResponseDTO> ClearCartList(long patient_id)
        {

            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                query = CardReqDTO.clearCart_delete();
                int a = await _dp.Execute(query, new { patient_id = patient_id }, Ecom_db);
                return new ResponseDTO(a > 0, a > 0 ? "Cart Clear" : ResponseMessage.Failed);
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(patient_id, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }

        public async Task<ResponseDTO> GetDeliveryDetails(DeliveryReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                query = DeliveryReqDTO.delivery_details_select();
                var data = (await _dp.SelectQuery<DeliveryReqDTO>(query, obj, Ecom_db)).ToList();
                return new ResponseDTO(data);
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }

        public async Task<ResponseDTO> GetOrderList(OrderReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                return new ResponseDTO(await GetOrderArray(obj));
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }


        public async Task<ResponseDTO> CheckOrderInProgress(long patient_id)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                var data = await _helperService.GetLiveOrderStatus(patient_id);

                if (data != null)
                {
                    query = OrderItemsReqDTO.order_items_select();
                    data.orderItemsReqDTOs = (await _dp.SelectQuery<OrderItemsReqDTO>(query, new { order_id = data.order_id }, Ecom_db)).ToList();
                    if (data.orderItemsReqDTOs.Count > 0)
                    {
                        foreach (var subItem in data.orderItemsReqDTOs)
                        {
                            GetProductListReqDTO obj2 = new GetProductListReqDTO();
                            obj2.ProductCode = subItem.ProductCode;
                            subItem.ProductList2ResDTO = await _homeService.GetProductListObj(obj2);
                        }
                    }

                }

                return new ResponseDTO(data);
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(patient_id, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }



        public async Task<List<OrderReqDTO>> GetOrderArray(OrderReqDTO obj)
        {
            string query = OrderReqDTO.orders_select();
            var parameters = new
            {
                patient_id = obj.patient_id,
                order_id = obj.order_id,
                doctor_id = obj.doctor_id,
                order_status = obj.order_status
            };
            var data = (await _dp.SelectQuery<OrderReqDTO>(query, parameters, Ecom_db)).ToList();

            if (data.Count > 0)
            {
                foreach (var item in data)
                {
                    query = OrderItemsReqDTO.order_item_select();
                    item.orderItemsReqDTOs = (await _dp.SelectQuery<OrderItemsReqDTO>(query, new { order_id = item.order_id }, Ecom_db)).ToList();
                    if (item.orderItemsReqDTOs.Count > 0)
                    {
                        foreach (var subItem in item.orderItemsReqDTOs)
                        {
                            GetProductListReqDTO obj2 = new GetProductListReqDTO();
                            obj2.ProductCode = subItem.ProductCode;
                            subItem.ProductList2ResDTO = await _homeService.GetProductListObj(obj2);
                        }
                    }
                }
            }
            return data;
        }


        public async Task<ResponseDTO> GetReview(ReviewReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                query = ReviewReqDTO.review_select();
                var data = (await _dp.SelectQuery<ReviewReqDTO>(query, obj, Ecom_db)).ToList();
                return new ResponseDTO(data);
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }

        //Product-Review
        public async Task<ResponseDTO> AddUpdateProductReviews(AddUpdateProductReviewReqDTO obj)
        {

            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                if (obj == null)
                    return new ResponseDTO(false, "Invalid request");
                if (!obj.ProductCode.HasValue || obj.ProductCode <= 0)
                    return new ResponseDTO(false, "Invalid Product Code");
                if (!obj.product_ratings.HasValue || obj.product_ratings < 1 || obj.product_ratings > 5)
                    return new ResponseDTO(false, "Rating must be between 1 and 5");
                if (!obj.created_by.HasValue || obj.created_by <= 0)
                    return new ResponseDTO(false, "User identification required");
                if (string.IsNullOrWhiteSpace(obj.review_title))
                    return new ResponseDTO(false, "Review title is required");

                // Check for existing review
                query = AddUpdateProductReviewReqDTO.review_exists();
                var existingReviewId = (await _dp.SelectQuery<long?>(query, obj, Ecom_db)).FirstOrDefault();

                long productReviewId;

                if (existingReviewId.HasValue && existingReviewId > 0)
                {
                    // Update existing review
                    obj.product_review_id = existingReviewId.Value;
                    query = AddUpdateProductReviewReqDTO.review_update();
                    await _dp.Execute(query, obj, Ecom_db);
                    productReviewId = existingReviewId.Value;
                    ErrorMessage = ResponseMessage.Updated_Successfully;
                }
                else
                {
                    // Insert new review
                    query = AddUpdateProductReviewReqDTO.review_insert();
                    productReviewId = await _dp.ExecuteAndGetId(query, obj, Ecom_db);
                    ErrorMessage = ResponseMessage.Saved_Successfully;
                }

                // Upload images
                if (obj.product_review_images != null && obj.product_review_images.Any())
                {
                    foreach (var file in obj.product_review_images)
                    {
                        if (file == null || file.Length == 0)
                            continue;

                        if (Validation.FileValidation(file) != null)
                            continue;

                        var fileName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
                        var folder = CommonFunctions.FolderPath("Img\\Review_img");

                        var path = await CommonFunctions.InsertImage(file, folder, fileName);
                        if (path == "Image not Uploaded") continue;

                        query = ProductReviewImgResDTO.review_image_insert();

                        await _dp.Execute(query,
                            new
                            {
                                product_review_id = productReviewId,
                                file_name = path.Replace(
                                    Directory.GetCurrentDirectory() + "\\", "")
                            },
                            Ecom_db);
                        ErrorMessage = ResponseMessage.File_Uploaded;
                    }

                }

                return new ResponseDTO(true, ErrorMessage);
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }



        public async Task<ResponseDTO> GetProductReview(ProductReviewReqDTO obj)
        {

            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                if (obj == null)
                    return new ResponseDTO(false, "Invalid request");

                query = ProductReviewReqDTO.product_review_get(obj);

                var (totalCount, reviews) = (await _dp.SelectQueryWithCount<long, dynamic>(query, obj, Ecom_db));

                query = ProductReviewResDTO.product_review_image_get();

                var images = (await _dp.SelectQuery<ProductReviewImgResDTO>(query, null, Ecom_db)).ToList();

                foreach (var review in reviews)
                {
                    review.review_product_images = images
                        .Where(x => x.product_review_id == review.product_review_id)
                        .ToList();
                }
                var response = new
                {
                    totalCount = totalCount,
                    items = reviews
                };

                return new ResponseDTO(response);
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }



        public async Task<ResponseDTO> PlaceOrder(OrderReqDTO Obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;

            if (Obj.orderItemsReqDTOs == null || !Obj.orderItemsReqDTOs.Any())
                return new ResponseDTO(false, "Order must contain at least one item.");

            try
            {

                if (string.IsNullOrWhiteSpace(Obj.order_from))
                {
                    Obj.order_from = "web";
                }

                string base64Prescription = Obj.prescription_img;
                Obj.prescription_img = null;

                Obj.verify_otp = CommonFunctions.GenerateOtp(4);

                // ✅ STEP 1: Verify Razorpay payment synchronously BEFORE inserting the order.
                // This prevents the scenario where an order is saved but payment is refunded
                // because it was never captured (authorized != captured in Razorpay).

                //PaymentDetails razorpayData = null;
                //if (!string.IsNullOrWhiteSpace(Obj.transaction_id))
                //{
                //    if (!CommonFunctions.DataOnLive())
                //        return new ResponseDTO(false, "Payment verification is only allowed in Live environment.");

                //    // Duplicate transaction guard — prevents replaying the same payment
                //    bool alreadyProcessed = await _paymentService.IsTransactionAlreadyProcessed(Obj.transaction_id);
                //    if (alreadyProcessed)
                //        return new ResponseDTO(false, "This payment has already been used for another order.");

                //    // Fetch payment details from Razorpay API
                //    try
                //    {
                //        razorpayData = await _paymentService.GetPaymentDetailsFromRazorpay(Obj.transaction_id);
                //    }
                //    catch (Exception ex)
                //    {
                //        CommonFunctions.ILoging(Obj, $"[Razorpay Fetch Failed] {ex}");
                //        return new ResponseDTO(false, "Unable to verify payment with Razorpay. Please try again.");
                //    }

                //    if (razorpayData == null)
                //        return new ResponseDTO(false, "Payment details not found in Razorpay.");

                //    // ❌ Reject if not captured — authorized payments are auto-refunded by Razorpay
                //    if (!string.Equals(razorpayData.Status, "captured", StringComparison.OrdinalIgnoreCase))
                //        return new ResponseDTO(false, $"Payment not completed. Current status: '{razorpayData.Status}'. Please complete the payment before placing the order.");

                //    // Use the canonical payment ID returned by Razorpay
                //    Obj.transaction_id = razorpayData.Id;
                //}

                query = OrderReqDTO.orders_insert();
                Obj.order_id = await _dp.ExecuteAndGetId(query, Obj, Ecom_db);

                if (Obj.order_id <= 0)
                    return new ResponseDTO(false, "Failed to create order.");

                foreach (var item in Obj.orderItemsReqDTOs)
                    item.order_id = Obj.order_id;

                query = OrderItemsReqDTO.order_items_insert();
                int itemsInserted = await _dp.Execute(query, Obj.orderItemsReqDTOs, Ecom_db);

                if (itemsInserted <= 0)
                {
                    await _dp.Execute(
                        $"DELETE FROM {Tbl.orders} WHERE order_id = @order_id",
                        new { order_id = Obj.order_id }, Ecom_db);

                    return new ResponseDTO(false, "Failed to insert order items.");
                }

                if (!string.IsNullOrWhiteSpace(base64Prescription))
                {
                    string savedPath = await SavePrescriptionImg(base64Prescription, Obj.order_id.Value);

                    if (!string.IsNullOrEmpty(savedPath))
                    {
                        query = $@"UPDATE {Tbl.orders} 
                    SET prescription_img = @prescription_img 
                    WHERE order_id = @order_id";

                        await _dp.Execute(query,
                            new { prescription_img = savedPath, order_id = Obj.order_id }, Ecom_db);
                    }
                }

                // ✅ STEP 2: Save the verified payment record synchronously.
                // This runs immediately after the order is confirmed in the DB,
                // ensuring tbl_payment_details is always populated for captured payments.

                //if (!string.IsNullOrWhiteSpace(Obj.transaction_id) && razorpayData != null)
                //{
                //    try
                //    {
                //        var paymentReqDTO = new PaymentReqDTO
                //        {
                //            order_id = Obj.order_id,
                //            patient_id = Obj.patient_id,
                //            payment_method = razorpayData.Method,
                //            payment_datetime = DateTime.Now,
                //            payment_status = "completed",
                //            transaction_id = Obj.transaction_id,
                //            amount = Obj.net_payable
                //        };
                //        await _paymentService.UpdatePayment(paymentReqDTO);
                //    }
                //    catch (Exception ex)
                //    {
                //        // Order is placed and payment is captured — log but don't fail the response.
                //        // The payment record can be reconciled manually from Razorpay dashboard.
                //        CommonFunctions.ILoging(Obj, $"[Payment Record Save Failed] order_id={Obj.order_id} | {ex}");
                //    }
                //}

                // ✅ STEP 3: Run non-critical side effects in background (notifications, coins, cart).
                // Payment verification is now handled synchronously above.
                _ = Task.Run(async () =>
                {
                    var tasks = new List<Task>();

                    if (!string.IsNullOrWhiteSpace(Obj.transaction_id))
                        tasks.Add(ProcessPaymentAsync(Obj));

                    // Payment is already verified & recorded — only background tasks here
                    if (Obj.used_hw_coins > 0)
                        tasks.Add(DeductCoinsAsync(Obj));

                    tasks.Add(ClearCartSafeAsync(Obj));

                    await Task.WhenAll(tasks);

                    await SendBranchNotificationsAsync(Obj);

                    await SendOrderMessageToPatient(Obj);

                    await SendOrderMessageToClinic(Obj);

                });


                #region
                //if (!string.IsNullOrWhiteSpace(Obj.transaction_id))
                //{
                //    try
                //    {
                //        //bool alreadyProcessed = await _paymentService.IsTransactionAlreadyProcessed(Obj.transaction_id);
                //        //if (alreadyProcessed)
                //        //{
                //        //    return new ResponseDTO(false, "Payment already processed for this transaction.");
                //        //}
                //        var data = await _paymentService.GetPaymentDetailsFromRazorpay(Obj.transaction_id);

                //        var paymentReqDTO = new PaymentReqDTO
                //        {
                //            order_id = Obj.order_id,
                //            patient_id = Obj.patient_id,
                //            payment_method = data?.Method,
                //            payment_datetime = DateTime.Now,
                //            payment_status = "completed",
                //            transaction_id = Obj.transaction_id,
                //            amount = Obj.net_payable
                //        };

                //        await _paymentService.UpdatePayment(paymentReqDTO);
                //    }
                //    catch (Exception ex)
                //    {
                //        CommonFunctions.ILoging(Obj, $"[Payment Failed] order_id={Obj.order_id} | {ex}");
                //    }
                //}
                //if (Obj.used_hw_coins > 0)
                //{
                //    try
                //    {
                //        var ccdObj = new Coins_Credit_DebitReqDTO
                //        {
                //            patient_id = Obj.patient_id,
                //            debited_coins = Obj.used_hw_coins
                //        };

                //        await _helperService.Coins_Credit_Debit(ccdObj);
                //    }
                //    catch (Exception ex)
                //    {
                //        CommonFunctions.ILoging(Obj, $"[Coins Debit Failed] order_id={Obj.order_id} | {ex}");
                //    }
                //}

                //try
                //{
                //    await ClearCartList(Obj.patient_id);
                //}
                //catch (Exception ex)
                //{
                //    CommonFunctions.ILoging(Obj, $"[ClearCart Failed] order_id={Obj.order_id} | {ex}");
                //}

                //try
                //{

                //    query = OrderDetailsMessage.orders_select();
                //    var orderDetails = (await _dp.SelectQuery<OrderDetailsMessage>(query
                //        , Obj, Ecom_db)).FirstOrDefault();

                //    if (orderDetails != null)
                //    {
                //        //var msgObj = new ChcPlaceOrderReqDTO
                //        //{
                //        //    phone_no = orderDetails.phone_no,
                //        //    patient_name = orderDetails.patient_name,
                //        //    order_id = orderDetails.order_id.ToString()
                //        //};
                //        //await _iqberrychatService.Chc_Place_Order(msgObj);

                //        if (orderDetails.clinic_id > 0)
                //        {
                //            string employeeSql = $@"SELECT CAST(gu_id AS VARCHAR(50)) 
                //            FROM tbl_employee_master 
                //            WHERE clinic_id = @clinic_id AND is_active = 1";

                //            var branchEmployees = await _dp.SelectQuery<string>(employeeSql,
                //                                    new { clinic_id = orderDetails.clinic_id }, Ecom_db);

                //            var notifyTasks = branchEmployees.Select(async empGuidStr =>
                //            {
                //                string userId = empGuidStr.ToLower();
                //                var tokenData = await _deviceTokenService.GetTokensForUser(userId, "dashboardWeb");
                //                if (tokenData != null && !string.IsNullOrEmpty(tokenData.token))
                //                {
                //                    var dashboardNotify = new DeviceNotificationRequest
                //                    {
                //                        Title = "🔔 New Branch Order Received!",
                //                        Body = $"New order #{Obj.order_id} has been assigned to your clinic.",
                //                        appName = "dashboardWeb",
                //                        DeviceToken = tokenData.token,
                //                        UserId = userId,
                //                        Data = new Dictionary<string, string> {
                //                            { "order_id", Obj.order_id.ToString() },
                //                            { "type", "new_order" }
                //                        }
                //                    };
                //                    await _firebaseService.SendToDevice(dashboardNotify);
                //                }
                //                else
                //                {
                //                    CommonFunctions.ILoging(Obj, $"[Notification Skipped] No Token for User: {userId}");
                //                }
                //            });
                //            await Task.WhenAll(notifyTasks);
                //        }
                //    }
                //}
                //catch (Exception ex)
                //{
                //    CommonFunctions.ILoging(Obj, $"[PushNotification Failed] order_id={Obj.order_id} | {ex}");
                //}
                #endregion

                return new ResponseDTO(true, "Order Placed Successfully");
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(Obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }

            return new ResponseDTO(false, ErrorMessage);
        }
        private async Task SendOrderMessageToClinic(OrderReqDTO obj)
        {
            try
            {
                if (obj.order_id == null)
                {
                    CommonFunctions.ILoging(obj, $"[SendOrderMessageToClinic] obj is null");
                    return;
                }
                if (obj.order_id != null && obj.order_id >= 0)
                {

                    string query = OrderDetailsMessage.orders_select();
                    var data = (await _dp.SelectQuery<OrderDetailsMessage>(query, new { order_id = obj.order_id }, Ecom_db)).FirstOrDefault();
                    if (data == null || string.IsNullOrWhiteSpace(data.wp_number)) return;
                    var msgObj = new ChcPlaceOrderPatientReqDTO
                    {
                        wp_number = data.wp_number,
                        order_date = data.order_datetime,
                        order_id = data.order_id,
                        patient_name = data.patient_name,
                        phone_no = data.phone_no
                    };

                    await _iqberrychatService.Chc_Place_Order_To_Clinic(msgObj);

                    if (CommonFunctions.DataOnLive() == true)
                    {
                        var msgObj1 = new ChcPlaceOrderPatientReqDTO
                        {
                            wp_number = "8810295169",
                            order_date = data.order_datetime,
                            order_id = data.order_id,
                            patient_name = data.patient_name,
                            phone_no = data.phone_no
                        };

                        await _iqberrychatService.Chc_Place_Order_To_Clinic(msgObj1);
                    }
                    else
                    {
                        var msgObj2 = new ChcPlaceOrderPatientReqDTO
                        {
                            wp_number = "6385234932",
                            order_date = data.order_datetime,
                            order_id = data.order_id,
                            patient_name = data.patient_name,
                            phone_no = data.phone_no
                        };

                        await _iqberrychatService.Chc_Place_Order_To_Clinic(msgObj2);
                    }

                }
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, $"[ThankYou Message to Clinic Failed] order_id={obj.order_id} | {ex}");
            }
        }

        private async Task SendOrderMessageToPatient(OrderReqDTO obj)
        {
            try
            {
                if (obj.order_id == null)
                {
                    CommonFunctions.ILoging(obj, $"[SendOrderMessageToPatient] obj is null");
                    return;
                }
                if (obj.order_id != null && obj.order_id >= 0)
                {
                    string query = OrderDetailsMessage.orders_select();

                    var orderDetails = (await _dp.SelectQuery<OrderDetailsMessage>(query, obj, Ecom_db)).FirstOrDefault();

                    if (orderDetails == null) return;

                    if (orderDetails != null)
                    {
                        var msgObj = new ChcPlaceOrderPatientReqDTO
                        {
                            phone_no = orderDetails.phone_no,
                            patient_name = orderDetails.patient_name,
                            order_id = orderDetails.order_id,
                        };
                        await _iqberrychatService.Chc_Place_Order_To_Patient(msgObj);
                    }
                }
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, $"[ThankYou Message Failed] order_id={obj.order_id} | {ex}");
            }
        }
        private async Task ProcessPaymentAsync(OrderReqDTO Obj)
        {
            try
            {
                if (!CommonFunctions.DataOnLive())
                {
                    throw new Exception("Payment verification is not allowed in Local environment.");
                }

                var data = await _paymentService.GetPaymentDetailsFromRazorpay(Obj.transaction_id);

                if (data == null)
                    throw new Exception("Payment details not found.");

                if (!string.Equals(data.Status, "captured", StringComparison.OrdinalIgnoreCase))
                    throw new Exception($"Payment is not completed. Current Status : {data.Status}");


                var paymentReqDTO = new PaymentReqDTO
                {
                    order_id = Obj.order_id,
                    patient_id = Obj.patient_id,
                    payment_method = data?.Method,
                    payment_datetime = DateTime.Now,
                    payment_status = "completed",
                    transaction_id = data.Id,
                    amount = Obj.net_payable
                };

                await _paymentService.UpdatePayment(paymentReqDTO);
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(Obj, $"[Payment Failed] order_id={Obj.order_id} | {ex}");
            }
        }
        private async Task DeductCoinsAsync(OrderReqDTO Obj)
        {
            try
            {
                var ccdObj = new Coins_Credit_DebitReqDTO
                {
                    patient_id = Obj.patient_id,
                    debited_coins = Obj.used_hw_coins
                };

                await _helperService.Coins_Credit_Debit(ccdObj);
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(Obj, $"[Coins Debit Failed] order_id={Obj.order_id} | {ex}");
            }
        }

        private async Task ClearCartSafeAsync(OrderReqDTO Obj)
        {
            try
            {
                await ClearCartList(Obj.patient_id);
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(Obj, $"[ClearCart Failed] order_id={Obj.order_id} | {ex}");
            }
        }
        private async Task SendBranchNotificationsAsync(OrderReqDTO Obj)
        {
            try
            {
                string query = OrderDetailsMessage.orders_select();
                var orderDetails = (await _dp.SelectQuery<OrderDetailsMessage>(query, Obj, Ecom_db))
                                    .FirstOrDefault();

                if (orderDetails == null || orderDetails.clinic_id <= 0)
                    return;

                string employeeSql = $@"SELECT CAST(gu_id AS VARCHAR(50)) 
            FROM tbl_employee_master 
            WHERE clinic_id = @clinic_id AND is_active = 1";

                var branchEmployees = await _dp.SelectQuery<string>(employeeSql,
                                        new { clinic_id = orderDetails.clinic_id }, Ecom_db);

                var notifyTasks = branchEmployees.Select(async empGuidStr =>
                {
                    try
                    {
                        string userId = empGuidStr.ToLower();
                        var tokenData = await _deviceTokenService.GetTokensForUser(userId, "dashboardWeb");

                        if (tokenData != null && !string.IsNullOrEmpty(tokenData.token))
                        {
                            var dashboardNotify = new DeviceNotificationRequest
                            {
                                Title = "🔔 New Branch Order Received!",
                                Body = $"New order #{Obj.order_id} has been assigned to your clinic.",
                                appName = "dashboardWeb",
                                DeviceToken = tokenData.token,
                                UserId = userId,
                                Data = new Dictionary<string, string>
                        {
                            { "order_id", Obj.order_id.ToString() },
                            { "type",     "new_order"             }
                        }
                            };
                            await _firebaseService.SendToDevice(dashboardNotify);
                        }
                        else
                        {
                            CommonFunctions.ILoging(Obj, $"[Notification Skipped] No Token for User: {userId}");
                        }
                    }
                    catch (Exception ex)
                    {
                        CommonFunctions.ILoging(Obj, $"[Notification Error] User={empGuidStr} | {ex.Message}");
                    }
                });

                await Task.WhenAll(notifyTasks);
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(Obj, $"[PushNotification Failed] order_id={Obj.order_id} | {ex}");
            }
        }

        private async Task<string> SavePrescriptionImg(string base64String, long orderId)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(base64String))
                    return null;

                string mimeType = "image/jpeg";
                string fileExtension = ".jpg";

                var match = Regex.Match(base64String, @"^data:([\w\/\+]+);base64,");
                if (match.Success)
                {
                    mimeType = match.Groups[1].Value;
                    base64String = base64String.Substring(match.Value.Length);
                }

                var mimeToExtensionMap = new Dictionary<string, string>
                 {
                     { "image/png",       ".png"  },
                     { "image/jpeg",      ".jpg"  },
                     { "image/jpg",       ".jpg"  },
                     { "image/gif",       ".gif"  },
                     { "image/webp",      ".webp" },
                     { "image/svg+xml",   ".svg"  },
                     { "application/pdf", ".pdf"  }
                 };

                if (mimeToExtensionMap.TryGetValue(mimeType, out string ext))
                    fileExtension = ext;

                byte[] fileBytes;
                try
                {
                    fileBytes = Convert.FromBase64String(base64String);
                }
                catch (FormatException ex)
                {
                    Console.WriteLine($"❌ Invalid Base64 for Order {orderId}: {ex.Message}");
                    return null;
                }


                string folderPath = CommonFunctions.FolderPath("file\\Order_Prescription");

                if (!Directory.Exists(folderPath))
                    Directory.CreateDirectory(folderPath);

                string fileName = $"prescription_{orderId}_{DateTime.Now:yyyyMMddHHmmss}{fileExtension}";
                string filePath = Path.Combine(folderPath, fileName);

                CommonFunctions.DeleteImage(filePath);

                await System.IO.File.WriteAllBytesAsync(filePath, fileBytes);

                return $"Resources/file/Order_Prescription/{fileName}";
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(null, ex.ToString());
                return null;
            }
        }
        public async Task<ResponseDTO> OrderDetails(OrderDetailsReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                query = OrderDetailsReqDTO.orders_select(obj);
                var (totalCount, data) = await _dp.SelectQueryWithCount<long, OrderDetailsResDTO>(query, obj, Ecom_db);
                var response = new
                {
                    totalCount = totalCount,
                    items = data
                };

                return new ResponseDTO(response);
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }



        public async Task<ResponseDTO> GetOrderDetails(long order_id)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                query = OrderDetailsReqDTO.orders_select();
                var data = (await _dp.SelectQuery<OrderDetailsResDTO2>(query, new { order_id = order_id }, Ecom_db)).FirstOrDefault();
                if (data != null)
                {
                    query = OrderDetailsReqDTO.order_items_select();
                    data.orderItemDetails = (await _dp.SelectQuery<OrderItemDetails>(query, new { order_id = order_id }, Ecom_db)).ToList();
                }
                return new ResponseDTO(data);
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(order_id, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }
        public async Task<ResponseDTO> UpdateOrderDetails(UpdateOrderDetailsReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {

                var data = (await _dp.SelectQuery<OrderDetailsMessage>(OrderDetailsMessage.orders_select(), obj, Ecom_db)).FirstOrDefault();

                query = OrderDetailsReqDTO.orders_select();
                var past_data = (await _dp.SelectQuery<OrderDetailsResDTO2>(query, new { order_id = obj.order_id }, Ecom_db)).FirstOrDefault();

                if (past_data.order_status == "delivered" || past_data.order_status == "cancelled")
                {
                    return new ResponseDTO { Status = false, Message = $"Its Already {past_data.order_status}" };
                }

                if (obj.clinic_id == null || obj.clinic_id == 0) obj.clinic_id = null;
                DeviceNotificationRequest notify = new DeviceNotificationRequest();

                if (obj.delivery_id != null && obj.delivery_id != 0)
                {
                    query = UpdateOrderDetailsReqDTO.delivery_details_update();
                    await _dp.Execute(query, obj, Ecom_db);
                }
                else
                {
                    if (obj.emp_id != null && obj.emp_id != 0)
                    {
                        query = UpdateOrderDetailsReqDTO.delivery_details_insert();
                        await _dp.Execute(query, obj, Ecom_db);

                    }
                }



                obj.past_datetime = obj.past_datetime == null ? DateTime.Now : obj.past_datetime;
                if (obj.order_status == "confirmed")
                {
                    if (past_data.order_status == "shipped")
                    {
                        return new ResponseDTO { Status = false, Message = "Cannot update the status is already shipped" };
                    }
                    if (past_data.delivery_type == "Courier")
                    {
                        return new ResponseDTO { Status = false, Message = "Cannot update status" };
                    }

                    query = UpdateOrderDetailsReqDTO.orders_update_confirmation();
                    await _dp.Execute(query, obj, Ecom_db);

                    #region Sms and Whatsapp message To Patient 
                    ChcOrderConfirmationReqDTO cOC = new ChcOrderConfirmationReqDTO();
                    cOC.phone_no = data.phone_no;
                    cOC.patient_name = data.patient_name;
                    cOC.deliveryed_by = data.clinic_name + " " + data.clinic_location + " (" + data.emp_name + ")";
                    cOC.order_id = data.order_id.ToString();
                    await _iqberrychatService.Chc_Order_Confirmation(cOC);

                    #endregion

                    #region sms and message to delivery boy

                    DeliveryBoyOrderReqDTO dto = new DeliveryBoyOrderReqDTO
                    {
                        phone_no = data.emp_phone_no,
                        delivery_boy_name = data.emp_name,
                        patient_name = data.patient_name,
                        patient_number = data.phone_no,
                        house_no_and_name = data.house_no_and_name,
                        street_name = data.street_name,
                        area_name = data.area_name,
                        city = data.city,
                        postal_code = data.postal_code,
                        order_id = data.order_id,
                        clinic_location = data.clinic_location,

                    };

                    await _iqberrychatService.DeliveryBoy_Order_Assigned(dto);

                    #endregion

                    #region Push Notification

                    if (data.emp_gu_id != null)
                    {
                        notify.Title = "🚚 New Delivery Assignment";
                        notify.Body = $"🚚 Vanakkam! New delivery assignment: Order #{data.order_id} 📦. Check route details in your CHC Delivery App 📱🗺️";
                        notify.appName = AppName.deliveryApp;
                        notify.Data = new Dictionary<string, string>
                                                    {
                                                        { "Order Id", cOC.order_id },
                                                        { "Patient Name", data.patient_name },
                                                        { "Clinic Address",cOC.deliveryed_by },
                                                        { "Delivery Address", data.house_no_and_name + " " + data.street_name + " " + data.area_name + " " + data.city + " " + data.postal_code }
                                                    };
                        notify.DeviceToken = data.emp_gu_id.ToString();
                        await _firebaseService.SendToDevice(notify);
                    }

                    if (data.patient_gu_id != null)
                    {
                        notify.Title = "🎯 Order Confirmed - All Set!";
                        notify.Body = $"🎯 Vanakkam! Your order #{data.order_id} is confirmed and will be delivered by {data.emp_name} 🚛. Questions? Call us at 74-3003-3003 📞 – we're happy to help!";
                        notify.Data = new Dictionary<string, string>
                                                    {
                                                        { "Order Id", cOC.order_id },
                                                        { "Delivery Boy Name", data.emp_name },
                                                        { "Order Status", "Confirmed" },
                                                        { "Delivery By", cOC.deliveryed_by }
                                                    };
                        notify.appName = AppName.pharmacyApp;
                        notify.DeviceToken = data.patient_gu_id.ToString();
                        await _firebaseService.SendToDevice(notify);
                    }

                    #endregion

                }
                else if (obj.order_status == "shipped")
                {
                    if (obj.delivery_type != "Courier")
                    {
                        obj.courier_type = null;
                    }
                    query = UpdateOrderDetailsReqDTO.orders_update_shipped();
                    await _dp.Execute(query, obj, Ecom_db);

                    #region Sms and Whatsapp message

                    ChcDispatchConfirmationReqDTO cDC = new ChcDispatchConfirmationReqDTO();
                    cDC.phone_no = data.phone_no;
                    cDC.patient_name = data.patient_name;
                    cDC.deliveryed_by = data.clinic_name + " " + data.clinic_location + " (" + data.emp_name + ")";
                    cDC.otp = data.otp.ToString();
                    cDC.order_id = data.order_id.ToString();
                    await _iqberrychatService.Chc_Dispatch_Confirmation(cDC);

                    #endregion

                    #region Push Notification

                    if (data.patient_gu_id != null)
                    {
                        notify.Title = "🚚 On The Way - Almost There!";
                        notify.Body = $"🚚 Vanakkam! Your order #{data.order_id} is on its way! 📦 Expected delivery is with in 30 Minutes. Your Delivery Authentication Code (DAC): {data.otp} 🔐. See you soon! 🎯";
                        notify.appName = AppName.pharmacyApp;
                        notify.Data = new Dictionary<string, string>
                                                    {
                                                        { "Order Id", cDC.order_id },
                                                        { "Delivery Boy Name", data.emp_name },
                                                        { "Order Status", "Shipped" },
                                                        { "Authentication Code (DAC)", data.otp.ToString() },
                                                        { "Delivery By", cDC.deliveryed_by }
                                                    };
                        notify.DeviceToken = data.patient_gu_id.ToString();
                        await _firebaseService.SendToDevice(notify);

                    }
                    #endregion

                }
                else if (obj.order_status == "delivered")
                {
                    query = UpdateOrderDetailsReqDTO.orders_update_delivered();
                    await _dp.Execute(query, obj, Ecom_db);

                    #region Sms and Whatsapp message

                    ChcDeliveryConfirmationReqDTO cDC = new ChcDeliveryConfirmationReqDTO();

                    //cDC.phone_no = data.phone_no;
                    //cDC.patient_name = data.patient_name;
                    //cDC.order_id = data.order_id.ToString();
                    //cDC.delivery_address = data.house_no_and_name + " " + data.street_name + " " + data.area_name + " " + data.city + " " + data.postal_code;
                    //cDC.google_review_link = data.google_review_link;

                    //await _iqberrychatService.Chc_Delivery_Confirmation(cDC);

                    #endregion
                    Coins_Credit_DebitReqDTO ccdObj = new Coins_Credit_DebitReqDTO();
                    ccdObj.patient_id = data.patient_id;
                    if (data.saved_coins != null && data.saved_coins != 0)
                    {
                        ccdObj.credited_coins = data.saved_coins.Value;

                        await _helperService.Coins_Credit_Debit(ccdObj);

                    }
                    #region Push Notification

                    if (data.emp_gu_id != null && obj.delivery_type == "Home Delivery")
                    {
                        notify.Title = "🙏 Delivery Complete - Great Job!";
                        notify.Body = $"🙏 Vanakkam! Thanks for successfully delivering order #{data.order_id} 🙌. Your dedication powers CHC Pharmacy! ⭐🚀";
                        notify.appName = AppName.deliveryApp;
                        notify.Data = new Dictionary<string, string>
                                                    {
                                                        { "Order Id", cDC.order_id },
                                                        { "Patient Name", data.patient_name },
                                                        { "Order Status", "Delivered" },
                                                       { "Delivery Address", cDC.delivery_address }
                                                    };
                        notify.DeviceToken = data.emp_gu_id.ToString();
                        await _firebaseService.SendToDevice(notify);
                    }

                    if (data.patient_gu_id != null)
                    {
                        notify.Title = "🎉 Delivered Successfully!";
                        notify.Body = $"🎉 Vanakkam! Your order #{data.order_id} has been safely delivered at {cDC.delivery_address} 🏠. How did we do? Rate and review us here: {data.google_review_link} ⭐";
                        notify.appName = AppName.pharmacyApp;
                        notify.Data = new Dictionary<string, string>
                                                    {
                                                        { "Order Id", cDC.order_id },
                                                        { "Delivery Boy Name", data.emp_name },
                                                        { "Order Status", "Delivered" },
                                                       { "Delivery Address", cDC.delivery_address }
                                                    };
                        notify.DeviceToken = data.patient_gu_id.ToString();
                        await _firebaseService.SendToDevice(notify);
                    }

                    #endregion



                }
                else if (obj.order_status == "cancelled")
                {
                    query = UpdateOrderDetailsReqDTO.orders_update_cancelled();
                    await _dp.Execute(query, obj, Ecom_db);

                    #region Push Notification

                    if (data.patient_gu_id != null)
                    {
                        notify.Title = "❌ Order Cancelled - We're Here to Help";
                        notify.Body = $"❌ Vanakkam! Your order #{data.order_id} has been cancelled. Need help or want to reorder? Call us at 74-3003-3003 📞 – we're here for you! 🤝";
                        notify.appName = AppName.pharmacyApp;
                        notify.DeviceToken = data.patient_gu_id.ToString();
                        await _firebaseService.SendToDevice(notify);
                    }

                    #endregion                
                }
                else
                {
                    query = UpdateOrderDetailsReqDTO.orders_update_remarks();
                    await _dp.Execute(query, obj, Ecom_db);
                }

                return new ResponseDTO(true, ResponseMessage.Updated_Successfully);

            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }


        public async Task<ResponseDTO> GetCheckOutSummary(GetCheckOutSummaryReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;

            try
            {
                GetCheckOutSummaryResDTO resObj = new GetCheckOutSummaryResDTO();


                // Determine discount type
                var employee = await _helperService.GetEmployeeDetail(obj.phone_no);
                string discount_type = employee != null ? "CHC Staff" : "General";

                // Get cart items
                string cartQuery = GetCheckOutSummaryReqDTO.cart_select();
                resObj.cartCheckOutSummeries = (await _dp.SelectQuery<CartCheckOutSummery>(cartQuery, obj, Ecom_db)).ToList();

                resObj.total = resObj.cartCheckOutSummeries.Sum(x => x.total_Amount);
                var departmentTotal = resObj.cartCheckOutSummeries.GroupBy(x => x.DepartmentName)
                    .Select(g => new CartCheckOutSummery
                    {
                        DepartmentName = g.Key,
                        total_Amount = g.Sum(x => x.total_Amount)
                    }).ToList();


                if (departmentTotal.Any())
                {
                    foreach (var item in departmentTotal)
                    {
                        // Get applicable discount percentage
                        string discountQuery = GetCheckOutSummaryReqDTO.discount_mast_select();

                        var discountPercentage = (await _dp.SelectQuery<decimal>(
                            discountQuery,
                            new { amount = item.total_Amount, discount_type = discount_type, departmentName = item.DepartmentName }, Ecom_db)).FirstOrDefault();

                        resObj.discount_price += discountPercentage > 0 ? Math.Floor((item.total_Amount * discountPercentage) / 100) : 0;
                    }
                }

                // Delivery charges default
                resObj.delivery_charges = 0;

                query = Delivery_chargesResDTO.tbl_delivery_charges_select();
                var deliveryChargesList = (await _dp.SelectQuery<Delivery_chargesResDTO>(query, new { total_distance = obj.km_in_distance }, connectionString: Ecom_db)).FirstOrDefault();

                if (obj.phone_no != "9003595328")
                {
                    if (deliveryChargesList != null)
                    {
                        if (Convert.ToDouble(resObj.total) < deliveryChargesList.min_order_value)
                        {
                            resObj.info_Message = $@"Order Must be place above {deliveryChargesList.min_order_value}";
                        }
                        else if (Convert.ToDouble(resObj.total) >= deliveryChargesList.min_order_value && Convert.ToDouble(resObj.total) < deliveryChargesList.free_delivery_applicable_above)
                        {
                            resObj.delivery_charges = Convert.ToDecimal(deliveryChargesList.delivery_charge);
                            resObj.info_Message = $@"Place the order above {deliveryChargesList.free_delivery_applicable_above} get free delivery";
                        }
                        else
                        {
                            resObj.delivery_charges = 0;
                        }
                    }
                    else
                    {
                        resObj.info_Message = "Service currently unavailable in your location. Stay tuned — we're launching soon!";
                    }

                }

                //if (deliveryChargesList.Any())
                //{
                //    foreach(var item in deliveryChargesList)
                //    {
                //        if(obj.km_in_distance >= item.from_kms  && item.to_kms == 0)
                //        {
                //            resObj.info_Message = "Service currently unavailable in your location. Stay tuned — we're launching soon!";
                //        }
                //        else if(obj.km_in_distance >= item.from_kms && obj.km_in_distance < item.to_kms)
                //        {
                //            if(Convert.ToDouble(resObj.total) < item.min_order_value)
                //            {
                //                resObj.info_Message = $@"Order Must be place above {item.min_order_value} above";
                //            }
                //            else if(Convert.ToDouble(resObj.total) >= item.min_order_value && Convert.ToDouble(resObj.total) < item.free_delivery_applicable_above)
                //            {
                //                resObj.delivery_charges = Convert.ToDecimal(item.delivery_charge);
                //            }
                //            else
                //            {
                //                resObj.delivery_charges = 0;
                //            }
                //        }                        
                //    }
                //}

                // Apply CHC coins if used
                if (obj.is_used_chc_coins == true)
                {
                    query = GetCheckOutSummaryReqDTO.patients_select();
                    var currentCoins = (await _dp.SelectQuery<decimal?>(query, new { patient_id = obj.patient_id }, Ecom_db)).FirstOrDefault();

                    if (currentCoins > (resObj.total - resObj.discount_price + resObj.delivery_charges))
                    {
                        resObj.chc_coins = resObj.total - resObj.discount_price + resObj.delivery_charges;
                    }
                    else
                    {
                        resObj.chc_coins = currentCoins ?? 0;
                    }

                }

                // Calculate final totals
                resObj.sub_total = Math.Round(resObj.total + resObj.delivery_charges - resObj.chc_coins, 2);

                if (resObj.info_Message == null || resObj.info_Message.Contains("Place the order above"))
                {
                    resObj.grand_total = Math.Round(resObj.sub_total);
                }
                resObj.km_in_distance = obj.km_in_distance;

                return new ResponseDTO(resObj);
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
                return new ResponseDTO(false, ErrorMessage);
            }
        }


    }
}
