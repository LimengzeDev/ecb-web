using System;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x020002E1 RID: 737
	[XmlRoot("fonts", Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = false)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public class CT_FontsList
	{
		// Token: 0x06001FD2 RID: 8146 RVA: 0x0004FC22 File Offset: 0x0004DE22
		public CT_FontsList()
		{
			this.fontField = new List<CT_Font>();
		}

		// Token: 0x17000BA5 RID: 2981
		// (get) Token: 0x06001FD3 RID: 8147 RVA: 0x0004FC35 File Offset: 0x0004DE35
		// (set) Token: 0x06001FD4 RID: 8148 RVA: 0x0004FC3D File Offset: 0x0004DE3D
		[XmlElement("font", Order = 0)]
		public List<CT_Font> font
		{
			get
			{
				return this.fontField;
			}
			set
			{
				this.fontField = value;
			}
		}

		// Token: 0x0400113D RID: 4413
		private List<CT_Font> fontField;
	}
}
