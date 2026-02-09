using System;
using System.Configuration;

namespace System.Diagnostics
{
	// Token: 0x0200048E RID: 1166
	internal class AssertSection : ConfigurationElement
	{
		// Token: 0x06002B3C RID: 11068 RVA: 0x000C4624 File Offset: 0x000C2824
		static AssertSection()
		{
			AssertSection._properties = new ConfigurationPropertyCollection();
			AssertSection._properties.Add(AssertSection._propAssertUIEnabled);
			AssertSection._properties.Add(AssertSection._propLogFile);
		}

		// Token: 0x17000A6F RID: 2671
		// (get) Token: 0x06002B3D RID: 11069 RVA: 0x000C4698 File Offset: 0x000C2898
		[ConfigurationProperty("assertuienabled", DefaultValue = true)]
		public bool AssertUIEnabled
		{
			get
			{
				return (bool)base[AssertSection._propAssertUIEnabled];
			}
		}

		// Token: 0x17000A70 RID: 2672
		// (get) Token: 0x06002B3E RID: 11070 RVA: 0x000C46AA File Offset: 0x000C28AA
		[ConfigurationProperty("logfilename", DefaultValue = "")]
		public string LogFileName
		{
			get
			{
				return (string)base[AssertSection._propLogFile];
			}
		}

		// Token: 0x17000A71 RID: 2673
		// (get) Token: 0x06002B3F RID: 11071 RVA: 0x000C46BC File Offset: 0x000C28BC
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return AssertSection._properties;
			}
		}

		// Token: 0x0400265E RID: 9822
		private static readonly ConfigurationPropertyCollection _properties;

		// Token: 0x0400265F RID: 9823
		private static readonly ConfigurationProperty _propAssertUIEnabled = new ConfigurationProperty("assertuienabled", typeof(bool), true, ConfigurationPropertyOptions.None);

		// Token: 0x04002660 RID: 9824
		private static readonly ConfigurationProperty _propLogFile = new ConfigurationProperty("logfilename", typeof(string), string.Empty, ConfigurationPropertyOptions.None);
	}
}
