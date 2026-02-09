using System;
using System.Collections.Specialized;
using System.Configuration;
using System.Security.Permissions;
using System.Web.Hosting;

namespace System.Web.Configuration
{
	// Token: 0x02000775 RID: 1909
	public static class WebConfigurationManager
	{
		// Token: 0x17001AEA RID: 6890
		// (get) Token: 0x06005BFF RID: 23551 RVA: 0x0013EA5D File Offset: 0x0013CC5D
		public static NameValueCollection AppSettings
		{
			get
			{
				return ConfigurationManager.AppSettings;
			}
		}

		// Token: 0x17001AEB RID: 6891
		// (get) Token: 0x06005C00 RID: 23552 RVA: 0x0013EA64 File Offset: 0x0013CC64
		public static ConnectionStringSettingsCollection ConnectionStrings
		{
			get
			{
				return ConfigurationManager.ConnectionStrings;
			}
		}

		// Token: 0x06005C01 RID: 23553 RVA: 0x0013EA6B File Offset: 0x0013CC6B
		public static object GetSection(string sectionName)
		{
			if (HttpConfigurationSystem.UseHttpConfigurationSystem)
			{
				return HttpConfigurationSystem.GetSection(sectionName);
			}
			return ConfigurationManager.GetSection(sectionName);
		}

		// Token: 0x06005C02 RID: 23554 RVA: 0x0013EA81 File Offset: 0x0013CC81
		public static object GetSection(string sectionName, string path)
		{
			if (HttpConfigurationSystem.UseHttpConfigurationSystem)
			{
				return HttpConfigurationSystem.GetSection(sectionName, path);
			}
			throw new InvalidOperationException(SR.GetString("Config_GetSectionWithPathArgInvalid"));
		}

		// Token: 0x06005C03 RID: 23555 RVA: 0x0013EAA1 File Offset: 0x0013CCA1
		public static object GetWebApplicationSection(string sectionName)
		{
			if (HttpConfigurationSystem.UseHttpConfigurationSystem)
			{
				return HttpConfigurationSystem.GetApplicationSection(sectionName);
			}
			return ConfigurationManager.GetSection(sectionName);
		}

		// Token: 0x06005C04 RID: 23556 RVA: 0x0013EAB8 File Offset: 0x0013CCB8
		private static Configuration OpenWebConfigurationImpl(WebLevel webLevel, ConfigurationFileMap fileMap, string path, string site, string locationSubPath, string server, string userName, string password, IntPtr userToken)
		{
			VirtualPath path2;
			if (HostingEnvironment.IsHosted)
			{
				path2 = VirtualPath.CreateNonRelativeAllowNull(path);
			}
			else
			{
				path2 = VirtualPath.CreateAbsoluteAllowNull(path);
			}
			return WebConfigurationHost.OpenConfiguration(webLevel, fileMap, path2, site, locationSubPath, server, userName, password, userToken);
		}

		// Token: 0x06005C05 RID: 23557 RVA: 0x0013EAF0 File Offset: 0x0013CCF0
		public static Configuration OpenMachineConfiguration()
		{
			return WebConfigurationManager.OpenWebConfigurationImpl(WebLevel.Machine, null, null, null, null, null, null, null, IntPtr.Zero);
		}

		// Token: 0x06005C06 RID: 23558 RVA: 0x0013EB10 File Offset: 0x0013CD10
		public static Configuration OpenMachineConfiguration(string locationSubPath)
		{
			return WebConfigurationManager.OpenWebConfigurationImpl(WebLevel.Machine, null, null, null, locationSubPath, null, null, null, IntPtr.Zero);
		}

		// Token: 0x06005C07 RID: 23559 RVA: 0x0013EB30 File Offset: 0x0013CD30
		public static Configuration OpenMachineConfiguration(string locationSubPath, string server)
		{
			return WebConfigurationManager.OpenWebConfigurationImpl(WebLevel.Machine, null, null, null, locationSubPath, server, null, null, IntPtr.Zero);
		}

		// Token: 0x06005C08 RID: 23560 RVA: 0x0013EB50 File Offset: 0x0013CD50
		public static Configuration OpenMachineConfiguration(string locationSubPath, string server, string userName, string password)
		{
			return WebConfigurationManager.OpenWebConfigurationImpl(WebLevel.Machine, null, null, null, locationSubPath, server, userName, password, IntPtr.Zero);
		}

		// Token: 0x06005C09 RID: 23561 RVA: 0x0013EB70 File Offset: 0x0013CD70
		[SecurityPermission(SecurityAction.Demand, Unrestricted = true)]
		public static Configuration OpenMachineConfiguration(string locationSubPath, string server, IntPtr userToken)
		{
			return WebConfigurationManager.OpenWebConfigurationImpl(WebLevel.Machine, null, null, null, locationSubPath, server, null, null, userToken);
		}

