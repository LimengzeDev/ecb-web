using System;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Shared
{
	// Token: 0x020001D5 RID: 469
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math")]
	[Serializable]
	public class CT_MCS
	{
		// Token: 0x0600114A RID: 4426 RVA: 0x00027FDC File Offset: 0x000261DC
		public CT_MCS()
		{
			this.mcField = new List<CT_MC>();
		}

		// Token: 0x17000675 RID: 1653
		// (get) Token: 0x0600114B RID: 4427 RVA: 0x00027FEF File Offset: 0x000261EF
		// (set) Token: 0x0600114C RID: 4428 RVA: 0x00027FF7 File Offset: 0x000261F7
		[XmlElement("mc", Order = 0)]
		public List<CT_MC> mc
		{
			get
			{
				return this.mcField;
			}
			set
			{
				this.mcField = value;
			}
		}

		// Token: 0x040009B6 RID: 2486
		private List<CT_MC> mcField;
	}
}
