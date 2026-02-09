using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.Diagram
{
	// Token: 0x02000042 RID: 66
	[GeneratedCode("System.Xml", "4.0.30319.17379")]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/diagram")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/diagram", IsNullable = true)]
	[Serializable]
	public class CT_CTDescription
	{
		// Token: 0x060002E7 RID: 743 RVA: 0x00009B53 File Offset: 0x00007D53
		public CT_CTDescription()
		{
			this.langField = "";
		}

		// Token: 0x17000129 RID: 297
		// (get) Token: 0x060002E8 RID: 744 RVA: 0x00009B66 File Offset: 0x00007D66
		// (set) Token: 0x060002E9 RID: 745 RVA: 0x00009B6E File Offset: 0x00007D6E
		[DefaultValue("")]
		[XmlAttribute]
		public string lang
		{
			get
			{
				return this.langField;
			}
			set
			{
				this.langField = value;
			}
		}

		// Token: 0x1700012A RID: 298
		// (get) Token: 0x060002EA RID: 746 RVA: 0x00009B77 File Offset: 0x00007D77
		// (set) Token: 0x060002EB RID: 747 RVA: 0x00009B7F File Offset: 0x00007D7F
		[XmlAttribute]
		public string val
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

		// Token: 0x0400014A RID: 330
		private string langField;

		// Token: 0x0400014B RID: 331
		private string valField;
	}
}
