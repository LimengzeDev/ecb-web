using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x020003BE RID: 958
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[Serializable]
	public class CT_PositiveFixedPercentage
	{
		// Token: 0x17000DB3 RID: 3507
		// (get) Token: 0x0600260E RID: 9742 RVA: 0x000666B9 File Offset: 0x000648B9
		// (set) Token: 0x0600260F RID: 9743 RVA: 0x000666C1 File Offset: 0x000648C1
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

		// Token: 0x0400177D RID: 6013
		private int valField;
	}
}
