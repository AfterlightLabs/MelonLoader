using MelonLoader.Bootstrap.RuntimeHandlers.Il2Cpp;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.InteropServices;

namespace MelonLoader.Bootstrap.Utils;

internal static class NativeFunc
{
    public static bool TryGetExport(nint hModule, string name, out nint export)
    {
        if (IL2CppSymbols.Map.TryGetValue(name, out var mapped))
            name = mapped;
        
        export = ModuleSymbolRedirect.GetSymbol(hModule, name);
        if (export == IntPtr.Zero)
            return false;
        return true;
    }

    public static T? GetExport<T>(nint hModule, string name) where T : Delegate
    {
        if (IL2CppSymbols.Map.TryGetValue(name, out var mapped))
            name = mapped;
        
        nint exportPtr = ModuleSymbolRedirect.GetSymbol(hModule, name);
        if (exportPtr == IntPtr.Zero)
            return null;
        return Marshal.GetDelegateForFunctionPointer<T>(exportPtr);
    }

    public static bool GetExport<T>(nint hModule, string name, [NotNullWhen(true)] out T? func) where T : Delegate
    {
        func = GetExport<T>(hModule, name);
        return func != null;
    }
}
