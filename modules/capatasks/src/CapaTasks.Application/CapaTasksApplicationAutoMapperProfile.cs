using CapaTasks.CapaDefects;
using CapaTasks.DefectLists;
using System;
using CapaTasks.Shared;
using Volo.Abp.AutoMapper;
using CapaTasks.Defects;
using AutoMapper;

namespace CapaTasks;

public class CapaTasksApplicationAutoMapperProfile : Profile
{
    public CapaTasksApplicationAutoMapperProfile()
    {
        /* You can configure your AutoMapper mapping configuration here.
         * Alternatively, you can split your mapping configurations
         * into multiple profile classes for a better organization. */

        CreateMap<Defect, DefectDto>();
        CreateMap<Defect, DefectExcelDto>();

        CreateMap<DefectList, DefectListDto>();
        CreateMap<DefectList, DefectListExcelDto>();

        CreateMap<CapaDefect, CapaDefectDto>();
        CreateMap<CapaDefect, CapaDefectExcelDto>();
    }
}