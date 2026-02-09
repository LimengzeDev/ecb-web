using System;
using System.ComponentModel;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x02000584 RID: 1412
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main", IsNullable = true)]
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[Serializable]
	public class CT_OleItem
	{
		// Token: 0x06003801 RID: 14337 RVA: 0x00087D1C File Offset: 0x00085F1C
		public CT_OleItem()
		{
			this.iconField = false;
			this.adviseField = false;
			this.preferPicField = false;
		}

		// Token: 0x170014C4 RID: 5316
		// (get) Token: 0x06003802 RID: 14338 RVA: 0x00087D39 File Offset: 0x00085F39
		// (set) Token: 0x06003803 RID: 14339 RVA: 0x00087D41 File Offset: 0x00085F41
		[XmlAttribute]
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

		// Token: 0x170014C5 RID: 5317
		// (get) Token: 0x06003804 RID: 14340 RVA: 0x00087D4A File Offset: 0x00085F4A
		// (set) Token: 0x06003805 RID: 14341 RVA: 0x00087D52 File Offset: 0x00085F52
		[DefaultValue(false)]
		[XmlAttribute]
		public bool icon
		{
			get
			{
				return this.iconField;
			}
			set
			{
				this.iconField = value;
			}
		}

		// Token: 0x170014C6 RID: 5318
		// (get) Token: 0x06003806 RID: 14342 RVA: 0x00087D5B File Offset: 0x00085F5B
		// (set) Token: 0x06003807 RID: 14343 RVA: 0x00087D63 File Offset: 0x00085F63
		[XmlAttribute]
		[DefaultValue(false)]
		public bool advise
		{
			get
			{
				return this.adviseField;
			}
			set
			{
				this.adviseField = value;
			}
		}

		// Token: 0x170014C7 RID: 5319
		// (get) Token: 0x06003808 RID: 14344 RVA: 0x00087D6C File Offset: 0x00085F6C
		// (set) Token: 0x06003809 RID: 14345 RVA: 0x00087D74 File Offset: 0x00085F74
		[DefaultValue(false)]
		[XmlAttribute]
		public bool preferPic
		{
			get
			{
				return this.preferPicField;
			}
			set
			{
				this.preferPicField = value;
			}
		}

		// Token: 0x0400236D RID: 9069
		private string nameField;

		// Token: 0x0400236E RID: 9070
		private bool iconField;

		// Token: 0x0400236F RID: 9071
		private bool adviseField;

		// Token: 0x04002370 RID: 9072
		private bool preferPicField;
	}
}
