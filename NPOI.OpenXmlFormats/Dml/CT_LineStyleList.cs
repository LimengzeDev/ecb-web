using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x0200015C RID: 348
	[DesignerCategory("code")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[Serializable]
	public class CT_LineStyleList
	{
		// Token: 0x06000DE8 RID: 3560 RVA: 0x0001E906 File Offset: 0x0001CB06
		public CT_LineStyleList()
		{
			this.lnField = new List<CT_LineProperties>();
		}

		// Token: 0x17000546 RID: 1350
		// (get) Token: 0x06000DE9 RID: 3561 RVA: 0x0001E919 File Offset: 0x0001CB19
		// (set) Token: 0x06000DEA RID: 3562 RVA: 0x0001E921 File Offset: 0x0001CB21
		[XmlElement("ln", Order = 0)]
		public List<CT_LineProperties> ln
		{
			get
			{
				return this.lnField;
			}
			set
			{
				this.lnField = value;
			}
		}

		// Token: 0x0400071C RID: 1820
		private List<CT_LineProperties> lnField;
	}
}
