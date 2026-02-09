using System;
using System.Configuration;

namespace System.Net.Configuration
{
	// Token: 0x0200032F RID: 815
	public sealed class DefaultProxySection : ConfigurationSection
	{
		// Token: 0x06001D24 RID: 7460 RVA: 0x0008AB08 File Offset: 0x00088D08
		public DefaultProxySection()
		{
			this.properties.Add(this.bypasslist);
			this.properties.Add(this.module);
			this.properties.Add(this.proxy);
			this.properties.Add(this.enabled);
			this.properties.Add(this.useDefaultCredentials);
		}

		// Token: 0x06001D25 RID: 7461 RVA: 0x0008AC14 File Offset: 0x00088E14
		protected override void PostDeserialize()
		{
			if (base.EvaluationContext.IsMachineLevel)
			{
				return;
			}
			try
			{
				ExceptionHelper.WebPermissionUnrestricted.Demand();
			}
			catch (Exception inner)
			{
				throw new ConfigurationErrorsException(SR.GetString("net_config_section_permission", new object[]
				{
					"defaultProxy"
				}), inner);
			}
		}

		// Token: 0x17000734 RID: 1844
		// (get) Token: 0x06001D26 RID: 7462 RVA: 0x0008AC6C File Offset: 0x00088E6C
		[ConfigurationProperty("bypasslist")]
		public BypassElementCollection BypassList
		{
			get
			{
				return (BypassElementCollection)base[this.bypasslist];
			}
		}

		// Token: 0x17000735 RID: 1845
		// (get) Token: 0x06001D27 RID: 7463 RVA: 0x0008AC7F File Offset: 0x00088E7F
		[ConfigurationProperty("module")]
		public ModuleElement Module
		{
			get
			{
				return (ModuleElement)base[this.module];
			}
		}

		// Token: 0x17000736 RID: 1846
		// (get) Token: 0x06001D28 RID: 7464 RVA: 0x0008AC92 File Offset: 0x00088E92
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return this.properties;
			}
		}

		// Token: 0x17000737 RID: 1847
		// (get) Token: 0x06001D29 RID: 7465 RVA: 0x0008AC9A File Offset: 0x00088E9A
		[ConfigurationProperty("proxy")]
		public ProxyElement Proxy
		{
			get
			{
				return (ProxyElement)base[this.proxy];
			}
		}

		// Token: 0x17000738 RID: 1848
		// (get) Token: 0x06001D2A RID: 7466 RVA: 0x0008ACAD File Offset: 0x00088EAD
		// (set) Token: 0x06001D2B RID: 7467 RVA: 0x0008ACC0 File Offset: 0x00088EC0
		[ConfigurationProperty("enabled", DefaultValue = true)]
		public bool Enabled
		{
			get
			{
				return (bool)base[this.enabled];
			}
			set
			{
				base[this.enabled] = value;
			}
		}

		// Token: 0x17000739 RID: 1849
		// (get) Token: 0x06001D2C RID: 7468 RVA: 0x0008ACD4 File Offset: 0x00088ED4
		// (set) Token: 0x06001D2D RID: 7469 RVA: 0x0008ACE7 File Offset: 0x00088EE7
		[ConfigurationProperty("useDefaultCredentials", DefaultValue = false)]
		public bool UseDefaultCredentials
		{
			get
			{
				return (bool)base[this.useDefaultCredentials];
			}
			set
			{
				base[this.useDefaultCredentials] = value;
			}
		}

		// Token: 0x06001D2E RID: 7470 RVA: 0x0008ACFC File Offset: 0x00088EFC
		protected override void Reset(ConfigurationElement parentElement)
		{
			DefaultProxySection defaultProxySection = new DefaultProxySection();
			defaultProxySection.InitializeDefault();
			base.Reset(defaultProxySection);
		}

		// Token: 0x04001C0D RID: 7181
		private ConfigurationPropertyCollection properties = new ConfigurationPropertyCollection();

		// Token: 0x04001C0E RID: 7182
		private readonly ConfigurationProperty bypasslist = new ConfigurationProperty("bypasslist", typeof(BypassElementCollection), null, ConfigurationPropertyOptions.None);

		// Token: 0x04001C0F RID: 7183
		private readonly ConfigurationProperty module = new ConfigurationProperty("module", typeof(ModuleElement), null, ConfigurationPropertyOptions.None);

		// Token: 0x04001C10 RID: 7184
		private readonly ConfigurationProperty proxy = new ConfigurationProperty("proxy", typeof(ProxyElement), null, ConfigurationPropertyOptions.None);

		// Token: 0x04001C11 RID: 7185
		private readonly ConfigurationProperty enabled = new ConfigurationProperty("enabled", typeof(bool), true, ConfigurationPropertyOptions.None);

		// Token: 0x04001C12 RID: 7186
		private readonly ConfigurationProperty useDefaultCredentials = new ConfigurationProperty("useDefaultCredentials", typeof(bool), false, ConfigurationPropertyOptions.None);
	}
}
