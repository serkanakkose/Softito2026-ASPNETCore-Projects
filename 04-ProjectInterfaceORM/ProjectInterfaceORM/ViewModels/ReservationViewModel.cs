using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.Rendering;
using ProjectInterfaceORM.Models.User;

namespace ProjectInterfaceORM.ViewModels
{
    public class ReservationViewModel
    {
        public Reservation Reservation { get; set; } = new Reservation { ReservationDate = DateTime.Today };
        public IEnumerable<SelectListItem> Rooms { get; set; } = new List<SelectListItem>();
        public decimal RoomPrice { get; set; }
    }
}
