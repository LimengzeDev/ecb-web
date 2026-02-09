using System;
using System.Configuration.Internal;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Web.Hosting;

namespace System.Web.Configuration
{
	// Token: 0x020006F6 RID: 1782
	internal class HttpConfigurationSystem : IInternalConfigSystem
	{
		// Token: 0x06005607 RID: 22023 RVA: 0x000031C1 File Offset: 0x000013C1
		private HttpConfigurationSystem()
		{
		}

		// Token: 0x06005608 RID: 22024 RVA: 0x0012DA40 File Offset: 0x0012BC40
		internal static void EnsureInit(IConfigMapPath configMapPath, bool listenToFileChanges, bool initComplete)
		{
			if (!HttpConfigurationSystem.s_inited)
			{
				object obj = HttpConfigurationSystem.s_initLock;
				lock (obj)
				{
					if (!HttpConfigurationSystem.s_inited)
					{
						HttpConfigurationSystem.s_initComplete = initComplete;
						if (configMapPath == null)
						{
							configMapPath = IISMapPath.GetInstance();
						}
						HttpConfigurationSystem.s_configMapPath = configMapPath;
						Type type = Type.GetType("System.Configuration.Internal.ConfigSystem, System.Configuration, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", true);
						HttpConfigurationSystem.s_configSystem = (IConfigSystem)Activator.CreateInstance(type, true);
						HttpConfigurationSystem.s_configSystem.Init(typeof(WebConfigurationHost), new object[]
						{
							true,
							HttpConfigurationSystem.s_configMapPath,
							null,
							HostingEnvironment.ApplicationVirtualPath,
							HostingEnvironment.SiteNameNoDemand,
							HostingEnvironment.SiteID
						});
						HttpConfigurationSystem.s_configRoot = HttpConfigurationSystem.s_configSystem.Root;
						HttpConfigurationSystem.s_configHost = (WebConfigurationHost)HttpConfigurationSystem.s_configSystem.Host;
						HttpConfigurationSystem httpConfigurationSystem = new HttpConfigurationSystem();
						if (listenToFileChanges)
						{
							HttpConfigurationSystem.s_configRoot.ConfigChanged += httpConfigurationSystem.OnConfigurationChanged;
						}
						Type type2 = Type.GetType("System.Configuration.Internal.InternalConfigSettingsFactory, System.Configuration, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", true);
						HttpConfigurationSystem.s_configSettingsFactory = (IInternalConfigSettingsFactory)Activator.CreateInstance(type2, true);
						HttpConfigurationSystem.s_configSettingsFactory.SetConfigurationSystem(httpConfigurationSystem, initComplete);
						HttpConfigurationSystem.s_httpConfigSystem = httpConfigurationSystem;
						HttpConfigurationSystem.s_inited = true;
					}
				}
			}
		}

		// Token: 0x06005609 RID: 22025 RVA: 0x0012DB90 File Offset: 0x0012BD90
		internal static void CompleteInit()
		{
			HttpConfigurationSystem.s_configSettingsFactory.CompleteInit();
			HttpConfigurationSystem.s_configSettingsFactory = null;
		}

		// Token: 0x170018CF RID: 6351
		// (get) Token: 0x0600560A RID: 22026 RVA: 0x0012DBA4 File Offset: 0x0012BDA4
		internal static bool UseHttpConfigurationSystem
		{
			get
			{
				if (!HttpConfigurationSystem.s_inited)
				{
					object obj = HttpConfigurationSystem.s_initLock;
					lock (obj)
					{
						if (!HttpConfigurationSystem.s_inited)
						{
							HttpConfigurationSystem.s_inited = true;
						}
					}
				}
				return HttpConfigurationSystem.s_httpConfigSystem != null;
			}
		}

		// Token: 0x170018D0 RID: 6352
		// (get) Token: 0x0600560B RID: 22027 RVA: 0x0012DC00 File Offset: 0x0012BE00
		internal static bool IsSet
		{
			get
			{
				return HttpConfigurationSystem.s_httpConfigSystem != null;
			}
		}

		// Token: 0x0600560C RID: 22028 RVA: 0x0012DC0A File Offset: 0x0012BE0A
		object IInternalConfigSystem.GetSection(string configKey)
		{
			return HttpConfigurationSystem.GetSection(configKey);
		}

		// Token: 0x0600560D RID: 22029 RVA: 0x00003A85 File Offset: 0x00001C85
		void IInternalConfigSystem.RefreshConfig(string sectionName)
		{
		}

