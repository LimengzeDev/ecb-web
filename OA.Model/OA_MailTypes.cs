using System;

namespace OA.Model
{
	// Token: 0x0200004C RID: 76
	[Serializable]
	public class OA_MailTypes
	{
		// Token: 0x1700032B RID: 811
		// (get) Token: 0x060006A1 RID: 1697 RVA: 0x00005916 File Offset: 0x00003B16
		// (set) Token: 0x060006A0 RID: 1696 RVA: 0x0000590D File Offset: 0x00003B0D
		public int TypeID
		{
			get
			{
				return this._typeid;
			}
			set
			{
				this._typeid = value;
			}
		}

		// Token: 0x1700032C RID: 812
		// (get) Token: 0x060006A3 RID: 1699 RVA: 0x00005927 File Offset: 0x00003B27
		// (set) Token: 0x060006A2 RID: 1698 RVA: 0x0000591E File Offset: 0x00003B1E
		public Guid CreateUser
		{
			get
			{
				return this._createuser;
			}
			set
			{
				this._createuser = value;
			}
		}

		// Token: 0x1700032D RID: 813
		// (get) Token: 0x060006A5 RID: 1701 RVA: 0x00005938 File Offset: 0x00003B38
		// (set) Token: 0x060006A4 RID: 1700 RVA: 0x0000592F File Offset: 0x00003B2F
		public DateTime? CreateTime
		{
			get
			{
				return this._createtime;
			}
			set
			{
				this._createtime = value;
			}
		}

		// Token: 0x1700032E RID: 814
		// (get) Token: 0x060006A7 RID: 1703 RVA: 0x00005949 File Offset: 0x00003B49
		// (set) Token: 0x060006A6 RID: 1702 RVA: 0x00005940 File Offset: 0x00003B40
		public string TypeName
		{
			get
			{
				return this._typename;
			}
			set
			{
				this._typename = value;
			}
		}

		// Token: 0x1700032F RID: 815
		// (get) Token: 0x060006A9 RID: 1705 RVA: 0x0000595A File Offset: 0x00003B5A
		// (set) Token: 0x060006A8 RID: 1704 RVA: 0x00005951 File Offset: 0x00003B51
		public string Color
		{
			get
			{
				return this._color;
			}
			set
			{
				this._color = value;
			}
		}

		// Token: 0x17000330 RID: 816
		// (get) Token: 0x060006AB RID: 1707 RVA: 0x0000596B File Offset: 0x00003B6B
		// (set) Token: 0x060006AA RID: 1706 RVA: 0x00005962 File Offset: 0x00003B62
		public bool IsUsed
		{
			get
			{
				return this._isused;
			}
			set
			{
				this._isused = value;
			}
		}

		// Token: 0x17000331 RID: 817
		// (get) Token: 0x060006AD RID: 1709 RVA: 0x0000597C File Offset: 0x00003B7C
		// (set) Token: 0x060006AC RID: 1708 RVA: 0x00005973 File Offset: 0x00003B73
		public int? Rank
		{
			get
			{
				return this._rank;
			}
			set
			{
				this._rank = value;
			}
		}

		// Token: 0x0400032B RID: 811
		private int _typeid;

		// Token: 0x0400032C RID: 812
		private Guid _createuser;

		// Token: 0x0400032D RID: 813
		private DateTime? _createtime;

		// Token: 0x0400032E RID: 814
		private string _typename;

		// Token: 0x0400032F RID: 815
		private string _color;

		// Token: 0x04000330 RID: 816
		private bool _isused;

		// Token: 0x04000331 RID: 817
		private int? _rank;
	}
}
