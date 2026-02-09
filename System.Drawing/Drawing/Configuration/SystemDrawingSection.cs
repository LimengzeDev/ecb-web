using System;
using System.Configuration;

namespace System.Drawing.Configuration
{
	// Token: 0x02000084 RID: 132
	public sealed class SystemDrawingSection : ConfigurationSection
	{
		// Token: 0x060008C2 RID: 2242 RVA: 0x00021FD0 File Offset: 0x000201D0
		static SystemDrawingSection()
		{
			SystemDrawingSection.properties.Add(SystemDrawingSection.bitmapSuffix);
		}

		// Token: 0x17000336 RID: 822
		// (get) Token: 0x060008C3 RID: 2243 RVA: 0x00022006 File Offset: 0x00020206
		// (set) Token: 0x060008C4 RID: 2244 RVA: 0x00022018 File Offset: 0x00020218
		[ConfigurationProperty("bitmapSuffix")]
		public string BitmapSuffix
		{
			get
			{
				return (string)base[SystemDrawingSection.bitmapSuffix];
			}
			set
			{
				base[SystemDrawingSection.bitmapSuffix] = value;
			}
		}

		// Token: 0x17000337 RID: 823
		// (get) Token: 0x060008C5 RID: 2245 RVA: 0x00022026 File Offset: 0x00020226
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return SystemDrawingSection.properties;
			}
		}

		// Token: 0x0400071C RID: 1820
		private const string BitmapSuffixSectionName = "bitmapSuffix";

		// Token: 0x0400071D RID: 1821
		private static readonly ConfigurationPropertyCollection properties = new ConfigurationPropertyCollection();

		// Token: 0x0400071E RID: 1822
		private static readonly ConfigurationProperty bitmapSuffix = new ConfigurationProperty("bitmapSuffix", typeof(string), null, ConfigurationPropertyOptions.None);
	}
}
