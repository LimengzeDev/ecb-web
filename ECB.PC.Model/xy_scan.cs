using System;

namespace ECB.PC.Model
{
	// Token: 0x02000050 RID: 80
	[Serializable]
	public class xy_scan
	{
		// Token: 0x17000310 RID: 784
		// (get) Token: 0x0600066F RID: 1647 RVA: 0x00008DB4 File Offset: 0x00006FB4
		// (set) Token: 0x0600066E RID: 1646 RVA: 0x00008DA8 File Offset: 0x00006FA8
		public Guid sid
		{
			get
			{
				return this._sid;
			}
			set
			{
				this._sid = value;
			}
		}

		// Token: 0x17000311 RID: 785
		// (get) Token: 0x06000671 RID: 1649 RVA: 0x00008DD8 File Offset: 0x00006FD8
		// (set) Token: 0x06000670 RID: 1648 RVA: 0x00008DCC File Offset: 0x00006FCC
		public Guid user_id
		{
			get
			{
				return this._user_id;
			}
			set
			{
				this._user_id = value;
			}
		}

		// Token: 0x17000312 RID: 786
		// (get) Token: 0x06000673 RID: 1651 RVA: 0x00008DFC File Offset: 0x00006FFC
		// (set) Token: 0x06000672 RID: 1650 RVA: 0x00008DF0 File Offset: 0x00006FF0
		public string token
		{
			get
			{
				return this._token;
			}
			set
			{
				this._token = value;
			}
		}

		// Token: 0x17000313 RID: 787
		// (get) Token: 0x06000675 RID: 1653 RVA: 0x00008E20 File Offset: 0x00007020
		// (set) Token: 0x06000674 RID: 1652 RVA: 0x00008E14 File Offset: 0x00007014
		public string stype
		{
			get
			{
				return this._stype;
			}
			set
			{
				this._stype = value;
			}
		}

		// Token: 0x17000314 RID: 788
		// (get) Token: 0x06000677 RID: 1655 RVA: 0x00008E44 File Offset: 0x00007044
		// (set) Token: 0x06000676 RID: 1654 RVA: 0x00008E38 File Offset: 0x00007038
		public DateTime? s_time
		{
			get
			{
				return this._s_time;
			}
			set
			{
				this._s_time = value;
			}
		}

		// Token: 0x17000315 RID: 789
		// (get) Token: 0x06000679 RID: 1657 RVA: 0x00008E68 File Offset: 0x00007068
		// (set) Token: 0x06000678 RID: 1656 RVA: 0x00008E5C File Offset: 0x0000705C
		public DateTime? c_time
		{
			get
			{
				return this._c_time;
			}
			set
			{
				this._c_time = value;
			}
		}

		// Token: 0x17000316 RID: 790
		// (get) Token: 0x0600067B RID: 1659 RVA: 0x00008E8C File Offset: 0x0000708C
		// (set) Token: 0x0600067A RID: 1658 RVA: 0x00008E80 File Offset: 0x00007080
		public int? isok
		{
			get
			{
				return this._isok;
			}
			set
			{
				this._isok = value;
			}
		}

		// Token: 0x17000317 RID: 791
		// (get) Token: 0x0600067D RID: 1661 RVA: 0x00008EB0 File Offset: 0x000070B0
		// (set) Token: 0x0600067C RID: 1660 RVA: 0x00008EA4 File Offset: 0x000070A4
		public string memo
		{
			get
			{
				return this._memo;
			}
			set
			{
				this._memo = value;
			}
		}

		// Token: 0x0400031B RID: 795
		private Guid _sid;

		// Token: 0x0400031C RID: 796
		private Guid _user_id;

		// Token: 0x0400031D RID: 797
		private string _token;

		// Token: 0x0400031E RID: 798
		private string _stype;

		// Token: 0x0400031F RID: 799
		private DateTime? _s_time;

		// Token: 0x04000320 RID: 800
		private DateTime? _c_time;

		// Token: 0x04000321 RID: 801
		private int? _isok;

		// Token: 0x04000322 RID: 802
		private string _memo;
	}
}
