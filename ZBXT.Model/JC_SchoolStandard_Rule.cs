using System;

namespace ZBXT.Model
{
	// Token: 0x02000004 RID: 4
	[Serializable]
	public class JC_SchoolStandard_Rule
	{
		// Token: 0x17000033 RID: 51
		// (get) Token: 0x06000069 RID: 105 RVA: 0x000023C3 File Offset: 0x000005C3
		// (set) Token: 0x06000068 RID: 104 RVA: 0x000023BA File Offset: 0x000005BA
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

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x0600006B RID: 107 RVA: 0x000023D4 File Offset: 0x000005D4
		// (set) Token: 0x0600006A RID: 106 RVA: 0x000023CB File Offset: 0x000005CB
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

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x0600006D RID: 109 RVA: 0x000023E5 File Offset: 0x000005E5
		// (set) Token: 0x0600006C RID: 108 RVA: 0x000023DC File Offset: 0x000005DC
		public int? StageType
		{
			get
			{
				return this._stagetype;
			}
			set
			{
				this._stagetype = value;
			}
		}

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x0600006F RID: 111 RVA: 0x000023F6 File Offset: 0x000005F6
		// (set) Token: 0x0600006E RID: 110 RVA: 0x000023ED File Offset: 0x000005ED
		public decimal? AvgTotalArea
		{
			get
			{
				return this._avgtotalarea;
			}
			set
			{
				this._avgtotalarea = value;
			}
		}

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x06000071 RID: 113 RVA: 0x00002407 File Offset: 0x00000607
		// (set) Token: 0x06000070 RID: 112 RVA: 0x000023FE File Offset: 0x000005FE
		public decimal? AvgBuildArea
		{
			get
			{
				return this._avgbuildarea;
			}
			set
			{
				this._avgbuildarea = value;
			}
		}

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x06000073 RID: 115 RVA: 0x00002418 File Offset: 0x00000618
		// (set) Token: 0x06000072 RID: 114 RVA: 0x0000240F File Offset: 0x0000060F
		public decimal? AvgSportArea
		{
			get
			{
				return this._avgsportarea;
			}
			set
			{
				this._avgsportarea = value;
			}
		}

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x06000075 RID: 117 RVA: 0x00002429 File Offset: 0x00000629
		// (set) Token: 0x06000074 RID: 116 RVA: 0x00002420 File Offset: 0x00000620
		public decimal? AvgDeviceNum
		{
			get
			{
				return this._avgdevicenum;
			}
			set
			{
				this._avgdevicenum = value;
			}
		}

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x06000077 RID: 119 RVA: 0x0000243A File Offset: 0x0000063A
		// (set) Token: 0x06000076 RID: 118 RVA: 0x00002431 File Offset: 0x00000631
		public decimal? AvgAssistArea
		{
			get
			{
				return this._avgassistarea;
			}
			set
			{
				this._avgassistarea = value;
			}
		}

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x06000079 RID: 121 RVA: 0x0000244B File Offset: 0x0000064B
		// (set) Token: 0x06000078 RID: 120 RVA: 0x00002442 File Offset: 0x00000642
		public decimal? AvgBookNum
		{
			get
			{
				return this._avgbooknum;
			}
			set
			{
				this._avgbooknum = value;
			}
		}

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x0600007B RID: 123 RVA: 0x0000245C File Offset: 0x0000065C
		// (set) Token: 0x0600007A RID: 122 RVA: 0x00002453 File Offset: 0x00000653
		public decimal? AvgPCNum
		{
			get
			{
				return this._avgpcnum;
			}
			set
			{
				this._avgpcnum = value;
			}
		}

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x0600007D RID: 125 RVA: 0x0000246D File Offset: 0x0000066D
		// (set) Token: 0x0600007C RID: 124 RVA: 0x00002464 File Offset: 0x00000664
		public decimal? AvgClassNum
		{
			get
			{
				return this._avgclassnum;
			}
			set
			{
				this._avgclassnum = value;
			}
		}

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x0600007F RID: 127 RVA: 0x0000247E File Offset: 0x0000067E
		// (set) Token: 0x0600007E RID: 126 RVA: 0x00002475 File Offset: 0x00000675
		public decimal? AvgTaskTeaNum
		{
			get
			{
				return this._avgtaskteanum;
			}
			set
			{
				this._avgtaskteanum = value;
			}
		}

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x06000081 RID: 129 RVA: 0x0000248F File Offset: 0x0000068F
		// (set) Token: 0x06000080 RID: 128 RVA: 0x00002486 File Offset: 0x00000686
		public decimal? AvgCollegeTeaNum
		{
			get
			{
				return this._avgcollegeteanum;
			}
			set
			{
				this._avgcollegeteanum = value;
			}
		}

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x06000083 RID: 131 RVA: 0x000024A0 File Offset: 0x000006A0
		// (set) Token: 0x06000082 RID: 130 RVA: 0x00002497 File Offset: 0x00000697
		public decimal? AvgSeniorTeaNum
		{
			get
			{
				return this._avgseniorteanum;
			}
			set
			{
				this._avgseniorteanum = value;
			}
		}

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x06000085 RID: 133 RVA: 0x000024B1 File Offset: 0x000006B1
		// (set) Token: 0x06000084 RID: 132 RVA: 0x000024A8 File Offset: 0x000006A8
		public decimal? AvgGraduationNum
		{
			get
			{
				return this._avggraduationnum;
			}
			set
			{
				this._avggraduationnum = value;
			}
		}

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x06000087 RID: 135 RVA: 0x000024C2 File Offset: 0x000006C2
		// (set) Token: 0x06000086 RID: 134 RVA: 0x000024B9 File Offset: 0x000006B9
		public decimal? AvgHeathyStuNum
		{
			get
			{
				return this._avgheathystunum;
			}
			set
			{
				this._avgheathystunum = value;
			}
		}

		// Token: 0x04000034 RID: 52
		private int? _columnid;

		// Token: 0x04000035 RID: 53
		private string _columnpath;

		// Token: 0x04000036 RID: 54
		private int? _stagetype;

		// Token: 0x04000037 RID: 55
		private decimal? _avgtotalarea;

		// Token: 0x04000038 RID: 56
		private decimal? _avgbuildarea;

		// Token: 0x04000039 RID: 57
		private decimal? _avgsportarea;

		// Token: 0x0400003A RID: 58
		private decimal? _avgdevicenum;

		// Token: 0x0400003B RID: 59
		private decimal? _avgassistarea;

		// Token: 0x0400003C RID: 60
		private decimal? _avgbooknum;

		// Token: 0x0400003D RID: 61
		private decimal? _avgpcnum;

		// Token: 0x0400003E RID: 62
		private decimal? _avgclassnum;

		// Token: 0x0400003F RID: 63
		private decimal? _avgtaskteanum;

		// Token: 0x04000040 RID: 64
		private decimal? _avgcollegeteanum;

		// Token: 0x04000041 RID: 65
		private decimal? _avgseniorteanum;

		// Token: 0x04000042 RID: 66
		private decimal? _avggraduationnum;

		// Token: 0x04000043 RID: 67
		private decimal? _avgheathystunum;
	}
}
