using chc_pharma_API.DTO.ReqDTO;
using chc_pharma_API.DTO.ResDTO;

namespace chc_pharma_API.IService.ILab_test
{
    public interface ILabTestService
    {
        Task<ResponseDTO> AddandUpdateLabTestMast(Lab_Test_Mast_ReqDTO obj);
        Task<ResponseDTO> UploadLabTestImg(Lab_Test_Mast_ReqDTO obj);
        Task<ResponseDTO> GetLabTestMastList(Lab_Test_Mast_ReqDTO obj);
        Task<ResponseDTO> GetLabTestList(Lab_Test_Mast_ReqDTO obj);
        Task<ResponseDTO> EditGetLabTestDetails(long lab_test_mast_id);

        Task<ResponseDTO> AddUpdateLabPackage(Lab_Package_Mast_ReqDTO obj);
        Task<ResponseDTO> UploadLabPackageImg(Lab_Package_Mast_ReqDTO obj);
        Task<ResponseDTO> GetLabPackageList(Lab_Package_Mast_ReqDTO obj);
        Task<ResponseDTO> Update_Priority_LabPackage_Mast(Update_Priority_LabPackage_Mast_ReqDTO obj);
        Task<ResponseDTO> EditGetLabPackageDetails(long lab_package_mast_id);
        Task<ResponseDTO> GetLabPackageSelectList(string lab_package_name);


        Task<ResponseDTO> BookingLabTest(Lab_Test_Booking_ReqDTO obj);
        Task<ResponseDTO> GetLabTestBookingList(Lab_Test_Booking_ReqDTO obj);
        Task<List<Lab_Test_Booking_ReqDTO>> GetLabTestBookingArray(Lab_Test_Booking_ReqDTO obj);

        Task<ResponseDTO> CancelLabTest(CancelLabTestReqDTO obj);
        Task<ResponseDTO> RescheduleLabTestByPatient(RescheduleLabTestReqDTO obj);

        Task<ResponseDTO> GetLabTestAvailableTimingList(GetLabTestAvailableTimingListReqDTO obj);

        Task<ResponseDTO> LabBookingDetails(LabBookingDetailsReqDTO obj);
        Task<ResponseDTO> GetLabBookingDetails(long lab_test_booking_id);
        Task<ResponseDTO> UpdateLabBookingDetails(UpdateLabBookingDetailsReqDTO obj);


    }
}
