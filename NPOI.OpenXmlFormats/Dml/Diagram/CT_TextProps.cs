using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.Diagram
{
	// Token: 0x02000081 RID: 129
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/diagram")]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/diagram", IsNullable = true)]
	[Serializable]
	public class CT_TextProps
	{
		// Token: 0x060004D1 RID: 1233 RVA: 0x0000B3B0 File Offset: 0x000095B0
		public CT_TextProps()
		{
			this.sp3dField = new CT_Shape3D();
		}

		// Token: 0x17000207 RID: 519
		// (get) Token: 0x060004D2 RID: 1234 RVA: 0x0000B3C3 File Offset: 0x000095C3
		// (set) Token: 0x060004D3 RID: 1235 RVA: 0x0000B3CB File Offset: 0x000095CB
		[XmlElement(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", Order = 0)]
		public CT_Shape3D sp3d
		{
			get
			{
				return this.sp3dField;
			}
			set
			{
				this.sp3dField = value;
			}
		}

		// Token: 0x17000208 RID: 520
		// (get) Token: 0x060004D4 RID: 1236 RVA: 0x0000B3D4 File Offset: 0x000095D4
		// (set) Token: 0x060004D5 RID: 1237 RVA: 0x0000B3DC File Offset: 0x000095DC
		[XmlElement(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", Order = 1)]
		public CT_FlatText flatTx
		{
			get
			{
				return this.flatTxField;
			}
			set
			{
				this.flatTxField = value;
			}
		}

		// Token: 0x04000301 RID: 769
		private CT_Shape3D sp3dField;

		// Token: 0x04000302 RID: 770
		private CT_FlatText flatTxField;
	}
}
