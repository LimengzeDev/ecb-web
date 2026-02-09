using System;

namespace OA.Model
{
	// Token: 0x02000050 RID: 80
	[Serializable]
	public class OA_Topic_New
	{
		// Token: 0x1700035A RID: 858
		// (get) Token: 0x06000703 RID: 1795 RVA: 0x00005C55 File Offset: 0x00003E55
		// (set) Token: 0x06000702 RID: 1794 RVA: 0x00005C4C File Offset: 0x00003E4C
		public int ID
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

		// Token: 0x1700035B RID: 859
		// (get) Token: 0x06000705 RID: 1797 RVA: 0x00005C66 File Offset: 0x00003E66
		// (set) Token: 0x06000704 RID: 1796 RVA: 0x00005C5D File Offset: 0x00003E5D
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

		// Token: 0x1700035C RID: 860
		// (get) Token: 0x06000707 RID: 1799 RVA: 0x00005C77 File Offset: 0x00003E77
		// (set) Token: 0x06000706 RID: 1798 RVA: 0x00005C6E File Offset: 0x00003E6E
		public int Topic_Type
		{
			get
			{
				return this._topic_type;
			}
			set
			{
				this._topic_type = value;
			}
		}

		// Token: 0x1700035D RID: 861
		// (get) Token: 0x06000709 RID: 1801 RVA: 0x00005C88 File Offset: 0x00003E88
		// (set) Token: 0x06000708 RID: 1800 RVA: 0x00005C7F File Offset: 0x00003E7F
		public int End_Year
		{
			get
			{
				return this._end_year;
			}
			set
			{
				this._end_year = value;
			}
		}

		// Token: 0x1700035E RID: 862
		// (get) Token: 0x0600070B RID: 1803 RVA: 0x00005C99 File Offset: 0x00003E99
		// (set) Token: 0x0600070A RID: 1802 RVA: 0x00005C90 File Offset: 0x00003E90
		public int OrderID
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

		// Token: 0x1700035F RID: 863
		// (get) Token: 0x0600070D RID: 1805 RVA: 0x00005CAA File Offset: 0x00003EAA
		// (set) Token: 0x0600070C RID: 1804 RVA: 0x00005CA1 File Offset: 0x00003EA1
		public string Role
		{
			get
			{
				return this._role;
			}
			set
			{
				this._role = value;
			}
		}

		// Token: 0x17000360 RID: 864
		// (get) Token: 0x0600070F RID: 1807 RVA: 0x00005CBB File Offset: 0x00003EBB
		// (set) Token: 0x0600070E RID: 1806 RVA: 0x00005CB2 File Offset: 0x00003EB2
		public bool Is_H
		{
			get
			{
				return this._is_h;
			}
			set
			{
				this._is_h = value;
			}
		}

		// Token: 0x17000361 RID: 865
		// (get) Token: 0x06000711 RID: 1809 RVA: 0x00005CCC File Offset: 0x00003ECC
		// (set) Token: 0x06000710 RID: 1808 RVA: 0x00005CC3 File Offset: 0x00003EC3
		public string Subject_Name
		{
			get
			{
				return this._subject_name;
			}
			set
			{
				this._subject_name = value;
			}
		}

		// Token: 0x17000362 RID: 866
		// (get) Token: 0x06000713 RID: 1811 RVA: 0x00005CDD File Offset: 0x00003EDD
		// (set) Token: 0x06000712 RID: 1810 RVA: 0x00005CD4 File Offset: 0x00003ED4
		public decimal Fee
		{
			get
			{
				return this._fee;
			}
			set
			{
				this._fee = value;
			}
		}

		// Token: 0x17000363 RID: 867
		// (get) Token: 0x06000715 RID: 1813 RVA: 0x00005CEE File Offset: 0x00003EEE
		// (set) Token: 0x06000714 RID: 1812 RVA: 0x00005CE5 File Offset: 0x00003EE5
		public Guid Author
		{
			get
			{
				return this._author;
			}
			set
			{
				this._author = value;
			}
		}

