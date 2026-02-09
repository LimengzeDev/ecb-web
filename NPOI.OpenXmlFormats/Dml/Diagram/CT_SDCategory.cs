using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.Diagram
{
	// Token: 0x02000083 RID: 131
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/diagram", IsNullable = true)]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/diagram")]
	[Serializable]
	public class CT_SDCategory
	{
		// Token: 0x1700020F RID: 527
		// (get) Token: 0x060004E3 RID: 1251 RVA: 0x0000B469 File Offset: 0x00009669
		// (set) Token: 0x060004E4 RID: 1252 RVA: 0x0000B471 File Offset: 0x00009671
		[XmlAttribute(DataType = "anyURI")]
		public string type
		{
			get
			{
				return this.typeField;
			}
			set
			{
				this.typeField = value;
			}
		}

		// Token: 0x17000210 RID: 528
		// (get) Token: 0x060004E5 RID: 1253 RVA: 0x0000B47A File Offset: 0x0000967A
		// (set) Token: 0x060004E6 RID: 1254 RVA: 0x0000B482 File Offset: 0x00009682
		[XmlAttribute]
		public uint pri
		{
			get
			{
				return this.priField;
			}
			set
			{
				this.priField = value;
			}
		}

		// Token: 0x04000309 RID: 777
		private string typeField;

		// Token: 0x0400030A RID: 778
		private uint priField;
	}
}
