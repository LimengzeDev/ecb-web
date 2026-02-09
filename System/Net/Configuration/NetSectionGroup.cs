using System;
using System.Configuration;

namespace System.Net.Configuration
{
	// Token: 0x0200033A RID: 826
	public sealed class NetSectionGroup : ConfigurationSectionGroup
	{
		// Token: 0x1700075A RID: 1882
		// (get) Token: 0x06001D70 RID: 7536 RVA: 0x0008BA02 File Offset: 0x00089C02
		[ConfigurationProperty("authenticationModules")]
		public AuthenticationModulesSection AuthenticationModules
		{
			get
			{
				return (AuthenticationModulesSection)base.Sections["authenticationModules"];
			}
		}

		// Token: 0x1700075B RID: 1883
		// (get) Token: 0x06001D71 RID: 7537 RVA: 0x0008BA19 File Offset: 0x00089C19
		[ConfigurationProperty("connectionManagement")]
		public ConnectionManagementSection ConnectionManagement
		{
			get
			{
				return (ConnectionManagementSection)base.Sections["connectionManagement"];
			}
		}

		// Token: 0x1700075C RID: 1884
		// (get) Token: 0x06001D72 RID: 7538 RVA: 0x0008BA30 File Offset: 0x00089C30
		[ConfigurationProperty("defaultProxy")]
		public DefaultProxySection DefaultProxy
		{
			get
			{
				return (DefaultProxySection)base.Sections["defaultProxy"];
			}
		}

		// Token: 0x1700075D RID: 1885
		// (get) Token: 0x06001D73 RID: 7539 RVA: 0x0008BA47 File Offset: 0x00089C47
		public MailSettingsSectionGroup MailSettings
		{
			get
			{
				return (MailSettingsSectionGroup)base.SectionGroups["mailSettings"];
			}
		}

		// Token: 0x06001D74 RID: 7540 RVA: 0x0008BA5E File Offset: 0x00089C5E
		public static NetSectionGroup GetSectionGroup(Configuration config)
		{
			if (config == null)
			{
				throw new ArgumentNullException("config");
			}
			return config.GetSectionGroup("system.net") as NetSectionGroup;
		}

		// Token: 0x1700075E RID: 1886
		// (get) Token: 0x06001D75 RID: 7541 RVA: 0x0008BA7E File Offset: 0x00089C7E
		[ConfigurationProperty("requestCaching")]
		public RequestCachingSection RequestCaching
		{
			get
			{
				return (RequestCachingSection)base.Sections["requestCaching"];
			}
		}

		// Token: 0x1700075F RID: 1887
		// (get) Token: 0x06001D76 RID: 7542 RVA: 0x0008BA95 File Offset: 0x00089C95
		[ConfigurationProperty("settings")]
		public SettingsSection Settings
		{
			get
			{
				return (SettingsSection)base.Sections["settings"];
			}
		}

		// Token: 0x17000760 RID: 1888
		// (get) Token: 0x06001D77 RID: 7543 RVA: 0x0008BAAC File Offset: 0x00089CAC
		[ConfigurationProperty("webRequestModules")]
		public WebRequestModulesSection WebRequestModules
		{
			get
			{
				return (WebRequestModulesSection)base.Sections["webRequestModules"];
			}
		}
	}
}
