using System;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x02000361 RID: 865
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_Divs
	{
		// Token: 0x06002345 RID: 9029 RVA: 0x0005AB19 File Offset: 0x00058D19
		public CT_Divs()
		{
			this.divField = new List<CT_Div>();
		}

		// Token: 0x17000CD7 RID: 3287
		// (get) Token: 0x06002346 RID: 9030 RVA: 0x0005AB2C File Offset: 0x00058D2C
		// (set) Token: 0x06002347 RID: 9031 RVA: 0x0005AB34 File Offset: 0x00058D34
		[XmlElement("div", Order = 0)]
		public List<CT_Div> div
		{
			get
			{
				return this.divField;
			}
			set
			{
				this.divField = value;
			}
		}

		// Token: 0x04001430 RID: 5168
		private List<CT_Div> divField;
	}
}
