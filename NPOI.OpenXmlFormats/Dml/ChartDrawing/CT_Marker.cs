using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.ChartDrawing
{
	// Token: 0x0200000D RID: 13
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chartDrawing", IsNullable = true)]
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chartDrawing")]
	[DebuggerStepThrough]
	[Serializable]
	public class CT_Marker
	{
		// Token: 0x1700002A RID: 42
		// (get) Token: 0x06000061 RID: 97 RVA: 0x0000289C File Offset: 0x00000A9C
		// (set) Token: 0x06000062 RID: 98 RVA: 0x000028A4 File Offset: 0x00000AA4
		[XmlElement(Order = 0)]
		public double x
		{
			get
			{
				return this.xField;
			}
			set
			{
				this.xField = value;
			}
		}

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x06000063 RID: 99 RVA: 0x000028AD File Offset: 0x00000AAD
		// (set) Token: 0x06000064 RID: 100 RVA: 0x000028B5 File Offset: 0x00000AB5
		[XmlElement(Order = 1)]
		public double y
		{
			get
			{
				return this.yField;
			}
			set
			{
				this.yField = value;
			}
		}

		// Token: 0x0400002A RID: 42
		private double xField;

		// Token: 0x0400002B RID: 43
		private double yField;
	}
}
