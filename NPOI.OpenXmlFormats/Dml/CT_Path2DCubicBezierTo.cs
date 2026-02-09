using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x020003F6 RID: 1014
	[DesignerCategory("code")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[DebuggerStepThrough]
	[Serializable]
	public class CT_Path2DCubicBezierTo
	{
		// Token: 0x17000E23 RID: 3619
		// (get) Token: 0x0600275E RID: 10078 RVA: 0x0006ABAD File Offset: 0x00068DAD
		// (set) Token: 0x0600275F RID: 10079 RVA: 0x0006ABB5 File Offset: 0x00068DB5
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

		// Token: 0x04001A12 RID: 6674
		private CT_AdjPoint2D[] ptField;
	}
}
