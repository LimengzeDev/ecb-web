using System;

namespace YunEdu.Model
{
	// Token: 0x02000088 RID: 136
	[Serializable]
	public class Train_Experts
	{
		// Token: 0x17000734 RID: 1844
		// (get) Token: 0x06000EEF RID: 3823 RVA: 0x00009F7E File Offset: 0x00008F7E
		// (set) Token: 0x06000EEE RID: 3822 RVA: 0x00009F75 File Offset: 0x00008F75
		public Guid ExpertID
		{
			get
			{
				return this._expertid;
			}
			set
			{
				this._expertid = value;
			}
		}

		// Token: 0x17000735 RID: 1845
		// (get) Token: 0x06000EF1 RID: 3825 RVA: 0x00009F8F File Offset: 0x00008F8F
		// (set) Token: 0x06000EF0 RID: 3824 RVA: 0x00009F86 File Offset: 0x00008F86
		public string ExpertName
		{
			get
			{
				return this._expertname;
			}
			set
			{
				this._expertname = value;
			}
		}

		// Token: 0x17000736 RID: 1846
		// (get) Token: 0x06000EF3 RID: 3827 RVA: 0x00009FA0 File Offset: 0x00008FA0
		// (set) Token: 0x06000EF2 RID: 3826 RVA: 0x00009F97 File Offset: 0x00008F97
		public string ExpertNo
		{
			get
			{
				return this._expertno;
			}
			set
			{
				this._expertno = value;
			}
		}

		// Token: 0x17000737 RID: 1847
		// (get) Token: 0x06000EF5 RID: 3829 RVA: 0x00009FB1 File Offset: 0x00008FB1
		// (set) Token: 0x06000EF4 RID: 3828 RVA: 0x00009FA8 File Offset: 0x00008FA8
		public string ExpertPwd
		{
			get
			{
				return this._expertpwd;
			}
			set
			{
				this._expertpwd = value;
			}
		}

		// Token: 0x17000738 RID: 1848
		// (get) Token: 0x06000EF7 RID: 3831 RVA: 0x00009FC2 File Offset: 0x00008FC2
		// (set) Token: 0x06000EF6 RID: 3830 RVA: 0x00009FB9 File Offset: 0x00008FB9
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

		// Token: 0x17000739 RID: 1849
		// (get) Token: 0x06000EF9 RID: 3833 RVA: 0x00009FD3 File Offset: 0x00008FD3
		// (set) Token: 0x06000EF8 RID: 3832 RVA: 0x00009FCA File Offset: 0x00008FCA
		public string Sex
		{
			get
			{
				return this._sex;
			}
			set
			{
				this._sex = value;
			}
		}

		// Token: 0x1700073A RID: 1850
		// (get) Token: 0x06000EFB RID: 3835 RVA: 0x00009FE4 File Offset: 0x00008FE4
		// (set) Token: 0x06000EFA RID: 3834 RVA: 0x00009FDB File Offset: 0x00008FDB
		public string ExperSummary
		{
			get
			{
				return this._expersummary;
			}
			set
			{
				this._expersummary = value;
			}
		}

		// Token: 0x1700073B RID: 1851
		// (get) Token: 0x06000EFD RID: 3837 RVA: 0x00009FF5 File Offset: 0x00008FF5
		// (set) Token: 0x06000EFC RID: 3836 RVA: 0x00009FEC File Offset: 0x00008FEC
		public string IdCard
		{
			get
			{
				return this._idcard;
			}
			set
			{
				this._idcard = value;
			}
		}

		// Token: 0x1700073C RID: 1852
		// (get) Token: 0x06000EFF RID: 3839 RVA: 0x0000A006 File Offset: 0x00009006
		// (set) Token: 0x06000EFE RID: 3838 RVA: 0x00009FFD File Offset: 0x00008FFD
		public string ExperPeriod
		{
			get
			{
				return this._experperiod;
			}
			set
			{
				this._experperiod = value;
			}
		}

