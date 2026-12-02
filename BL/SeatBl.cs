using AutoMapper;
using DTO;
using Entities;
using פרויקט;

namespace BL
{
    public class SeatBl
    {
        private readonly SeatService _dal = new SeatService();
        private readonly IMapper _mapper = MapperConfig.Mapper;

        // R - כל המקומות
        public List<SeatDto> GetAll()
        {
            List<Seat> seats = _dal.GetAll();
            return _mapper.Map<List<SeatDto>>(seats);
        }

        // R - מקום אחד
        public SeatDto? GetById(int id)
        {
            Seat? seat = _dal.GetById(id);
            if (seat == null) return null;
            return _mapper.Map<SeatDto>(seat);
        }

        // C - הוספה
        public SeatDto Add(SeatDto dto)
        {
            Seat seat = _mapper.Map<Seat>(dto);
            Seat created = _dal.Add(seat);
            return _mapper.Map<SeatDto>(created);
        }

        // U - עדכון
        public bool Update(int id, SeatDto dto)
        {
            Seat seat = _mapper.Map<Seat>(dto);
            return _dal.Update(id, seat);
        }

        // D - מחיקה
        public bool Delete(int id)
        {
            return _dal.Delete(id);
        }
    }
}