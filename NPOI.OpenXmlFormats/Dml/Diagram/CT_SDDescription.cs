using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.Diagram
{
	// Token: 0x02000084 RID: 132
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/diagram")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/diagram", IsNullable = true)]
	[DebuggerStepThrough]
	[Serializable]
	public class CT_SDDescription
	{
		// Token: 0x060004E8 RID: 1256 RVA: 0x0000B493 File Offset: 0x00009693
		public CT_SDDescription()
		{
			this.langField = "";
		}

		// Token: 0x17000211 RID: 529
		// (get) Token: 0x060004E9 RID: 1257 RVA: 0x0000B4A6 File Offset: 0x000096A6
		// (set) Token: 0x060004EA RID: 1258 RVA: 0x0000B4AE File Offset: 0x000096AE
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

		// Token: 0x17000212 RID: 530
		// (get) Token: 0x060004EB RID: 1259 RVA: 0x0000B4B7 File Offset: 0x000096B7
		// (set) Token: 0x060004EC RID: 1260 RVA: 0x0000B4BF File Offset: 0x000096BF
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

		// Token: 0x0400030B RID: 779
		private string langField;

		// Token: 0x0400030C RID: 780
		private string valField;
	}
}