		// Token: 0x1700073D RID: 1853
		// (get) Token: 0x06000F01 RID: 3841 RVA: 0x0000A017 File Offset: 0x00009017
		// (set) Token: 0x06000F00 RID: 3840 RVA: 0x0000A00E File Offset: 0x0000900E
		public string ExperSubject
		{
			get
			{
				return this._expersubject;
			}
			set
			{
				this._expersubject = value;
			}
		}

		// Token: 0x1700073E RID: 1854
		// (get) Token: 0x06000F03 RID: 3843 RVA: 0x0000A028 File Offset: 0x00009028
		// (set) Token: 0x06000F02 RID: 3842 RVA: 0x0000A01F File Offset: 0x0000901F
		public string ExperResearch
		{
			get
			{
				return this._experresearch;
			}
			set
			{
				this._experresearch = value;
			}
		}

		// Token: 0x1700073F RID: 1855
		// (get) Token: 0x06000F05 RID: 3845 RVA: 0x0000A039 File Offset: 0x00009039
		// (set) Token: 0x06000F04 RID: 3844 RVA: 0x0000A030 File Offset: 0x00009030
		public Guid OrgID
		{
			get
			{
				return this._orgid;
			}
			set
			{
				this._orgid = value;
			}
		}

		// Token: 0x17000740 RID: 1856
		// (get) Token: 0x06000F07 RID: 3847 RVA: 0x0000A04A File Offset: 0x0000904A
		// (set) Token: 0x06000F06 RID: 3846 RVA: 0x0000A041 File Offset: 0x00009041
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

		// Token: 0x17000741 RID: 1857
		// (get) Token: 0x06000F09 RID: 3849 RVA: 0x0000A05B File Offset: 0x0000905B
		// (set) Token: 0x06000F08 RID: 3848 RVA: 0x0000A052 File Offset: 0x00009052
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

		// Token: 0x17000742 RID: 1858
		// (get) Token: 0x06000F0B RID: 3851 RVA: 0x0000A06C File Offset: 0x0000906C
		// (set) Token: 0x06000F0A RID: 3850 RVA: 0x0000A063 File Offset: 0x00009063
		public bool? IsSendCheck
		{
			get
			{
				return this._issendcheck;
			}
			set
			{
				this._issendcheck = value;
			}
		}

		// Token: 0x17000743 RID: 1859
		// (get) Token: 0x06000F0D RID: 3853 RVA: 0x0000A07D File Offset: 0x0000907D
		// (set) Token: 0x06000F0C RID: 3852 RVA: 0x0000A074 File Offset: 0x00009074
		public DateTime? SendCheckTime
		{
			get
			{
				return this._sendchecktime;
			}
			set
			{
				this._sendchecktime = value;
			}
		}

		// Token: 0x17000744 RID: 1860
		// (get) Token: 0x06000F0F RID: 3855 RVA: 0x0000A08E File Offset: 0x0000908E
		// (set) Token: 0x06000F0E RID: 3854 RVA: 0x0000A085 File Offset: 0x00009085
		public Guid SendCheckBy
		{
			get
			{
				return this._sendcheckby;
			}
			set
			{
				this._sendcheckby = value;
			}
		}

		// Token: 0x17000745 RID: 1861
		// (get) Token: 0x06000F11 RID: 3857 RVA: 0x0000A09F File Offset: 0x0000909F
		// (set) Token: 0x06000F10 RID: 3856 RVA: 0x0000A096 File Offset: 0x00009096
		public bool? IsPassed
		{
			get
			{
				return this._ispassed;
			}
			set
			{
				this._ispassed = value;
			}
		}

		// Token: 0x17000746 RID: 1862
		// (get) Token: 0x06000F13 RID: 3859 RVA: 0x0000A0B0 File Offset: 0x000090B0
		// (set) Token: 0x06000F12 RID: 3858 RVA: 0x0000A0A7 File Offset: 0x000090A7
		public DateTime? PassTime
		{
			get
			{
				return this._passtime;
			}
			set
			{
				this._passtime = value;
			}
		}

