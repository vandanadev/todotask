namespace ToDo.Api.Models
{
    public class TodoTask
    {
        [GraphQLType(typeof(IdType))]
        public int Id { get; set; }
        public string Title { get; set; } = default!;
        public string? Description { get; set; }
        public string Status { get; set; } = "Pending"; // Pending | Completed
    }
}
