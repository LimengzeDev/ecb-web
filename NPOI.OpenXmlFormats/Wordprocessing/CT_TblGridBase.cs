using System;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x02000656 RID: 1622
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[XmlInclude(typeof(CT_TblGrid))]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_TblGridBase
	{
		// Token: 0x06004477 RID: 17527 RVA: 0x000A3E33 File Offset: 0x000A2033
		public CT_TblGridBase()
		{
			this.gridColField = new List<CT_TblGridCol>();
		}

		// Token: 0x17001A11 RID: 6673
		// (get) Token: 0x06004478 RID: 17528 RVA: 0x000A3E46 File Offset: 0x000A2046
		// (set) Token: 0x06004479 RID: 17529 RVA: 0x000A3E4E File Offset: 0x000A204E
		[XmlElement("gridCol", Order = 0)]
		public List<CT_TblGridCol> gridCol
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

		// Token: 0x04002B43 RID: 11075
		private List<CT_TblGridCol> gridColField;
	}
}
