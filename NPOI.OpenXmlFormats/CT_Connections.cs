using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats
{
	// Token: 0x02000552 RID: 1362
	[DebuggerStepThrough]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main", IsNullable = true)]
	[DesignerCategory("code")]
	[Serializable]
	public class CT_Connections
	{
		// Token: 0x170013E2 RID: 5090
		// (get) Token: 0x060035F5 RID: 13813 RVA: 0x00085D3B File Offset: 0x00083F3B
		// (set) Token: 0x060035F6 RID: 13814 RVA: 0x00085D43 File Offset: 0x00083F43
		[XmlElement("connection")]
		public CT_Connection[] connection
		{
			get
			{
				return this.connectionField;
			}
			set
			{
				this.connectionField = value;
			}
		}

		// Token: 0x0400225D RID: 8797
		private CT_Connection[] connectionField;
	}
}
