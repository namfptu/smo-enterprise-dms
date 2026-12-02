using AutoMapper;
using Common;
using DMS.CORE.Entities.MD;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DMS.BUSINESS.Dtos.MD
{
    public class StoreDto : BaseMdDto, IMapFrom, IDto
    {

        [Key]
        public string? Id { get; set; }
        [Required]
        public string Code { get; set; }
        [Required]

        public string Text { get; set; }
        [Required]

        public string OrgCode { get; set; }
        [Required]

        public string DischardPoint { get; set; }
        [Required]

        public string Email { get; set; }
        [Required]

        public string Phone { get; set; }
        public string Description { get; set; }


        public void Mapping(Profile profile)
        {
            profile.CreateMap<TblMdStore, StoreDto>().ReverseMap();
        }
    }
}
