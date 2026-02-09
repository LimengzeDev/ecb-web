using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.Diagram
{
	// Token: 0x02000087 RID: 135
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/diagram", IsNullable = true)]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/diagram")]
	[Serializable]
	public class CT_SDCategories
	{
		// Token: 0x060004FF RID: 1279 RVA: 0x0000B59E File Offset: 0x0000979E
		public CT_SDCategories()
		{
			this.catField = new List<CT_SDCategory>();
		}

		// Token: 0x1700021B RID: 539
		// (get) Token: 0x06000500 RID: 1280 RVA: 0x0000B5B1 File Offset: 0x000097B1
		// (set) Token: 0x06000501 RID: 1281 RVA: 0x0000B5B9 File Offset: 0x000097B9
		[XmlElement("cat", Order = 0)]
		public List<CT_SDCategory> cat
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

		// Token: 0x04000315 RID: 789
		private List<CT_SDCategory> catField;
	}
}
