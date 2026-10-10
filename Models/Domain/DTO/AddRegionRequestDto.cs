using System.ComponentModel.DataAnnotations;

namespace NZWalksS.API.Models.Domain.DTO
{
    public class AddRegionRequestDto
    {
        [Required]
        [MinLength(3, ErrorMessage ="Code Has to Be minimum of 3 char")]
        [MaxLength(3, ErrorMessage ="Code Has to Be Max of 3 char")]
        public string Code { get; set; }
        
        [Required]
        [MaxLength(100, ErrorMessage = "Name Has to Be Max of 100 char")]
        public string Name { get; set; }

        public string? RegionImgUrl { get; set; }
        
    }
}
