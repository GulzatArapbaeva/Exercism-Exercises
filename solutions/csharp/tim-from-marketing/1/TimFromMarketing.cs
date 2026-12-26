static class Badge
{
    public static string Print(int? id, string name, string? department)
    {
        string prefix = id == null ? "" : $"[{id}] - ";
        string dpt = department?.ToUpper() ?? "OWNER";
        return $"{prefix}{name} - {dpt}";
    }
}
