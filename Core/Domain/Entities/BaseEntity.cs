namespace Domain.Entities
{
    public class BaseEntity<TKey>//Generic class Specifiy PK type
    {
        public TKey Id { get; set; }//Id:Guid , int
    }
}
