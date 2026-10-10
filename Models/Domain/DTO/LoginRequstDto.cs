using System.ComponentModel.DataAnnotations;

namespace NZWalksS.API.Models.Domain.DTO
{
    public class LoginRequstDto
    {
        [Required]
        [DataType(DataType.EmailAddress)]
        public string UserName { get; set; }

        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; }
    }
}
