using System;

namespace YunEdu.Model
{
	// Token: 0x02000087 RID: 135
	[Serializable]
	public class Train_Credits
	{
		// Token: 0x17000715 RID: 1813
		// (get) Token: 0x06000EB0 RID: 3760 RVA: 0x00009D4F File Offset: 0x00008D4F
		// (set) Token: 0x06000EAF RID: 3759 RVA: 0x00009D46 File Offset: 0x00008D46
		public Guid CreditID
		{
			get
			{
				return this._creditid;
			}
			set
			{
				this._creditid = value;
			}
		}

		// Token: 0x17000716 RID: 1814
		// (get) Token: 0x06000EB2 RID: 3762 RVA: 0x00009D60 File Offset: 0x00008D60
		// (set) Token: 0x06000EB1 RID: 3761 RVA: 0x00009D57 File Offset: 0x00008D57
		public Guid TeacherID
		{
			get
			{
				return this._teacherid;
			}
			set
			{
				this._teacherid = value;
			}
		}

		// Token: 0x17000717 RID: 1815
		// (get) Token: 0x06000EB4 RID: 3764 RVA: 0x00009D71 File Offset: 0x00008D71
		// (set) Token: 0x06000EB3 RID: 3763 RVA: 0x00009D68 File Offset: 0x00008D68
		public string TeacherIdCard
		{
			get
			{
				return this._teacheridcard;
			}
			set
			{
				this._teacheridcard = value;
			}
		}

		// Token: 0x17000718 RID: 1816
		// (get) Token: 0x06000EB6 RID: 3766 RVA: 0x00009D82 File Offset: 0x00008D82
		// (set) Token: 0x06000EB5 RID: 3765 RVA: 0x00009D79 File Offset: 0x00008D79
		public int EducationId
		{
			get
			{
				return this._educationid;
			}
			set
			{
				this._educationid = value;
			}
		}

		// Token: 0x17000719 RID: 1817
		// (get) Token: 0x06000EB8 RID: 3768 RVA: 0x00009D93 File Offset: 0x00008D93
		// (set) Token: 0x06000EB7 RID: 3767 RVA: 0x00009D8A File Offset: 0x00008D8A
		public string CreditSummary
		{
			get
			{
				return this._creditsummary;
			}
			set
			{
				this._creditsummary = value;
			}
		}

		// Token: 0x1700071A RID: 1818
		// (get) Token: 0x06000EBA RID: 3770 RVA: 0x00009DA4 File Offset: 0x00008DA4
		// (set) Token: 0x06000EB9 RID: 3769 RVA: 0x00009D9B File Offset: 0x00008D9B
		public string SchoolProfessional
		{
			get
			{
				return this._schoolprofessional;
			}
			set
			{
				this._schoolprofessional = value;
			}
		}

		// Token: 0x1700071B RID: 1819
		// (get) Token: 0x06000EBC RID: 3772 RVA: 0x00009DB5 File Offset: 0x00008DB5
		// (set) Token: 0x06000EBB RID: 3771 RVA: 0x00009DAC File Offset: 0x00008DAC
		public int CreditScore
		{
			get
			{
				return this._creditscore;
			}
			set
			{
				this._creditscore = value;
			}
		}

		// Token: 0x1700071C RID: 1820
		// (get) Token: 0x06000EBE RID: 3774 RVA: 0x00009DC6 File Offset: 0x00008DC6
		// (set) Token: 0x06000EBD RID: 3773 RVA: 0x00009DBD File Offset: 0x00008DBD
		public int PlanID
		{
			get
			{
				return this._planid;
			}
			set
			{
				this._planid = value;
			}
		}

		// Token: 0x1700071D RID: 1821
		// (get) Token: 0x06000EC0 RID: 3776 RVA: 0x00009DD7 File Offset: 0x00008DD7
		// (set) Token: 0x06000EBF RID: 3775 RVA: 0x00009DCE File Offset: 0x00008DCE
		public DateTime CreateTime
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

