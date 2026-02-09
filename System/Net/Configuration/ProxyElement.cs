using System;
using System.ComponentModel;
using System.Configuration;

namespace System.Net.Configuration
{
	// Token: 0x0200033C RID: 828
	public sealed class ProxyElement : ConfigurationElement
	{
		// Token: 0x06001D7C RID: 7548 RVA: 0x0008BB44 File Offset: 0x00089D44
		public ProxyElement()
		{
			this.properties.Add(this.autoDetect);
			this.properties.Add(this.scriptLocation);
			this.properties.Add(this.bypassonlocal);
			this.properties.Add(this.proxyaddress);
			this.properties.Add(this.usesystemdefault);
		}

		// Token: 0x17000763 RID: 1891
		// (get) Token: 0x06001D7D RID: 7549 RVA: 0x0008BC90 File Offset: 0x00089E90
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return this.properties;
			}
		}

		// Token: 0x17000764 RID: 1892
		// (get) Token: 0x06001D7E RID: 7550 RVA: 0x0008BC98 File Offset: 0x00089E98
		// (set) Token: 0x06001D7F RID: 7551 RVA: 0x0008BCAB File Offset: 0x00089EAB
		[ConfigurationProperty("autoDetect", DefaultValue = ProxyElement.AutoDetectValues.Unspecified)]
		public ProxyElement.AutoDetectValues AutoDetect
		{
			get
			{
				return (ProxyElement.AutoDetectValues)base[this.autoDetect];
			}
			set
			{
				base[this.autoDetect] = value;
			}
		}

		// Token: 0x17000765 RID: 1893
		// (get) Token: 0x06001D80 RID: 7552 RVA: 0x0008BCBF File Offset: 0x00089EBF
		// (set) Token: 0x06001D81 RID: 7553 RVA: 0x0008BCD2 File Offset: 0x00089ED2
		[ConfigurationProperty("scriptLocation")]
		public Uri ScriptLocation
		{
			get
			{
				return (Uri)base[this.scriptLocation];
			}
			set
			{
				base[this.scriptLocation] = value;
			}
		}

		// Token: 0x17000766 RID: 1894
		// (get) Token: 0x06001D82 RID: 7554 RVA: 0x0008BCE1 File Offset: 0x00089EE1
		// (set) Token: 0x06001D83 RID: 7555 RVA: 0x0008BCF4 File Offset: 0x00089EF4
		[ConfigurationProperty("bypassonlocal", DefaultValue = ProxyElement.BypassOnLocalValues.Unspecified)]
		public ProxyElement.BypassOnLocalValues BypassOnLocal
		{
			get
			{
				return (ProxyElement.BypassOnLocalValues)base[this.bypassonlocal];
			}
			set
			{
				base[this.bypassonlocal] = value;
			}
		}

		// Token: 0x17000767 RID: 1895
		// (get) Token: 0x06001D84 RID: 7556 RVA: 0x0008BD08 File Offset: 0x00089F08
		// (set) Token: 0x06001D85 RID: 7557 RVA: 0x0008BD1B File Offset: 0x00089F1B
		[ConfigurationProperty("proxyaddress")]
		public Uri ProxyAddress
		{
			get
			{
				return (Uri)base[this.proxyaddress];
			}
			set
			{
				base[this.proxyaddress] = value;
			}
		}

		// Token: 0x17000768 RID: 1896
		// (get) Token: 0x06001D86 RID: 7558 RVA: 0x0008BD2A File Offset: 0x00089F2A
		// (set) Token: 0x06001D87 RID: 7559 RVA: 0x0008BD3D File Offset: 0x00089F3D
		[ConfigurationProperty("usesystemdefault", DefaultValue = ProxyElement.UseSystemDefaultValues.Unspecified)]
		public ProxyElement.UseSystemDefaultValues UseSystemDefault
		{
			get
			{
				return (ProxyElement.UseSystemDefaultValues)base[this.usesystemdefault];
			}
			set
			{
				base[this.usesystemdefault] = value;
			}
		}

		// Token: 0x04001C35 RID: 7221
		private ConfigurationPropertyCollection properties = new ConfigurationPropertyCollection();

		// Token: 0x04001C36 RID: 7222
		private readonly ConfigurationProperty autoDetect = new ConfigurationProperty("autoDetect", typeof(ProxyElement.AutoDetectValues), ProxyElement.AutoDetectValues.Unspecified, new EnumConverter(typeof(ProxyElement.AutoDetectValues)), null, ConfigurationPropertyOptions.None);

		// Token: 0x04001C37 RID: 7223
		private readonly ConfigurationProperty scriptLocation = new ConfigurationProperty("scriptLocation", typeof(Uri), null, new UriTypeConverter(UriKind.Absolute), null, ConfigurationPropertyOptions.None);

		// Token: 0x04001C38 RID: 7224
		private readonly ConfigurationProperty bypassonlocal = new ConfigurationProperty("bypassonlocal", typeof(ProxyElement.BypassOnLocalValues), ProxyElement.BypassOnLocalValues.Unspecified, new EnumConverter(typeof(ProxyElement.BypassOnLocalValues)), null, ConfigurationPropertyOptions.None);

		// Token: 0x04001C39 RID: 7225
		private readonly ConfigurationProperty proxyaddress = new ConfigurationProperty("proxyaddress", typeof(Uri), null, new UriTypeConverter(UriKind.Absolute), null, ConfigurationPropertyOptions.None);

		// Token: 0x04001C3A RID: 7226
		private readonly ConfigurationProperty usesystemdefault = new ConfigurationProperty("usesystemdefault", typeof(ProxyElement.UseSystemDefaultValues), ProxyElement.UseSystemDefaultValues.Unspecified, new EnumConverter(typeof(ProxyElement.UseSystemDefaultValues)), null, ConfigurationPropertyOptions.None);

		// Token: 0x020007C0 RID: 1984
		public enum BypassOnLocalValues
		{
			// Token: 0x04003452 RID: 13394
			Unspecified = -1,
			// Token: 0x04003453 RID: 13395
			False,
			// Token: 0x04003454 RID: 13396
			True
		}

		// Token: 0x020007C1 RID: 1985
		public enum UseSystemDefaultValues
		{
			// Token: 0x04003456 RID: 13398
			Unspecified = -1,
			// Token: 0x04003457 RID: 13399
			False,
			// Token: 0x04003458 RID: 13400
			True
		}

		// Token: 0x020007C2 RID: 1986
		public enum AutoDetectValues
		{
			// Token: 0x0400345A RID: 13402
			Unspecified = -1,
			// Token: 0x0400345B RID: 13403
			False,
			// Token: 0x0400345C RID: 13404
			True
		}
	}
}
