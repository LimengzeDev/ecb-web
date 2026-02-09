using System;
using System.Configuration;

namespace System.Web.Configuration
{
	// Token: 0x0200077D RID: 1917
	public sealed class XhtmlConformanceSection : ConfigurationSection
	{
		// Token: 0x06005C36 RID: 23606 RVA: 0x0013F1D1 File Offset: 0x0013D3D1
		static XhtmlConformanceSection()
		{
			XhtmlConformanceSection._properties = new ConfigurationPropertyCollection();
			XhtmlConformanceSection._properties.Add(XhtmlConformanceSection._propMode);
		}

		// Token: 0x17001AFD RID: 6909
		// (get) Token: 0x06005C37 RID: 23607 RVA: 0x0013F20C File Offset: 0x0013D40C
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return XhtmlConformanceSection._properties;
			}
		}

		// Token: 0x17001AFE RID: 6910
		// (get) Token: 0x06005C38 RID: 23608 RVA: 0x0013F213 File Offset: 0x0013D413
		// (set) Token: 0x06005C39 RID: 23609 RVA: 0x0013F225 File Offset: 0x0013D425
		[ConfigurationProperty("mode", DefaultValue = XhtmlConformanceMode.Transitional)]
		public XhtmlConformanceMode Mode
		{
			get
			{
				return (XhtmlConformanceMode)base[XhtmlConformanceSection._propMode];
			}
			set
			{
				base[XhtmlConformanceSection._propMode] = value;
			}
		}

		// Token: 0x0400307F RID: 12415
		private static ConfigurationPropertyCollection _properties;

		// Token: 0x04003080 RID: 12416
		internal const XhtmlConformanceMode DefaultMode = XhtmlConformanceMode.Transitional;

		// Token: 0x04003081 RID: 12417
		private static readonly ConfigurationProperty _propMode = new ConfigurationProperty("mode", typeof(XhtmlConformanceMode), XhtmlConformanceMode.Transitional, ConfigurationPropertyOptions.None);
	}
}
