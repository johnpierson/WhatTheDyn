using System;

namespace WhatTheDynamo.Classes
{
    internal static class PackagePaths
    {
        //skip the built in and the program data locations, so we land on a folder the user installs packages to.
        //ordinal comparison: culture-aware ToLower() turns the "I" in "%BuiltInPackages%" into a dotless "ı" in Turkish/Azeri.
        internal static bool IsUserPackagePath(string packagePath)
        {
            return packagePath.IndexOf("builtinpackages", StringComparison.OrdinalIgnoreCase) < 0
                   && !packagePath.StartsWith(@"c:\programdata\", StringComparison.OrdinalIgnoreCase);
        }
    }
}
