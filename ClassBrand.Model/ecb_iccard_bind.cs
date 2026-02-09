using System;

namespace ClassBrand.Model
{
	// Token: 0x02000006 RID: 6
	[Serializable]
	public class ecb_iccard_bind
	{
		// Token: 0x17000026 RID: 38
		// (get) Token: 0x06000051 RID: 81 RVA: 0x000025CC File Offset: 0x000007CC
		// (set) Token: 0x06000050 RID: 80 RVA: 0x000025BF File Offset: 0x000007BF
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

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x06000053 RID: 83 RVA: 0x000025F0 File Offset: 0x000007F0
		// (set) Token: 0x06000052 RID: 82 RVA: 0x000025E4 File Offset: 0x000007E4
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

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x06000055 RID: 85 RVA: 0x00002614 File Offset: 0x00000814
		// (set) Token: 0x06000054 RID: 84 RVA: 0x00002608 File Offset: 0x00000808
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

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x06000057 RID: 87 RVA: 0x00002638 File Offset: 0x00000838
		// (set) Token: 0x06000056 RID: 86 RVA: 0x0000262C File Offset: 0x0000082C
		public Guid UserId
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

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x06000059 RID: 89 RVA: 0x0000265C File Offset: 0x0000085C
		// (set) Token: 0x06000058 RID: 88 RVA: 0x00002650 File Offset: 0x00000850
		public string CardNo
		{
			get
			{
				return this._cardno;
			}
			set
			{
				this._cardno = value;
			}
		}

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x0600005B RID: 91 RVA: 0x00002680 File Offset: 0x00000880
		// (set) Token: 0x0600005A RID: 90 RVA: 0x00002674 File Offset: 0x00000874
		public DateTime? UpdateTime
		{
			get
			{
				return this._updatetime;
			}
			set
			{
				this._updatetime = value;
			}
		}

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x0600005D RID: 93 RVA: 0x000026A4 File Offset: 0x000008A4
		// (set) Token: 0x0600005C RID: 92 RVA: 0x00002698 File Offset: 0x00000898
		public Guid UpdateUser
		{
			get
			{
				return this._updateuser;
			}
			set
			{
				this._updateuser = value;
			}
		}

		// Token: 0x04000026 RID: 38
		private Guid _id;

		// Token: 0x04000027 RID: 39
		private int _columnid;

		// Token: 0x04000028 RID: 40
		private string _columnpath;

		// Token: 0x04000029 RID: 41
		private Guid _userid;

		// Token: 0x0400002A RID: 42
		private string _cardno;

		// Token: 0x0400002B RID: 43
		private DateTime? _updatetime;

		// Token: 0x0400002C RID: 44
		private Guid _updateuser;
	}
}
