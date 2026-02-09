using System;

namespace YunEdu.Model
{
	// Token: 0x0200003F RID: 63
	[Serializable]
	public class JC_Students_Exchanges
	{
		// Token: 0x1700036C RID: 876
		// (get) Token: 0x06000716 RID: 1814 RVA: 0x00005C74 File Offset: 0x00004C74
		// (set) Token: 0x06000715 RID: 1813 RVA: 0x00005C6B File Offset: 0x00004C6B
		public int ExChangeId
		{
			get
			{
				return this._exchangeid;
			}
			set
			{
				this._exchangeid = value;
			}
		}

		// Token: 0x1700036D RID: 877
		// (get) Token: 0x06000718 RID: 1816 RVA: 0x00005C85 File Offset: 0x00004C85
		// (set) Token: 0x06000717 RID: 1815 RVA: 0x00005C7C File Offset: 0x00004C7C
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

		// Token: 0x1700036E RID: 878
		// (get) Token: 0x0600071A RID: 1818 RVA: 0x00005C96 File Offset: 0x00004C96
		// (set) Token: 0x06000719 RID: 1817 RVA: 0x00005C8D File Offset: 0x00004C8D
		public DateTime? ExChangeDate
		{
			get
			{
				return this._exchangedate;
			}
			set
			{
				this._exchangedate = value;
			}
		}

		// Token: 0x1700036F RID: 879
		// (get) Token: 0x0600071C RID: 1820 RVA: 0x00005CA7 File Offset: 0x00004CA7
		// (set) Token: 0x0600071B RID: 1819 RVA: 0x00005C9E File Offset: 0x00004C9E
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

		// Token: 0x17000370 RID: 880
		// (get) Token: 0x0600071E RID: 1822 RVA: 0x00005CB8 File Offset: 0x00004CB8
		// (set) Token: 0x0600071D RID: 1821 RVA: 0x00005CAF File Offset: 0x00004CAF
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

		// Token: 0x17000371 RID: 881
		// (get) Token: 0x06000720 RID: 1824 RVA: 0x00005CC9 File Offset: 0x00004CC9
		// (set) Token: 0x0600071F RID: 1823 RVA: 0x00005CC0 File Offset: 0x00004CC0
		public Guid GradeId
		{
			get
			{
				return this._gradeid;
			}
			set
			{
				this._gradeid = value;
			}
		}

		// Token: 0x17000372 RID: 882
		// (get) Token: 0x06000722 RID: 1826 RVA: 0x00005CDA File Offset: 0x00004CDA
		// (set) Token: 0x06000721 RID: 1825 RVA: 0x00005CD1 File Offset: 0x00004CD1
		public Guid ClassId
		{
			get
			{
				return this._classid;
			}
			set
			{
				this._classid = value;
			}
		}

		// Token: 0x17000373 RID: 883
		// (get) Token: 0x06000724 RID: 1828 RVA: 0x00005CEB File Offset: 0x00004CEB
		// (set) Token: 0x06000723 RID: 1827 RVA: 0x00005CE2 File Offset: 0x00004CE2
		public int? NewColumnId
		{
			get
			{
				return this._newcolumnid;
			}
			set
			{
				this._newcolumnid = value;
			}
		}

		// Token: 0x17000374 RID: 884
		// (get) Token: 0x06000726 RID: 1830 RVA: 0x00005CFC File Offset: 0x00004CFC
		// (set) Token: 0x06000725 RID: 1829 RVA: 0x00005CF3 File Offset: 0x00004CF3
		public string NewColumnPath
		{
			get
			{
				return this._newcolumnpath;
			}
			set
			{
				this._newcolumnpath = value;
			}
		}

		// Token: 0x17000375 RID: 885
		// (get) Token: 0x06000728 RID: 1832 RVA: 0x00005D0D File Offset: 0x00004D0D
		// (set) Token: 0x06000727 RID: 1831 RVA: 0x00005D04 File Offset: 0x00004D04
		public Guid DoChangeUserId
		{
			get
			{
				return this._dochangeuserid;
			}
			set
			{
				this._dochangeuserid = value;
			}
		}

		// Token: 0x17000376 RID: 886
		// (get) Token: 0x0600072A RID: 1834 RVA: 0x00005D1E File Offset: 0x00004D1E
		// (set) Token: 0x06000729 RID: 1833 RVA: 0x00005D15 File Offset: 0x00004D15
		public bool IsConfirm
		{
			get
			{
				return this._isconfirm;
			}
			set
			{
				this._isconfirm = value;
			}
		}

		// Token: 0x17000377 RID: 887
		// (get) Token: 0x0600072C RID: 1836 RVA: 0x00005D2F File Offset: 0x00004D2F
		// (set) Token: 0x0600072B RID: 1835 RVA: 0x00005D26 File Offset: 0x00004D26
		public string Comment
		{
			get
			{
				return this._comment;
			}
			set
			{
				this._comment = value;
			}
		}

		// Token: 0x17000378 RID: 888
		// (get) Token: 0x0600072E RID: 1838 RVA: 0x00005D40 File Offset: 0x00004D40
		// (set) Token: 0x0600072D RID: 1837 RVA: 0x00005D37 File Offset: 0x00004D37
		public DateTime? ConfirmDate
		{
			get
			{
				return this._confirmdate;
			}
			set
			{
				this._confirmdate = value;
			}
		}

		// Token: 0x0400037E RID: 894
		private int _exchangeid;

		// Token: 0x0400037F RID: 895
		private Guid _userid;

		// Token: 0x04000380 RID: 896
		private DateTime? _exchangedate;

		// Token: 0x04000381 RID: 897
		private int? _columnid;

		// Token: 0x04000382 RID: 898
		private string _columnpath;

		// Token: 0x04000383 RID: 899
		private Guid _gradeid;

		// Token: 0x04000384 RID: 900
		private Guid _classid;

		// Token: 0x04000385 RID: 901
		private int? _newcolumnid;

		// Token: 0x04000386 RID: 902
		private string _newcolumnpath;

		// Token: 0x04000387 RID: 903
		private Guid _dochangeuserid;

		// Token: 0x04000388 RID: 904
		private bool _isconfirm;

		// Token: 0x04000389 RID: 905
		private string _comment;

		// Token: 0x0400038A RID: 906
		private DateTime? _confirmdate;

		// Token: 0x0400038B RID: 907
		public string SchoolYear;
	}
}
