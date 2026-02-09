using System;

namespace OA.Model
{
	// Token: 0x0200004D RID: 77
	[Serializable]
	public class OA_TimeSheets
	{
		// Token: 0x17000332 RID: 818
		// (get) Token: 0x060006B0 RID: 1712 RVA: 0x00005995 File Offset: 0x00003B95
		// (set) Token: 0x060006AF RID: 1711 RVA: 0x0000598C File Offset: 0x00003B8C
		public int SheetID
		{
			get
			{
				return this._sheetid;
			}
			set
			{
				this._sheetid = value;
			}
		}

		// Token: 0x17000333 RID: 819
		// (get) Token: 0x060006B2 RID: 1714 RVA: 0x000059A6 File Offset: 0x00003BA6
		// (set) Token: 0x060006B1 RID: 1713 RVA: 0x0000599D File Offset: 0x00003B9D
		public string WorkBeginTime
		{
			get
			{
				return this._workbegintime;
			}
			set
			{
				this._workbegintime = value;
			}
		}

		// Token: 0x17000334 RID: 820
		// (get) Token: 0x060006B4 RID: 1716 RVA: 0x000059B7 File Offset: 0x00003BB7
		// (set) Token: 0x060006B3 RID: 1715 RVA: 0x000059AE File Offset: 0x00003BAE
		public string WorkEndTime
		{
			get
			{
				return this._workendtime;
			}
			set
			{
				this._workendtime = value;
			}
		}

		// Token: 0x17000335 RID: 821
		// (get) Token: 0x060006B6 RID: 1718 RVA: 0x000059C8 File Offset: 0x00003BC8
		// (set) Token: 0x060006B5 RID: 1717 RVA: 0x000059BF File Offset: 0x00003BBF
		public DateTime? KaoQingTime
		{
			get
			{
				return this._kaoqingtime;
			}
			set
			{
				this._kaoqingtime = value;
			}
		}

		// Token: 0x17000336 RID: 822
		// (get) Token: 0x060006B8 RID: 1720 RVA: 0x000059D9 File Offset: 0x00003BD9
		// (set) Token: 0x060006B7 RID: 1719 RVA: 0x000059D0 File Offset: 0x00003BD0
		public int? Type
		{
			get
			{
				return this._type;
			}
			set
			{
				this._type = value;
			}
		}

		// Token: 0x17000337 RID: 823
		// (get) Token: 0x060006BA RID: 1722 RVA: 0x000059EA File Offset: 0x00003BEA
		// (set) Token: 0x060006B9 RID: 1721 RVA: 0x000059E1 File Offset: 0x00003BE1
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

		// Token: 0x17000338 RID: 824
		// (get) Token: 0x060006BC RID: 1724 RVA: 0x000059FB File Offset: 0x00003BFB
		// (set) Token: 0x060006BB RID: 1723 RVA: 0x000059F2 File Offset: 0x00003BF2
		public Guid CheckUserID
		{
			get
			{
				return this._checkuserid;
			}
			set
			{
				this._checkuserid = value;
			}
		}

		// Token: 0x17000339 RID: 825
		// (get) Token: 0x060006BE RID: 1726 RVA: 0x00005A0C File Offset: 0x00003C0C
		// (set) Token: 0x060006BD RID: 1725 RVA: 0x00005A03 File Offset: 0x00003C03
		public DateTime? CheckTime
		{
			get
			{
				return this._checktime;
			}
			set
			{
				this._checktime = value;
			}
		}

		// Token: 0x1700033A RID: 826
		// (get) Token: 0x060006C0 RID: 1728 RVA: 0x00005A1D File Offset: 0x00003C1D
		// (set) Token: 0x060006BF RID: 1727 RVA: 0x00005A14 File Offset: 0x00003C14
		public int? CheckStatus
		{
			get
			{
				return this._checkstatus;
			}
			set
			{
				this._checkstatus = value;
			}
		}

		// Token: 0x1700033B RID: 827
		// (get) Token: 0x060006C2 RID: 1730 RVA: 0x00005A2E File Offset: 0x00003C2E
		// (set) Token: 0x060006C1 RID: 1729 RVA: 0x00005A25 File Offset: 0x00003C25
		public string Remark
		{
			get
			{
				return this._remark;
			}
			set
			{
				this._remark = value;
			}
		}

		// Token: 0x1700033C RID: 828
		// (get) Token: 0x060006C4 RID: 1732 RVA: 0x00005A3F File Offset: 0x00003C3F
		// (set) Token: 0x060006C3 RID: 1731 RVA: 0x00005A36 File Offset: 0x00003C36
		public int? AreaId
		{
			get
			{
				return this._areaid;
			}
			set
			{
				this._areaid = value;
			}
		}

		// Token: 0x1700033D RID: 829
		// (get) Token: 0x060006C6 RID: 1734 RVA: 0x00005A50 File Offset: 0x00003C50
		// (set) Token: 0x060006C5 RID: 1733 RVA: 0x00005A47 File Offset: 0x00003C47
		public string AreaPath
		{
			get
			{
				return this._areapath;
			}
			set
			{
				this._areapath = value;
			}
		}

		// Token: 0x04000332 RID: 818
		private int _sheetid;

		// Token: 0x04000333 RID: 819
		private string _workbegintime;

		// Token: 0x04000334 RID: 820
		private string _workendtime;

		// Token: 0x04000335 RID: 821
		private DateTime? _kaoqingtime;

		// Token: 0x04000336 RID: 822
		private int? _type;

		// Token: 0x04000337 RID: 823
		private Guid _userid;

		// Token: 0x04000338 RID: 824
		private Guid _checkuserid;

		// Token: 0x04000339 RID: 825
		private DateTime? _checktime;

		// Token: 0x0400033A RID: 826
		private int? _checkstatus;

		// Token: 0x0400033B RID: 827
		private string _remark;

		// Token: 0x0400033C RID: 828
		private int? _areaid;

		// Token: 0x0400033D RID: 829
		private string _areapath;
	}
}
