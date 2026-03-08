using System;
using System.IO;

namespace UnrealPatcher
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Unreal Engine Executable Patcher Started (Educational/Template Version).");
            Console.WriteLine("Note: Le firme in byte esatte dipendono dall'eseguibile del gioco. Questo è un template.");

            if (args.Length < 1)
            {
                Console.WriteLine("Usage: UnrealPatcher <path_to_executable>");
                return;
            }

            string exePath = args[0];

            if (!File.Exists(exePath))
            {
                Console.WriteLine($"Error: File '{exePath}' not found.");
                return;
            }

            try
            {
                Console.WriteLine($"Reading {exePath}...");
                byte[] fileBytes = File.ReadAllBytes(exePath);

                // Esempio: Modificare un controllo anti-cheat o di firma SSL.
                // Le firme corrette (search pattern) per la versione 1.11 devono essere
                // ricavate facendo reverse engineering con strumenti come IDA Pro o Ghidra.
                // Il pattern usato qui è puramente dimostrativo.

                // Ricerca ipotetica di un salto condizionale JZ (0x74) per cambiarlo in JMP (0xEB)
                byte[] searchPattern = new byte[] { 0x74, 0x1A, 0x85, 0xC0, 0x74, 0x05 };
                byte[] replacePattern = new byte[] { 0xEB, 0x1A, 0x85, 0xC0, 0x74, 0x05 };

                int patchCount = PatchBytes(fileBytes, searchPattern, replacePattern);

                if (patchCount > 0)
                {
                    Console.WriteLine($"Successfully patched {patchCount} occurrence(s).");

                    // Backup del file originale per sicurezza
                    string backupPath = exePath + ".bak";
                    if (!File.Exists(backupPath))
                    {
                        File.Copy(exePath, backupPath);
                        Console.WriteLine($"Created backup at: {backupPath}");
                    }

                    // Scrive le modifiche nell'eseguibile
                    File.WriteAllBytes(exePath, fileBytes);
                    Console.WriteLine("File saved successfully.");
                }
                else
                {
                    Console.WriteLine("Pattern not found. No patches applied. Check your byte signatures.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred during patching: {ex.Message}");
            }
        }

        static int PatchBytes(byte[] fileBytes, byte[] searchPattern, byte[] replacePattern)
        {
            int patchCount = 0;
            if (searchPattern.Length != replacePattern.Length)
            {
                Console.WriteLine("Search and replace patterns must be of the same length.");
                return patchCount;
            }

            for (int i = 0; i < fileBytes.Length - searchPattern.Length; i++)
            {
                bool match = true;
                for (int j = 0; j < searchPattern.Length; j++)
                {
                    if (fileBytes[i + j] != searchPattern[j])
                    {
                        match = false;
                        break;
                    }
                }

                if (match)
                {
                    // Applica la modifica in memoria
                    for (int j = 0; j < replacePattern.Length; j++)
                    {
                        fileBytes[i + j] = replacePattern[j];
                    }
                    patchCount++;
                    i += searchPattern.Length - 1; // Salta in avanti per evitare doppie patch
                }
            }

            return patchCount;
        }
    }
}
