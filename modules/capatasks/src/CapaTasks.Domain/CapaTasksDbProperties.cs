namespace CapaTasks;

public static class CapaTasksDbProperties
{
    public static string DbTablePrefix { get; set; } = "CapaTasks";

    public static string? DbSchema { get; set; } = "CapaTasks";

    public const string ConnectionStringName = "Default";
}
