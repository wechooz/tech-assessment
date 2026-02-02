using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using WeChooz.TechAssessment.Data.Enums;

namespace WeChooz.TechAssessment.Data.Entities
{
    public record Session
    {
        public int Id { get; set; }

        public DateTime Date { get; set; } = default;

        [StringLength(10)]
        public string Delivrance{ get; set; } = null!;

        public List<Participant> Participants { get; set; } = new ();

        //Navigation Properties
        public int CoursId { get; set; }
        public Cours Cours { get; set; } = null!;
    }
}
