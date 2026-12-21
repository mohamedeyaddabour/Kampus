namespace Kampus
{
    // Every stored record has an Id. The database team can map this to a primary key.
    public interface IEntity
    {
        int Id { get; set; }
    }
}
