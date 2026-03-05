using chc_pharma_API.DTO.ReqDTO;
using chc_pharma_API.DTO.ResDTO;

namespace chc_pharma_API.IService.ILab_test
{
    public interface ILabTestService    
    {
        Task<ResponseDTO> AddandUpdateLabTestMast(Lab_Test_Mast_ReqDTO obj);
        Task<ResponseDTO> UploadLabTestImg(Lab_Test_Mast_ReqDTO obj);
        Task<ResponseDTO> GetLabTestMastList(Lab_Test_Mast_ReqDTO obj);
        Task<ResponseDTO> EditGetLabTestDetails(long lab_test_mast_id);

        Task<ResponseDTO> AddUpdateLabPackage(Lab_Package_Mast_ReqDTO obj);
        Task<ResponseDTO> UploadLabPackageImg(Lab_Package_Mast_ReqDTO obj);
        Task<ResponseDTO> GetLabPackageList(Lab_Package_Mast_ReqDTO obj);
        Task<ResponseDTO> EditGetLabPackageDetails(long lab_package_mast_id);

            
    }
}   
        