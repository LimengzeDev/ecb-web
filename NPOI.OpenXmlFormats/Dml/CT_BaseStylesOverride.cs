using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x02000474 RID: 1140
	[DebuggerStepThrough]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[XmlRoot("themeOverride", Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = false)]
	[DesignerCategory("code")]
	[Serializable]
	public class CT_BaseStylesOverride
	{
		// Token: 0x06002CEF RID: 11503 RVA: 0x00076546 File Offset: 0x00074746
		public CT_BaseStylesOverride()
		{
			this.fmtSchemeField = new CT_StyleMatrix();
			this.fontSchemeField = new CT_FontScheme();
			this.clrSchemeField = new CT_ColorScheme();
		}

		// Token: 0x1700103C RID: 4156
		// (get) Token: 0x06002CF0 RID: 11504 RVA: 0x0007656F File Offset: 0x0007476F
		// (set) Token: 0x06002CF1 RID: 11505 RVA: 0x00076577 File Offset: 0x00074777
		[XmlElement(Order = 0)]
		public CT_ColorScheme clrScheme
		{
			get
			{
				return this.clrSchemeField;
			}
			set
			{
				this.clrSchemeField = value;
			}
		}

		// Token: 0x1700103D RID: 4157
		// (get) Token: 0x06002CF2 RID: 11506 RVA: 0x00076580 File Offset: 0x00074780
		// (set) Token: 0x06002CF3 RID: 11507 RVA: 0x00076588 File Offset: 0x00074788
		[XmlElement(Order = 1)]
		public CT_FontScheme fontScheme
		{
			get
			{
				return this.fontSchemeField;
			}
			set
			{
				this.fontSchemeField = value;
			}
		}

		// Token: 0x1700103E RID: 4158
		// (get) Token: 0x06002CF4 RID: 11508 RVA: 0x00076591 File Offset: 0x00074791
		// (set) Token: 0x06002CF5 RID: 11509 RVA: 0x00076599 File Offset: 0x00074799
		[XmlElement(Order = 2)]
		public CT_StyleMatrix fmtScheme
		{
			get
			{
				return this.fmtSchemeField;
			}
			set
			{
				this.fmtSchemeField = value;
			}
		}

		// Token: 0x04001CAE RID: 7342
		private CT_ColorScheme clrSchemeField;

		// Token: 0x04001CAF RID: 7343
		private CT_FontScheme fontSchemeField;

		// Token: 0x04001CB0 RID: 7344
		private CT_StyleMatrix fmtSchemeField;
	}
}
