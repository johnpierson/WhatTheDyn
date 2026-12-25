namespace WhatTheDynamo.Classes
{
    internal static class PackagePaths
    {
        //skip the built in and the program data locations, so we land on a folder the user installs packages to
        internal static bool IsUserPackagePath(string packagePath)
        {
            return !packagePath.ToLower().Contains(@"builtinpackages") && !packagePath.ToLower().StartsWith("c:\\programdata\\");
        }
    }
}
