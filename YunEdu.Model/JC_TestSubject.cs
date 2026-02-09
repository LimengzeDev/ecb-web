using System;

namespace YunEdu.Model
{
	// Token: 0x02000049 RID: 73
	[Serializable]
	public class JC_TestSubject
	{
		// Token: 0x17000403 RID: 1027
		// (get) Token: 0x0600084D RID: 2125 RVA: 0x000066C2 File Offset: 0x000056C2
		// (set) Token: 0x0600084E RID: 2126 RVA: 0x000066CA File Offset: 0x000056CA
		public string SchoolYear
		{
			get
			{
				return this._schoolYear;
			}
			set
			{
				this._schoolYear = value;
			}
		}

		// Token: 0x17000404 RID: 1028
		// (get) Token: 0x06000850 RID: 2128 RVA: 0x000066DC File Offset: 0x000056DC
		// (set) Token: 0x0600084F RID: 2127 RVA: 0x000066D3 File Offset: 0x000056D3
		public Guid TestID
		{
			get
			{
				return this._testid;
			}
			set
			{
				this._testid = value;
			}
		}

		// Token: 0x17000405 RID: 1029
		// (get) Token: 0x06000852 RID: 2130 RVA: 0x000066ED File Offset: 0x000056ED
		// (set) Token: 0x06000851 RID: 2129 RVA: 0x000066E4 File Offset: 0x000056E4
		public int? ColumnID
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

		// Token: 0x17000406 RID: 1030
		// (get) Token: 0x06000854 RID: 2132 RVA: 0x000066FE File Offset: 0x000056FE
		// (set) Token: 0x06000853 RID: 2131 RVA: 0x000066F5 File Offset: 0x000056F5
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

		// Token: 0x17000407 RID: 1031
		// (get) Token: 0x06000856 RID: 2134 RVA: 0x0000670F File Offset: 0x0000570F
		// (set) Token: 0x06000855 RID: 2133 RVA: 0x00006706 File Offset: 0x00005706
		public Guid ClassID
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

		// Token: 0x17000408 RID: 1032
		// (get) Token: 0x06000858 RID: 2136 RVA: 0x00006720 File Offset: 0x00005720
		// (set) Token: 0x06000857 RID: 2135 RVA: 0x00006717 File Offset: 0x00005717
		public string SubjectCode
		{
			get
			{
				return this._subjectcode;
			}
			set
			{
				this._subjectcode = value;
			}
		}

		// Token: 0x17000409 RID: 1033
		// (get) Token: 0x0600085A RID: 2138 RVA: 0x00006731 File Offset: 0x00005731
		// (set) Token: 0x06000859 RID: 2137 RVA: 0x00006728 File Offset: 0x00005728
		public int? MaxScore
		{
			get
			{
				return this._maxscore;
			}
			set
			{
				this._maxscore = value;
			}
		}

		// Token: 0x1700040A RID: 1034
		// (get) Token: 0x0600085C RID: 2140 RVA: 0x00006742 File Offset: 0x00005742
		// (set) Token: 0x0600085B RID: 2139 RVA: 0x00006739 File Offset: 0x00005739
		public decimal? ExcellentRate
		{
			get
			{
				return this._excellentrate;
			}
			set
			{
				this._excellentrate = value;
			}
		}

		// Token: 0x1700040B RID: 1035
		// (get) Token: 0x0600085E RID: 2142 RVA: 0x00006753 File Offset: 0x00005753
		// (set) Token: 0x0600085D RID: 2141 RVA: 0x0000674A File Offset: 0x0000574A
		public decimal? QualifiedRate
		{
			get
			{
				return this._qualifiedrate;
			}
			set
			{
				this._qualifiedrate = value;
			}
		}

		// Token: 0x04000416 RID: 1046
		private Guid _testid;

		// Token: 0x04000417 RID: 1047
		private int? _columnid;

		// Token: 0x04000418 RID: 1048
		private string _columnpath;

		// Token: 0x04000419 RID: 1049
		private Guid _classid;

		// Token: 0x0400041A RID: 1050
		private string _subjectcode;

		// Token: 0x0400041B RID: 1051
		private int? _maxscore;

		// Token: 0x0400041C RID: 1052
		private decimal? _excellentrate;

		// Token: 0x0400041D RID: 1053
		private decimal? _qualifiedrate;

		// Token: 0x0400041E RID: 1054
		private string _schoolYear;
	}
}
