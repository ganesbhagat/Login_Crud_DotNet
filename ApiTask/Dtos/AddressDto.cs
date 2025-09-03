using System.ComponentModel.DataAnnotations;

namespace ApiTask.Dtos
{
    public class AddressDto
    {
        [MaxLength(200)]
        public string? AddressLine1 { get; set; }

        [MaxLength(100)]
        public string? Town { get; set; }

        [MaxLength(100)]
        public string? City { get; set; }

        [RegularExpression(@"^\d{4,6}$", ErrorMessage = "Invalid Pin Code.")]
        public string? PinCode { get; set; }
    }
}

