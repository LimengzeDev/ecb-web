using System;
using System.Collections.Generic;
using System.Security.Permissions;
using System.Threading;
using System.Web.Compilation;
using System.Web.Hosting;
using Microsoft.Win32;

namespace System.Web.Configuration
{
	// Token: 0x02000750 RID: 1872
	internal static class ServerConfig
	{
		// Token: 0x17001A36 RID: 6710
		// (get) Token: 0x06005A3D RID: 23101 RVA: 0x0013A5E7 File Offset: 0x001387E7
		// (set) Token: 0x06005A3E RID: 23102 RVA: 0x0013A5EE File Offset: 0x001387EE
		internal static string IISExpressVersion
		{
			get
			{
				return ServerConfig.s_iisExpressVersion;
			}
			set
			{
				if (Thread.GetDomain().IsDefaultAppDomain() || (ServerConfig.s_iisExpressVersion != null && ServerConfig.s_iisExpressVersion != value))
				{
					throw new InvalidOperationException();
				}
				ServerConfig.s_iisExpressVersion = value;
			}
		}

		// Token: 0x17001A37 RID: 6711
		// (get) Token: 0x06005A3F RID: 23103 RVA: 0x0013A61C File Offset: 0x0013881C
		internal static bool UseMetabase
		{
			get
			{
				if (ServerConfig.IISExpressVersion != null || HostingEnvironment.IsUnderIISExpressProcess)
				{
					return false;
				}
				if (ServerConfig.s_iisMajorVersion == 0)
				{
					int value2;
					try
					{
						new RegistryPermission(RegistryPermissionAccess.Read, "HKEY_LOCAL_MACHINE\\Software\\Microsoft\\InetStp").Assert();
						object value = Registry.GetValue("HKEY_LOCAL_MACHINE\\Software\\Microsoft\\InetStp", "MajorVersion", 0);
						value2 = ((value != null) ? ((int)value) : -1);
					}
					catch (ArgumentException)
					{
						value2 = -1;
					}
					Interlocked.CompareExchange(ref ServerConfig.s_iisMajorVersion, value2, 0);
				}
				return ServerConfig.s_iisMajorVersion <= 6;
			}
		}

		// Token: 0x06005A40 RID: 23104 RVA: 0x0013A6A4 File Offset: 0x001388A4
		internal static IServerConfig GetInstance()
		{
			if (ServerConfig.UseMetabase)
			{
				return MetabaseServerConfig.GetInstance();
			}
			if (ServerConfig.IISExpressVersion == null)
			{
				return ProcessHostServerConfig.GetInstance();
			}
			return ExpressServerConfig.GetInstance(ServerConfig.IISExpressVersion);
		}

		// Token: 0x06005A41 RID: 23105 RVA: 0x0013A6CC File Offset: 0x001388CC
		internal static IServerConfig GetDefaultDomainInstance(string version)
		{
			if (version == null)
			{
				return ServerConfig.GetInstance();
			}
			ExpressServerConfig expressServerConfig = null;
			object obj = ServerConfig.s_expressConfigsLock;
			lock (obj)
			{
				if (ServerConfig.s_expressConfigs == null)
				{
					if (!Thread.GetDomain().IsDefaultAppDomain())
					{
						throw new InvalidOperationException();
					}
					ServerConfig.s_expressConfigs = new Dictionary<string, ExpressServerConfig>(3);
				}
				if (!ServerConfig.s_expressConfigs.TryGetValue(version, out expressServerConfig))
				{
					expressServerConfig = new ExpressServerConfig(version);
					ServerConfig.s_expressConfigs[version] = expressServerConfig;
				}
			}
			return expressServerConfig;
		}

		// Token: 0x17001A38 RID: 6712
		// (get) Token: 0x06005A42 RID: 23106 RVA: 0x0013A758 File Offset: 0x00138958
		internal static bool UseServerConfig
		{
			get
			{
				if (ServerConfig.s_useServerConfig == -1)
				{
					int value = 0;
					if (!HostingEnvironment.IsHosted)
					{
						value = 1;
					}
					else if (HostingEnvironment.ApplicationHostInternal is ISAPIApplicationHost)
					{
						value = 1;
					}
					else if (HostingEnvironment.IsUnderIISProcess && !BuildManagerHost.InClientBuildManager)
					{
						value = 1;
					}
					Interlocked.CompareExchange(ref ServerConfig.s_useServerConfig, value, -1);
				}
				return ServerConfig.s_useServerConfig == 1;
			}
		}

		// Token: 0x04002FCA RID: 12234
		private static int s_iisMajorVersion = 0;

		// Token: 0x04002FCB RID: 12235
		private static object s_expressConfigsLock = new object();

		// Token: 0x04002FCC RID: 12236
		private static Dictionary<string, ExpressServerConfig> s_expressConfigs;

		// Token: 0x04002FCD RID: 12237
		private static string s_iisExpressVersion;

		// Token: 0x04002FCE RID: 12238
		private static int s_useServerConfig = -1;
	}
}
