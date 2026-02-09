using System;
using System.Configuration;

namespace System.Diagnostics
{
	// Token: 0x0200049D RID: 1181
	internal class PerfCounterSection : ConfigurationElement
	{
		// Token: 0x06002BD4 RID: 11220 RVA: 0x000C6348 File Offset: 0x000C4548
		static PerfCounterSection()
		{
			PerfCounterSection._properties = new ConfigurationPropertyCollection();
			PerfCounterSection._properties.Add(PerfCounterSection._propFileMappingSize);
		}

		// Token: 0x17000A93 RID: 2707
		// (get) Token: 0x06002BD5 RID: 11221 RVA: 0x000C6387 File Offset: 0x000C4587
		[ConfigurationProperty("filemappingsize", DefaultValue = 524288)]
		public int FileMappingSize
		{
			get
			{
				return (int)base[PerfCounterSection._propFileMappingSize];
			}
		}

		// Token: 0x17000A94 RID: 2708
		// (get) Token: 0x06002BD6 RID: 11222 RVA: 0x000C6399 File Offset: 0x000C4599
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return PerfCounterSection._properties;
			}
		}

		// Token: 0x0400267C RID: 9852
		private static readonly ConfigurationPropertyCollection _properties;

		// Token: 0x0400267D RID: 9853
		private static readonly ConfigurationProperty _propFileMappingSize = new ConfigurationProperty("filemappingsize", typeof(int), 524288, ConfigurationPropertyOptions.None);
	}
}
