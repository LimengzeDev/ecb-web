using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x020003F8 RID: 1016
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[Serializable]
	public class CT_Path2DQuadBezierTo
	{
		// Token: 0x17000E26 RID: 3622
		// (get) Token: 0x06002768 RID: 10088 RVA: 0x0006AC9E File Offset: 0x00068E9E
		// (set) Token: 0x06002769 RID: 10089 RVA: 0x0006ACA6 File Offset: 0x00068EA6
		[XmlElement("pt", Order = 0)]
		public CT_AdjPoint2D[] pt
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

		// Token: 0x04001A15 RID: 6677
		private CT_AdjPoint2D[] ptField;
	}
}
