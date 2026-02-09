using System;

namespace YunEdu.Model
{
	// Token: 0x02000086 RID: 134
	[Serializable]
	public class Train_Configs
	{
		// Token: 0x1700070C RID: 1804
		// (get) Token: 0x06000E9D RID: 3741 RVA: 0x00009CAE File Offset: 0x00008CAE
		// (set) Token: 0x06000E9C RID: 3740 RVA: 0x00009CA5 File Offset: 0x00008CA5
		public int TrainConfigId
		{
			get
			{
				return this._trainconfigid;
			}
			set
			{
				this._trainconfigid = value;
			}
		}

		// Token: 0x1700070D RID: 1805
		// (get) Token: 0x06000E9F RID: 3743 RVA: 0x00009CBF File Offset: 0x00008CBF
		// (set) Token: 0x06000E9E RID: 3742 RVA: 0x00009CB6 File Offset: 0x00008CB6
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

		// Token: 0x1700070E RID: 1806
		// (get) Token: 0x06000EA1 RID: 3745 RVA: 0x00009CD0 File Offset: 0x00008CD0
		// (set) Token: 0x06000EA0 RID: 3744 RVA: 0x00009CC7 File Offset: 0x00008CC7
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

		// Token: 0x1700070F RID: 1807
		// (get) Token: 0x06000EA3 RID: 3747 RVA: 0x00009CE1 File Offset: 0x00008CE1
		// (set) Token: 0x06000EA2 RID: 3746 RVA: 0x00009CD8 File Offset: 0x00008CD8
		public int? CreditNum
		{
			get
			{
				return this._creditnum;
			}
			set
			{
				this._creditnum = value;
			}
		}

		// Token: 0x17000710 RID: 1808
		// (get) Token: 0x06000EA5 RID: 3749 RVA: 0x00009CF2 File Offset: 0x00008CF2
		// (set) Token: 0x06000EA4 RID: 3748 RVA: 0x00009CE9 File Offset: 0x00008CE9
		public int? CreditNumOption
		{
			get
			{
				return this._creditnumoption;
			}
			set
			{
				this._creditnumoption = value;
			}
		}

		// Token: 0x17000711 RID: 1809
		// (get) Token: 0x06000EA7 RID: 3751 RVA: 0x00009D03 File Offset: 0x00008D03
		// (set) Token: 0x06000EA6 RID: 3750 RVA: 0x00009CFA File Offset: 0x00008CFA
		public DateTime? CreateDate
		{
			get
			{
				return this._createdate;
			}
			set
			{
				this._createdate = value;
			}
		}

		// Token: 0x17000712 RID: 1810
		// (get) Token: 0x06000EA9 RID: 3753 RVA: 0x00009D14 File Offset: 0x00008D14
		// (set) Token: 0x06000EA8 RID: 3752 RVA: 0x00009D0B File Offset: 0x00008D0B
		public int? Year
		{
			get
			{
				return this._year;
			}
			set
			{
				this._year = value;
			}
		}

		// Token: 0x17000713 RID: 1811
		// (get) Token: 0x06000EAB RID: 3755 RVA: 0x00009D25 File Offset: 0x00008D25
		// (set) Token: 0x06000EAA RID: 3754 RVA: 0x00009D1C File Offset: 0x00008D1C
		public bool? IsCheck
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

		// Token: 0x17000714 RID: 1812
		// (get) Token: 0x06000EAD RID: 3757 RVA: 0x00009D36 File Offset: 0x00008D36
		// (set) Token: 0x06000EAC RID: 3756 RVA: 0x00009D2D File Offset: 0x00008D2D
		public DateTime? IsCheckDate
		{
			get
			{
				return this._ischeckdate;
			}
			set
			{
				this._ischeckdate = value;
			}
		}

		// Token: 0x04000720 RID: 1824
		private int _trainconfigid;

		// Token: 0x04000721 RID: 1825
		private int? _columnid;

		// Token: 0x04000722 RID: 1826
		private string _columnpath;

		// Token: 0x04000723 RID: 1827
		private int? _creditnum;

		// Token: 0x04000724 RID: 1828
		private int? _creditnumoption;

		// Token: 0x04000725 RID: 1829
		private DateTime? _createdate;

		// Token: 0x04000726 RID: 1830
		private int? _year;

		// Token: 0x04000727 RID: 1831
		private bool? _ischeck;

		// Token: 0x04000728 RID: 1832
		private DateTime? _ischeckdate;
	}
}
