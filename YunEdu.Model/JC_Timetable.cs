using System;

namespace YunEdu.Model
{
	// Token: 0x0200004A RID: 74
	[Serializable]
	public class JC_Timetable
	{
		// Token: 0x1700040C RID: 1036
		// (get) Token: 0x06000860 RID: 2144 RVA: 0x00006763 File Offset: 0x00005763
		// (set) Token: 0x06000861 RID: 2145 RVA: 0x0000676B File Offset: 0x0000576B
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

		// Token: 0x1700040D RID: 1037
		// (get) Token: 0x06000863 RID: 2147 RVA: 0x0000677D File Offset: 0x0000577D
		// (set) Token: 0x06000862 RID: 2146 RVA: 0x00006774 File Offset: 0x00005774
		public Guid ID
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

		// Token: 0x1700040E RID: 1038
		// (get) Token: 0x06000865 RID: 2149 RVA: 0x0000678E File Offset: 0x0000578E
		// (set) Token: 0x06000864 RID: 2148 RVA: 0x00006785 File Offset: 0x00005785
		public int? SchoolColumnID
		{
			get
			{
				return this._schoolcolumnid;
			}
			set
			{
				this._schoolcolumnid = value;
			}
		}

		// Token: 0x1700040F RID: 1039
		// (get) Token: 0x06000867 RID: 2151 RVA: 0x0000679F File Offset: 0x0000579F
		// (set) Token: 0x06000866 RID: 2150 RVA: 0x00006796 File Offset: 0x00005796
		public string SchoolColumnPath
		{
			get
			{
				return this._schoolcolumnpath;
			}
			set
			{
				this._schoolcolumnpath = value;
			}
		}

		// Token: 0x17000410 RID: 1040
		// (get) Token: 0x06000869 RID: 2153 RVA: 0x000067B0 File Offset: 0x000057B0
		// (set) Token: 0x06000868 RID: 2152 RVA: 0x000067A7 File Offset: 0x000057A7
		public Guid GradeID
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

		// Token: 0x17000411 RID: 1041
		// (get) Token: 0x0600086B RID: 2155 RVA: 0x000067C1 File Offset: 0x000057C1
		// (set) Token: 0x0600086A RID: 2154 RVA: 0x000067B8 File Offset: 0x000057B8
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

		// Token: 0x17000412 RID: 1042
		// (get) Token: 0x0600086D RID: 2157 RVA: 0x000067D2 File Offset: 0x000057D2
		// (set) Token: 0x0600086C RID: 2156 RVA: 0x000067C9 File Offset: 0x000057C9
		public Guid TermID
		{
			get
			{
				return this._termid;
			}
			set
			{
				this._termid = value;
			}
		}

		// Token: 0x17000413 RID: 1043
		// (get) Token: 0x0600086F RID: 2159 RVA: 0x000067E3 File Offset: 0x000057E3
		// (set) Token: 0x0600086E RID: 2158 RVA: 0x000067DA File Offset: 0x000057DA
		public string Weekday
		{
			get
			{
				return this._weekday;
			}
			set
			{
				this._weekday = value;
			}
		}

		// Token: 0x17000414 RID: 1044
		// (get) Token: 0x06000870 RID: 2160 RVA: 0x000067EB File Offset: 0x000057EB
		// (set) Token: 0x06000871 RID: 2161 RVA: 0x000067F3 File Offset: 0x000057F3
		public string Class0
		{
			get
			{
				return this._class0;
			}
			set
			{
				this._class0 = value;
			}
		}

		// Token: 0x17000415 RID: 1045
		// (get) Token: 0x06000873 RID: 2163 RVA: 0x00006805 File Offset: 0x00005805
		// (set) Token: 0x06000872 RID: 2162 RVA: 0x000067FC File Offset: 0x000057FC
		public string Class1
		{
			get
			{
				return this._class1;
			}
			set
			{
				this._class1 = value;
			}
		}

		// Token: 0x17000416 RID: 1046
		// (get) Token: 0x06000875 RID: 2165 RVA: 0x00006816 File Offset: 0x00005816
		// (set) Token: 0x06000874 RID: 2164 RVA: 0x0000680D File Offset: 0x0000580D
		public string Class2
		{
			get
			{
				return this._class2;
			}
			set
			{
				this._class2 = value;
			}
		}

		// Token: 0x17000417 RID: 1047
		// (get) Token: 0x06000877 RID: 2167 RVA: 0x00006827 File Offset: 0x00005827
		// (set) Token: 0x06000876 RID: 2166 RVA: 0x0000681E File Offset: 0x0000581E
		public string Class3
		{
			get
			{
				return this._class3;
			}
			set
			{
				this._class3 = value;
			}
		}

		// Token: 0x17000418 RID: 1048
		// (get) Token: 0x06000879 RID: 2169 RVA: 0x00006838 File Offset: 0x00005838
		// (set) Token: 0x06000878 RID: 2168 RVA: 0x0000682F File Offset: 0x0000582F
		public string Class4
		{
			get
			{
				return this._class4;
			}
			set
			{
				this._class4 = value;
			}
		}

