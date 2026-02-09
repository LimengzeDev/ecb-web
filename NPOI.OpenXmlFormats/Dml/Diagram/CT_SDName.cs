using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.Diagram
{
	// Token: 0x02000080 RID: 128
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/diagram", IsNullable = true)]
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/diagram")]
	[DebuggerStepThrough]
	[Serializable]
	public class CT_SDName
	{
		// Token: 0x060004CC RID: 1228 RVA: 0x0000B37B File Offset: 0x0000957B
		public CT_SDName()
		{
			this.langField = "";
		}

		// Token: 0x17000205 RID: 517
		// (get) Token: 0x060004CD RID: 1229 RVA: 0x0000B38E File Offset: 0x0000958E
		// (set) Token: 0x060004CE RID: 1230 RVA: 0x0000B396 File Offset: 0x00009596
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

		// Token: 0x17000206 RID: 518
		// (get) Token: 0x060004CF RID: 1231 RVA: 0x0000B39F File Offset: 0x0000959F
		// (set) Token: 0x060004D0 RID: 1232 RVA: 0x0000B3A7 File Offset: 0x000095A7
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

		// Token: 0x040002FF RID: 767
		private string langField;

		// Token: 0x04000300 RID: 768
		private string valField;
	}
}