		// Token: 0x1700071E RID: 1822
		// (get) Token: 0x06000EC2 RID: 3778 RVA: 0x00009DE8 File Offset: 0x00008DE8
		// (set) Token: 0x06000EC1 RID: 3777 RVA: 0x00009DDF File Offset: 0x00008DDF
		public bool IsPassSchool
		{
			get
			{
				return this._ispassschool;
			}
			set
			{
				this._ispassschool = value;
			}
		}

		// Token: 0x1700071F RID: 1823
		// (get) Token: 0x06000EC4 RID: 3780 RVA: 0x00009DF9 File Offset: 0x00008DF9
		// (set) Token: 0x06000EC3 RID: 3779 RVA: 0x00009DF0 File Offset: 0x00008DF0
		public Guid SchoolPassBy
		{
			get
			{
				return this._schoolpassby;
			}
			set
			{
				this._schoolpassby = value;
			}
		}

		// Token: 0x17000720 RID: 1824
		// (get) Token: 0x06000EC6 RID: 3782 RVA: 0x00009E0A File Offset: 0x00008E0A
		// (set) Token: 0x06000EC5 RID: 3781 RVA: 0x00009E01 File Offset: 0x00008E01
		public DateTime ShoolPassTime
		{
			get
			{
				return this._shoolpasstime;
			}
			set
			{
				this._shoolpasstime = value;
			}
		}

		// Token: 0x17000721 RID: 1825
		// (get) Token: 0x06000EC8 RID: 3784 RVA: 0x00009E1B File Offset: 0x00008E1B
		// (set) Token: 0x06000EC7 RID: 3783 RVA: 0x00009E12 File Offset: 0x00008E12
		public string ShoolPassSummary
		{
			get
			{
				return this._shoolpasssummary;
			}
			set
			{
				this._shoolpasssummary = value;
			}
		}

		// Token: 0x17000722 RID: 1826
		// (get) Token: 0x06000ECA RID: 3786 RVA: 0x00009E2C File Offset: 0x00008E2C
		// (set) Token: 0x06000EC9 RID: 3785 RVA: 0x00009E23 File Offset: 0x00008E23
		public bool IsPassCounty
		{
			get
			{
				return this._ispasscounty;
			}
			set
			{
				this._ispasscounty = value;
			}
		}

		// Token: 0x17000723 RID: 1827
		// (get) Token: 0x06000ECC RID: 3788 RVA: 0x00009E3D File Offset: 0x00008E3D
		// (set) Token: 0x06000ECB RID: 3787 RVA: 0x00009E34 File Offset: 0x00008E34
		public Guid CountyPassBy
		{
			get
			{
				return this._countypassby;
			}
			set
			{
				this._countypassby = value;
			}
		}

		// Token: 0x17000724 RID: 1828
		// (get) Token: 0x06000ECE RID: 3790 RVA: 0x00009E4E File Offset: 0x00008E4E
		// (set) Token: 0x06000ECD RID: 3789 RVA: 0x00009E45 File Offset: 0x00008E45
		public DateTime CountyPassTime
		{
			get
			{
				return this._countypasstime;
			}
			set
			{
				this._countypasstime = value;
			}
		}

		// Token: 0x17000725 RID: 1829
		// (get) Token: 0x06000ED0 RID: 3792 RVA: 0x00009E5F File Offset: 0x00008E5F
		// (set) Token: 0x06000ECF RID: 3791 RVA: 0x00009E56 File Offset: 0x00008E56
		public string CountyPassSummary
		{
			get
			{
				return this._countypasssummary;
			}
			set
			{
				this._countypasssummary = value;
			}
		}

		// Token: 0x17000726 RID: 1830
		// (get) Token: 0x06000ED2 RID: 3794 RVA: 0x00009E70 File Offset: 0x00008E70
		// (set) Token: 0x06000ED1 RID: 3793 RVA: 0x00009E67 File Offset: 0x00008E67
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

