using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x020004CD RID: 1229
	public class CT_RevisionMove
	{
		// Token: 0x06003005 RID: 12293 RVA: 0x00079FC4 File Offset: 0x000781C4
		public CT_RevisionMove()
		{
			this.itemsField = new List<object>();
			this.uaField = false;
			this.raField = false;
			this.sourceSheetIdField = 0U;
		}

		// Token: 0x17001177 RID: 4471
		// (get) Token: 0x06003006 RID: 12294 RVA: 0x00079FEC File Offset: 0x000781EC
		// (set) Token: 0x06003007 RID: 12295 RVA: 0x00079FF4 File Offset: 0x000781F4
		public List<object> Items
		{
			get
			{
				return this.itemsField;
			}
			set
			{
				this.itemsField = value;
			}
		}

		// Token: 0x17001178 RID: 4472
		// (get) Token: 0x06003008 RID: 12296 RVA: 0x00079FFD File Offset: 0x000781FD
		// (set) Token: 0x06003009 RID: 12297 RVA: 0x0007A005 File Offset: 0x00078205
		public uint rId
		{
			get
			{
				return this.rIdField;
			}
			set
			{
				this.rIdField = value;
			}
		}

		// Token: 0x17001179 RID: 4473
		// (get) Token: 0x0600300A RID: 12298 RVA: 0x0007A00E File Offset: 0x0007820E
		// (set) Token: 0x0600300B RID: 12299 RVA: 0x0007A016 File Offset: 0x00078216
		[DefaultValue(false)]
		public bool ua
		{
			get
			{
				return this.uaField;
			}
			set
			{
				this.uaField = value;
			}
		}

		// Token: 0x1700117A RID: 4474
		// (get) Token: 0x0600300C RID: 12300 RVA: 0x0007A01F File Offset: 0x0007821F
		// (set) Token: 0x0600300D RID: 12301 RVA: 0x0007A027 File Offset: 0x00078227
		[DefaultValue(false)]
		public bool ra
		{
			get
			{
				return this.raField;
			}
			set
			{
				this.raField = value;
			}
		}

		// Token: 0x1700117B RID: 4475
		// (get) Token: 0x0600300E RID: 12302 RVA: 0x0007A030 File Offset: 0x00078230
		// (set) Token: 0x0600300F RID: 12303 RVA: 0x0007A038 File Offset: 0x00078238
		public uint sheetId
		{
			get
			{
				return this.sheetIdField;
			}
			set
			{
				this.sheetIdField = value;
			}
		}

		// Token: 0x1700117C RID: 4476
		// (get) Token: 0x06003010 RID: 12304 RVA: 0x0007A041 File Offset: 0x00078241
		// (set) Token: 0x06003011 RID: 12305 RVA: 0x0007A049 File Offset: 0x00078249
		public string source
		{
			get
			{
				return this.sourceField;
			}
			set
			{
				this.sourceField = value;
			}
		}

		// Token: 0x1700117D RID: 4477
		// (get) Token: 0x06003012 RID: 12306 RVA: 0x0007A052 File Offset: 0x00078252
		// (set) Token: 0x06003013 RID: 12307 RVA: 0x0007A05A File Offset: 0x0007825A
		public string destination
		{
			get
			{
				return this.destinationField;
			}
			set
			{
				this.destinationField = value;
			}
		}

		// Token: 0x1700117E RID: 4478
		// (get) Token: 0x06003014 RID: 12308 RVA: 0x0007A063 File Offset: 0x00078263
		// (set) Token: 0x06003015 RID: 12309 RVA: 0x0007A06B File Offset: 0x0007826B
		[DefaultValue(typeof(uint), "0")]
		public uint sourceSheetId
		{
			get
			{
				return this.sourceSheetIdField;
			}
			set
			{
				this.sourceSheetIdField = value;
			}
		}

		// Token: 0x04001EFA RID: 7930
		private List<object> itemsField;

		// Token: 0x04001EFB RID: 7931
		private uint rIdField;

		// Token: 0x04001EFC RID: 7932
		private bool uaField;

		// Token: 0x04001EFD RID: 7933
		private bool raField;

		// Token: 0x04001EFE RID: 7934
		private uint sheetIdField;

		// Token: 0x04001EFF RID: 7935
		private string sourceField;

		// Token: 0x04001F00 RID: 7936
		private string destinationField;

		// Token: 0x04001F01 RID: 7937
		private uint sourceSheetIdField;
	}
}
