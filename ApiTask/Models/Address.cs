using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace ApiTask.Models;

public partial class Address
{
    public int AddressId { get; set; }

    public int ClientId { get; set; }

    public string? AddressLine1 { get; set; }

    public string? Town { get; set; }

    public string? City { get; set; }

    public string? PinCode { get; set; }

    [JsonIgnore]
    public virtual Client Client { get; set; } = null!;
}