		// Token: 0x17000727 RID: 1831
		// (get) Token: 0x06000ED4 RID: 3796 RVA: 0x00009E81 File Offset: 0x00008E81
		// (set) Token: 0x06000ED3 RID: 3795 RVA: 0x00009E78 File Offset: 0x00008E78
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

		// Token: 0x17000728 RID: 1832
		// (get) Token: 0x06000ED6 RID: 3798 RVA: 0x00009E92 File Offset: 0x00008E92
		// (set) Token: 0x06000ED5 RID: 3797 RVA: 0x00009E89 File Offset: 0x00008E89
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

		// Token: 0x17000729 RID: 1833
		// (get) Token: 0x06000ED8 RID: 3800 RVA: 0x00009EA3 File Offset: 0x00008EA3
		// (set) Token: 0x06000ED7 RID: 3799 RVA: 0x00009E9A File Offset: 0x00008E9A
		public string FilePath1
		{
			get
			{
				return this._filepath1;
			}
			set
			{
				this._filepath1 = value;
			}
		}

		// Token: 0x1700072A RID: 1834
		// (get) Token: 0x06000EDA RID: 3802 RVA: 0x00009EB4 File Offset: 0x00008EB4
		// (set) Token: 0x06000ED9 RID: 3801 RVA: 0x00009EAB File Offset: 0x00008EAB
		public string FilePath2
		{
			get
			{
				return this._filepath2;
			}
			set
			{
				this._filepath2 = value;
			}
		}

		// Token: 0x1700072B RID: 1835
		// (get) Token: 0x06000EDC RID: 3804 RVA: 0x00009EC5 File Offset: 0x00008EC5
		// (set) Token: 0x06000EDB RID: 3803 RVA: 0x00009EBC File Offset: 0x00008EBC
		public string FilePath3
		{
			get
			{
				return this._filepath3;
			}
			set
			{
				this._filepath3 = value;
			}
		}

		// Token: 0x1700072C RID: 1836
		// (get) Token: 0x06000EDE RID: 3806 RVA: 0x00009ED6 File Offset: 0x00008ED6
		// (set) Token: 0x06000EDD RID: 3805 RVA: 0x00009ECD File Offset: 0x00008ECD
		public string FilePath4
		{
			get
			{
				return this._filepath4;
			}
			set
			{
				this._filepath4 = value;
			}
		}

		// Token: 0x1700072D RID: 1837
		// (get) Token: 0x06000EE0 RID: 3808 RVA: 0x00009EE7 File Offset: 0x00008EE7
		// (set) Token: 0x06000EDF RID: 3807 RVA: 0x00009EDE File Offset: 0x00008EDE
		public string FilePath5
		{
			get
			{
				return this._filepath5;
			}
			set
			{
				this._filepath5 = value;
			}
		}

		// Token: 0x1700072E RID: 1838
		// (get) Token: 0x06000EE2 RID: 3810 RVA: 0x00009EF8 File Offset: 0x00008EF8
		// (set) Token: 0x06000EE1 RID: 3809 RVA: 0x00009EEF File Offset: 0x00008EEF
		public string FilePath6
		{
			get
			{
				return this._filepath6;
			}
			set
			{
				this._filepath6 = value;
			}
		}

		// Token: 0x1700072F RID: 1839
		// (get) Token: 0x06000EE4 RID: 3812 RVA: 0x00009F09 File Offset: 0x00008F09
		// (set) Token: 0x06000EE3 RID: 3811 RVA: 0x00009F00 File Offset: 0x00008F00
		public string FilePath7
		{
			get
			{
				return this._filepath7;
			}
			set
			{
				this._filepath7 = value;
			}
		}

		// Token: 0x17000730 RID: 1840
		// (get) Token: 0x06000EE6 RID: 3814 RVA: 0x00009F1A File Offset: 0x00008F1A
		// (set) Token: 0x06000EE5 RID: 3813 RVA: 0x00009F11 File Offset: 0x00008F11
		public int CreditYear
		{
			get
			{
				return this._credityear;
			}
			set
			{
				this._credityear = value;
			}
		}

