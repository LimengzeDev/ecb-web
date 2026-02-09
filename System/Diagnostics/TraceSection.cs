using System;
using System.Configuration;

namespace System.Diagnostics
{
	// Token: 0x020004B4 RID: 1204
	internal class TraceSection : ConfigurationElement
	{
		// Token: 0x06002CF2 RID: 11506 RVA: 0x000C9AF8 File Offset: 0x000C7CF8
		static TraceSection()
		{
			TraceSection._properties = new ConfigurationPropertyCollection();
			TraceSection._properties.Add(TraceSection._propListeners);
			TraceSection._properties.Add(TraceSection._propAutoFlush);
			TraceSection._properties.Add(TraceSection._propIndentSize);
			TraceSection._properties.Add(TraceSection._propUseGlobalLock);
		}

		// Token: 0x17000ADC RID: 2780
		// (get) Token: 0x06002CF3 RID: 11507 RVA: 0x000C9BCA File Offset: 0x000C7DCA
		[ConfigurationProperty("autoflush", DefaultValue = false)]
		public bool AutoFlush
		{
			get
			{
				return (bool)base[TraceSection._propAutoFlush];
			}
		}

		// Token: 0x17000ADD RID: 2781
		// (get) Token: 0x06002CF4 RID: 11508 RVA: 0x000C9BDC File Offset: 0x000C7DDC
		[ConfigurationProperty("indentsize", DefaultValue = 4)]
		public int IndentSize
		{
			get
			{
				return (int)base[TraceSection._propIndentSize];
			}
		}

		// Token: 0x17000ADE RID: 2782
		// (get) Token: 0x06002CF5 RID: 11509 RVA: 0x000C9BEE File Offset: 0x000C7DEE
		[ConfigurationProperty("listeners")]
		public ListenerElementsCollection Listeners
		{
			get
			{
				return (ListenerElementsCollection)base[TraceSection._propListeners];
			}
		}

		// Token: 0x17000ADF RID: 2783
		// (get) Token: 0x06002CF6 RID: 11510 RVA: 0x000C9C00 File Offset: 0x000C7E00
		[ConfigurationProperty("useGlobalLock", DefaultValue = true)]
		public bool UseGlobalLock
		{
			get
			{
				return (bool)base[TraceSection._propUseGlobalLock];
			}
		}

		// Token: 0x17000AE0 RID: 2784
		// (get) Token: 0x06002CF7 RID: 11511 RVA: 0x000C9C12 File Offset: 0x000C7E12
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return TraceSection._properties;
			}
		}

		// Token: 0x040026DE RID: 9950
		private static readonly ConfigurationPropertyCollection _properties;

		// Token: 0x040026DF RID: 9951
		private static readonly ConfigurationProperty _propListeners = new ConfigurationProperty("listeners", typeof(ListenerElementsCollection), new ListenerElementsCollection(), ConfigurationPropertyOptions.None);

		// Token: 0x040026E0 RID: 9952
		private static readonly ConfigurationProperty _propAutoFlush = new ConfigurationProperty("autoflush", typeof(bool), false, ConfigurationPropertyOptions.None);

		// Token: 0x040026E1 RID: 9953
		private static readonly ConfigurationProperty _propIndentSize = new ConfigurationProperty("indentsize", typeof(int), 4, ConfigurationPropertyOptions.None);

		// Token: 0x040026E2 RID: 9954
		private static readonly ConfigurationProperty _propUseGlobalLock = new ConfigurationProperty("useGlobalLock", typeof(bool), true, ConfigurationPropertyOptions.None);
	}
}
