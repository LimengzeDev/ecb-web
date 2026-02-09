using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x0200016D RID: 365
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[Serializable]
	public class CT_DashStopList
	{
		// Token: 0x17000560 RID: 1376
		// (get) Token: 0x06000E36 RID: 3638 RVA: 0x0001F60A File Offset: 0x0001D80A
		// (set) Token: 0x06000E37 RID: 3639 RVA: 0x0001F612 File Offset: 0x0001D812
		[XmlElement("ds", Order = 0)]
		public List<CT_DashStop> ds
		{
			get
			{
				return this.dsField;
			}
			set
			{
				this.dsField = value;
			}
		}

		// Token: 0x04000762 RID: 1890
		private List<CT_DashStop> dsField;
	}
}
