using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.Diagram
{
	// Token: 0x02000053 RID: 83
	[DesignerCategory("code")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/diagram", IsNullable = true)]
	[DebuggerStepThrough]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/diagram")]
	[Serializable]
	public class CT_Parameter
	{
		// Token: 0x1700015D RID: 349
		// (get) Token: 0x0600035E RID: 862 RVA: 0x0000A0C0 File Offset: 0x000082C0
		// (set) Token: 0x0600035F RID: 863 RVA: 0x0000A0C8 File Offset: 0x000082C8
		[XmlAttribute]
		public ST_ParameterId type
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

		// Token: 0x1700015E RID: 350
		// (get) Token: 0x06000360 RID: 864 RVA: 0x0000A0D1 File Offset: 0x000082D1
		// (set) Token: 0x06000361 RID: 865 RVA: 0x0000A0D9 File Offset: 0x000082D9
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

		// Token: 0x0400018A RID: 394
		private ST_ParameterId typeField;

		// Token: 0x0400018B RID: 395
		private string valField;
	}
}
