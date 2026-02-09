using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x02000466 RID: 1126
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[Serializable]
	public class CT_BiLevelEffect
	{
		// Token: 0x17001012 RID: 4114
		// (get) Token: 0x06002C85 RID: 11397 RVA: 0x000755A9 File Offset: 0x000737A9
		// (set) Token: 0x06002C86 RID: 11398 RVA: 0x000755B1 File Offset: 0x000737B1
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

		// Token: 0x04001C7B RID: 7291
		private int threshField;
	}
}
