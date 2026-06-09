using AutoMapper;
using Scaffold.Core.BaseData;
using Scaffold.Core.Orders;
using Scaffold.Core.Orders.Dbo;
using Scaffold.Core.Orders.Dtos;

namespace Scaffold.Core
{
    /// <summary>
    /// AutoMapper 映射配置
    /// 只映射 Entity → DTO 方向，DTO → Entity 在 AppService 中手动赋值
    /// </summary>
    public class ScaffoldApplicationAutoMapperProfile : Profile
    {
        public ScaffoldApplicationAutoMapperProfile()
        {
            // 数据字典
            CreateMap<DataDictionary, DictionaryDto>();
            CreateMap<DataDictionaryDetail, DictionaryDetailDto>();

            // 订单
            CreateMap<Order, OrderDto>();
            CreateMap<OrderDbo, OrderDto>();
        }
    }
}
