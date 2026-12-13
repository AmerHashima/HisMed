using HIS.Clinical.Contracts.Icd110;
using HIS.Clinical.Domain;
using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIS.Clinical.Application.Mappings
{
    public class EmrProfile:Profile
    {
        public EmrProfile()
        {
            CreateMap<CreateEmr_icd110Dto, emr_icd110>();
            CreateMap<emr_icd110, EmrResponseDto>();
            CreateMap<UpdateEmrIcd110Dto, emr_icd110>()
                .ForMember(dest => dest.Oid,opt => opt.Ignore());
        }
    }
}
