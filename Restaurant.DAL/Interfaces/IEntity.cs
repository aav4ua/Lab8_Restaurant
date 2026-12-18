namespace Restaurant.DAL.Interfaces
{
    /// <summary>
    /// Базовий інтерфейс сутності, що має унікальний ідентифікатор.
    /// </summary>
    public interface IEntity
    {
        /// <summary>
        /// Унікальний ідентифікатор сутності.
        /// </summary>
        int Id { get; set; }
    }
}
