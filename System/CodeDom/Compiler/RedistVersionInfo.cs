using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.Win32;

namespace System.CodeDom.Compiler
{
	// Token: 0x02000682 RID: 1666
	internal static class RedistVersionInfo
	{
		// Token: 0x06003D62 RID: 15714 RVA: 0x000FB5A0 File Offset: 0x000F97A0
		public static string GetCompilerPath(IDictionary<string, string> provOptions, string compilerExecutable)
		{
			string text = Executor.GetRuntimeInstallDirectory();
			if (provOptions != null)
			{
				string result;
				bool flag = provOptions.TryGetValue("CompilerDirectoryPath", out result);
				string text2;
				bool flag2 = provOptions.TryGetValue("CompilerVersion", out text2);
				if (flag && flag2)
				{
					throw new InvalidOperationException(SR.GetString("Cannot_Specify_Both_Compiler_Path_And_Version", new object[]
					{
						"CompilerDirectoryPath",
						"CompilerVersion"
					}));
				}
				if (flag)
				{
					return result;
				}
				if (flag2 && !(text2 == "v4.0"))
				{
					if (!(text2 == "v3.5"))
					{
						if (!(text2 == "v2.0"))
						{
							text = null;
						}
						else
						{
							text = RedistVersionInfo.GetCompilerPathFromRegistry(text2);
						}
					}
					else
					{
						text = RedistVersionInfo.GetCompilerPathFromRegistry(text2);
					}
				}
			}
			if (text == null)
			{
				throw new InvalidOperationException(SR.GetString("CompilerNotFound", new object[]
				{
					compilerExecutable
				}));
			}
			return text;
		}

		// Token: 0x06003D63 RID: 15715 RVA: 0x000FB668 File Offset: 0x000F9868
		private static string GetCompilerPathFromRegistry(string versionVal)
		{
			string environmentVariable = Environment.GetEnvironmentVariable("COMPLUS_InstallRoot");
			string environmentVariable2 = Environment.GetEnvironmentVariable("COMPLUS_Version");
			string text;
			if (!string.IsNullOrEmpty(environmentVariable) && !string.IsNullOrEmpty(environmentVariable2))
			{
				text = Path.Combine(environmentVariable, environmentVariable2);
				if (Directory.Exists(text))
				{
					return text;
				}
			}
			string str = versionVal.Substring(1);
			string keyName = "HKEY_LOCAL_MACHINE\\SOFTWARE\\Microsoft\\MSBuild\\ToolsVersions\\" + str;
			text = (Registry.GetValue(keyName, "MSBuildToolsPath", null) as string);
			if (text != null && Directory.Exists(text))
			{
				return text;
			}
			return null;
		}

		// Token: 0x04002CA1 RID: 11425
		internal const string DirectoryPath = "CompilerDirectoryPath";

		// Token: 0x04002CA2 RID: 11426
		internal const string NameTag = "CompilerVersion";

		// Token: 0x04002CA3 RID: 11427
		internal const string DefaultVersion = "v4.0";

		// Token: 0x04002CA4 RID: 11428
		internal const string InPlaceVersion = "v4.0";

		// Token: 0x04002CA5 RID: 11429
		internal const string RedistVersion = "v3.5";

		// Token: 0x04002CA6 RID: 11430
		internal const string RedistVersion20 = "v2.0";

		// Token: 0x04002CA7 RID: 11431
		private const string MSBuildToolsPath = "MSBuildToolsPath";

		// Token: 0x04002CA8 RID: 11432
		private const string dotNetFrameworkRegistryPath = "HKEY_LOCAL_MACHINE\\SOFTWARE\\Microsoft\\MSBuild\\ToolsVersions\\";
	}
}
