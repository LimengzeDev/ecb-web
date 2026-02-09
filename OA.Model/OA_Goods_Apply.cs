using System;

namespace OA.Model
{
	// Token: 0x02000027 RID: 39
	[Serializable]
	public class OA_Goods_Apply
	{
		// Token: 0x17000181 RID: 385
		// (get) Token: 0x06000328 RID: 808 RVA: 0x00003B40 File Offset: 0x00001D40
		// (set) Token: 0x06000327 RID: 807 RVA: 0x00003B37 File Offset: 0x00001D37
		public int ApplyID
		{
			get
			{
				return this._applyid;
			}
			set
			{
				this._applyid = value;
			}
		}

		// Token: 0x17000182 RID: 386
		// (get) Token: 0x0600032A RID: 810 RVA: 0x00003B51 File Offset: 0x00001D51
		// (set) Token: 0x06000329 RID: 809 RVA: 0x00003B48 File Offset: 0x00001D48
		public string ApplyNo
		{
			get
			{
				return this._applyno;
			}
			set
			{
				this._applyno = value;
			}
		}

		// Token: 0x17000183 RID: 387
		// (get) Token: 0x0600032C RID: 812 RVA: 0x00003B62 File Offset: 0x00001D62
		// (set) Token: 0x0600032B RID: 811 RVA: 0x00003B59 File Offset: 0x00001D59
		public string ApplyName
		{
			get
			{
				return this._applyname;
			}
			set
			{
				this._applyname = value;
			}
		}

		// Token: 0x17000184 RID: 388
		// (get) Token: 0x0600032E RID: 814 RVA: 0x00003B73 File Offset: 0x00001D73
		// (set) Token: 0x0600032D RID: 813 RVA: 0x00003B6A File Offset: 0x00001D6A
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

		// Token: 0x17000185 RID: 389
		// (get) Token: 0x06000330 RID: 816 RVA: 0x00003B84 File Offset: 0x00001D84
		// (set) Token: 0x0600032F RID: 815 RVA: 0x00003B7B File Offset: 0x00001D7B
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

		// Token: 0x17000186 RID: 390
		// (get) Token: 0x06000332 RID: 818 RVA: 0x00003B95 File Offset: 0x00001D95
		// (set) Token: 0x06000331 RID: 817 RVA: 0x00003B8C File Offset: 0x00001D8C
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

		// Token: 0x17000187 RID: 391
		// (get) Token: 0x06000334 RID: 820 RVA: 0x00003BA6 File Offset: 0x00001DA6
		// (set) Token: 0x06000333 RID: 819 RVA: 0x00003B9D File Offset: 0x00001D9D
		public DateTime? PlanTime
		{
			get
			{
				return this._plantime;
			}
			set
			{
				this._plantime = value;
			}
		}

		// Token: 0x17000188 RID: 392
		// (get) Token: 0x06000336 RID: 822 RVA: 0x00003BB7 File Offset: 0x00001DB7
		// (set) Token: 0x06000335 RID: 821 RVA: 0x00003BAE File Offset: 0x00001DAE
		public int? DeptID
		{
			get
			{
				return this._deptid;
			}
			set
			{
				this._deptid = value;
			}
		}

		// Token: 0x17000189 RID: 393
		// (get) Token: 0x06000338 RID: 824 RVA: 0x00003BC8 File Offset: 0x00001DC8
		// (set) Token: 0x06000337 RID: 823 RVA: 0x00003BBF File Offset: 0x00001DBF
		public string DeptName
		{
			get
			{
				return this._deptname;
			}
			set
			{
				this._deptname = value;
			}
		}

		// Token: 0x1700018A RID: 394
		// (get) Token: 0x0600033A RID: 826 RVA: 0x00003BD9 File Offset: 0x00001DD9
		// (set) Token: 0x06000339 RID: 825 RVA: 0x00003BD0 File Offset: 0x00001DD0
		public string ApplyMarks
		{
			get
			{
				return this._applymarks;
			}
			set
			{
				this._applymarks = value;
			}
		}

		// Token: 0x1700018B RID: 395
		// (get) Token: 0x0600033C RID: 828 RVA: 0x00003BEA File Offset: 0x00001DEA
		// (set) Token: 0x0600033B RID: 827 RVA: 0x00003BE1 File Offset: 0x00001DE1
		public int? TotalCount
		{
			get
			{
				return this._totalcount;
			}
			set
			{
				this._totalcount = value;
			}
		}