		// Token: 0x17000364 RID: 868
		// (get) Token: 0x06000717 RID: 1815 RVA: 0x00005CFF File Offset: 0x00003EFF
		// (set) Token: 0x06000716 RID: 1814 RVA: 0x00005CF6 File Offset: 0x00003EF6
		public DateTime? AddTime
		{
			get
			{
				return this._addtime;
			}
			set
			{
				this._addtime = value;
			}
		}

		// Token: 0x17000365 RID: 869
		// (get) Token: 0x06000719 RID: 1817 RVA: 0x00005D10 File Offset: 0x00003F10
		// (set) Token: 0x06000718 RID: 1816 RVA: 0x00005D07 File Offset: 0x00003F07
		public int? Topic_Level
		{
			get
			{
				return this._topic_level;
			}
			set
			{
				this._topic_level = value;
			}
		}

		// Token: 0x17000366 RID: 870
		// (get) Token: 0x0600071B RID: 1819 RVA: 0x00005D21 File Offset: 0x00003F21
		// (set) Token: 0x0600071A RID: 1818 RVA: 0x00005D18 File Offset: 0x00003F18
		public string CheckState
		{
			get
			{
				return this._checkstate;
			}
			set
			{
				this._checkstate = value;
			}
		}

		// Token: 0x17000367 RID: 871
		// (get) Token: 0x0600071D RID: 1821 RVA: 0x00005D32 File Offset: 0x00003F32
		// (set) Token: 0x0600071C RID: 1820 RVA: 0x00005D29 File Offset: 0x00003F29
		public string Topic_Number
		{
			get
			{
				return this._topic_number;
			}
			set
			{
				this._topic_number = value;
			}
		}

		// Token: 0x17000368 RID: 872
		// (get) Token: 0x0600071F RID: 1823 RVA: 0x00005D43 File Offset: 0x00003F43
		// (set) Token: 0x0600071E RID: 1822 RVA: 0x00005D3A File Offset: 0x00003F3A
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

		// Token: 0x17000369 RID: 873
		// (get) Token: 0x06000721 RID: 1825 RVA: 0x00005D54 File Offset: 0x00003F54
		// (set) Token: 0x06000720 RID: 1824 RVA: 0x00005D4B File Offset: 0x00003F4B
		public string FileUrl
		{
			get
			{
				return this._fileurl;
			}
			set
			{
				this._fileurl = value;
			}
		}

		// Token: 0x1700036A RID: 874
		// (get) Token: 0x06000723 RID: 1827 RVA: 0x00005D65 File Offset: 0x00003F65
		// (set) Token: 0x06000722 RID: 1826 RVA: 0x00005D5C File Offset: 0x00003F5C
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

		// Token: 0x1700036B RID: 875
		// (get) Token: 0x06000725 RID: 1829 RVA: 0x00005D76 File Offset: 0x00003F76
		// (set) Token: 0x06000724 RID: 1828 RVA: 0x00005D6D File Offset: 0x00003F6D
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

		// Token: 0x0400035A RID: 858
		private int _id;

		// Token: 0x0400035B RID: 859
		private string _name;

		// Token: 0x0400035C RID: 860
		private int _topic_type;

		// Token: 0x0400035D RID: 861
		private int _end_year;

		// Token: 0x0400035E RID: 862
		private int _orderid;

		// Token: 0x0400035F RID: 863
		private string _role;

		// Token: 0x04000360 RID: 864
		private bool _is_h;

		// Token: 0x04000361 RID: 865
		private string _subject_name;

		// Token: 0x04000362 RID: 866
		private decimal _fee;

		// Token: 0x04000363 RID: 867
		private Guid _author;

		// Token: 0x04000364 RID: 868
		private DateTime? _addtime;

		// Token: 0x04000365 RID: 869
		private int? _topic_level;

		// Token: 0x04000366 RID: 870
		private string _checkstate;

		// Token: 0x04000367 RID: 871
		private string _topic_number;

		// Token: 0x04000368 RID: 872
		private DateTime? _checktime;

		// Token: 0x04000369 RID: 873
		private string _fileurl;

		// Token: 0x0400036A RID: 874
		private int? _areaid;

		// Token: 0x0400036B RID: 875
		private string _areapath;
	}
}
