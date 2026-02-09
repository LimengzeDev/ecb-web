using System;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats
{
	// Token: 0x02000487 RID: 1159
	[XmlType(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/characteristics")]
	[Serializable]
	public class CT_AdditionalCharacteristics
	{
		// Token: 0x06002DC6 RID: 11718 RVA: 0x00077250 File Offset: 0x00075450
		public CT_AdditionalCharacteristics()
		{
			this.characteristicField = new List<CT_Characteristic>();
		}

		// Token: 0x1700108C RID: 4236
		// (get) Token: 0x06002DC7 RID: 11719 RVA: 0x00077263 File Offset: 0x00075463
		// (set) Token: 0x06002DC8 RID: 11720 RVA: 0x0007726B File Offset: 0x0007546B
		public List<CT_Characteristic> characteristic
		{
			get
			{
				return this.characteristicField;
			}
			set
			{
				this.characteristicField = value;
			}
		}

		// Token: 0x04001D27 RID: 7463
		private List<CT_Characteristic> characteristicField;
	}
}
