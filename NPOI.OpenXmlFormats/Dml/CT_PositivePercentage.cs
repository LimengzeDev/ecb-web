using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x020003BC RID: 956
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_PositivePercentage
	{
		// Token: 0x17000DB1 RID: 3505
		// (get) Token: 0x06002608 RID: 9736 RVA: 0x00066687 File Offset: 0x00064887
		// (set) Token: 0x06002609 RID: 9737 RVA: 0x0006668F File Offset: 0x0006488F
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

		// Token: 0x0400177B RID: 6011
		private int valField;
	}
}
