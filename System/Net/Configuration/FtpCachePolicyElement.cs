using System;
using System.Configuration;
using System.Net.Cache;
using System.Xml;

namespace System.Net.Configuration
{
	// Token: 0x02000335 RID: 821
	public sealed class FtpCachePolicyElement : ConfigurationElement
	{
		// Token: 0x06001D5B RID: 7515 RVA: 0x0008B80C File Offset: 0x00089A0C
		public FtpCachePolicyElement()
		{
			this.properties.Add(this.policyLevel);
		}

		// Token: 0x17000751 RID: 1873
		// (get) Token: 0x06001D5C RID: 7516 RVA: 0x0008B85C File Offset: 0x00089A5C
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return this.properties;
			}
		}

		// Token: 0x17000752 RID: 1874
		// (get) Token: 0x06001D5D RID: 7517 RVA: 0x0008B864 File Offset: 0x00089A64
		// (set) Token: 0x06001D5E RID: 7518 RVA: 0x0008B877 File Offset: 0x00089A77
		[ConfigurationProperty("policyLevel", DefaultValue = RequestCacheLevel.Default)]
		public RequestCacheLevel PolicyLevel
		{
			get
			{
				return (RequestCacheLevel)base[this.policyLevel];
			}
			set
			{
				base[this.policyLevel] = value;
			}
		}

		// Token: 0x06001D5F RID: 7519 RVA: 0x0008B88B File Offset: 0x00089A8B
		protected override void DeserializeElement(XmlReader reader, bool serializeCollectionKey)
		{
			this.wasReadFromConfig = true;
			base.DeserializeElement(reader, serializeCollectionKey);
		}

		// Token: 0x06001D60 RID: 7520 RVA: 0x0008B89C File Offset: 0x00089A9C
		protected override void Reset(ConfigurationElement parentElement)
		{
			if (parentElement != null)
			{
				FtpCachePolicyElement ftpCachePolicyElement = (FtpCachePolicyElement)parentElement;
				this.wasReadFromConfig = ftpCachePolicyElement.wasReadFromConfig;
			}
			base.Reset(parentElement);
		}

		// Token: 0x17000753 RID: 1875
		// (get) Token: 0x06001D61 RID: 7521 RVA: 0x0008B8C6 File Offset: 0x00089AC6
		internal bool WasReadFromConfig
		{
			get
			{
				return this.wasReadFromConfig;
			}
		}

		// Token: 0x04001C2B RID: 7211
		private bool wasReadFromConfig;

		// Token: 0x04001C2C RID: 7212
		private ConfigurationPropertyCollection properties = new ConfigurationPropertyCollection();

		// Token: 0x04001C2D RID: 7213
		private readonly ConfigurationProperty policyLevel = new ConfigurationProperty("policyLevel", typeof(RequestCacheLevel), RequestCacheLevel.Default, ConfigurationPropertyOptions.None);
	}
}