		// Token: 0x17000419 RID: 1049
		// (get) Token: 0x0600087B RID: 2171 RVA: 0x00006849 File Offset: 0x00005849
		// (set) Token: 0x0600087A RID: 2170 RVA: 0x00006840 File Offset: 0x00005840
		public string Class5
		{
			get
			{
				return this._class5;
			}
			set
			{
				this._class5 = value;
			}
		}

		// Token: 0x1700041A RID: 1050
		// (get) Token: 0x0600087D RID: 2173 RVA: 0x0000685A File Offset: 0x0000585A
		// (set) Token: 0x0600087C RID: 2172 RVA: 0x00006851 File Offset: 0x00005851
		public string Class6
		{
			get
			{
				return this._class6;
			}
			set
			{
				this._class6 = value;
			}
		}

		// Token: 0x1700041B RID: 1051
		// (get) Token: 0x0600087F RID: 2175 RVA: 0x0000686B File Offset: 0x0000586B
		// (set) Token: 0x0600087E RID: 2174 RVA: 0x00006862 File Offset: 0x00005862
		public string Class7
		{
			get
			{
				return this._class7;
			}
			set
			{
				this._class7 = value;
			}
		}

		// Token: 0x1700041C RID: 1052
		// (get) Token: 0x06000881 RID: 2177 RVA: 0x0000687C File Offset: 0x0000587C
		// (set) Token: 0x06000880 RID: 2176 RVA: 0x00006873 File Offset: 0x00005873
		public string Class8
		{
			get
			{
				return this._class8;
			}
			set
			{
				this._class8 = value;
			}
		}

		// Token: 0x1700041D RID: 1053
		// (get) Token: 0x06000883 RID: 2179 RVA: 0x0000688D File Offset: 0x0000588D
		// (set) Token: 0x06000882 RID: 2178 RVA: 0x00006884 File Offset: 0x00005884
		public string Class9
		{
			get
			{
				return this._class9;
			}
			set
			{
				this._class9 = value;
			}
		}

		// Token: 0x1700041E RID: 1054
		// (get) Token: 0x06000885 RID: 2181 RVA: 0x0000689E File Offset: 0x0000589E
		// (set) Token: 0x06000884 RID: 2180 RVA: 0x00006895 File Offset: 0x00005895
		public string Class10
		{
			get
			{
				return this._class10;
			}
			set
			{
				this._class10 = value;
			}
		}

		// Token: 0x1700041F RID: 1055
		// (get) Token: 0x06000887 RID: 2183 RVA: 0x000068AF File Offset: 0x000058AF
		// (set) Token: 0x06000886 RID: 2182 RVA: 0x000068A6 File Offset: 0x000058A6
		public string Class11
		{
			get
			{
				return this._class11;
			}
			set
			{
				this._class11 = value;
			}
		}

		// Token: 0x17000420 RID: 1056
		// (get) Token: 0x06000889 RID: 2185 RVA: 0x000068C0 File Offset: 0x000058C0
		// (set) Token: 0x06000888 RID: 2184 RVA: 0x000068B7 File Offset: 0x000058B7
		public string Class12
		{
			get
			{
				return this._class12;
			}
			set
			{
				this._class12 = value;
			}
		}

		// Token: 0x0400041F RID: 1055
		private Guid _id;

		// Token: 0x04000420 RID: 1056
		private int? _schoolcolumnid;

		// Token: 0x04000421 RID: 1057
		private string _schoolcolumnpath;

		// Token: 0x04000422 RID: 1058
		private Guid _gradeid;

		// Token: 0x04000423 RID: 1059
		private Guid _classid;

		// Token: 0x04000424 RID: 1060
		private Guid _termid;

		// Token: 0x04000425 RID: 1061
		private string _weekday;

		// Token: 0x04000426 RID: 1062
		private string _class0;

		// Token: 0x04000427 RID: 1063
		private string _class1;

		// Token: 0x04000428 RID: 1064
		private string _class2;

		// Token: 0x04000429 RID: 1065
		private string _class3;

		// Token: 0x0400042A RID: 1066
		private string _class4;

		// Token: 0x0400042B RID: 1067
		private string _class5;

		// Token: 0x0400042C RID: 1068
		private string _class6;

		// Token: 0x0400042D RID: 1069
		private string _class7;

		// Token: 0x0400042E RID: 1070
		private string _class8;

		// Token: 0x0400042F RID: 1071
		private string _class9;

		// Token: 0x04000430 RID: 1072
		private string _class10;

		// Token: 0x04000431 RID: 1073
		private string _class11;

		// Token: 0x04000432 RID: 1074
		private string _class12;

		// Token: 0x04000433 RID: 1075
		private string _schoolYear;
	}
}
