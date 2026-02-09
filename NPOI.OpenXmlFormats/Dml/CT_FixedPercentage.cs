using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x020003BD RID: 957
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_FixedPercentage
	{
		// Token: 0x17000DB2 RID: 3506
		// (get) Token: 0x0600260B RID: 9739 RVA: 0x000666A0 File Offset: 0x000648A0
		// (set) Token: 0x0600260C RID: 9740 RVA: 0x000666A8 File Offset: 0x000648A8
		[XmlAttribute]
		public int val
		{
			get
			{
				return this.valField;
			}
			set
			{
				this.valField = value;
			}
		}

		// Token: 0x0400177C RID: 6012
		private int valField;
	}
}
