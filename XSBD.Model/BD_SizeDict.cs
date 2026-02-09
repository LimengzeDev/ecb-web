using System;

namespace XSBD.Model
{
	// Token: 0x02000005 RID: 5
	[Serializable]
	public class BD_SizeDict
	{
		// Token: 0x1700001B RID: 27
		// (get) Token: 0x0600003A RID: 58 RVA: 0x00002434 File Offset: 0x00000634
		// (set) Token: 0x06000039 RID: 57 RVA: 0x00002427 File Offset: 0x00000627
		public Guid ID
		{
			get
			{
				return this._id;
			}
			set
			{
				this._id = value;
			}
		}

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x0600003C RID: 60 RVA: 0x00002458 File Offset: 0x00000658
		// (set) Token: 0x0600003B RID: 59 RVA: 0x0000244C File Offset: 0x0000064C
		public string Value
		{
			get
			{
				return this._value;
			}
			set
			{
				this._value = value;
			}
		}

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x0600003E RID: 62 RVA: 0x0000247C File Offset: 0x0000067C
		// (set) Token: 0x0600003D RID: 61 RVA: 0x00002470 File Offset: 0x00000670
		public string Text
		{
			get
			{
				return this._text;
			}
			set
			{
				this._text = value;
			}
		}

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x06000040 RID: 64 RVA: 0x000024A0 File Offset: 0x000006A0
		// (set) Token: 0x0600003F RID: 63 RVA: 0x00002494 File Offset: 0x00000694
		public int? OrderId
		{
			get
			{
				return this._orderid;
			}
			set
			{
				this._orderid = value;
			}
		}

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x06000042 RID: 66 RVA: 0x000024C4 File Offset: 0x000006C4
		// (set) Token: 0x06000041 RID: 65 RVA: 0x000024B8 File Offset: 0x000006B8
		public int? ColumnId
		{
			get
			{
				return this._columnid;
			}
			set
			{
				this._columnid = value;
			}
		}

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x06000044 RID: 68 RVA: 0x000024E8 File Offset: 0x000006E8
		// (set) Token: 0x06000043 RID: 67 RVA: 0x000024DC File Offset: 0x000006DC
		public string ColumnPath
		{
			get
			{
				return this._columnpath;
			}
			set
			{
				this._columnpath = value;
			}
		}

		// Token: 0x0400001B RID: 27
		private Guid _id;

		// Token: 0x0400001C RID: 28
		private string _value;

		// Token: 0x0400001D RID: 29
		private string _text;

		// Token: 0x0400001E RID: 30
		private int? _orderid;

		// Token: 0x0400001F RID: 31
		private int? _columnid;

		// Token: 0x04000020 RID: 32
		private string _columnpath;
	}
}