		// Token: 0x1700018C RID: 396
		// (get) Token: 0x0600033E RID: 830 RVA: 0x00003BFB File Offset: 0x00001DFB
		// (set) Token: 0x0600033D RID: 829 RVA: 0x00003BF2 File Offset: 0x00001DF2
		public decimal? TotalPrice
		{
			get
			{
				return this._totalprice;
			}
			set
			{
				this._totalprice = value;
			}
		}

		// Token: 0x1700018D RID: 397
		// (get) Token: 0x06000340 RID: 832 RVA: 0x00003C0C File Offset: 0x00001E0C
		// (set) Token: 0x0600033F RID: 831 RVA: 0x00003C03 File Offset: 0x00001E03
		public int? Status
		{
			get
			{
				return this._status;
			}
			set
			{
				this._status = value;
			}
		}

		// Token: 0x1700018E RID: 398
		// (get) Token: 0x06000342 RID: 834 RVA: 0x00003C1D File Offset: 0x00001E1D
		// (set) Token: 0x06000341 RID: 833 RVA: 0x00003C14 File Offset: 0x00001E14
		public bool IsCheck
		{
			get
			{
				return this._ischeck;
			}
			set
			{
				this._ischeck = value;
			}
		}

		// Token: 0x1700018F RID: 399
		// (get) Token: 0x06000344 RID: 836 RVA: 0x00003C2E File Offset: 0x00001E2E
		// (set) Token: 0x06000343 RID: 835 RVA: 0x00003C25 File Offset: 0x00001E25
		public Guid CheckUser
		{
			get
			{
				return this._checkuser;
			}
			set
			{
				this._checkuser = value;
			}
		}

		// Token: 0x17000190 RID: 400
		// (get) Token: 0x06000346 RID: 838 RVA: 0x00003C3F File Offset: 0x00001E3F
		// (set) Token: 0x06000345 RID: 837 RVA: 0x00003C36 File Offset: 0x00001E36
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

		// Token: 0x17000191 RID: 401
		// (get) Token: 0x06000348 RID: 840 RVA: 0x00003C50 File Offset: 0x00001E50
		// (set) Token: 0x06000347 RID: 839 RVA: 0x00003C47 File Offset: 0x00001E47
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

		// Token: 0x17000192 RID: 402
		// (get) Token: 0x0600034A RID: 842 RVA: 0x00003C61 File Offset: 0x00001E61
		// (set) Token: 0x06000349 RID: 841 RVA: 0x00003C58 File Offset: 0x00001E58
		public bool IsOver
		{
			get
			{
				return this._isover;
			}
			set
			{
				this._isover = value;
			}
		}

		// Token: 0x17000193 RID: 403
		// (get) Token: 0x0600034C RID: 844 RVA: 0x00003C72 File Offset: 0x00001E72
		// (set) Token: 0x0600034B RID: 843 RVA: 0x00003C69 File Offset: 0x00001E69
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

		// Token: 0x17000194 RID: 404
		// (get) Token: 0x0600034E RID: 846 RVA: 0x00003C83 File Offset: 0x00001E83
		// (set) Token: 0x0600034D RID: 845 RVA: 0x00003C7A File Offset: 0x00001E7A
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

		// Token: 0x04000181 RID: 385
		private int _applyid;

		// Token: 0x04000182 RID: 386
		private string _applyno;

		// Token: 0x04000183 RID: 387
		private string _applyname;

		// Token: 0x04000184 RID: 388
		private Guid _createuser;

		// Token: 0x04000185 RID: 389
		private string _username;

		// Token: 0x04000186 RID: 390
		private DateTime? _createtime;

		// Token: 0x04000187 RID: 391
		private DateTime? _plantime;

		// Token: 0x04000188 RID: 392
		private int? _deptid;

		// Token: 0x04000189 RID: 393
		private string _deptname;

		// Token: 0x0400018A RID: 394
		private string _applymarks;

		// Token: 0x0400018B RID: 395
		private int? _totalcount;

		// Token: 0x0400018C RID: 396
		private decimal? _totalprice;

		// Token: 0x0400018D RID: 397
		private int? _status;

		// Token: 0x0400018E RID: 398
		private bool _ischeck;

		// Token: 0x0400018F RID: 399
		private Guid _checkuser;

		// Token: 0x04000190 RID: 400
		private DateTime? _checktime;

		// Token: 0x04000191 RID: 401
		private string _remark;

		// Token: 0x04000192 RID: 402
		private bool _isover;

		// Token: 0x04000193 RID: 403
		private int? _areaid;

		// Token: 0x04000194 RID: 404
		private string _areapath;
	}
}
