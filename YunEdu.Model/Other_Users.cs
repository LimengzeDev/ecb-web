using System;

namespace YunEdu.Model
{
	// Token: 0x02000074 RID: 116
	[Serializable]
	public class Other_Users
	{
		// Token: 0x17000650 RID: 1616
		// (get) Token: 0x06000D13 RID: 3347 RVA: 0x00008F60 File Offset: 0x00007F60
		// (set) Token: 0x06000D12 RID: 3346 RVA: 0x00008F57 File Offset: 0x00007F57
		public Guid UserID
		{
			get
			{
				return this._userid;
			}
			set
			{
				this._userid = value;
			}
		}

		// Token: 0x17000651 RID: 1617
		// (get) Token: 0x06000D15 RID: 3349 RVA: 0x00008F71 File Offset: 0x00007F71
		// (set) Token: 0x06000D14 RID: 3348 RVA: 0x00008F68 File Offset: 0x00007F68
		public string UserNo
		{
			get
			{
				return this._userno;
			}
			set
			{
				this._userno = value;
			}
		}

		// Token: 0x17000652 RID: 1618
		// (get) Token: 0x06000D17 RID: 3351 RVA: 0x00008F82 File Offset: 0x00007F82
		// (set) Token: 0x06000D16 RID: 3350 RVA: 0x00008F79 File Offset: 0x00007F79
		public string UserName
		{
			get
			{
				return this._username;
			}
			set
			{
				this._username = value;
			}
		}

		// Token: 0x17000653 RID: 1619
		// (get) Token: 0x06000D19 RID: 3353 RVA: 0x00008F93 File Offset: 0x00007F93
		// (set) Token: 0x06000D18 RID: 3352 RVA: 0x00008F8A File Offset: 0x00007F8A
		public string UserPwd
		{
			get
			{
				return this._userpwd;
			}
			set
			{
				this._userpwd = value;
			}
		}

		// Token: 0x17000654 RID: 1620
		// (get) Token: 0x06000D1B RID: 3355 RVA: 0x00008FA4 File Offset: 0x00007FA4
		// (set) Token: 0x06000D1A RID: 3354 RVA: 0x00008F9B File Offset: 0x00007F9B
		public string ColumnParh
		{
			get
			{
				return this._columnparh;
			}
			set
			{
				this._columnparh = value;
			}
		}

		// Token: 0x17000655 RID: 1621
		// (get) Token: 0x06000D1D RID: 3357 RVA: 0x00008FB5 File Offset: 0x00007FB5
		// (set) Token: 0x06000D1C RID: 3356 RVA: 0x00008FAC File Offset: 0x00007FAC
		public int? ColumnDepth
		{
			get
			{
				return this._columndepth;
			}
			set
			{
				this._columndepth = value;
			}
		}

		// Token: 0x04000663 RID: 1635
		private Guid _userid;

		// Token: 0x04000664 RID: 1636
		private string _userno;

		// Token: 0x04000665 RID: 1637
		private string _username;

		// Token: 0x04000666 RID: 1638
		private string _userpwd;

		// Token: 0x04000667 RID: 1639
		private string _columnparh;

		// Token: 0x04000668 RID: 1640
		private int? _columndepth;
	}
}
