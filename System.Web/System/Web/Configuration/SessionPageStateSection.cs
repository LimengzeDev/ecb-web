using System;
using System.Configuration;

namespace System.Web.Configuration
{
	// Token: 0x02000751 RID: 1873
	public sealed class SessionPageStateSection : ConfigurationSection
	{
		// Token: 0x06005A44 RID: 23108 RVA: 0x0013A7C8 File Offset: 0x001389C8
		static SessionPageStateSection()
		{
			SessionPageStateSection._properties = new ConfigurationPropertyCollection();
			SessionPageStateSection._properties.Add(SessionPageStateSection._propHistorySize);
		}

		// Token: 0x17001A39 RID: 6713
		// (get) Token: 0x06005A45 RID: 23109 RVA: 0x0013A815 File Offset: 0x00138A15
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return SessionPageStateSection._properties;
			}
		}

		// Token: 0x17001A3A RID: 6714
		// (get) Token: 0x06005A46 RID: 23110 RVA: 0x0013A81C File Offset: 0x00138A1C
		// (set) Token: 0x06005A47 RID: 23111 RVA: 0x0013A82E File Offset: 0x00138A2E
		[ConfigurationProperty("historySize", DefaultValue = 9)]
		[IntegerValidator(MinValue = 1)]
		public int HistorySize
		{
			get
			{
				return (int)base[SessionPageStateSection._propHistorySize];
			}
			set
			{
				base[SessionPageStateSection._propHistorySize] = value;
			}
		}

		// Token: 0x04002FCF RID: 12239
		private static ConfigurationPropertyCollection _properties;

		// Token: 0x04002FD0 RID: 12240
		public const int DefaultHistorySize = 9;

		// Token: 0x04002FD1 RID: 12241
		private static readonly ConfigurationProperty _propHistorySize = new ConfigurationProperty("historySize", typeof(int), 9, null, StdValidatorsAndConverters.NonZeroPositiveIntegerValidator, ConfigurationPropertyOptions.None);
	}
}
