using System;

namespace WhatTheDynamo.Classes
{
    internal static class PackagePaths
    {
        //ProgramData is not necessarily on C:, so ask Windows where it is
        internal static bool IsUserPackagePath(string packagePath)
        {
            return IsUserPackagePath(packagePath, Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData));
        }

        //skip the built in and the program data locations, so we land on a folder the user installs packages to.
        //ordinal comparison: culture-aware ToLower() turns the "I" in "%BuiltInPackages%" into a dotless "ı" in Turkish/Azeri.
        internal static bool IsUserPackagePath(string packagePath, string programDataPath)
        {
            if (string.IsNullOrWhiteSpace(packagePath)) return false;

            if (packagePath.IndexOf("builtinpackages", StringComparison.OrdinalIgnoreCase) >= 0) return false;

            return string.IsNullOrEmpty(programDataPath) ||
                   !packagePath.StartsWith(programDataPath, StringComparison.OrdinalIgnoreCase);
        }
    }
}
