using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x0200034F RID: 847
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public class CT_RecipientData
	{
		// Token: 0x060022F2 RID: 8946 RVA: 0x0005A282 File Offset: 0x00058482
		public CT_RecipientData()
		{
			this.columnField = new CT_DecimalNumber();
			this.activeField = new CT_OnOff();
		}

		// Token: 0x17000CBA RID: 3258
		// (get) Token: 0x060022F3 RID: 8947 RVA: 0x0005A2A0 File Offset: 0x000584A0
		// (set) Token: 0x060022F4 RID: 8948 RVA: 0x0005A2A8 File Offset: 0x000584A8
		[XmlElement(Order = 0)]
		public CT_OnOff active
		{
			get
			{
				return this.activeField;
			}
			set
			{
				this.activeField = value;
			}
		}

		// Token: 0x17000CBB RID: 3259
		// (get) Token: 0x060022F5 RID: 8949 RVA: 0x0005A2B1 File Offset: 0x000584B1
		// (set) Token: 0x060022F6 RID: 8950 RVA: 0x0005A2B9 File Offset: 0x000584B9
		[XmlElement(Order = 1)]
		public CT_DecimalNumber column
		{
			get
			{
				return this.columnField;
			}
			set
			{
				this.columnField = value;
			}
		}

		// Token: 0x17000CBC RID: 3260
		// (get) Token: 0x060022F7 RID: 8951 RVA: 0x0005A2C2 File Offset: 0x000584C2
		// (set) Token: 0x060022F8 RID: 8952 RVA: 0x0005A2CA File Offset: 0x000584CA
		[XmlElement(DataType = "base64Binary", Order = 2)]
		public byte[] uniqueTag
		{
			get
			{
				return this.uniqueTagField;
			}
			set
			{
				this.uniqueTagField = value;
			}
		}

		// Token: 0x040013BE RID: 5054
		private CT_OnOff activeField;

		// Token: 0x040013BF RID: 5055
		private CT_DecimalNumber columnField;

		// Token: 0x040013C0 RID: 5056
		private byte[] uniqueTagField;
	}
}
