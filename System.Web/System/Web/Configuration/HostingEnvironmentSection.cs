using System;
using System.ComponentModel;
using System.Configuration;

namespace System.Web.Configuration
{
	// Token: 0x020006EF RID: 1775
	public sealed class HostingEnvironmentSection : ConfigurationSection
	{
		// Token: 0x06005542 RID: 21826 RVA: 0x0012A4CC File Offset: 0x001286CC
		static HostingEnvironmentSection()
		{
			HostingEnvironmentSection._properties = new ConfigurationPropertyCollection();
			HostingEnvironmentSection._properties.Add(HostingEnvironmentSection._propIdleTimeout);
			HostingEnvironmentSection._properties.Add(HostingEnvironmentSection._propShutdownTimeout);
			HostingEnvironmentSection._properties.Add(HostingEnvironmentSection._propShadowCopyBinAssemblies);
			HostingEnvironmentSection._properties.Add(HostingEnvironmentSection._propUrlMetadataSlidingExpiration);
		}

		// Token: 0x1700184D RID: 6221
		// (get) Token: 0x06005544 RID: 21828 RVA: 0x0012A5F9 File Offset: 0x001287F9
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return HostingEnvironmentSection._properties;
			}
		}

		// Token: 0x1700184E RID: 6222
		// (get) Token: 0x06005545 RID: 21829 RVA: 0x0012A600 File Offset: 0x00128800
		// (set) Token: 0x06005546 RID: 21830 RVA: 0x0012A612 File Offset: 0x00128812
		[ConfigurationProperty("shutdownTimeout", DefaultValue = "00:00:30")]
		[TypeConverter(typeof(TimeSpanSecondsConverter))]
		[TimeSpanValidator(MinValueString = "00:00:00", MaxValueString = "10675199.02:48:05.4775807")]
		public TimeSpan ShutdownTimeout
		{
			get
			{
				return (TimeSpan)base[HostingEnvironmentSection._propShutdownTimeout];
			}
			set
			{
				base[HostingEnvironmentSection._propShutdownTimeout] = value;
			}
		}

		// Token: 0x1700184F RID: 6223
		// (get) Token: 0x06005547 RID: 21831 RVA: 0x0012A625 File Offset: 0x00128825
		// (set) Token: 0x06005548 RID: 21832 RVA: 0x0012A637 File Offset: 0x00128837
		[ConfigurationProperty("idleTimeout", DefaultValue = "10675199.02:48:05.4775807")]
		[TypeConverter(typeof(TimeSpanMinutesOrInfiniteConverter))]
		[TimeSpanValidator(MinValueString = "00:00:00", MaxValueString = "10675199.02:48:05.4775807")]
		public TimeSpan IdleTimeout
		{
			get
			{
				return (TimeSpan)base[HostingEnvironmentSection._propIdleTimeout];
			}
			set
			{
				base[HostingEnvironmentSection._propIdleTimeout] = value;
			}
		}

		// Token: 0x17001850 RID: 6224
		// (get) Token: 0x06005549 RID: 21833 RVA: 0x0012A64A File Offset: 0x0012884A
		// (set) Token: 0x0600554A RID: 21834 RVA: 0x0012A65C File Offset: 0x0012885C
		[ConfigurationProperty("shadowCopyBinAssemblies", DefaultValue = true)]
		public bool ShadowCopyBinAssemblies
		{
			get
			{
				return (bool)base[HostingEnvironmentSection._propShadowCopyBinAssemblies];
			}
			set
			{
				base[HostingEnvironmentSection._propShadowCopyBinAssemblies] = value;
			}
		}

		// Token: 0x17001851 RID: 6225
		// (get) Token: 0x0600554B RID: 21835 RVA: 0x0012A66F File Offset: 0x0012886F
		// (set) Token: 0x0600554C RID: 21836 RVA: 0x0012A681 File Offset: 0x00128881
		[ConfigurationProperty("urlMetadataSlidingExpiration", DefaultValue = "00:01:00")]
		[TypeConverter(typeof(InfiniteTimeSpanConverter))]
		[TimeSpanValidator(MinValueString = "00:00:00", MaxValueString = "10675199.02:48:05.4775807")]
		public TimeSpan UrlMetadataSlidingExpiration
		{
			get
			{
				return (TimeSpan)base[HostingEnvironmentSection._propUrlMetadataSlidingExpiration];
			}
			set
			{
				base[HostingEnvironmentSection._propUrlMetadataSlidingExpiration] = value;
			}
		}

		// Token: 0x04002CAD RID: 11437
		internal const int DefaultShutdownTimeout = 30;

		// Token: 0x04002CAE RID: 11438
		internal static readonly TimeSpan DefaultIdleTimeout = TimeSpan.MaxValue;

		// Token: 0x04002CAF RID: 11439
		internal static readonly TimeSpan DefaultUrlMetadataSlidingExpiration = TimeSpan.FromMinutes(1.0);

		// Token: 0x04002CB0 RID: 11440
		internal const string sectionName = "system.web/hostingEnvironment";

		// Token: 0x04002CB1 RID: 11441
		private static ConfigurationPropertyCollection _properties;

		// Token: 0x04002CB2 RID: 11442
		private static readonly ConfigurationProperty _propIdleTimeout = new ConfigurationProperty("idleTimeout", typeof(TimeSpan), HostingEnvironmentSection.DefaultIdleTimeout, StdValidatorsAndConverters.TimeSpanMinutesOrInfiniteConverter, StdValidatorsAndConverters.PositiveTimeSpanValidator, ConfigurationPropertyOptions.None);

		// Token: 0x04002CB3 RID: 11443
		private static readonly ConfigurationProperty _propShutdownTimeout = new ConfigurationProperty("shutdownTimeout", typeof(TimeSpan), TimeSpan.FromSeconds(30.0), StdValidatorsAndConverters.TimeSpanSecondsConverter, StdValidatorsAndConverters.PositiveTimeSpanValidator, ConfigurationPropertyOptions.None);

		// Token: 0x04002CB4 RID: 11444
		private static readonly ConfigurationProperty _propShadowCopyBinAssemblies = new ConfigurationProperty("shadowCopyBinAssemblies", typeof(bool), true, ConfigurationPropertyOptions.None);

		// Token: 0x04002CB5 RID: 11445
		private static readonly ConfigurationProperty _propUrlMetadataSlidingExpiration = new ConfigurationProperty("urlMetadataSlidingExpiration", typeof(TimeSpan), HostingEnvironmentSection.DefaultUrlMetadataSlidingExpiration, StdValidatorsAndConverters.InfiniteTimeSpanConverter, new TimeSpanValidator(TimeSpan.Zero, TimeSpan.MaxValue), ConfigurationPropertyOptions.None);
	}
}
