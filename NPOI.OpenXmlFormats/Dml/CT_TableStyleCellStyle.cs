using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x0200012F RID: 303
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_TableStyleCellStyle
	{
		// Token: 0x06000B94 RID: 2964 RVA: 0x00019F7F File Offset: 0x0001817F
		public CT_TableStyleCellStyle()
		{
			this.cell3DField = new CT_Cell3D();
			this.fillRefField = new CT_StyleMatrixReference();
			this.fillField = new CT_FillProperties();
			this.tcBdrField = new CT_TableCellBorderStyle();
		}

		// Token: 0x17000473 RID: 1139
		// (get) Token: 0x06000B95 RID: 2965 RVA: 0x00019FB3 File Offset: 0x000181B3
		// (set) Token: 0x06000B96 RID: 2966 RVA: 0x00019FBB File Offset: 0x000181BB
		[XmlElement(Order = 0)]
		public CT_TableCellBorderStyle tcBdr
		{
			get
			{
				return this.tcBdrField;
			}
			set
			{
				this.tcBdrField = value;
			}
		}

		// Token: 0x17000474 RID: 1140
		// (get) Token: 0x06000B97 RID: 2967 RVA: 0x00019FC4 File Offset: 0x000181C4
		// (set) Token: 0x06000B98 RID: 2968 RVA: 0x00019FCC File Offset: 0x000181CC
		[XmlElement(Order = 1)]
		public CT_FillProperties fill
		{
			get
			{
				return this.fillField;
			}
			set
			{
				this.fillField = value;
			}
		}

		// Token: 0x17000475 RID: 1141
		// (get) Token: 0x06000B99 RID: 2969 RVA: 0x00019FD5 File Offset: 0x000181D5
		// (set) Token: 0x06000B9A RID: 2970 RVA: 0x00019FDD File Offset: 0x000181DD
		[XmlElement(Order = 2)]
		public CT_StyleMatrixReference fillRef
		{
			get
			{
				return this.fillRefField;
			}
			set
			{
				this.fillRefField = value;
			}
		}

		// Token: 0x17000476 RID: 1142
		// (get) Token: 0x06000B9B RID: 2971 RVA: 0x00019FE6 File Offset: 0x000181E6
		// (set) Token: 0x06000B9C RID: 2972 RVA: 0x00019FEE File Offset: 0x000181EE
		[XmlElement(Order = 3)]
		public CT_Cell3D cell3D
		{
			get
			{
				return this.cell3DField;
			}
			set
			{
				this.cell3DField = value;
			}
		}

		// Token: 0x040005F1 RID: 1521
		private CT_TableCellBorderStyle tcBdrField;

		// Token: 0x040005F2 RID: 1522
		private CT_FillProperties fillField;

		// Token: 0x040005F3 RID: 1523
		private CT_StyleMatrixReference fillRefField;

		// Token: 0x040005F4 RID: 1524
		private CT_Cell3D cell3DField;
	}
}
