using System;
using System.Globalization;
using WhatTheDynamo.Classes;
using Xunit;

namespace WhatTheDyn.Tests
{
    public class PackagePathsTests
    {
        // Dynamo 2.12+ always writes this token first in CustomPackageFolders.
        private const string BuiltInToken = "%BuiltInPackages%";
        private const string ProgramData = @"C:\ProgramData";
        private const string ProgramDataPath = @"C:\ProgramData\Dynamo\Dynamo Revit\2.19\packages";
        private const string UserPath = @"C:\Users\someone\AppData\Roaming\Dynamo\Dynamo Revit\2.19";

        [Theory]
        [InlineData("en-US")]
        [InlineData("tr-TR")]
        [InlineData("az-Latn-AZ")]
        public void Skips_builtin_and_programdata_folders_in_any_culture(string culture)
        {
            WithCulture(culture, () =>
            {
                Assert.False(PackagePaths.IsUserPackagePath(BuiltInToken, ProgramData));
                Assert.False(PackagePaths.IsUserPackagePath(ProgramDataPath, ProgramData));
                Assert.True(PackagePaths.IsUserPackagePath(UserPath, ProgramData));
            });
        }

        [Fact]
        public void Skips_blank_entries()
        {
            Assert.False(PackagePaths.IsUserPackagePath("", ProgramData));
            Assert.False(PackagePaths.IsUserPackagePath("  ", ProgramData));
        }

        [Fact]
        public void Skips_programdata_when_it_is_not_on_the_c_drive()
        {
            Assert.False(PackagePaths.IsUserPackagePath(@"D:\ProgramData\Dynamo\packages", @"D:\ProgramData"));
        }

        private static void WithCulture(string name, Action action)
        {
            var previous = CultureInfo.CurrentCulture;
            CultureInfo.CurrentCulture = new CultureInfo(name);
            try
            {
                action();
            }
            finally
            {
                CultureInfo.CurrentCulture = previous;
            }
        }
    }
}
