using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x0200043A RID: 1082
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_AlphaBiLevelEffect
	{
		// Token: 0x17000F6E RID: 3950
		// (get) Token: 0x06002AE2 RID: 10978 RVA: 0x000726D6 File Offset: 0x000708D6
		// (set) Token: 0x06002AE3 RID: 10979 RVA: 0x000726DE File Offset: 0x000708DE
		[XmlAttribute]
		public int thresh
		{
			get
			{
				return this.threshField;
			}
			set
			{
				this.threshField = value;
			}
		}

		// Token: 0x04001B7C RID: 7036
		private int threshField;
	}
}
