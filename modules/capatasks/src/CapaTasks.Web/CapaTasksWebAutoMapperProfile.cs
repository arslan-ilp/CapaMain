using CapaTasks.Web.Pages.CapaTasks.CapaDefects;
using CapaTasks.CapaDefects;
using CapaTasks.Web.Pages.CapaTasks.DefectLists;
using CapaTasks.DefectLists;
using CapaTasks.Web.Pages.CapaTasks.Defects;
using Volo.Abp.AutoMapper;
using CapaTasks.Defects;
using AutoMapper;

namespace CapaTasks.Web;

public class CapaTasksWebAutoMapperProfile : Profile
{
    public CapaTasksWebAutoMapperProfile()
    {
        /* You can configure your AutoMapper mapping configuration here.
         * Alternatively, you can split your mapping configurations
         * into multiple profile classes for a better organization. */

        CreateMap<DefectDto, DefectUpdateViewModel>();
        CreateMap<DefectUpdateViewModel, DefectUpdateDto>();
        CreateMap<DefectCreateViewModel, DefectCreateDto>();

        CreateMap<DefectListDto, DefectListUpdateViewModel>();
        CreateMap<DefectListUpdateViewModel, DefectListUpdateDto>();
        CreateMap<DefectListCreateViewModel, DefectListCreateDto>();

        CreateMap<CapaDefectDto, CapaDefectUpdateViewModel>();
        CreateMap<CapaDefectUpdateViewModel, CapaDefectUpdateDto>();
        CreateMap<CapaDefectCreateViewModel, CapaDefectCreateDto>();
    }
}