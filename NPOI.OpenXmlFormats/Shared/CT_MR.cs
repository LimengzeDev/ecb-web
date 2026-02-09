using System;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Shared
{
	// Token: 0x020001D7 RID: 471
	[XmlType(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math", IsNullable = true)]
	[Serializable]
	public class CT_MR
	{
		// Token: 0x06001162 RID: 4450 RVA: 0x000283B1 File Offset: 0x000265B1
		public CT_MR()
		{
			this.eField = new List<CT_OMathArg>();
		}

		// Token: 0x1700067F RID: 1663
		// (get) Token: 0x06001163 RID: 4451 RVA: 0x000283C4 File Offset: 0x000265C4
		// (set) Token: 0x06001164 RID: 4452 RVA: 0x000283CC File Offset: 0x000265CC
		[XmlElement("e", Order = 0)]
		public List<CT_OMathArg> e
		{
			get
			{
				return this.eField;
			}
			set
			{
				this.eField = value;
			}
		}

		// Token: 0x040009C0 RID: 2496
		private List<CT_OMathArg> eField;
	}
}
