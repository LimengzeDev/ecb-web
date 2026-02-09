using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x020003B9 RID: 953
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_Angle
	{
		// Token: 0x17000DAE RID: 3502
		// (get) Token: 0x060025FF RID: 9727 RVA: 0x0006663C File Offset: 0x0006483C
		// (set) Token: 0x06002600 RID: 9728 RVA: 0x00066644 File Offset: 0x00064844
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

		// Token: 0x04001778 RID: 6008
		private int valField;
	}
}
