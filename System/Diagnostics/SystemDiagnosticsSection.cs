using System;
using System.Configuration;

namespace System.Diagnostics
{
	// Token: 0x020004A9 RID: 1193
	internal class SystemDiagnosticsSection : ConfigurationSection
	{
		// Token: 0x06002C2B RID: 11307 RVA: 0x000C7110 File Offset: 0x000C5310
		static SystemDiagnosticsSection()
		{
			SystemDiagnosticsSection._properties = new ConfigurationPropertyCollection();
			SystemDiagnosticsSection._properties.Add(SystemDiagnosticsSection._propAssert);
			SystemDiagnosticsSection._properties.Add(SystemDiagnosticsSection._propPerfCounters);
			SystemDiagnosticsSection._properties.Add(SystemDiagnosticsSection._propSources);
			SystemDiagnosticsSection._properties.Add(SystemDiagnosticsSection._propSharedListeners);
			SystemDiagnosticsSection._properties.Add(SystemDiagnosticsSection._propSwitches);
			SystemDiagnosticsSection._properties.Add(SystemDiagnosticsSection._propTrace);
		}

		// Token: 0x17000AB1 RID: 2737
		// (get) Token: 0x06002C2C RID: 11308 RVA: 0x000C723B File Offset: 0x000C543B
		[ConfigurationProperty("assert")]
		public AssertSection Assert
		{
			get
			{
				return (AssertSection)base[SystemDiagnosticsSection._propAssert];
			}
		}

		// Token: 0x17000AB2 RID: 2738
		// (get) Token: 0x06002C2D RID: 11309 RVA: 0x000C724D File Offset: 0x000C544D
		[ConfigurationProperty("performanceCounters")]
		public PerfCounterSection PerfCounters
		{
			get
			{
				return (PerfCounterSection)base[SystemDiagnosticsSection._propPerfCounters];
			}
		}

		// Token: 0x17000AB3 RID: 2739
		// (get) Token: 0x06002C2E RID: 11310 RVA: 0x000C725F File Offset: 0x000C545F
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return SystemDiagnosticsSection._properties;
			}
		}

		// Token: 0x17000AB4 RID: 2740
		// (get) Token: 0x06002C2F RID: 11311 RVA: 0x000C7266 File Offset: 0x000C5466
		[ConfigurationProperty("sources")]
		public SourceElementsCollection Sources
		{
			get
			{
				return (SourceElementsCollection)base[SystemDiagnosticsSection._propSources];
			}
		}

		// Token: 0x17000AB5 RID: 2741
		// (get) Token: 0x06002C30 RID: 11312 RVA: 0x000C7278 File Offset: 0x000C5478
		[ConfigurationProperty("sharedListeners")]
		public ListenerElementsCollection SharedListeners
		{
			get
			{
				return (ListenerElementsCollection)base[SystemDiagnosticsSection._propSharedListeners];
			}
		}

		// Token: 0x17000AB6 RID: 2742
		// (get) Token: 0x06002C31 RID: 11313 RVA: 0x000C728A File Offset: 0x000C548A
		[ConfigurationProperty("switches")]
		public SwitchElementsCollection Switches
		{
			get
			{
				return (SwitchElementsCollection)base[SystemDiagnosticsSection._propSwitches];
			}
		}

		// Token: 0x17000AB7 RID: 2743
		// (get) Token: 0x06002C32 RID: 11314 RVA: 0x000C729C File Offset: 0x000C549C
		[ConfigurationProperty("trace")]
		public TraceSection Trace
		{
			get
			{
				return (TraceSection)base[SystemDiagnosticsSection._propTrace];
			}
		}

		// Token: 0x06002C33 RID: 11315 RVA: 0x000C72AE File Offset: 0x000C54AE
		protected override void InitializeDefault()
		{
			this.Trace.Listeners.InitializeDefaultInternal();
		}

		// Token: 0x040026A3 RID: 9891
		private static readonly ConfigurationPropertyCollection _properties;

		// Token: 0x040026A4 RID: 9892
		private static readonly ConfigurationProperty _propAssert = new ConfigurationProperty("assert", typeof(AssertSection), new AssertSection(), ConfigurationPropertyOptions.None);

		// Token: 0x040026A5 RID: 9893
		private static readonly ConfigurationProperty _propPerfCounters = new ConfigurationProperty("performanceCounters", typeof(PerfCounterSection), new PerfCounterSection(), ConfigurationPropertyOptions.None);

		// Token: 0x040026A6 RID: 9894
		private static readonly ConfigurationProperty _propSources = new ConfigurationProperty("sources", typeof(SourceElementsCollection), new SourceElementsCollection(), ConfigurationPropertyOptions.None);

		// Token: 0x040026A7 RID: 9895
		private static readonly ConfigurationProperty _propSharedListeners = new ConfigurationProperty("sharedListeners", typeof(SharedListenerElementsCollection), new SharedListenerElementsCollection(), ConfigurationPropertyOptions.None);

		// Token: 0x040026A8 RID: 9896
		private static readonly ConfigurationProperty _propSwitches = new ConfigurationProperty("switches", typeof(SwitchElementsCollection), new SwitchElementsCollection(), ConfigurationPropertyOptions.None);

		// Token: 0x040026A9 RID: 9897
		private static readonly ConfigurationProperty _propTrace = new ConfigurationProperty("trace", typeof(TraceSection), new TraceSection(), ConfigurationPropertyOptions.None);
	}
}