		// Token: 0x17000731 RID: 1841
		// (get) Token: 0x06000EE8 RID: 3816 RVA: 0x00009F2B File Offset: 0x00008F2B
		// (set) Token: 0x06000EE7 RID: 3815 RVA: 0x00009F22 File Offset: 0x00008F22
		public bool? IsPassProvince
		{
			get
			{
				return this._ispassprovince;
			}
			set
			{
				this._ispassprovince = value;
			}
		}

		// Token: 0x17000732 RID: 1842
		// (get) Token: 0x06000EEA RID: 3818 RVA: 0x00009F3C File Offset: 0x00008F3C
		// (set) Token: 0x06000EE9 RID: 3817 RVA: 0x00009F33 File Offset: 0x00008F33
		public DateTime? ProvincePassTime
		{
			get
			{
				return this._provincepasstime;
			}
			set
			{
				this._provincepasstime = value;
			}
		}

		// Token: 0x17000733 RID: 1843
		// (get) Token: 0x06000EEC RID: 3820 RVA: 0x00009F4D File Offset: 0x00008F4D
		// (set) Token: 0x06000EEB RID: 3819 RVA: 0x00009F44 File Offset: 0x00008F44
		public Guid ProvincePassBy
		{
			get
			{
				return this._provincepassby;
			}
			set
			{
				this._provincepassby = value;
			}
		}

		// Token: 0x04000729 RID: 1833
		private Guid _creditid;

		// Token: 0x0400072A RID: 1834
		private Guid _teacherid;

		// Token: 0x0400072B RID: 1835
		private string _teacheridcard;

		// Token: 0x0400072C RID: 1836
		private int _educationid;

		// Token: 0x0400072D RID: 1837
		private string _creditsummary;

		// Token: 0x0400072E RID: 1838
		private string _schoolprofessional;

		// Token: 0x0400072F RID: 1839
		private int _creditscore;

		// Token: 0x04000730 RID: 1840
		private int _planid;

		// Token: 0x04000731 RID: 1841
		private DateTime _createtime;

		// Token: 0x04000732 RID: 1842
		private bool _ispassschool;

		// Token: 0x04000733 RID: 1843
		private Guid _schoolpassby;

		// Token: 0x04000734 RID: 1844
		private DateTime _shoolpasstime;

		// Token: 0x04000735 RID: 1845
		private string _shoolpasssummary;

		// Token: 0x04000736 RID: 1846
		private bool _ispasscounty;

		// Token: 0x04000737 RID: 1847
		private Guid _countypassby;

		// Token: 0x04000738 RID: 1848
		private DateTime _countypasstime;

		// Token: 0x04000739 RID: 1849
		private string _countypasssummary;

		// Token: 0x0400073A RID: 1850
		private bool _isover;

		// Token: 0x0400073B RID: 1851
		private int _columnid;

		// Token: 0x0400073C RID: 1852
		private string _columnpath;

		// Token: 0x0400073D RID: 1853
		private string _filepath1;

		// Token: 0x0400073E RID: 1854
		private string _filepath2;

		// Token: 0x0400073F RID: 1855
		private string _filepath3;

		// Token: 0x04000740 RID: 1856
		private string _filepath4;

		// Token: 0x04000741 RID: 1857
		private string _filepath5;

		// Token: 0x04000742 RID: 1858
		private string _filepath6;

		// Token: 0x04000743 RID: 1859
		private string _filepath7;

		// Token: 0x04000744 RID: 1860
		private int _credityear;

		// Token: 0x04000745 RID: 1861
		private bool? _ispassprovince;

		// Token: 0x04000746 RID: 1862
		private DateTime? _provincepasstime;

		// Token: 0x04000747 RID: 1863
		private Guid _provincepassby;
	}
}
