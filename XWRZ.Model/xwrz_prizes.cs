using System;

namespace XWRZ.Model
{
	// Token: 0x02000006 RID: 6
	[Serializable]
	public class xwrz_prizes
	{
		// Token: 0x1700001E RID: 30
		// (get) Token: 0x06000041 RID: 65 RVA: 0x0000226E File Offset: 0x0000046E
		// (set) Token: 0x06000040 RID: 64 RVA: 0x00002265 File Offset: 0x00000465
		public int Id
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

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x06000043 RID: 67 RVA: 0x0000227F File Offset: 0x0000047F
		// (set) Token: 0x06000042 RID: 66 RVA: 0x00002276 File Offset: 0x00000476
		public int ColumnId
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
		// (get) Token: 0x06000045 RID: 69 RVA: 0x00002290 File Offset: 0x00000490
		// (set) Token: 0x06000044 RID: 68 RVA: 0x00002287 File Offset: 0x00000487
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

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x06000047 RID: 71 RVA: 0x000022A1 File Offset: 0x000004A1
		// (set) Token: 0x06000046 RID: 70 RVA: 0x00002298 File Offset: 0x00000498
		public string name
		{
			get
			{
				return this._name;
			}
			set
			{
				this._name = value;
			}
		}

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x06000049 RID: 73 RVA: 0x000022B2 File Offset: 0x000004B2
		// (set) Token: 0x06000048 RID: 72 RVA: 0x000022A9 File Offset: 0x000004A9
		public string Category
		{
			get
			{
				return this._category;
			}
			set
			{
				this._category = value;
			}
		}

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x0600004B RID: 75 RVA: 0x000022C3 File Offset: 0x000004C3
		// (set) Token: 0x0600004A RID: 74 RVA: 0x000022BA File Offset: 0x000004BA
		public bool IsShowWinner
		{
			get
			{
				return this._isshowwinner;
			}
			set
			{
				this._isshowwinner = value;
			}
		}

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x0600004D RID: 77 RVA: 0x000022D4 File Offset: 0x000004D4
		// (set) Token: 0x0600004C RID: 76 RVA: 0x000022CB File Offset: 0x000004CB
		public int OrderId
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

		// Token: 0x0400001E RID: 30
		private int _id;

		// Token: 0x0400001F RID: 31
		private int _columnid;

		// Token: 0x04000020 RID: 32
		private string _columnpath;

		// Token: 0x04000021 RID: 33
		private string _name;

		// Token: 0x04000022 RID: 34
		private string _category;

		// Token: 0x04000023 RID: 35
		private bool _isshowwinner;

		// Token: 0x04000024 RID: 36
		private int _orderid;
	}
}
