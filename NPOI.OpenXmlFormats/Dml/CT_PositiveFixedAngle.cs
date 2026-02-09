using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x020003BA RID: 954
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_PositiveFixedAngle
	{
		// Token: 0x17000DAF RID: 3503
		// (get) Token: 0x06002602 RID: 9730 RVA: 0x00066655 File Offset: 0x00064855
		// (set) Token: 0x06002603 RID: 9731 RVA: 0x0006665D File Offset: 0x0006485D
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

		// Token: 0x04001779 RID: 6009
		private int valField;
	}
}
