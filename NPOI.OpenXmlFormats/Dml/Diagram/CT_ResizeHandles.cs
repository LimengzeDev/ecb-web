using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.Diagram
{
	// Token: 0x0200007C RID: 124
	[DebuggerStepThrough]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/diagram")]
	[DesignerCategory("code")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/diagram", IsNullable = true)]
	[Serializable]
	public class CT_ResizeHandles
	{
		// Token: 0x060004A5 RID: 1189 RVA: 0x0000B157 File Offset: 0x00009357
		public CT_ResizeHandles()
		{
			this.valField = ST_ResizeHandlesStr.rel;
		}

		// Token: 0x170001F3 RID: 499
		// (get) Token: 0x060004A6 RID: 1190 RVA: 0x0000B166 File Offset: 0x00009366
		// (set) Token: 0x060004A7 RID: 1191 RVA: 0x0000B16E File Offset: 0x0000936E
		[DefaultValue(ST_ResizeHandlesStr.rel)]
		[XmlAttribute]
		public ST_ResizeHandlesStr val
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

		// Token: 0x040002EA RID: 746
		private ST_ResizeHandlesStr valField;
	}
}