		// Token: 0x170018D1 RID: 6353
		// (get) Token: 0x0600560E RID: 22030 RVA: 0x0000782E File Offset: 0x00005A2E
		bool IInternalConfigSystem.SupportsUserConfig
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0600560F RID: 22031 RVA: 0x0012DC14 File Offset: 0x0012BE14
		internal static object GetSection(string sectionName)
		{
			HttpContext httpContext = HttpContext.Current;
			if (httpContext != null)
			{
				return httpContext.GetSection(sectionName);
			}
			return HttpConfigurationSystem.GetApplicationSection(sectionName);
		}

		// Token: 0x06005610 RID: 22032 RVA: 0x0012DC38 File Offset: 0x0012BE38
		internal static object GetSection(string sectionName, VirtualPath path)
		{
			CachedPathData virtualPathData = CachedPathData.GetVirtualPathData(path, true);
			return virtualPathData.ConfigRecord.GetSection(sectionName);
		}

		// Token: 0x06005611 RID: 22033 RVA: 0x0012DC59 File Offset: 0x0012BE59
		internal static object GetSection(string sectionName, string path)
		{
			return HttpConfigurationSystem.GetSection(sectionName, VirtualPath.CreateNonRelativeAllowNull(path));
		}

		// Token: 0x06005612 RID: 22034 RVA: 0x0012DC68 File Offset: 0x0012BE68
		internal static object GetApplicationSection(string sectionName)
		{
			CachedPathData applicationPathData = CachedPathData.GetApplicationPathData();
			return applicationPathData.ConfigRecord.GetSection(sectionName);
		}

		// Token: 0x06005613 RID: 22035 RVA: 0x0012DC88 File Offset: 0x0012BE88
		internal static IInternalConfigRecord GetUniqueConfigRecord(string configPath)
		{
			if (!HttpConfigurationSystem.UseHttpConfigurationSystem)
			{
				return null;
			}
			return HttpConfigurationSystem.s_configRoot.GetUniqueConfigRecord(configPath);
		}

		// Token: 0x06005614 RID: 22036 RVA: 0x0012DCAB File Offset: 0x0012BEAB
		internal static void AddFileDependency(string file)
		{
			if (string.IsNullOrEmpty(file))
			{
				return;
			}
			if (HttpConfigurationSystem.UseHttpConfigurationSystem)
			{
				if (HttpConfigurationSystem.s_fileChangeEventHandler == null)
				{
					HttpConfigurationSystem.s_fileChangeEventHandler = new FileChangeEventHandler(HttpConfigurationSystem.s_httpConfigSystem.OnConfigFileChanged);
				}
				HttpRuntime.FileChangesMonitor.StartMonitoringFile(file, HttpConfigurationSystem.s_fileChangeEventHandler);
			}
		}

		// Token: 0x06005615 RID: 22037 RVA: 0x0012DCEA File Offset: 0x0012BEEA
		internal void OnConfigurationChanged(object sender, InternalConfigEventArgs e)
		{
			HttpRuntime.OnConfigChange(null);
		}

		// Token: 0x06005616 RID: 22038 RVA: 0x0012DCF4 File Offset: 0x0012BEF4
		internal void OnConfigFileChanged(object sender, FileChangeEvent e)
		{
			string message = FileChangesMonitor.GenerateErrorMessage(e.Action, e.FileName);
			HttpRuntime.OnConfigChange(message);
		}

		// Token: 0x170018D2 RID: 6354
		// (get) Token: 0x06005617 RID: 22039 RVA: 0x0012DD19 File Offset: 0x0012BF19
		internal static string MsCorLibDirectory
		{
			[FileIOPermission(SecurityAction.Assert, AllFiles = FileIOPermissionAccess.PathDiscovery)]
			get
			{
				if (HttpConfigurationSystem.s_MsCorLibDirectory == null)
				{
					HttpConfigurationSystem.s_MsCorLibDirectory = RuntimeEnvironment.GetRuntimeDirectory();
				}
				return HttpConfigurationSystem.s_MsCorLibDirectory;
			}
		}

		// Token: 0x170018D3 RID: 6355
		// (get) Token: 0x06005618 RID: 22040 RVA: 0x0012DD31 File Offset: 0x0012BF31
		internal static string MachineConfigurationDirectory
		{
			get
			{
				if (HttpConfigurationSystem.s_MachineConfigurationDirectory == null)
				{
					HttpConfigurationSystem.s_MachineConfigurationDirectory = Path.Combine(HttpConfigurationSystem.MsCorLibDirectory, "Config");
				}
				return HttpConfigurationSystem.s_MachineConfigurationDirectory;
			}
		}

