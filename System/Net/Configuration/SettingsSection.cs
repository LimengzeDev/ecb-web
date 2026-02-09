using System;
using System.Configuration;
using System.Net.Cache;

namespace System.Net.Configuration
{
	// Token: 0x0200033F RID: 831
	public sealed class SettingsSection : ConfigurationSection
	{
		// Token: 0x06001DA3 RID: 7587 RVA: 0x0008C20C File Offset: 0x0008A40C
		internal static void EnsureConfigLoaded()
		{
			try
			{
				AuthenticationManager.EnsureConfigLoaded();
				object obj = RequestCacheManager.IsCachingEnabled;
				obj = System.Net.ServicePointManager.DefaultConnectionLimit;
				obj = System.Net.ServicePointManager.Expect100Continue;
				obj = WebRequest.PrefixList;
				obj = WebRequest.InternalDefaultWebProxy;
			}
			catch
			{
			}
		}

		// Token: 0x06001DA4 RID: 7588 RVA: 0x0008C260 File Offset: 0x0008A460
		public SettingsSection()
		{
			this.properties.Add(this.httpWebRequest);
			this.properties.Add(this.ipv6);
			this.properties.Add(this.servicePointManager);
			this.properties.Add(this.socket);
			this.properties.Add(this.webProxyScript);
			this.properties.Add(this.performanceCounters);
			this.properties.Add(this.httpListener);
			this.properties.Add(this.webUtility);
			this.properties.Add(this.windowsAuthentication);
		}

		// Token: 0x1700077A RID: 1914
		// (get) Token: 0x06001DA5 RID: 7589 RVA: 0x0008C413 File Offset: 0x0008A613
		[ConfigurationProperty("httpWebRequest")]
		public HttpWebRequestElement HttpWebRequest
		{
			get
			{
				return (HttpWebRequestElement)base[this.httpWebRequest];
			}
		}

		// Token: 0x1700077B RID: 1915
		// (get) Token: 0x06001DA6 RID: 7590 RVA: 0x0008C426 File Offset: 0x0008A626
		[ConfigurationProperty("ipv6")]
		public Ipv6Element Ipv6
		{
			get
			{
				return (Ipv6Element)base[this.ipv6];
			}
		}

		// Token: 0x1700077C RID: 1916
		// (get) Token: 0x06001DA7 RID: 7591 RVA: 0x0008C439 File Offset: 0x0008A639
		[ConfigurationProperty("servicePointManager")]
		public ServicePointManagerElement ServicePointManager
		{
			get
			{
				return (ServicePointManagerElement)base[this.servicePointManager];
			}
		}

		// Token: 0x1700077D RID: 1917
		// (get) Token: 0x06001DA8 RID: 7592 RVA: 0x0008C44C File Offset: 0x0008A64C
		[ConfigurationProperty("socket")]
		public SocketElement Socket
		{
			get
			{
				return (SocketElement)base[this.socket];
			}
		}

		// Token: 0x1700077E RID: 1918
		// (get) Token: 0x06001DA9 RID: 7593 RVA: 0x0008C45F File Offset: 0x0008A65F
		[ConfigurationProperty("webProxyScript")]
		public WebProxyScriptElement WebProxyScript
		{
			get
			{
				return (WebProxyScriptElement)base[this.webProxyScript];
			}
		}

		// Token: 0x1700077F RID: 1919
		// (get) Token: 0x06001DAA RID: 7594 RVA: 0x0008C472 File Offset: 0x0008A672
		[ConfigurationProperty("performanceCounters")]
		public PerformanceCountersElement PerformanceCounters
		{
			get
			{
				return (PerformanceCountersElement)base[this.performanceCounters];
			}
		}

		// Token: 0x17000780 RID: 1920
		// (get) Token: 0x06001DAB RID: 7595 RVA: 0x0008C485 File Offset: 0x0008A685
		[ConfigurationProperty("httpListener")]
		public HttpListenerElement HttpListener
		{
			get
			{
				return (HttpListenerElement)base[this.httpListener];
			}
		}

		// Token: 0x17000781 RID: 1921
		// (get) Token: 0x06001DAC RID: 7596 RVA: 0x0008C498 File Offset: 0x0008A698
		[ConfigurationProperty("webUtility")]
		public WebUtilityElement WebUtility
		{
			get
			{
				return (WebUtilityElement)base[this.webUtility];
			}
		}

		// Token: 0x17000782 RID: 1922
		// (get) Token: 0x06001DAD RID: 7597 RVA: 0x0008C4AB File Offset: 0x0008A6AB
		[ConfigurationProperty("windowsAuthentication")]
		public WindowsAuthenticationElement WindowsAuthentication
		{
			get
			{
				return (WindowsAuthenticationElement)base[this.windowsAuthentication];
			}
		}

		// Token: 0x17000783 RID: 1923
		// (get) Token: 0x06001DAE RID: 7598 RVA: 0x0008C4BE File Offset: 0x0008A6BE
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return this.properties;
			}
		}

		// Token: 0x04001C4C RID: 7244
		private ConfigurationPropertyCollection properties = new ConfigurationPropertyCollection();

		// Token: 0x04001C4D RID: 7245
		private readonly ConfigurationProperty httpWebRequest = new ConfigurationProperty("httpWebRequest", typeof(HttpWebRequestElement), null, ConfigurationPropertyOptions.None);

		// Token: 0x04001C4E RID: 7246
		private readonly ConfigurationProperty ipv6 = new ConfigurationProperty("ipv6", typeof(Ipv6Element), null, ConfigurationPropertyOptions.None);

		// Token: 0x04001C4F RID: 7247
		private readonly ConfigurationProperty servicePointManager = new ConfigurationProperty("servicePointManager", typeof(ServicePointManagerElement), null, ConfigurationPropertyOptions.None);

		// Token: 0x04001C50 RID: 7248
		private readonly ConfigurationProperty socket = new ConfigurationProperty("socket", typeof(SocketElement), null, ConfigurationPropertyOptions.None);

		// Token: 0x04001C51 RID: 7249
		private readonly ConfigurationProperty webProxyScript = new ConfigurationProperty("webProxyScript", typeof(WebProxyScriptElement), null, ConfigurationPropertyOptions.None);

		// Token: 0x04001C52 RID: 7250
		private readonly ConfigurationProperty performanceCounters = new ConfigurationProperty("performanceCounters", typeof(PerformanceCountersElement), null, ConfigurationPropertyOptions.None);

		// Token: 0x04001C53 RID: 7251
		private readonly ConfigurationProperty httpListener = new ConfigurationProperty("httpListener", typeof(HttpListenerElement), null, ConfigurationPropertyOptions.None);

		// Token: 0x04001C54 RID: 7252
		private readonly ConfigurationProperty webUtility = new ConfigurationProperty("webUtility", typeof(WebUtilityElement), null, ConfigurationPropertyOptions.None);

		// Token: 0x04001C55 RID: 7253
		private readonly ConfigurationProperty windowsAuthentication = new ConfigurationProperty("windowsAuthentication", typeof(WindowsAuthenticationElement), null, ConfigurationPropertyOptions.None);
	}
}
