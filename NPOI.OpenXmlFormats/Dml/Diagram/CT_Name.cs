using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.Diagram
{
	// Token: 0x0200004D RID: 77
	[DebuggerStepThrough]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/diagram")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/diagram", IsNullable = true)]
	[DesignerCategory("code")]
	[Serializable]
	public class CT_Name
	{
		// Token: 0x06000336 RID: 822 RVA: 0x00009F02 File Offset: 0x00008102
		public CT_Name()
		{
			this.langField = "";
		}

		// Token: 0x1700014C RID: 332
		// (get) Token: 0x06000337 RID: 823 RVA: 0x00009F15 File Offset: 0x00008115
		// (set) Token: 0x06000338 RID: 824 RVA: 0x00009F1D File Offset: 0x0000811D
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

		// Token: 0x1700014D RID: 333
		// (get) Token: 0x06000339 RID: 825 RVA: 0x00009F26 File Offset: 0x00008126
		// (set) Token: 0x0600033A RID: 826 RVA: 0x00009F2E File Offset: 0x0000812E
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

		// Token: 0x04000179 RID: 377
		private string langField;

		// Token: 0x0400017A RID: 378
		private string valField;
	}
}
