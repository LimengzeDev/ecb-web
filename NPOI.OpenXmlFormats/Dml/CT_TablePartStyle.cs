using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x02000130 RID: 304
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[Serializable]
	public class CT_TablePartStyle
	{
		// Token: 0x06000B9D RID: 2973 RVA: 0x00019FF7 File Offset: 0x000181F7
		public CT_TablePartStyle()
		{
			this.tcStyleField = new CT_TableStyleCellStyle();
			this.tcTxStyleField = new CT_TableStyleTextStyle();
		}

		// Token: 0x17000477 RID: 1143
		// (get) Token: 0x06000B9E RID: 2974 RVA: 0x0001A015 File Offset: 0x00018215
		// (set) Token: 0x06000B9F RID: 2975 RVA: 0x0001A01D File Offset: 0x0001821D
		[XmlElement(Order = 0)]
		public CT_TableStyleTextStyle tcTxStyle
		{
			get
			{
				return this.tcTxStyleField;
			}
			set
			{
				this.tcTxStyleField = value;
			}
		}

		// Token: 0x17000478 RID: 1144
		// (get) Token: 0x06000BA0 RID: 2976 RVA: 0x0001A026 File Offset: 0x00018226
		// (set) Token: 0x06000BA1 RID: 2977 RVA: 0x0001A02E File Offset: 0x0001822E
		[XmlElement(Order = 1)]
		public CT_TableStyleCellStyle tcStyle
		{
			get
			{
				return this.tcStyleField;
			}
			set
			{
				this.tcStyleField = value;
			}
		}

		// Token: 0x040005F5 RID: 1525
		private CT_TableStyleTextStyle tcTxStyleField;

		// Token: 0x040005F6 RID: 1526
		private CT_TableStyleCellStyle tcStyleField;
	}
}
