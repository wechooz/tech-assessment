namespace WeChooz.TechAssessment.Domain.Entities
{
    public class DomainEntity
    {
        public DomainEntity() { }

        public DomainEntity(int id)
        {
            this.Id = id;
        }

        public int Id { get; set; }
    }
}