		// Token: 0x170018D4 RID: 6356
		// (get) Token: 0x06005619 RID: 22041 RVA: 0x0012DD53 File Offset: 0x0012BF53
		internal static string MachineConfigurationFilePath
		{
			get
			{
				if (HttpConfigurationSystem.s_MachineConfigurationFilePath == null)
				{
					HttpConfigurationSystem.s_MachineConfigurationFilePath = Path.Combine(HttpConfigurationSystem.MachineConfigurationDirectory, "machine.config");
				}
				return HttpConfigurationSystem.s_MachineConfigurationFilePath;
			}
		}

		// Token: 0x170018D5 RID: 6357
		// (get) Token: 0x0600561A RID: 22042 RVA: 0x0012DD75 File Offset: 0x0012BF75
		// (set) Token: 0x0600561B RID: 22043 RVA: 0x0012DD97 File Offset: 0x0012BF97
		internal static string RootWebConfigurationFilePath
		{
			get
			{
				if (HttpConfigurationSystem.s_RootWebConfigurationFilePath == null)
				{
					HttpConfigurationSystem.s_RootWebConfigurationFilePath = Path.Combine(HttpConfigurationSystem.MachineConfigurationDirectory, "web.config");
				}
				return HttpConfigurationSystem.s_RootWebConfigurationFilePath;
			}
			set
			{
				HttpConfigurationSystem.s_RootWebConfigurationFilePath = value;
				if (HttpConfigurationSystem.s_RootWebConfigurationFilePath == null)
				{
					HttpConfigurationSystem.s_RootWebConfigurationFilePath = Path.Combine(HttpConfigurationSystem.MachineConfigurationDirectory, "web.config");
				}
			}
		}

		// Token: 0x04002DAA RID: 11690
		private const string InternalConfigSettingsFactoryTypeString = "System.Configuration.Internal.InternalConfigSettingsFactory, System.Configuration, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a";

		// Token: 0x04002DAB RID: 11691
		internal const string ConfigSystemTypeString = "System.Configuration.Internal.ConfigSystem, System.Configuration, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a";

		// Token: 0x04002DAC RID: 11692
		internal const string MachineConfigSubdirectory = "Config";

		// Token: 0x04002DAD RID: 11693
		internal const string MachineConfigFilename = "machine.config";

		// Token: 0x04002DAE RID: 11694
		internal const string RootWebConfigFilename = "web.config";

		// Token: 0x04002DAF RID: 11695
		internal const string WebConfigFileName = "web.config";

		// Token: 0x04002DB0 RID: 11696
		internal const string InetsrvDirectoryName = "inetsrv";

		// Token: 0x04002DB1 RID: 11697
		internal const string ApplicationHostConfigFileName = "applicationHost.config";

		// Token: 0x04002DB2 RID: 11698
		private static object s_initLock = new object();

		// Token: 0x04002DB3 RID: 11699
		private static volatile bool s_inited;

		// Token: 0x04002DB4 RID: 11700
		private static HttpConfigurationSystem s_httpConfigSystem;

		// Token: 0x04002DB5 RID: 11701
		private static IConfigSystem s_configSystem;

		// Token: 0x04002DB6 RID: 11702
		private static IConfigMapPath s_configMapPath;

		// Token: 0x04002DB7 RID: 11703
		private static WebConfigurationHost s_configHost;

		// Token: 0x04002DB8 RID: 11704
		private static FileChangeEventHandler s_fileChangeEventHandler;

		// Token: 0x04002DB9 RID: 11705
		private static string s_MsCorLibDirectory;

		// Token: 0x04002DBA RID: 11706
		private static string s_MachineConfigurationDirectory;

		// Token: 0x04002DBB RID: 11707
		private static string s_MachineConfigurationFilePath;

		// Token: 0x04002DBC RID: 11708
		private static string s_RootWebConfigurationFilePath;

		// Token: 0x04002DBD RID: 11709
		private static IInternalConfigRoot s_configRoot;

		// Token: 0x04002DBE RID: 11710
		private static IInternalConfigSettingsFactory s_configSettingsFactory;

		// Token: 0x04002DBF RID: 11711
		private static bool s_initComplete;
	}
}
