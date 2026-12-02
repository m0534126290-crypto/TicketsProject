using AutoMapper;
using DTO;
using Entities;
using פרויקט;

namespace BL
{
    public class OrderBl
    {
        private readonly OrderService _dal = new OrderService();
        private readonly IMapper _mapper = MapperConfig.Mapper;

        // R - כל ההזמנות
        public List<OrderDto> GetAll()
        {
            List<Order> orders = _dal.GetAll();
            return _mapper.Map<List<OrderDto>>(orders);
        }

        // R - הזמנה אחת
        public OrderDto? GetById(int id)
        {
            Order? order = _dal.GetById(id);
            if (order == null) return null;
            return _mapper.Map<OrderDto>(order);
        }

        // C - הוספה (מחזיר null אם המקום כבר תפוס)
        public OrderDto? Add(OrderDto dto)
        {
            Order order = _mapper.Map<Order>(dto);
            Order? created = _dal.Add(order);
            if (created == null) return null;
            return _mapper.Map<OrderDto>(created);
        }

        // U - עדכון
        public bool Update(int id, OrderDto dto)
        {
            Order order = _mapper.Map<Order>(dto);
            return _dal.Update(id, order);
        }

        // D - מחיקה
        public bool Delete(int id)
        {
            return _dal.Delete(id);
        }
    }
}