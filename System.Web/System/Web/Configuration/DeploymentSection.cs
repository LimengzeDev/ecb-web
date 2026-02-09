using System;
using System.Configuration;

namespace System.Web.Configuration
{
	// Token: 0x020006D2 RID: 1746
	public sealed class DeploymentSection : ConfigurationSection
	{
		// Token: 0x06005412 RID: 21522 RVA: 0x00126DE7 File Offset: 0x00124FE7
		static DeploymentSection()
		{
			DeploymentSection._properties = new ConfigurationPropertyCollection();
			DeploymentSection._properties.Add(DeploymentSection._propRetail);
		}

		// Token: 0x170017F5 RID: 6133
		// (get) Token: 0x06005414 RID: 21524 RVA: 0x00126E22 File Offset: 0x00125022
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return DeploymentSection._properties;
			}
		}

		// Token: 0x170017F6 RID: 6134
		// (get) Token: 0x06005415 RID: 21525 RVA: 0x00126E29 File Offset: 0x00125029
		// (set) Token: 0x06005416 RID: 21526 RVA: 0x00126E3B File Offset: 0x0012503B
		[ConfigurationProperty("retail", DefaultValue = false)]
		public bool Retail
		{
			get
			{
				return (bool)base[DeploymentSection._propRetail];
			}
			set
			{
				base[DeploymentSection._propRetail] = value;
			}
		}

		// Token: 0x170017F7 RID: 6135
		// (get) Token: 0x06005417 RID: 21527 RVA: 0x00126E4E File Offset: 0x0012504E
		internal static bool RetailInternal
		{
			get
			{
				if (!DeploymentSection.s_hasCachedData)
				{
					DeploymentSection.s_retail = RuntimeConfig.GetAppConfig().Deployment.Retail;
					DeploymentSection.s_hasCachedData = true;
				}
				return DeploymentSection.s_retail;
			}
		}

		// Token: 0x04002C36 RID: 11318
		private static ConfigurationPropertyCollection _properties;

		// Token: 0x04002C37 RID: 11319
		private static readonly ConfigurationProperty _propRetail = new ConfigurationProperty("retail", typeof(bool), false, ConfigurationPropertyOptions.None);

		// Token: 0x04002C38 RID: 11320
		private static bool s_hasCachedData;

		// Token: 0x04002C39 RID: 11321
		private static bool s_retail;
	}
}
