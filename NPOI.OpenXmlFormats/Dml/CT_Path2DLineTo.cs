using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x02000402 RID: 1026
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[Serializable]
	public class CT_Path2DLineTo
	{
		// Token: 0x060027B2 RID: 10162 RVA: 0x0006B34D File Offset: 0x0006954D
		public CT_Path2DLineTo()
		{
			this.ptField = new CT_AdjPoint2D();
		}

		// Token: 0x17000E41 RID: 3649
		// (get) Token: 0x060027B3 RID: 10163 RVA: 0x0006B360 File Offset: 0x00069560
		// (set) Token: 0x060027B4 RID: 10164 RVA: 0x0006B368 File Offset: 0x00069568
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

		// Token: 0x04001A30 RID: 6704
		private CT_AdjPoint2D ptField;
	}
}
