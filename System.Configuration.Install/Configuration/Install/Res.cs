using System;
using System.Globalization;
using System.Resources;
using System.Threading;

namespace System.Configuration.Install
{
	// Token: 0x0200001A RID: 26
	internal sealed class Res
	{
		// Token: 0x0600009D RID: 157 RVA: 0x00005186 File Offset: 0x00003386
		internal Res()
		{
			this.resources = new ResourceManager("System.Configuration.Install", base.GetType().Assembly);
		}

		// Token: 0x0600009E RID: 158 RVA: 0x000051AC File Offset: 0x000033AC
		private static Res GetLoader()
		{
			if (Res.loader == null)
			{
				Res value = new Res();
				Interlocked.CompareExchange<Res>(ref Res.loader, value, null);
			}
			return Res.loader;
		}

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x0600009F RID: 159 RVA: 0x000051D8 File Offset: 0x000033D8
		private static CultureInfo Culture
		{
			get
			{
				return null;
			}
		}

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x060000A0 RID: 160 RVA: 0x000051DB File Offset: 0x000033DB
		public static ResourceManager Resources
		{
			get
			{
				return Res.GetLoader().resources;
			}
		}

		// Token: 0x060000A1 RID: 161 RVA: 0x000051E8 File Offset: 0x000033E8
		public static string GetString(string name, params object[] args)
		{
			Res res = Res.GetLoader();
			if (res == null)
			{
				return null;
			}
			string @string = res.resources.GetString(name, Res.Culture);
			if (args != null && args.Length != 0)
			{
				for (int i = 0; i < args.Length; i++)
				{
					string text = args[i] as string;
					if (text != null && text.Length > 1024)
					{
						args[i] = text.Substring(0, 1021) + "...";
					}
				}
				return string.Format(CultureInfo.CurrentCulture, @string, args);
			}
			return @string;
		}

		// Token: 0x060000A2 RID: 162 RVA: 0x00005268 File Offset: 0x00003468
		public static string GetString(string name)
		{
			Res res = Res.GetLoader();
			if (res == null)
			{
				return null;
			}
			return res.resources.GetString(name, Res.Culture);
		}

		// Token: 0x060000A3 RID: 163 RVA: 0x00005291 File Offset: 0x00003491
		public static string GetString(string name, out bool usedFallback)
		{
			usedFallback = false;
			return Res.GetString(name);
		}

		// Token: 0x060000A4 RID: 164 RVA: 0x0000529C File Offset: 0x0000349C
		public static object GetObject(string name)
		{
			Res res = Res.GetLoader();
			if (res == null)
			{
				return null;
			}
			return res.resources.GetObject(name, Res.Culture);
		}

		// Token: 0x040000C9 RID: 201
		internal const string InstallAbort = "InstallAbort";

		// Token: 0x040000CA RID: 202
		internal const string InstallException = "InstallException";

		// Token: 0x040000CB RID: 203
		internal const string InstallLogContent = "InstallLogContent";

		// Token: 0x040000CC RID: 204
		internal const string InstallFileLocation = "InstallFileLocation";

		// Token: 0x040000CD RID: 205
		internal const string InstallLogParameters = "InstallLogParameters";

		// Token: 0x040000CE RID: 206
		internal const string InstallLogNone = "InstallLogNone";

		// Token: 0x040000CF RID: 207
		internal const string InstallNoPublicInstallers = "InstallNoPublicInstallers";

		// Token: 0x040000D0 RID: 208
		internal const string InstallFileNotFound = "InstallFileNotFound";

		// Token: 0x040000D1 RID: 209
		internal const string InstallNoInstallerTypes = "InstallNoInstallerTypes";

		// Token: 0x040000D2 RID: 210
		internal const string InstallCannotCreateInstance = "InstallCannotCreateInstance";

		// Token: 0x040000D3 RID: 211
		internal const string InstallBadParent = "InstallBadParent";

		// Token: 0x040000D4 RID: 212
		internal const string InstallRecursiveParent = "InstallRecursiveParent";

		// Token: 0x040000D5 RID: 213
		internal const string InstallNullParameter = "InstallNullParameter";

		// Token: 0x040000D6 RID: 214
		internal const string InstallDictionaryMissingValues = "InstallDictionaryMissingValues";

		// Token: 0x040000D7 RID: 215
		internal const string InstallDictionaryCorrupted = "InstallDictionaryCorrupted";

		// Token: 0x040000D8 RID: 216
		internal const string InstallCommitException = "InstallCommitException";

		// Token: 0x040000D9 RID: 217
		internal const string InstallRollbackException = "InstallRollbackException";

		// Token: 0x040000DA RID: 218
		internal const string InstallUninstallException = "InstallUninstallException";

