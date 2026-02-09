using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x020003D2 RID: 978
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_Scale2D
	{
		// Token: 0x06002665 RID: 9829 RVA: 0x00068DE1 File Offset: 0x00066FE1
		public CT_Scale2D()
		{
			this.syField = new CT_Ratio();
			this.sxField = new CT_Ratio();
		}

		// Token: 0x17000DCD RID: 3533
		// (get) Token: 0x06002666 RID: 9830 RVA: 0x00068DFF File Offset: 0x00066FFF
		// (set) Token: 0x06002667 RID: 9831 RVA: 0x00068E07 File Offset: 0x00067007
		[XmlElement(Order = 0)]
		public CT_Ratio sx
		{
			get
			{
				return this.sxField;
			}
			set
			{
				this.sxField = value;
			}
		}

		// Token: 0x17000DCE RID: 3534
		// (get) Token: 0x06002668 RID: 9832 RVA: 0x00068E10 File Offset: 0x00067010
		// (set) Token: 0x06002669 RID: 9833 RVA: 0x00068E18 File Offset: 0x00067018
		[XmlElement(Order = 1)]
		public CT_Ratio sy
		{
			get
			{
				return this.syField;
			}
			set
			{
				this.syField = value;
			}
		}

		// Token: 0x04001878 RID: 6264
		private CT_Ratio sxField;

		// Token: 0x04001879 RID: 6265
		private CT_Ratio syField;
	}
}
