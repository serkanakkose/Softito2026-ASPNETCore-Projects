using System;
using System.Collections.Generic;

namespace ProjectDdFirst.Models;

public partial class Car
{
    public int CarId { get; set; }

    public string Model { get; set; } = null!;

    public int? Year { get; set; }

    public decimal DailyPrice { get; set; }

    public int BrandId { get; set; }

    public int CategoryId { get; set; }

    public virtual Brand Brand { get; set; } = null!;

    public virtual CarCategory Category { get; set; } = null!;

    public virtual ICollection<Rental> Rentals { get; set; } = new List<Rental>();
}
