using System;
using System.Configuration;
using System.Net.Cache;
using System.Xml;

namespace System.Net.Configuration
{
	// Token: 0x02000334 RID: 820
	public sealed class HttpCachePolicyElement : ConfigurationElement
	{
		// Token: 0x06001D4E RID: 7502 RVA: 0x0008B630 File Offset: 0x00089830
		public HttpCachePolicyElement()
		{
			this.properties.Add(this.maximumAge);
			this.properties.Add(this.maximumStale);
			this.properties.Add(this.minimumFresh);
			this.properties.Add(this.policyLevel);
		}

		// Token: 0x1700074B RID: 1867
		// (get) Token: 0x06001D4F RID: 7503 RVA: 0x0008B722 File Offset: 0x00089922
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return this.properties;
			}
		}

		// Token: 0x1700074C RID: 1868
		// (get) Token: 0x06001D50 RID: 7504 RVA: 0x0008B72A File Offset: 0x0008992A
		// (set) Token: 0x06001D51 RID: 7505 RVA: 0x0008B73D File Offset: 0x0008993D
		[ConfigurationProperty("maximumAge", DefaultValue = "10675199.02:48:05.4775807")]
		public TimeSpan MaximumAge
		{
			get
			{
				return (TimeSpan)base[this.maximumAge];
			}
			set
			{
				base[this.maximumAge] = value;
			}
		}

		// Token: 0x1700074D RID: 1869
		// (get) Token: 0x06001D52 RID: 7506 RVA: 0x0008B751 File Offset: 0x00089951
		// (set) Token: 0x06001D53 RID: 7507 RVA: 0x0008B764 File Offset: 0x00089964
		[ConfigurationProperty("maximumStale", DefaultValue = "-10675199.02:48:05.4775808")]
		public TimeSpan MaximumStale
		{
			get
			{
				return (TimeSpan)base[this.maximumStale];
			}
			set
			{
				base[this.maximumStale] = value;
			}
		}

		// Token: 0x1700074E RID: 1870
		// (get) Token: 0x06001D54 RID: 7508 RVA: 0x0008B778 File Offset: 0x00089978
		// (set) Token: 0x06001D55 RID: 7509 RVA: 0x0008B78B File Offset: 0x0008998B
		[ConfigurationProperty("minimumFresh", DefaultValue = "-10675199.02:48:05.4775808")]
		public TimeSpan MinimumFresh
		{
			get
			{
				return (TimeSpan)base[this.minimumFresh];
			}
			set
			{
				base[this.minimumFresh] = value;
			}
		}

		// Token: 0x1700074F RID: 1871
		// (get) Token: 0x06001D56 RID: 7510 RVA: 0x0008B79F File Offset: 0x0008999F
		// (set) Token: 0x06001D57 RID: 7511 RVA: 0x0008B7B2 File Offset: 0x000899B2
		[ConfigurationProperty("policyLevel", IsRequired = true, DefaultValue = HttpRequestCacheLevel.Default)]
		public HttpRequestCacheLevel PolicyLevel
		{
			get
			{
				return (HttpRequestCacheLevel)base[this.policyLevel];
			}
			set
			{
				base[this.policyLevel] = value;
			}
		}

		// Token: 0x06001D58 RID: 7512 RVA: 0x0008B7C6 File Offset: 0x000899C6
		protected override void DeserializeElement(XmlReader reader, bool serializeCollectionKey)
		{
			this.wasReadFromConfig = true;
			base.DeserializeElement(reader, serializeCollectionKey);
		}

		// Token: 0x06001D59 RID: 7513 RVA: 0x0008B7D8 File Offset: 0x000899D8
		protected override void Reset(ConfigurationElement parentElement)
		{
			if (parentElement != null)
			{
				HttpCachePolicyElement httpCachePolicyElement = (HttpCachePolicyElement)parentElement;
				this.wasReadFromConfig = httpCachePolicyElement.wasReadFromConfig;
			}
			base.Reset(parentElement);
		}

		// Token: 0x17000750 RID: 1872
		// (get) Token: 0x06001D5A RID: 7514 RVA: 0x0008B802 File Offset: 0x00089A02
		internal bool WasReadFromConfig
		{
			get
			{
				return this.wasReadFromConfig;
			}
		}

		// Token: 0x04001C25 RID: 7205
		private bool wasReadFromConfig;

		// Token: 0x04001C26 RID: 7206
		private ConfigurationPropertyCollection properties = new ConfigurationPropertyCollection();

		// Token: 0x04001C27 RID: 7207
		private readonly ConfigurationProperty maximumAge = new ConfigurationProperty("maximumAge", typeof(TimeSpan), TimeSpan.MaxValue, ConfigurationPropertyOptions.None);

		// Token: 0x04001C28 RID: 7208
		private readonly ConfigurationProperty maximumStale = new ConfigurationProperty("maximumStale", typeof(TimeSpan), TimeSpan.MinValue, ConfigurationPropertyOptions.None);

		// Token: 0x04001C29 RID: 7209
		private readonly ConfigurationProperty minimumFresh = new ConfigurationProperty("minimumFresh", typeof(TimeSpan), TimeSpan.MinValue, ConfigurationPropertyOptions.None);

		// Token: 0x04001C2A RID: 7210
		private readonly ConfigurationProperty policyLevel = new ConfigurationProperty("policyLevel", typeof(HttpRequestCacheLevel), HttpRequestCacheLevel.Default, ConfigurationPropertyOptions.None);
	}
}
