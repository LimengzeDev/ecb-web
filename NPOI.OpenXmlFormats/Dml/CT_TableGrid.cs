using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x02000128 RID: 296
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[DesignerCategory("code")]
	[DebuggerStepThrough]
	[Serializable]
	public class CT_TableGrid
	{
		// Token: 0x06000B52 RID: 2898 RVA: 0x00019C81 File Offset: 0x00017E81
		public CT_TableGrid()
		{
			this.gridColField = new List<CT_TableCol>();
		}

		// Token: 0x17000455 RID: 1109
		// (get) Token: 0x06000B53 RID: 2899 RVA: 0x00019C94 File Offset: 0x00017E94
		// (set) Token: 0x06000B54 RID: 2900 RVA: 0x00019C9C File Offset: 0x00017E9C
		[XmlElement("gridCol", Order = 0)]
		public List<CT_TableCol> gridCol
		{
			get
			{
				return this.gridColField;
			}
			set
			{
				this.gridColField = value;
			}
		}

		// Token: 0x040005CF RID: 1487
		private List<CT_TableCol> gridColField;
	}
}
