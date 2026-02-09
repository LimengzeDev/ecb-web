using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.Diagram
{
	// Token: 0x0200003C RID: 60
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/diagram", IsNullable = true)]
	[DebuggerStepThrough]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/diagram")]
	[GeneratedCode("System.Xml", "4.0.30319.17379")]
	[DesignerCategory("code")]
	[Serializable]
	public class CT_CTName
	{
		// Token: 0x060002C5 RID: 709 RVA: 0x000099C3 File Offset: 0x00007BC3
		public CT_CTName()
		{
			this.langField = "";
		}

		// Token: 0x1700011A RID: 282
		// (get) Token: 0x060002C6 RID: 710 RVA: 0x000099D6 File Offset: 0x00007BD6
		// (set) Token: 0x060002C7 RID: 711 RVA: 0x000099DE File Offset: 0x00007BDE
		[XmlAttribute]
		[DefaultValue("")]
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

		// Token: 0x1700011B RID: 283
		// (get) Token: 0x060002C8 RID: 712 RVA: 0x000099E7 File Offset: 0x00007BE7
		// (set) Token: 0x060002C9 RID: 713 RVA: 0x000099EF File Offset: 0x00007BEF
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

		// Token: 0x04000134 RID: 308
		private string langField;

		// Token: 0x04000135 RID: 309
		private string valField;
	}
}
