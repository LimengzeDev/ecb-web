using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.Diagram
{
	// Token: 0x0200004E RID: 78
	[DebuggerStepThrough]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/diagram", IsNullable = true)]
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/diagram")]
	[Serializable]
	public class CT_Description
	{
		// Token: 0x0600033B RID: 827 RVA: 0x00009F37 File Offset: 0x00008137
		public CT_Description()
		{
			this.langField = "";
		}

		// Token: 0x1700014E RID: 334
		// (get) Token: 0x0600033C RID: 828 RVA: 0x00009F4A File Offset: 0x0000814A
		// (set) Token: 0x0600033D RID: 829 RVA: 0x00009F52 File Offset: 0x00008152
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

		// Token: 0x1700014F RID: 335
		// (get) Token: 0x0600033E RID: 830 RVA: 0x00009F5B File Offset: 0x0000815B
		// (set) Token: 0x0600033F RID: 831 RVA: 0x00009F63 File Offset: 0x00008163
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

		// Token: 0x0400017B RID: 379
		private string langField;

		// Token: 0x0400017C RID: 380
		private string valField;
	}
}
