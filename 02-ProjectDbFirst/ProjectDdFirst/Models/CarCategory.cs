using System;
using System.Collections.Generic;

namespace ProjectDdFirst.Models;

public partial class CarCategory
{
    public int CategoryId { get; set; }

    public string CategoryName { get; set; } = null!;

    public virtual ICollection<Car> Cars { get; set; } = new List<Car>();
}
