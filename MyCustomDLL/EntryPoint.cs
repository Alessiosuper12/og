using System;
using System.Runtime.InteropServices;

namespace MyCustomDLL
{
    public class EntryPoint
    {
        [UnmanagedCallersOnly(EntryPoint = "Main")]
        public static void Main()
        {
            Console.WriteLine("DLL Loaded successfully!");
        }
    }
}
