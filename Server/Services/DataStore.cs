using Server.Models;

namespace Server.Services;

public static class DataStore
{
    public static Dictionary<string, string> Users = new();
    public static List<TaskDto> Tasks = new();
}
