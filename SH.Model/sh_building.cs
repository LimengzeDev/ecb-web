using System;

namespace SH.Model
{
	// Token: 0x02000005 RID: 5
	[Serializable]
	public class sh_building
	{
		// Token: 0x1700001E RID: 30
		// (get) Token: 0x06000040 RID: 64 RVA: 0x000024A0 File Offset: 0x000006A0
		// (set) Token: 0x0600003F RID: 63 RVA: 0x00002493 File Offset: 0x00000693
		public Guid Id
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
		// (get) Token: 0x06000042 RID: 66 RVA: 0x000024C4 File Offset: 0x000006C4
		// (set) Token: 0x06000041 RID: 65 RVA: 0x000024B8 File Offset: 0x000006B8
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

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x06000046 RID: 70 RVA: 0x0000250C File Offset: 0x0000070C
		// (set) Token: 0x06000045 RID: 69 RVA: 0x00002500 File Offset: 0x00000700
		public string Name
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
		// (get) Token: 0x06000048 RID: 72 RVA: 0x00002530 File Offset: 0x00000730
		// (set) Token: 0x06000047 RID: 71 RVA: 0x00002524 File Offset: 0x00000724
		public string Character
		{
			get
			{
				return this._character;
			}
			set
			{
				this._character = value;
			}
		}

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x0600004A RID: 74 RVA: 0x00002554 File Offset: 0x00000754
		// (set) Token: 0x06000049 RID: 73 RVA: 0x00002548 File Offset: 0x00000748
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

		// Token: 0x0400001E RID: 30
		private Guid _id;

		// Token: 0x0400001F RID: 31
		private int _columnid;

		// Token: 0x04000020 RID: 32
		private string _columnpath;

		// Token: 0x04000021 RID: 33
		private string _name;

		// Token: 0x04000022 RID: 34
		private string _character;

		// Token: 0x04000023 RID: 35
		private int? _orderid;
	}
}
