using System;
using System.Configuration;
using System.Net.Cache;
using System.Xml;

namespace System.Net.Configuration
{
	// Token: 0x0200033D RID: 829
	public sealed class RequestCachingSection : ConfigurationSection
	{
		// Token: 0x06001D88 RID: 7560 RVA: 0x0008BD54 File Offset: 0x00089F54
		public RequestCachingSection()
		{
			this.properties.Add(this.disableAllCaching);
			this.properties.Add(this.defaultPolicyLevel);
			this.properties.Add(this.isPrivateCache);
			this.properties.Add(this.defaultHttpCachePolicy);
			this.properties.Add(this.defaultFtpCachePolicy);
			this.properties.Add(this.unspecifiedMaximumAge);
		}

		// Token: 0x17000769 RID: 1897
		// (get) Token: 0x06001D89 RID: 7561 RVA: 0x0008BEA1 File Offset: 0x0008A0A1
		[ConfigurationProperty("defaultHttpCachePolicy")]
		public HttpCachePolicyElement DefaultHttpCachePolicy
		{
			get
			{
				return (HttpCachePolicyElement)base[this.defaultHttpCachePolicy];
			}
		}

		// Token: 0x1700076A RID: 1898
		// (get) Token: 0x06001D8A RID: 7562 RVA: 0x0008BEB4 File Offset: 0x0008A0B4
		[ConfigurationProperty("defaultFtpCachePolicy")]
		public FtpCachePolicyElement DefaultFtpCachePolicy
		{
			get
			{
				return (FtpCachePolicyElement)base[this.defaultFtpCachePolicy];
			}
		}

		// Token: 0x1700076B RID: 1899
		// (get) Token: 0x06001D8B RID: 7563 RVA: 0x0008BEC7 File Offset: 0x0008A0C7
		// (set) Token: 0x06001D8C RID: 7564 RVA: 0x0008BEDA File Offset: 0x0008A0DA
		[ConfigurationProperty("defaultPolicyLevel", DefaultValue = RequestCacheLevel.BypassCache)]
		public RequestCacheLevel DefaultPolicyLevel
		{
			get
			{
				return (RequestCacheLevel)base[this.defaultPolicyLevel];
			}
			set
			{
				base[this.defaultPolicyLevel] = value;
			}
		}

		// Token: 0x1700076C RID: 1900
		// (get) Token: 0x06001D8D RID: 7565 RVA: 0x0008BEEE File Offset: 0x0008A0EE
		// (set) Token: 0x06001D8E RID: 7566 RVA: 0x0008BF01 File Offset: 0x0008A101
		[ConfigurationProperty("disableAllCaching", DefaultValue = false)]
		public bool DisableAllCaching
		{
			get
			{
				return (bool)base[this.disableAllCaching];
			}
			set
			{
				base[this.disableAllCaching] = value;
			}
		}

		// Token: 0x1700076D RID: 1901
		// (get) Token: 0x06001D8F RID: 7567 RVA: 0x0008BF15 File Offset: 0x0008A115
		// (set) Token: 0x06001D90 RID: 7568 RVA: 0x0008BF28 File Offset: 0x0008A128
		[ConfigurationProperty("isPrivateCache", DefaultValue = true)]
		public bool IsPrivateCache
		{
			get
			{
				return (bool)base[this.isPrivateCache];
			}
			set
			{
				base[this.isPrivateCache] = value;
			}
		}

		// Token: 0x1700076E RID: 1902
		// (get) Token: 0x06001D91 RID: 7569 RVA: 0x0008BF3C File Offset: 0x0008A13C
		// (set) Token: 0x06001D92 RID: 7570 RVA: 0x0008BF4F File Offset: 0x0008A14F
		[ConfigurationProperty("unspecifiedMaximumAge", DefaultValue = "1.00:00:00")]
		public TimeSpan UnspecifiedMaximumAge
		{
			get
			{
				return (TimeSpan)base[this.unspecifiedMaximumAge];
			}
			set
			{
				base[this.unspecifiedMaximumAge] = value;
			}
		}

		// Token: 0x06001D93 RID: 7571 RVA: 0x0008BF64 File Offset: 0x0008A164
		protected override void DeserializeElement(XmlReader reader, bool serializeCollectionKey)
		{
			bool flag = this.DisableAllCaching;
			base.DeserializeElement(reader, serializeCollectionKey);
			if (flag)
			{
				this.DisableAllCaching = true;
			}
		}

		// Token: 0x06001D94 RID: 7572 RVA: 0x0008BF8C File Offset: 0x0008A18C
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
					"requestCaching"
				}), inner);
			}
		}

		// Token: 0x1700076F RID: 1903
		// (get) Token: 0x06001D95 RID: 7573 RVA: 0x0008BFE4 File Offset: 0x0008A1E4
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return this.properties;
			}
		}

		// Token: 0x04001C3B RID: 7227
		private ConfigurationPropertyCollection properties = new ConfigurationPropertyCollection();

		// Token: 0x04001C3C RID: 7228
		private readonly ConfigurationProperty defaultHttpCachePolicy = new ConfigurationProperty("defaultHttpCachePolicy", typeof(HttpCachePolicyElement), null, ConfigurationPropertyOptions.None);

		// Token: 0x04001C3D RID: 7229
		private readonly ConfigurationProperty defaultFtpCachePolicy = new ConfigurationProperty("defaultFtpCachePolicy", typeof(FtpCachePolicyElement), null, ConfigurationPropertyOptions.None);

		// Token: 0x04001C3E RID: 7230
		private readonly ConfigurationProperty defaultPolicyLevel = new ConfigurationProperty("defaultPolicyLevel", typeof(RequestCacheLevel), RequestCacheLevel.BypassCache, ConfigurationPropertyOptions.None);

		// Token: 0x04001C3F RID: 7231
		private readonly ConfigurationProperty disableAllCaching = new ConfigurationProperty("disableAllCaching", typeof(bool), false, ConfigurationPropertyOptions.None);

		// Token: 0x04001C40 RID: 7232
		private readonly ConfigurationProperty isPrivateCache = new ConfigurationProperty("isPrivateCache", typeof(bool), true, ConfigurationPropertyOptions.None);

		// Token: 0x04001C41 RID: 7233
		private readonly ConfigurationProperty unspecifiedMaximumAge = new ConfigurationProperty("unspecifiedMaximumAge", typeof(TimeSpan), TimeSpan.FromDays(1.0), ConfigurationPropertyOptions.None);
	}
}
