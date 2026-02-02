using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using WeChooz.TechAssessment.Data.Enums;

namespace WeChooz.TechAssessment.Data.Entities
{
    public record Cours
    {
        public int Id { get; set; }
        [StringLength(100)]
        public string Nom { get; set; } = null!;
        [StringLength(250)]
        public string Chapo { get; set; } = null!;
        [StringLength(2500)]
        public string? Description { get; set; }
        public float Duree { get; set; }
        [StringLength(25)]
        public string Cible { get; set; } = null!;
        public int Capacite { get; set; }
        public int FormateurId { get; set; }                // Required foreign key
        public Formateur Formateur { get; set; } = null!;   // Required reference navigation
    }
}
