using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.Diagram
{
	// Token: 0x02000063 RID: 99
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/diagram")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/diagram", IsNullable = true)]
	[Serializable]
	public class CT_Adj
	{
		// Token: 0x17000194 RID: 404
		// (get) Token: 0x060003D5 RID: 981 RVA: 0x0000A8AC File Offset: 0x00008AAC
		// (set) Token: 0x060003D6 RID: 982 RVA: 0x0000A8B4 File Offset: 0x00008AB4
		[XmlAttribute]
		public uint idx
		{
			get
			{
				return this.idxField;
			}
			set
			{
				this.idxField = value;
			}
		}

		// Token: 0x17000195 RID: 405
		// (get) Token: 0x060003D7 RID: 983 RVA: 0x0000A8BD File Offset: 0x00008ABD
		// (set) Token: 0x060003D8 RID: 984 RVA: 0x0000A8C5 File Offset: 0x00008AC5
		[XmlAttribute]
		public double val
		{
			get
			{
				return this.valField;
			}
			set
			{
				this.valField = value;
			}
		}

		// Token: 0x04000267 RID: 615
		private uint idxField;

		// Token: 0x04000268 RID: 616
		private double valField;
	}
}
