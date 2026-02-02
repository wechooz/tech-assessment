using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace WeChooz.TechAssessment.Data.Entities
{
    public record Participant
    {
        public int Id { get; set; }
        [Required]
        [StringLength(100)]
        public string Nom { get; set; } = null!;
        [Required]
        [StringLength(50)]
        public string Prenom { get; set; } = null!;
        [Required]
        [EmailAddress]
        public string Email { get; set; } = null!;
        [StringLength(100)]
        public string Entreprise { get; set; } = null!;
        public List<Session> Sessions { get; set; } = [];
    }
}
