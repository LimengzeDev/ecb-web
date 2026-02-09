using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x02000475 RID: 1141
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[Serializable]
	public class CT_ClipboardStyleSheet
	{
		// Token: 0x06002CF6 RID: 11510 RVA: 0x000765A2 File Offset: 0x000747A2
		public CT_ClipboardStyleSheet()
		{
			this.clrMapField = new CT_ColorMapping();
			this.themeElementsField = new CT_BaseStyles();
		}

		// Token: 0x1700103F RID: 4159
		// (get) Token: 0x06002CF7 RID: 11511 RVA: 0x000765C0 File Offset: 0x000747C0
		// (set) Token: 0x06002CF8 RID: 11512 RVA: 0x000765C8 File Offset: 0x000747C8
		[XmlElement(Order = 0)]
		public CT_BaseStyles themeElements
		{
			get
			{
				return this.themeElementsField;
			}
			set
			{
				this.themeElementsField = value;
			}
		}

		// Token: 0x17001040 RID: 4160
		// (get) Token: 0x06002CF9 RID: 11513 RVA: 0x000765D1 File Offset: 0x000747D1
		// (set) Token: 0x06002CFA RID: 11514 RVA: 0x000765D9 File Offset: 0x000747D9
		[XmlElement(Order = 1)]
		public CT_ColorMapping clrMap
		{
			get
			{
				return this.clrMapField;
			}
			set
			{
				this.clrMapField = value;
			}
		}

		// Token: 0x04001CB1 RID: 7345
		private CT_BaseStyles themeElementsField;

		// Token: 0x04001CB2 RID: 7346
		private CT_ColorMapping clrMapField;
	}
}