		// Token: 0x17000747 RID: 1863
		// (get) Token: 0x06000F15 RID: 3861 RVA: 0x0000A0C1 File Offset: 0x000090C1
		// (set) Token: 0x06000F14 RID: 3860 RVA: 0x0000A0B8 File Offset: 0x000090B8
		public Guid PassBy
		{
			get
			{
				return this._passby;
			}
			set
			{
				this._passby = value;
			}
		}

		// Token: 0x17000748 RID: 1864
		// (get) Token: 0x06000F17 RID: 3863 RVA: 0x0000A0D2 File Offset: 0x000090D2
		// (set) Token: 0x06000F16 RID: 3862 RVA: 0x0000A0C9 File Offset: 0x000090C9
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

		// Token: 0x17000749 RID: 1865
		// (get) Token: 0x06000F19 RID: 3865 RVA: 0x0000A0E3 File Offset: 0x000090E3
		// (set) Token: 0x06000F18 RID: 3864 RVA: 0x0000A0DA File Offset: 0x000090DA
		public string Mobile
		{
			get
			{
				return this._mobile;
			}
			set
			{
				this._mobile = value;
			}
		}

		// Token: 0x1700074A RID: 1866
		// (get) Token: 0x06000F1B RID: 3867 RVA: 0x0000A0F4 File Offset: 0x000090F4
		// (set) Token: 0x06000F1A RID: 3866 RVA: 0x0000A0EB File Offset: 0x000090EB
		public string Telephone
		{
			get
			{
				return this._telephone;
			}
			set
			{
				this._telephone = value;
			}
		}

		// Token: 0x1700074B RID: 1867
		// (get) Token: 0x06000F1D RID: 3869 RVA: 0x0000A105 File Offset: 0x00009105
		// (set) Token: 0x06000F1C RID: 3868 RVA: 0x0000A0FC File Offset: 0x000090FC
		public string UserPhoto
		{
			get
			{
				return this._userphoto;
			}
			set
			{
				this._userphoto = value;
			}
		}

		// Token: 0x1700074C RID: 1868
		// (get) Token: 0x06000F1F RID: 3871 RVA: 0x0000A116 File Offset: 0x00009116
		// (set) Token: 0x06000F1E RID: 3870 RVA: 0x0000A10D File Offset: 0x0000910D
		public string Address
		{
			get
			{
				return this._address;
			}
			set
			{
				this._address = value;
			}
		}

		// Token: 0x1700074D RID: 1869
		// (get) Token: 0x06000F21 RID: 3873 RVA: 0x0000A127 File Offset: 0x00009127
		// (set) Token: 0x06000F20 RID: 3872 RVA: 0x0000A11E File Offset: 0x0000911E
		public string PostCode
		{
			get
			{
				return this._postcode;
			}
			set
			{
				this._postcode = value;
			}
		}

		// Token: 0x1700074E RID: 1870
		// (get) Token: 0x06000F23 RID: 3875 RVA: 0x0000A138 File Offset: 0x00009138
		// (set) Token: 0x06000F22 RID: 3874 RVA: 0x0000A12F File Offset: 0x0000912F
		public int? Version
		{
			get
			{
				return this._version;
			}
			set
			{
				this._version = value;
			}
		}

		// Token: 0x1700074F RID: 1871
		// (get) Token: 0x06000F25 RID: 3877 RVA: 0x0000A149 File Offset: 0x00009149
		// (set) Token: 0x06000F24 RID: 3876 RVA: 0x0000A140 File Offset: 0x00009140
		public string Postion
		{
			get
			{
				return this._postion;
			}
			set
			{
				this._postion = value;
			}
		}

