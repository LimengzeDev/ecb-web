using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x020003BB RID: 955
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[Serializable]
	public class CT_Percentage
	{
		// Token: 0x17000DB0 RID: 3504
		// (get) Token: 0x06002605 RID: 9733 RVA: 0x0006666E File Offset: 0x0006486E
		// (set) Token: 0x06002606 RID: 9734 RVA: 0x00066676 File Offset: 0x00064876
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

		// Token: 0x0400177A RID: 6010
		private int valField;
	}
}