		// Token: 0x040000DB RID: 219
		internal const string InstallEventException = "InstallEventException";

		// Token: 0x040000DC RID: 220
		internal const string InstallInstallerNotFound = "InstallInstallerNotFound";

		// Token: 0x040000DD RID: 221
		internal const string InstallSeverityError = "InstallSeverityError";

		// Token: 0x040000DE RID: 222
		internal const string InstallSeverityWarning = "InstallSeverityWarning";

		// Token: 0x040000DF RID: 223
		internal const string InstallLogInner = "InstallLogInner";

		// Token: 0x040000E0 RID: 224
		internal const string InstallLogError = "InstallLogError";

		// Token: 0x040000E1 RID: 225
		internal const string InstallLogCommitException = "InstallLogCommitException";

		// Token: 0x040000E2 RID: 226
		internal const string InstallLogRollbackException = "InstallLogRollbackException";

		// Token: 0x040000E3 RID: 227
		internal const string InstallLogUninstallException = "InstallLogUninstallException";

		// Token: 0x040000E4 RID: 228
		internal const string InstallRollback = "InstallRollback";

		// Token: 0x040000E5 RID: 229
		internal const string InstallAssemblyHelp = "InstallAssemblyHelp";

		// Token: 0x040000E6 RID: 230
		internal const string InstallActivityRollingBack = "InstallActivityRollingBack";

		// Token: 0x040000E7 RID: 231
		internal const string InstallActivityUninstalling = "InstallActivityUninstalling";

		// Token: 0x040000E8 RID: 232
		internal const string InstallActivityCommitting = "InstallActivityCommitting";

		// Token: 0x040000E9 RID: 233
		internal const string InstallActivityInstalling = "InstallActivityInstalling";

		// Token: 0x040000EA RID: 234
		internal const string InstallInfoTransacted = "InstallInfoTransacted";

		// Token: 0x040000EB RID: 235
		internal const string InstallInfoBeginInstall = "InstallInfoBeginInstall";

		// Token: 0x040000EC RID: 236
		internal const string InstallInfoException = "InstallInfoException";

		// Token: 0x040000ED RID: 237
		internal const string InstallInfoBeginRollback = "InstallInfoBeginRollback";

		// Token: 0x040000EE RID: 238
		internal const string InstallInfoRollbackDone = "InstallInfoRollbackDone";

		// Token: 0x040000EF RID: 239
		internal const string InstallInfoBeginCommit = "InstallInfoBeginCommit";

		// Token: 0x040000F0 RID: 240
		internal const string InstallInfoCommitDone = "InstallInfoCommitDone";

		// Token: 0x040000F1 RID: 241
		internal const string InstallInfoTransactedDone = "InstallInfoTransactedDone";

		// Token: 0x040000F2 RID: 242
		internal const string InstallInfoBeginUninstall = "InstallInfoBeginUninstall";

		// Token: 0x040000F3 RID: 243
		internal const string InstallInfoUninstallDone = "InstallInfoUninstallDone";

		// Token: 0x040000F4 RID: 244
		internal const string InstallSavedStateFileCorruptedWarning = "InstallSavedStateFileCorruptedWarning";

		// Token: 0x040000F5 RID: 245
		internal const string IncompleteEventLog = "IncompleteEventLog";

		// Token: 0x040000F6 RID: 246
		internal const string IncompletePerformanceCounter = "IncompletePerformanceCounter";

		// Token: 0x040000F7 RID: 247
		internal const string PerfInvalidCategoryName = "PerfInvalidCategoryName";

		// Token: 0x040000F8 RID: 248
		internal const string NotCustomPerformanceCategory = "NotCustomPerformanceCategory";

		// Token: 0x040000F9 RID: 249
		internal const string RemovingInstallState = "RemovingInstallState";

		// Token: 0x040000FA RID: 250
		internal const string InstallUnableDeleteFile = "InstallUnableDeleteFile";

		// Token: 0x040000FB RID: 251
		internal const string InstallInitializeException = "InstallInitializeException";

		// Token: 0x040000FC RID: 252
		internal const string InstallFileDoesntExist = "InstallFileDoesntExist";

		// Token: 0x040000FD RID: 253
		internal const string InstallFileDoesntExistCommandLine = "InstallFileDoesntExistCommandLine";

		// Token: 0x040000FE RID: 254
		internal const string WinNTRequired = "WinNTRequired";

		// Token: 0x040000FF RID: 255
		internal const string WrappedExceptionSource = "WrappedExceptionSource";

		// Token: 0x04000100 RID: 256
		internal const string InvalidProperty = "InvalidProperty";

		// Token: 0x04000101 RID: 257
		internal const string InstallRollbackNtRun = "InstallRollbackNtRun";