		// Token: 0x06005C0A RID: 23562 RVA: 0x0013EB8C File Offset: 0x0013CD8C
		public static Configuration OpenMappedMachineConfiguration(ConfigurationFileMap fileMap)
		{
			return WebConfigurationManager.OpenWebConfigurationImpl(WebLevel.Machine, fileMap, null, null, null, null, null, null, IntPtr.Zero);
		}

		// Token: 0x06005C0B RID: 23563 RVA: 0x0013EBAC File Offset: 0x0013CDAC
		public static Configuration OpenMappedMachineConfiguration(ConfigurationFileMap fileMap, string locationSubPath)
		{
			return WebConfigurationManager.OpenWebConfigurationImpl(WebLevel.Machine, fileMap, null, null, locationSubPath, null, null, null, IntPtr.Zero);
		}

		// Token: 0x06005C0C RID: 23564 RVA: 0x0013EBCC File Offset: 0x0013CDCC
		public static Configuration OpenWebConfiguration(string path)
		{
			return WebConfigurationManager.OpenWebConfigurationImpl(WebLevel.Path, null, path, null, null, null, null, null, IntPtr.Zero);
		}

		// Token: 0x06005C0D RID: 23565 RVA: 0x0013EBEC File Offset: 0x0013CDEC
		public static Configuration OpenWebConfiguration(string path, string site)
		{
			return WebConfigurationManager.OpenWebConfigurationImpl(WebLevel.Path, null, path, site, null, null, null, null, IntPtr.Zero);
		}

		// Token: 0x06005C0E RID: 23566 RVA: 0x0013EC0C File Offset: 0x0013CE0C
		public static Configuration OpenWebConfiguration(string path, string site, string locationSubPath)
		{
			return WebConfigurationManager.OpenWebConfigurationImpl(WebLevel.Path, null, path, site, locationSubPath, null, null, null, IntPtr.Zero);
		}

		// Token: 0x06005C0F RID: 23567 RVA: 0x0013EC2C File Offset: 0x0013CE2C
		public static Configuration OpenWebConfiguration(string path, string site, string locationSubPath, string server)
		{
			return WebConfigurationManager.OpenWebConfigurationImpl(WebLevel.Path, null, path, site, locationSubPath, server, null, null, IntPtr.Zero);
		}

		// Token: 0x06005C10 RID: 23568 RVA: 0x0013EC4C File Offset: 0x0013CE4C
		public static Configuration OpenWebConfiguration(string path, string site, string locationSubPath, string server, string userName, string password)
		{
			return WebConfigurationManager.OpenWebConfigurationImpl(WebLevel.Path, null, path, site, locationSubPath, server, userName, password, IntPtr.Zero);
		}

		// Token: 0x06005C11 RID: 23569 RVA: 0x0013EC70 File Offset: 0x0013CE70
		[SecurityPermission(SecurityAction.Demand, Unrestricted = true)]
		public static Configuration OpenWebConfiguration(string path, string site, string locationSubPath, string server, IntPtr userToken)
		{
			return WebConfigurationManager.OpenWebConfigurationImpl(WebLevel.Path, null, path, site, locationSubPath, server, null, null, userToken);
		}

		// Token: 0x06005C12 RID: 23570 RVA: 0x0013EC8C File Offset: 0x0013CE8C
		public static Configuration OpenMappedWebConfiguration(WebConfigurationFileMap fileMap, string path)
		{
			return WebConfigurationManager.OpenWebConfigurationImpl(WebLevel.Path, fileMap, path, null, null, null, null, null, IntPtr.Zero);
		}

		// Token: 0x06005C13 RID: 23571 RVA: 0x0013ECAC File Offset: 0x0013CEAC
		public static Configuration OpenMappedWebConfiguration(WebConfigurationFileMap fileMap, string path, string site)
		{
			return WebConfigurationManager.OpenWebConfigurationImpl(WebLevel.Path, fileMap, path, site, null, null, null, null, IntPtr.Zero);
		}

		// Token: 0x06005C14 RID: 23572 RVA: 0x0013ECCC File Offset: 0x0013CECC
		public static Configuration OpenMappedWebConfiguration(WebConfigurationFileMap fileMap, string path, string site, string locationSubPath)
		{
			return WebConfigurationManager.OpenWebConfigurationImpl(WebLevel.Path, fileMap, path, site, locationSubPath, null, null, null, IntPtr.Zero);
		}
	}
}
