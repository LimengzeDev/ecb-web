using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x020003BF RID: 959
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[Serializable]
	public class CT_Ratio
	{
		// Token: 0x17000DB4 RID: 3508
		// (get) Token: 0x06002611 RID: 9745 RVA: 0x000666D2 File Offset: 0x000648D2
		// (set) Token: 0x06002612 RID: 9746 RVA: 0x000666DA File Offset: 0x000648DA
		[XmlAttribute]
		public long n
		{
			get
			{
				return this.nField;
			}
			set
			{
				this.nField = value;
			}
		}

		// Token: 0x17000DB5 RID: 3509
		// (get) Token: 0x06002613 RID: 9747 RVA: 0x000666E3 File Offset: 0x000648E3
		// (set) Token: 0x06002614 RID: 9748 RVA: 0x000666EB File Offset: 0x000648EB
		[XmlAttribute]
		public long d
		{
			get
			{
				return this.dField;
			}
			set
			{
				this.dField = value;
			}
		}

		// Token: 0x0400177E RID: 6014
		private long nField;

		// Token: 0x0400177F RID: 6015
		private long dField;
	}
}
