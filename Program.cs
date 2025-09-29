using Floatly_ApiTester;

public class Program
{
    public static void Main(string[] args)
    {
        // Print welcome messages
        Console.WriteLine("Welcome to Floatly-ApiTester\n\nTESTING API\n");
        WorkFlow().Wait();
    }
    public static async Task WorkFlow()
    {
        if (!await API.GetServerInfo("Get Server Info")) return;
        if (!await API.DesktopLogin("Login")) return;
        if (!await API.DesktopAutoLogin("AutoLogin")) return;
        if (!await API.GetLibrary("Search Default Library","")) return;
        if (!await API.GetLibrary("Search Library","a")) return;
        if (!await API.GetArtist("Search Artist","3")) return;
        if (!await API.GetAlbum("Search Album","10")) return;
    }
}