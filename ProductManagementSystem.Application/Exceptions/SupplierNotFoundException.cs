namespace ProductManagementSystem.Application.Exceptions
{
    public class SupplierNotFoundException : Exception
    {
        public SupplierNotFoundException(int id) : base($"Supplier with ID {id} was not found.")
        {
            Id = id;
        }

        public int Id { get; }
    }
} 