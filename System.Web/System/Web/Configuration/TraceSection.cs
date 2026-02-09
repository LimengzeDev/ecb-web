using System;
using System.Configuration;

namespace System.Web.Configuration
{
	// Token: 0x02000761 RID: 1889
	public sealed class TraceSection : ConfigurationSection
	{
		// Token: 0x06005B15 RID: 23317 RVA: 0x0013C464 File Offset: 0x0013A664
		static TraceSection()
		{
			TraceSection._properties = new ConfigurationPropertyCollection();
			TraceSection._properties.Add(TraceSection._propEnabled);
			TraceSection._properties.Add(TraceSection._propLocalOnly);
			TraceSection._properties.Add(TraceSection._propMostRecent);
			TraceSection._properties.Add(TraceSection._propPageOutput);
			TraceSection._properties.Add(TraceSection._propRequestLimit);
			TraceSection._properties.Add(TraceSection._propMode);
			TraceSection._properties.Add(TraceSection._writeToDiagnosticTrace);
		}

		// Token: 0x17001AA8 RID: 6824
		// (get) Token: 0x06005B17 RID: 23319 RVA: 0x0013C5CB File Offset: 0x0013A7CB
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return TraceSection._properties;
			}
		}

		// Token: 0x17001AA9 RID: 6825
		// (get) Token: 0x06005B18 RID: 23320 RVA: 0x0013C5D2 File Offset: 0x0013A7D2
		// (set) Token: 0x06005B19 RID: 23321 RVA: 0x0013C5E4 File Offset: 0x0013A7E4
		[ConfigurationProperty("enabled", DefaultValue = false)]
		public bool Enabled
		{
			get
			{
				return (bool)base[TraceSection._propEnabled];
			}
			set
			{
				base[TraceSection._propEnabled] = value;
			}
		}

		// Token: 0x17001AAA RID: 6826
		// (get) Token: 0x06005B1A RID: 23322 RVA: 0x0013C5F7 File Offset: 0x0013A7F7
		// (set) Token: 0x06005B1B RID: 23323 RVA: 0x0013C609 File Offset: 0x0013A809
		[ConfigurationProperty("mostRecent", DefaultValue = false)]
		public bool MostRecent
		{
			get
			{
				return (bool)base[TraceSection._propMostRecent];
			}
			set
			{
				base[TraceSection._propMostRecent] = value;
			}
		}

		// Token: 0x17001AAB RID: 6827
		// (get) Token: 0x06005B1C RID: 23324 RVA: 0x0013C61C File Offset: 0x0013A81C
		// (set) Token: 0x06005B1D RID: 23325 RVA: 0x0013C62E File Offset: 0x0013A82E
		[ConfigurationProperty("localOnly", DefaultValue = true)]
		public bool LocalOnly
		{
			get
			{
				return (bool)base[TraceSection._propLocalOnly];
			}
			set
			{
				base[TraceSection._propLocalOnly] = value;
			}
		}

		// Token: 0x17001AAC RID: 6828
		// (get) Token: 0x06005B1E RID: 23326 RVA: 0x0013C641 File Offset: 0x0013A841
		// (set) Token: 0x06005B1F RID: 23327 RVA: 0x0013C653 File Offset: 0x0013A853
		[ConfigurationProperty("pageOutput", DefaultValue = false)]
		public bool PageOutput
		{
			get
			{
				return (bool)base[TraceSection._propPageOutput];
			}
			set
			{
				base[TraceSection._propPageOutput] = value;
			}
		}

		// Token: 0x17001AAD RID: 6829
		// (get) Token: 0x06005B20 RID: 23328 RVA: 0x0013C666 File Offset: 0x0013A866
		// (set) Token: 0x06005B21 RID: 23329 RVA: 0x0013C678 File Offset: 0x0013A878
		[ConfigurationProperty("requestLimit", DefaultValue = 10)]
		[IntegerValidator(MinValue = 0)]
		public int RequestLimit
		{
			get
			{
				return (int)base[TraceSection._propRequestLimit];
			}
			set
			{
				base[TraceSection._propRequestLimit] = value;
			}
		}

		// Token: 0x17001AAE RID: 6830
		// (get) Token: 0x06005B22 RID: 23330 RVA: 0x0013C68B File Offset: 0x0013A88B
		// (set) Token: 0x06005B23 RID: 23331 RVA: 0x0013C69D File Offset: 0x0013A89D
		[ConfigurationProperty("traceMode", DefaultValue = TraceDisplayMode.SortByTime)]
		public TraceDisplayMode TraceMode
		{
			get
			{
				return (TraceDisplayMode)base[TraceSection._propMode];
			}
			set
			{
				base[TraceSection._propMode] = value;
			}
		}

		// Token: 0x17001AAF RID: 6831
		// (get) Token: 0x06005B24 RID: 23332 RVA: 0x0013C6B0 File Offset: 0x0013A8B0
		// (set) Token: 0x06005B25 RID: 23333 RVA: 0x0013C6C2 File Offset: 0x0013A8C2
		[ConfigurationProperty("writeToDiagnosticsTrace", DefaultValue = false)]
		public bool WriteToDiagnosticsTrace
		{
			get
			{
				return (bool)base[TraceSection._writeToDiagnosticTrace];
			}
			set
			{
				base[TraceSection._writeToDiagnosticTrace] = value;
			}
		}

		// Token: 0x0400301A RID: 12314
		private static ConfigurationPropertyCollection _properties;

		// Token: 0x0400301B RID: 12315
		private static readonly ConfigurationProperty _propEnabled = new ConfigurationProperty("enabled", typeof(bool), false, ConfigurationPropertyOptions.None);

		// Token: 0x0400301C RID: 12316
		private static readonly ConfigurationProperty _propLocalOnly = new ConfigurationProperty("localOnly", typeof(bool), true, ConfigurationPropertyOptions.None);

		// Token: 0x0400301D RID: 12317
		private static readonly ConfigurationProperty _propMostRecent = new ConfigurationProperty("mostRecent", typeof(bool), false, ConfigurationPropertyOptions.None);

		// Token: 0x0400301E RID: 12318
		private static readonly ConfigurationProperty _propPageOutput = new ConfigurationProperty("pageOutput", typeof(bool), false, ConfigurationPropertyOptions.None);

		// Token: 0x0400301F RID: 12319
		private static readonly ConfigurationProperty _propRequestLimit = new ConfigurationProperty("requestLimit", typeof(int), 10, null, StdValidatorsAndConverters.PositiveIntegerValidator, ConfigurationPropertyOptions.None);

		// Token: 0x04003020 RID: 12320
		private static readonly ConfigurationProperty _propMode = new ConfigurationProperty("traceMode", typeof(TraceDisplayMode), TraceDisplayMode.SortByTime, ConfigurationPropertyOptions.None);

		// Token: 0x04003021 RID: 12321
		private static readonly ConfigurationProperty _writeToDiagnosticTrace = new ConfigurationProperty("writeToDiagnosticsTrace", typeof(bool), false, ConfigurationPropertyOptions.None);
	}
}