		// Token: 0x17000750 RID: 1872
		// (get) Token: 0x06000F27 RID: 3879 RVA: 0x0000A15A File Offset: 0x0000915A
		// (set) Token: 0x06000F26 RID: 3878 RVA: 0x0000A151 File Offset: 0x00009151
		public string Email
		{
			get
			{
				return this._email;
			}
			set
			{
				this._email = value;
			}
		}

		// Token: 0x17000751 RID: 1873
		// (get) Token: 0x06000F29 RID: 3881 RVA: 0x0000A16B File Offset: 0x0000916B
		// (set) Token: 0x06000F28 RID: 3880 RVA: 0x0000A162 File Offset: 0x00009162
		public DateTime? Birthday
		{
			get
			{
				return this._birthday;
			}
			set
			{
				this._birthday = value;
			}
		}

		// Token: 0x17000752 RID: 1874
		// (get) Token: 0x06000F2B RID: 3883 RVA: 0x0000A17C File Offset: 0x0000917C
		// (set) Token: 0x06000F2A RID: 3882 RVA: 0x0000A173 File Offset: 0x00009173
		public string Degree
		{
			get
			{
				return this._degree;
			}
			set
			{
				this._degree = value;
			}
		}

		// Token: 0x17000753 RID: 1875
		// (get) Token: 0x06000F2D RID: 3885 RVA: 0x0000A18D File Offset: 0x0000918D
		// (set) Token: 0x06000F2C RID: 3884 RVA: 0x0000A184 File Offset: 0x00009184
		public string Major
		{
			get
			{
				return this._major;
			}
			set
			{
				this._major = value;
			}
		}

		// Token: 0x04000748 RID: 1864
		private Guid _expertid;

		// Token: 0x04000749 RID: 1865
		private string _expertname;

		// Token: 0x0400074A RID: 1866
		private string _expertno;

		// Token: 0x0400074B RID: 1867
		private string _expertpwd;

		// Token: 0x0400074C RID: 1868
		private Guid _userid;

		// Token: 0x0400074D RID: 1869
		private string _sex;

		// Token: 0x0400074E RID: 1870
		private string _expersummary;

		// Token: 0x0400074F RID: 1871
		private string _idcard;

		// Token: 0x04000750 RID: 1872
		private string _experperiod;

		// Token: 0x04000751 RID: 1873
		private string _expersubject;

		// Token: 0x04000752 RID: 1874
		private string _experresearch;

		// Token: 0x04000753 RID: 1875
		private Guid _orgid;

		// Token: 0x04000754 RID: 1876
		private DateTime? _createtime;

		// Token: 0x04000755 RID: 1877
		private string _columnpath;

		// Token: 0x04000756 RID: 1878
		private bool? _issendcheck = new bool?(false);

		// Token: 0x04000757 RID: 1879
		private DateTime? _sendchecktime;

		// Token: 0x04000758 RID: 1880
		private Guid _sendcheckby;

		// Token: 0x04000759 RID: 1881
		private bool? _ispassed = new bool?(false);

		// Token: 0x0400075A RID: 1882
		private DateTime? _passtime;

		// Token: 0x0400075B RID: 1883
		private Guid _passby;

		// Token: 0x0400075C RID: 1884
		private int? _columnid;

		// Token: 0x0400075D RID: 1885
		private string _mobile;

		// Token: 0x0400075E RID: 1886
		private string _telephone;

		// Token: 0x0400075F RID: 1887
		private string _userphoto;

		// Token: 0x04000760 RID: 1888
		private string _address;

		// Token: 0x04000761 RID: 1889
		private string _postcode;

		// Token: 0x04000762 RID: 1890
		private int? _version;

		// Token: 0x04000763 RID: 1891
		private string _postion;

		// Token: 0x04000764 RID: 1892
		private string _email;

		// Token: 0x04000765 RID: 1893
		private DateTime? _birthday;

		// Token: 0x04000766 RID: 1894
		private string _degree;

		// Token: 0x04000767 RID: 1895
		private string _major;
	}
}
