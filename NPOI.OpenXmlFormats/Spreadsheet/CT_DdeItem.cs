using System;
using System.ComponentModel;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x02000579 RID: 1401
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_DdeItem
	{
		// Token: 0x060037AA RID: 14250 RVA: 0x00087300 File Offset: 0x00085500
		public CT_DdeItem()
		{
			this.nameField = "0";
			this.oleField = false;
			this.adviseField = false;
			this.preferPicField = false;
		}

		// Token: 0x170014A5 RID: 5285
		// (get) Token: 0x060037AB RID: 14251 RVA: 0x00087328 File Offset: 0x00085528
		// (set) Token: 0x060037AC RID: 14252 RVA: 0x00087330 File Offset: 0x00085530
		public CT_DdeValues values
		{
			get
			{
				return this.valuesField;
			}
			set
			{
				this.valuesField = value;
			}
		}

		// Token: 0x170014A6 RID: 5286
		// (get) Token: 0x060037AD RID: 14253 RVA: 0x00087339 File Offset: 0x00085539
		// (set) Token: 0x060037AE RID: 14254 RVA: 0x00087341 File Offset: 0x00085541
		[DefaultValue("0")]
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

		// Token: 0x170014A7 RID: 5287
		// (get) Token: 0x060037AF RID: 14255 RVA: 0x0008734A File Offset: 0x0008554A
		// (set) Token: 0x060037B0 RID: 14256 RVA: 0x00087352 File Offset: 0x00085552
		[XmlAttribute]
		[DefaultValue(false)]
		public bool ole
		{
			get
			{
				return this.oleField;
			}
			set
			{
				this.oleField = value;
			}
		}

		// Token: 0x170014A8 RID: 5288
		// (get) Token: 0x060037B1 RID: 14257 RVA: 0x0008735B File Offset: 0x0008555B
		// (set) Token: 0x060037B2 RID: 14258 RVA: 0x00087363 File Offset: 0x00085563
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

		// Token: 0x170014A9 RID: 5289
		// (get) Token: 0x060037B3 RID: 14259 RVA: 0x0008736C File Offset: 0x0008556C
		// (set) Token: 0x060037B4 RID: 14260 RVA: 0x00087374 File Offset: 0x00085574
		[XmlAttribute]
		[DefaultValue(false)]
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

		// Token: 0x04002348 RID: 9032
		private CT_DdeValues valuesField;

		// Token: 0x04002349 RID: 9033
		private string nameField;

		// Token: 0x0400234A RID: 9034
		private bool oleField;

		// Token: 0x0400234B RID: 9035
		private bool adviseField;

		// Token: 0x0400234C RID: 9036
		private bool preferPicField;
	}
}
