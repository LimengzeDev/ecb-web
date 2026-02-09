using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.Diagram
{
	// Token: 0x02000041 RID: 65
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/diagram", IsNullable = true)]
	[DebuggerStepThrough]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/diagram")]
	[GeneratedCode("System.Xml", "4.0.30319.17379")]
	[DesignerCategory("code")]
	[Serializable]
	public class CT_CTCategory
	{
		// Token: 0x17000127 RID: 295
		// (get) Token: 0x060002E2 RID: 738 RVA: 0x00009B29 File Offset: 0x00007D29
		// (set) Token: 0x060002E3 RID: 739 RVA: 0x00009B31 File Offset: 0x00007D31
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

		// Token: 0x17000128 RID: 296
		// (get) Token: 0x060002E4 RID: 740 RVA: 0x00009B3A File Offset: 0x00007D3A
		// (set) Token: 0x060002E5 RID: 741 RVA: 0x00009B42 File Offset: 0x00007D42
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

		// Token: 0x04000148 RID: 328
		private string typeField;

		// Token: 0x04000149 RID: 329
		private uint priField;
	}
}
