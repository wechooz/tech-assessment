using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace WeChooz.TechAssessment.Data.Entities
{
    public record Formateur
    {
        public int Id { get; set; }
        [Required]
        [StringLength(100)]
        public string Nom { get; set; } = null!;
        [Required]
        [StringLength(50)]
        public string Prenom { get; set; } = null!;
        public ICollection<Cours> Cours { get; set; } = new List<Cours>();
   }
}
