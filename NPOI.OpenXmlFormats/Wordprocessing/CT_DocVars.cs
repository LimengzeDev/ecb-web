using System;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x020002E0 RID: 736
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_DocVars
	{
		// Token: 0x06001FCF RID: 8143 RVA: 0x0004FBFE File Offset: 0x0004DDFE
		public CT_DocVars()
		{
			this.docVarField = new List<CT_DocVar>();
		}

		// Token: 0x17000BA4 RID: 2980
		// (get) Token: 0x06001FD0 RID: 8144 RVA: 0x0004FC11 File Offset: 0x0004DE11
		// (set) Token: 0x06001FD1 RID: 8145 RVA: 0x0004FC19 File Offset: 0x0004DE19
		[XmlElement("docVar", Order = 0)]
		public List<CT_DocVar> docVar
		{
			get
			{
				return this.docVarField;
			}
			set
			{
				this.docVarField = value;
			}
		}

		// Token: 0x0400113C RID: 4412
		private List<CT_DocVar> docVarField;
	}
}
