using System.ComponentModel.DataAnnotations;

namespace ApiTask.Dtos
{
    public class ClientDto
    {
        [Required(ErrorMessage = "Title is required.")]
        [RegularExpression(@"^(Mr|Mrs|Ms)$", ErrorMessage = "Title must be Mr, Mrs, or Ms.")]
        public string Title { get; set; } = null!;

        [Required(ErrorMessage = "First Name is required.")]
        public string FirstName { get; set; } = null!;

        [Required(ErrorMessage = "Last Name is required.")]
        public string LastName { get; set; } = null!;

        [Required(ErrorMessage = "Gender is required.")]
        [RegularExpression(@"^(Male|Female|Other)$", ErrorMessage = "Gender must be Male, Female, or Other.")]
        public string Gender { get; set; } = null!;

        public DateOnly? DateOfBirth { get; set; }

        public List<AddressDto>? Addresses { get; set; }
    }
}

