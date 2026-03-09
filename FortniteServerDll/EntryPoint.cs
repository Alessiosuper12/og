using System.Runtime.InteropServices;

namespace FortniteServerDll;

public class EntryPoint
{
    [UnmanagedCallersOnly(EntryPoint = "Init")]
    public static void Init()
    {
        // Initialization code for Fortnite Server DLL
        System.Console.WriteLine("Fortnite Server DLL initialized.");
    }
}
