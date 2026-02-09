using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.Diagram
{
	// Token: 0x0200006D RID: 109
	[XmlRoot("layoutDefHdrLst", Namespace = "http://schemas.openxmlformats.org/drawingml/2006/diagram", IsNullable = false)]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/diagram")]
	[Serializable]
	public class CT_DiagramDefinitionHeaderLst
	{
		// Token: 0x06000420 RID: 1056 RVA: 0x0000AC6D File Offset: 0x00008E6D
		public CT_DiagramDefinitionHeaderLst()
		{
			this.layoutDefHdrField = new List<CT_DiagramDefinitionHeader>();
		}

		// Token: 0x170001B6 RID: 438
		// (get) Token: 0x06000421 RID: 1057 RVA: 0x0000AC80 File Offset: 0x00008E80
		// (set) Token: 0x06000422 RID: 1058 RVA: 0x0000AC88 File Offset: 0x00008E88
		[XmlElement("layoutDefHdr", Order = 0)]
		public List<CT_DiagramDefinitionHeader> layoutDefHdr
		{
			get
			{
				return this.layoutDefHdrField;
			}
			set
			{
				this.layoutDefHdrField = value;
			}
		}

		// Token: 0x0400029C RID: 668
		private List<CT_DiagramDefinitionHeader> layoutDefHdrField;
	}
}
