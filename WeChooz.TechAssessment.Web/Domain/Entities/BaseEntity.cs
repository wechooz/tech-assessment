using System.ComponentModel.DataAnnotations;

namespace WeChooz.TechAssessment.Web.Domain.Entities;

public abstract class BaseEntity
{
    [Key]
    public int Id { get; set; }
}
