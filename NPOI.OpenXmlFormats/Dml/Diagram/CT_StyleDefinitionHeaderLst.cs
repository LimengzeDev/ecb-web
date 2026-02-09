using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.Diagram
{
	// Token: 0x02000086 RID: 134
	[DebuggerStepThrough]
	[XmlRoot("styleDefHdrLst", Namespace = "http://schemas.openxmlformats.org/drawingml/2006/diagram", IsNullable = false)]
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/diagram")]
	[Serializable]
	public class CT_StyleDefinitionHeaderLst
	{
		// Token: 0x060004FC RID: 1276 RVA: 0x0000B57A File Offset: 0x0000977A
		public CT_StyleDefinitionHeaderLst()
		{
			this.styleDefHdrField = new List<CT_StyleDefinitionHeader>();
		}

		// Token: 0x1700021A RID: 538
		// (get) Token: 0x060004FD RID: 1277 RVA: 0x0000B58D File Offset: 0x0000978D
		// (set) Token: 0x060004FE RID: 1278 RVA: 0x0000B595 File Offset: 0x00009795
		[XmlElement("styleDefHdr", Order = 0)]
		public List<CT_StyleDefinitionHeader> styleDefHdr
		{
			get
			{
				return this.styleDefHdrField;
			}
			set
			{
				this.styleDefHdrField = value;
			}
		}

		// Token: 0x04000314 RID: 788
		private List<CT_StyleDefinitionHeader> styleDefHdrField;
	}
}
