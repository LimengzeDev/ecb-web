using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.Diagram
{
	// Token: 0x0200006A RID: 106
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/diagram")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/diagram", IsNullable = true)]
	[DebuggerStepThrough]
	[Serializable]
	public class CT_Categories
	{
		// Token: 0x060003F5 RID: 1013 RVA: 0x0000AA34 File Offset: 0x00008C34
		public CT_Categories()
		{
			this.catField = new List<CT_Category>();
		}

		// Token: 0x170001A2 RID: 418
		// (get) Token: 0x060003F6 RID: 1014 RVA: 0x0000AA47 File Offset: 0x00008C47
		// (set) Token: 0x060003F7 RID: 1015 RVA: 0x0000AA4F File Offset: 0x00008C4F
		[XmlElement("cat", Order = 0)]
		public List<CT_Category> cat
		{
			get
			{
				return this.catField;
			}
			set
			{
				this.catField = value;
			}
		}

		// Token: 0x04000288 RID: 648
		private List<CT_Category> catField;
	}
}
