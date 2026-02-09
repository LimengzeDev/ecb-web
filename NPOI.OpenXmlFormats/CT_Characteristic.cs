using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats
{
	// Token: 0x02000488 RID: 1160
	[XmlType(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/characteristics")]
	[Serializable]
	public class CT_Characteristic
	{
		// Token: 0x1700108D RID: 4237
		// (get) Token: 0x06002DC9 RID: 11721 RVA: 0x00077274 File Offset: 0x00075474
		// (set) Token: 0x06002DCA RID: 11722 RVA: 0x0007727C File Offset: 0x0007547C
		public string name
		{
			get
			{
				return this.nameField;
			}
			set
			{
				this.nameField = value;
			}
		}

		// Token: 0x1700108E RID: 4238
		// (get) Token: 0x06002DCB RID: 11723 RVA: 0x00077285 File Offset: 0x00075485
		// (set) Token: 0x06002DCC RID: 11724 RVA: 0x0007728D File Offset: 0x0007548D
		public ST_Relation relation
		{
			get
			{
				return this.relationField;
			}
			set
			{
				this.relationField = value;
			}
		}

		// Token: 0x1700108F RID: 4239
		// (get) Token: 0x06002DCD RID: 11725 RVA: 0x00077296 File Offset: 0x00075496
		// (set) Token: 0x06002DCE RID: 11726 RVA: 0x0007729E File Offset: 0x0007549E
		public string val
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

		// Token: 0x17001090 RID: 4240
		// (get) Token: 0x06002DCF RID: 11727 RVA: 0x000772A7 File Offset: 0x000754A7
		// (set) Token: 0x06002DD0 RID: 11728 RVA: 0x000772AF File Offset: 0x000754AF
		public string vocabulary
		{
			get
			{
				return this.vocabularyField;
			}
			set
			{
				this.vocabularyField = value;
			}
		}

		// Token: 0x04001D28 RID: 7464
		private string nameField;

		// Token: 0x04001D29 RID: 7465
		private ST_Relation relationField;

		// Token: 0x04001D2A RID: 7466
		private string valField;

		// Token: 0x04001D2B RID: 7467
		private string vocabularyField;
	}
}
