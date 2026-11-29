using Entities;
using פרויקט;

namespace BL
{
    public class OrderBl
    {
        // BL פונה ל-DAL
        private readonly OrderService _dal = new OrderService();

        // R - כל ההזמנות
        public List<Order> GetAll()
        {
            return _dal.GetAll();
        }

        // R - הזמנה אחת לפי מזהה
        public Order? GetById(int id)
        {
            return _dal.GetById(id);
        }

        // C - הוספה (מחזיר null אם המקום כבר תפוס)
        public Order? Add(Order order)
        {
            return _dal.Add(order);
        }

        // U - עדכון
        public bool Update(int id, Order order)
        {
            return _dal.Update(id, order);
        }

        // D - מחיקה
        public bool Delete(int id)
        {
            return _dal.Delete(id);
        }
    }
}