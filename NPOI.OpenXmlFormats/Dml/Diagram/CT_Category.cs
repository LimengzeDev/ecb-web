using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.Diagram
{
	// Token: 0x0200004F RID: 79
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/diagram", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/diagram")]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[Serializable]
	public class CT_Category
	{
		// Token: 0x17000150 RID: 336
		// (get) Token: 0x06000340 RID: 832 RVA: 0x00009F6C File Offset: 0x0000816C
		// (set) Token: 0x06000341 RID: 833 RVA: 0x00009F74 File Offset: 0x00008174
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

		// Token: 0x17000151 RID: 337
		// (get) Token: 0x06000342 RID: 834 RVA: 0x00009F7D File Offset: 0x0000817D
		// (set) Token: 0x06000343 RID: 835 RVA: 0x00009F85 File Offset: 0x00008185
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

		// Token: 0x0400017D RID: 381
		private string typeField;

		// Token: 0x0400017E RID: 382
		private uint priField;
	}
}
