using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.Diagram
{
	// Token: 0x02000050 RID: 80
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/diagram", IsNullable = true)]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/diagram")]
	[Serializable]
	public class CT_SampleData
	{
		// Token: 0x06000345 RID: 837 RVA: 0x00009F96 File Offset: 0x00008196
		public CT_SampleData()
		{
			this.dataModelField = new CT_DataModel();
			this.useDefField = false;
		}

		// Token: 0x17000152 RID: 338
		// (get) Token: 0x06000346 RID: 838 RVA: 0x00009FB0 File Offset: 0x000081B0
		// (set) Token: 0x06000347 RID: 839 RVA: 0x00009FB8 File Offset: 0x000081B8
		[XmlElement(Order = 0)]
		public CT_DataModel dataModel
		{
			get
			{
				return this.dataModelField;
			}
			set
			{
				this.dataModelField = value;
			}
		}

		// Token: 0x17000153 RID: 339
		// (get) Token: 0x06000348 RID: 840 RVA: 0x00009FC1 File Offset: 0x000081C1
		// (set) Token: 0x06000349 RID: 841 RVA: 0x00009FC9 File Offset: 0x000081C9
		[XmlAttribute]
		[DefaultValue(false)]
		public bool useDef
		{
			get
			{
				return this.useDefField;
			}
			set
			{
				this.useDefField = value;
			}
		}

		// Token: 0x0400017F RID: 383
		private CT_DataModel dataModelField;

		// Token: 0x04000180 RID: 384
		private bool useDefField;
	}
}
