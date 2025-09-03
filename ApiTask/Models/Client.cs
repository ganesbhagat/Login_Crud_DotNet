using System;
using System.Collections.Generic;

namespace ApiTask.Models;

public partial class Client
{
    public int ClientId { get; set; }

    public string Title { get; set; } = null!;

    public string FirstName { get; set; } = null!;

    public string LastName { get; set; } = null!;

    public string Gender { get; set; } = null!;

    public DateOnly? DateOfBirth { get; set; }

    public virtual ICollection<Address> Addresses { get; set; } = new List<Address>();
}
