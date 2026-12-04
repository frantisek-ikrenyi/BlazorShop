using System.ComponentModel.DataAnnotations;

namespace Blazor.Shop.Admin.Components.Products
{
    public sealed class ProductTabForm
    {
        public string? Id { get; set; }

        public long? IdProduct { get; set; }

        public long? IdCategory { get; set; }

        [Required(ErrorMessage = "The internal name is required.")]
        [StringLength(
            200,
            ErrorMessage = "The name cannot exceed 200 characters.")]
        public string Name { get; set; } = string.Empty;

        [Range(0, int.MaxValue)]
        public int Position { get; set; }

        public List<ProductTabTranslationForm> Translations { get; set; } = [];
    }

    public sealed class ProductTabTranslationForm
    {
        public Guid ClientId { get; } = Guid.NewGuid();

        public string? Id { get; set; }

        public long? LangId { get; set; }

        public string Title { get; set; } = string.Empty;

        public string Text { get; set; } = string.Empty;

        public bool Expanded { get; set; }
    }
}
