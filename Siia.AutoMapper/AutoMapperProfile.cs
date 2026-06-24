using AutoMapper;
using Siia.DataCore;
using Siia.Model;
using System;
using System.Reflection.Emit;

namespace Siia.AutoMapper
{
    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            /* 此处写映射关系
                无特殊处理.ReverseMap()//相互映射
                特殊情况指定映射关系
             */          
        }
    }

}