		// Token: 0x04000102 RID: 258
		internal const string InstallCommitNtRun = "InstallCommitNtRun";

		// Token: 0x04000103 RID: 259
		internal const string InstallUninstallNtRun = "InstallUninstallNtRun";

		// Token: 0x04000104 RID: 260
		internal const string InstallInstallNtRun = "InstallInstallNtRun";

		// Token: 0x04000105 RID: 261
		internal const string InstallHelpMessageStart = "InstallHelpMessageStart";

		// Token: 0x04000106 RID: 262
		internal const string InstallHelpMessageEnd = "InstallHelpMessageEnd";

		// Token: 0x04000107 RID: 263
		internal const string CantAddSelf = "CantAddSelf";

		// Token: 0x04000108 RID: 264
		internal const string Desc_Installer_HelpText = "Desc_Installer_HelpText";

		// Token: 0x04000109 RID: 265
		internal const string Desc_Installer_Parent = "Desc_Installer_Parent";

		// Token: 0x0400010A RID: 266
		internal const string Desc_AssemblyInstaller_Assembly = "Desc_AssemblyInstaller_Assembly";

		// Token: 0x0400010B RID: 267
		internal const string Desc_AssemblyInstaller_CommandLine = "Desc_AssemblyInstaller_CommandLine";

		// Token: 0x0400010C RID: 268
		internal const string Desc_AssemblyInstaller_Path = "Desc_AssemblyInstaller_Path";

		// Token: 0x0400010D RID: 269
		internal const string Desc_AssemblyInstaller_UseNewContext = "Desc_AssemblyInstaller_UseNewContext";

		// Token: 0x0400010E RID: 270
		internal const string NotAnEventLog = "NotAnEventLog";

		// Token: 0x0400010F RID: 271
		internal const string CreatingEventLog = "CreatingEventLog";

		// Token: 0x04000110 RID: 272
		internal const string RestoringEventLog = "RestoringEventLog";

		// Token: 0x04000111 RID: 273
		internal const string RemovingEventLog = "RemovingEventLog";

		// Token: 0x04000112 RID: 274
		internal const string DeletingEventLog = "DeletingEventLog";

		// Token: 0x04000113 RID: 275
		internal const string LocalSourceNotRegisteredWarning = "LocalSourceNotRegisteredWarning";

		// Token: 0x04000114 RID: 276
		internal const string Desc_CategoryResourceFile = "Desc_CategoryResourceFile";

		// Token: 0x04000115 RID: 277
		internal const string Desc_CategoryCount = "Desc_CategoryCount";

		// Token: 0x04000116 RID: 278
		internal const string Desc_Log = "Desc_Log";

		// Token: 0x04000117 RID: 279
		internal const string Desc_MessageResourceFile = "Desc_MessageResourceFile";

		// Token: 0x04000118 RID: 280
		internal const string Desc_ParameterResourceFile = "Desc_ParameterResourceFile";

		// Token: 0x04000119 RID: 281
		internal const string Desc_Source = "Desc_Source";

		// Token: 0x0400011A RID: 282
		internal const string Desc_UninstallAction = "Desc_UninstallAction";

		// Token: 0x0400011B RID: 283
		internal const string NotAPerformanceCounter = "NotAPerformanceCounter";

		// Token: 0x0400011C RID: 284
		internal const string NewCategory = "NewCategory";

		// Token: 0x0400011D RID: 285
		internal const string RestoringPerformanceCounter = "RestoringPerformanceCounter";

		// Token: 0x0400011E RID: 286
		internal const string CreatingPerformanceCounter = "CreatingPerformanceCounter";

		// Token: 0x0400011F RID: 287
		internal const string RemovingPerformanceCounter = "RemovingPerformanceCounter";

		// Token: 0x04000120 RID: 288
		internal const string PCCategoryName = "PCCategoryName";

		// Token: 0x04000121 RID: 289
		internal const string PCCounterName = "PCCounterName";

		// Token: 0x04000122 RID: 290
		internal const string PCInstanceName = "PCInstanceName";

		// Token: 0x04000123 RID: 291
		internal const string PCMachineName = "PCMachineName";

		// Token: 0x04000124 RID: 292
		internal const string PCI_CategoryHelp = "PCI_CategoryHelp";

		// Token: 0x04000125 RID: 293
		internal const string PCI_Counters = "PCI_Counters";

		// Token: 0x04000126 RID: 294
		internal const string PCI_IsMultiInstance = "PCI_IsMultiInstance";

		// Token: 0x04000127 RID: 295
		internal const string PCI_UninstallAction = "PCI_UninstallAction";

		// Token: 0x04000128 RID: 296
		private static Res loader;

		// Token: 0x04000129 RID: 297
		private ResourceManager resources;
	}
}
