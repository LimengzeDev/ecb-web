using System;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x020004D5 RID: 1237
	public class CT_SharedUser
	{
		// Token: 0x0600305F RID: 12383 RVA: 0x0007A34C File Offset: 0x0007854C
		public CT_SharedUser()
		{
			this.extLstField = new CT_ExtensionList();
		}

		// Token: 0x170011A1 RID: 4513
		// (get) Token: 0x06003060 RID: 12384 RVA: 0x0007A35F File Offset: 0x0007855F
		// (set) Token: 0x06003061 RID: 12385 RVA: 0x0007A367 File Offset: 0x00078567
		public CT_ExtensionList extLst
		{
			get
			{
				return this.extLstField;
			}
			set
			{
				this.extLstField = value;
			}
		}

		// Token: 0x170011A2 RID: 4514
		// (get) Token: 0x06003062 RID: 12386 RVA: 0x0007A370 File Offset: 0x00078570
		// (set) Token: 0x06003063 RID: 12387 RVA: 0x0007A378 File Offset: 0x00078578
		public string guid
		{
			get
			{
				return this.guidField;
			}
			set
			{
				this.guidField = value;
			}
		}

		// Token: 0x170011A3 RID: 4515
		// (get) Token: 0x06003064 RID: 12388 RVA: 0x0007A381 File Offset: 0x00078581
		// (set) Token: 0x06003065 RID: 12389 RVA: 0x0007A389 File Offset: 0x00078589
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

		// Token: 0x170011A4 RID: 4516
		// (get) Token: 0x06003066 RID: 12390 RVA: 0x0007A392 File Offset: 0x00078592
		// (set) Token: 0x06003067 RID: 12391 RVA: 0x0007A39A File Offset: 0x0007859A
		public int id
		{
			get
			{
				return this.idField;
			}
			set
			{
				this.idField = value;
			}
		}

		// Token: 0x170011A5 RID: 4517
		// (get) Token: 0x06003068 RID: 12392 RVA: 0x0007A3A3 File Offset: 0x000785A3
		// (set) Token: 0x06003069 RID: 12393 RVA: 0x0007A3AB File Offset: 0x000785AB
		public DateTime dateTime
		{
			get
			{
				return this.dateTimeField;
			}
			set
			{
				this.dateTimeField = value;
			}
		}

		// Token: 0x04001F2F RID: 7983
		private CT_ExtensionList extLstField;

		// Token: 0x04001F30 RID: 7984
		private string guidField;

		// Token: 0x04001F31 RID: 7985
		private string nameField;

		// Token: 0x04001F32 RID: 7986
		private int idField;

		// Token: 0x04001F33 RID: 7987
		private DateTime dateTimeField;
	}
}
