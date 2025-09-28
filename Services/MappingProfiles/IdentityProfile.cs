using AutoMapper;
using Domain.Models.IDentityModuLes;
using Shared.DataTransfareObjects.IDintityDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.MappingProfiles
{
    internal class IdentityProfile:Profile
    {
        public IdentityProfile()
        {
            CreateMap<Address ,AddressDto>().ReverseMap();
        }
    }
}
