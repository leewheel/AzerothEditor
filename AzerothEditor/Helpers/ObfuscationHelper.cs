using System;
using System.Reflection;
using System.Runtime.InteropServices;

namespace AzerothEditor.Helpers
{
    internal static class ObfuscationHelper
    {
        private static readonly byte[] _key = { 0x4A, 0x7B, 0x2E, 0x9F, 0x1C, 0x8D, 0x3A, 0x5B };
        
        [Obfuscation(Exclude = false, Feature = "encryption")]
        public static string Decode(byte[] encoded)
        {
            var result = new char[encoded.Length];
            for (int i = 0; i < encoded.Length; i++)
            {
                result[i] = (char)(encoded[i] ^ _key[i % _key.Length]);
            }
            return new string(result);
        }
        
        [Obfuscation(Exclude = false)]
        public static void AntiDebug()
        {
            if (Environment.GetEnvironmentVariable("COR_ENABLE_PROFILING") != null ||
                Environment.GetEnvironmentVariable("COMPLUS_ProfAPI_ProfilerCompatibilitySetting") != null)
            {
                Environment.Exit(-1);
            }
        }
        
        [Obfuscation(Exclude = false)]
        public static bool IsDebuggerAttached()
        {
            return System.Diagnostics.Debugger.IsAttached || 
                   System.Diagnostics.Debugger.IsLogging();
        }
        
        [DllImport("kernel32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool IsDebuggerPresent();
        
        [Obfuscation(Exclude = false)]
        public static void Protect()
        {
            if (IsDebuggerPresent() || IsDebuggerAttached())
            {
                Environment.Exit(-1);
            }
            AntiDebug();
        }
    }
}
