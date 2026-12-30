using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace CampusLost.Models
{
    public class ObjetSignale
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Le nom de l'objet est obligatoire.")]
        [StringLength(60, MinimumLength = 3, ErrorMessage = "Le nom doit contenir entre 3 et 60 caractères.")]
        [DisplayName("Nom de l'objet")]
        public string NomObjet { get; set; } = string.Empty;

        [Required(ErrorMessage = "Veuillez sélectionner un type de déclaration.")]
        [DisplayName("Type de déclaration")]
        public string TypeDeclaration { get; set; } = "Perdu";

        [Required(ErrorMessage = "Veuillez sélectionner une catégorie.")]
        [DisplayName("Catégorie")]
        public string Categorie { get; set; } = "Autre";

        [Required(ErrorMessage = "Le lieu est obligatoire.")]
        [StringLength(80, ErrorMessage = "Le lieu ne doit pas dépasser 80 caractères.")]
        [DisplayName("Lieu sur le campus")]
        public string Lieu { get; set; } = string.Empty;

        [StringLength(250, ErrorMessage = "La description ne doit pas dépasser 250 caractères.")]
        [DisplayName("Description")]
        public string? Description { get; set; }

        [Required(ErrorMessage = "La date est obligatoire.")]
        [DataType(DataType.Date)]
        [DisplayName("Date de signalement")]
        public DateTime DateSignalement { get; set; } = DateTime.Today;

        [Required(ErrorMessage = "Le contact est obligatoire.")]
        [StringLength(80, ErrorMessage = "Le contact ne doit pas dépasser 80 caractères.")]
        [DisplayName("Contact (Email ou Téléphone)")]
        public string Contact { get; set; } = string.Empty;

        [Required]
        [DisplayName("Statut")]
        public string Statut { get; set; } = "En attente";
    }
}
