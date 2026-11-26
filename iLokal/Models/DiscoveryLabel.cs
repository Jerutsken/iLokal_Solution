using System.ComponentModel.DataAnnotations;

namespace iLokal.Models;

// Hidden Local: Newly Listed, Low Exposure, Rising, Hidden Gem
public class DiscoveryLabel
{
    [Key]
    public int LabelID { get; set; }

    [Required(ErrorMessage = "Label name is required")]
    [StringLength(50)]
    [Display(Name = "Label")]
    public string LabelName { get; set; } = string.Empty;

    [StringLength(255)]
    public string? Description { get; set; }

    public ICollection<ProductDiscoveryLabel> ProductDiscoveryLabels { get; set; } = new List<ProductDiscoveryLabel>();
}
