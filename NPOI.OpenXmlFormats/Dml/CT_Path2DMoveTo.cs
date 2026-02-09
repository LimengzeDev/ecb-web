using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x02000401 RID: 1025
	[DebuggerStepThrough]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[DesignerCategory("code")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_Path2DMoveTo
	{
		// Token: 0x060027AF RID: 10159 RVA: 0x0006B329 File Offset: 0x00069529
		public CT_Path2DMoveTo()
		{
			this.ptField = new CT_AdjPoint2D();
		}

		// Token: 0x17000E40 RID: 3648
		// (get) Token: 0x060027B0 RID: 10160 RVA: 0x0006B33C File Offset: 0x0006953C
		// (set) Token: 0x060027B1 RID: 10161 RVA: 0x0006B344 File Offset: 0x00069544
		[XmlElement(Order = 0)]
		public CT_AdjPoint2D pt
		{
			get
			{
				return this.ptField;
			}
			set
			{
				this.ptField = value;
			}
		}

		// Token: 0x04001A2F RID: 6703
		private CT_AdjPoint2D ptField;
	}
}
