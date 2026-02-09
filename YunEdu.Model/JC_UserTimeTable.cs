using System;

namespace YunEdu.Model
{
	// Token: 0x0200004E RID: 78
	[Serializable]
	public class JC_UserTimeTable
	{
		// Token: 0x1700044F RID: 1103
		// (get) Token: 0x060008EA RID: 2282 RVA: 0x00006BF6 File Offset: 0x00005BF6
		// (set) Token: 0x060008EB RID: 2283 RVA: 0x00006BFE File Offset: 0x00005BFE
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

		// Token: 0x17000450 RID: 1104
		// (get) Token: 0x060008ED RID: 2285 RVA: 0x00006C10 File Offset: 0x00005C10
		// (set) Token: 0x060008EC RID: 2284 RVA: 0x00006C07 File Offset: 0x00005C07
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

		// Token: 0x17000451 RID: 1105
		// (get) Token: 0x060008EF RID: 2287 RVA: 0x00006C21 File Offset: 0x00005C21
		// (set) Token: 0x060008EE RID: 2286 RVA: 0x00006C18 File Offset: 0x00005C18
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

		// Token: 0x17000452 RID: 1106
		// (get) Token: 0x060008F1 RID: 2289 RVA: 0x00006C32 File Offset: 0x00005C32
		// (set) Token: 0x060008F0 RID: 2288 RVA: 0x00006C29 File Offset: 0x00005C29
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

		// Token: 0x17000453 RID: 1107
		// (get) Token: 0x060008F3 RID: 2291 RVA: 0x00006C43 File Offset: 0x00005C43
		// (set) Token: 0x060008F2 RID: 2290 RVA: 0x00006C3A File Offset: 0x00005C3A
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

		// Token: 0x17000454 RID: 1108
		// (get) Token: 0x060008F5 RID: 2293 RVA: 0x00006C54 File Offset: 0x00005C54
		// (set) Token: 0x060008F4 RID: 2292 RVA: 0x00006C4B File Offset: 0x00005C4B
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

		// Token: 0x17000455 RID: 1109
		// (get) Token: 0x060008F7 RID: 2295 RVA: 0x00006C65 File Offset: 0x00005C65
		// (set) Token: 0x060008F6 RID: 2294 RVA: 0x00006C5C File Offset: 0x00005C5C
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

		// Token: 0x17000456 RID: 1110
		// (get) Token: 0x060008F9 RID: 2297 RVA: 0x00006C76 File Offset: 0x00005C76
		// (set) Token: 0x060008F8 RID: 2296 RVA: 0x00006C6D File Offset: 0x00005C6D
		public string StudentCode
		{
			get
			{
				return this._studentcode;
			}
			set
			{
				this._studentcode = value;
			}
		}

		// Token: 0x17000457 RID: 1111
		// (get) Token: 0x060008FB RID: 2299 RVA: 0x00006C87 File Offset: 0x00005C87
		// (set) Token: 0x060008FA RID: 2298 RVA: 0x00006C7E File Offset: 0x00005C7E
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

		// Token: 0x17000458 RID: 1112
		// (get) Token: 0x060008FD RID: 2301 RVA: 0x00006C98 File Offset: 0x00005C98
		// (set) Token: 0x060008FC RID: 2300 RVA: 0x00006C8F File Offset: 0x00005C8F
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

		// Token: 0x17000459 RID: 1113
		// (get) Token: 0x060008FF RID: 2303 RVA: 0x00006CA9 File Offset: 0x00005CA9
		// (set) Token: 0x060008FE RID: 2302 RVA: 0x00006CA0 File Offset: 0x00005CA0
		public Guid Class1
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

		// Token: 0x1700045A RID: 1114
		// (get) Token: 0x06000901 RID: 2305 RVA: 0x00006CBA File Offset: 0x00005CBA
		// (set) Token: 0x06000900 RID: 2304 RVA: 0x00006CB1 File Offset: 0x00005CB1
		public Guid Class2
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

		// Token: 0x1700045B RID: 1115
		// (get) Token: 0x06000903 RID: 2307 RVA: 0x00006CCB File Offset: 0x00005CCB
		// (set) Token: 0x06000902 RID: 2306 RVA: 0x00006CC2 File Offset: 0x00005CC2
		public Guid Class3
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

		// Token: 0x1700045C RID: 1116
		// (get) Token: 0x06000905 RID: 2309 RVA: 0x00006CDC File Offset: 0x00005CDC
		// (set) Token: 0x06000904 RID: 2308 RVA: 0x00006CD3 File Offset: 0x00005CD3
		public Guid Class4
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

		// Token: 0x1700045D RID: 1117
		// (get) Token: 0x06000907 RID: 2311 RVA: 0x00006CED File Offset: 0x00005CED
		// (set) Token: 0x06000906 RID: 2310 RVA: 0x00006CE4 File Offset: 0x00005CE4
		public Guid Class5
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

		// Token: 0x1700045E RID: 1118
		// (get) Token: 0x06000909 RID: 2313 RVA: 0x00006CFE File Offset: 0x00005CFE
		// (set) Token: 0x06000908 RID: 2312 RVA: 0x00006CF5 File Offset: 0x00005CF5
		public Guid Class6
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

		// Token: 0x1700045F RID: 1119
		// (get) Token: 0x0600090B RID: 2315 RVA: 0x00006D0F File Offset: 0x00005D0F
		// (set) Token: 0x0600090A RID: 2314 RVA: 0x00006D06 File Offset: 0x00005D06
		public Guid Class7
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

		// Token: 0x17000460 RID: 1120
		// (get) Token: 0x0600090D RID: 2317 RVA: 0x00006D20 File Offset: 0x00005D20
		// (set) Token: 0x0600090C RID: 2316 RVA: 0x00006D17 File Offset: 0x00005D17
		public Guid Class8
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

		// Token: 0x17000461 RID: 1121
		// (get) Token: 0x0600090F RID: 2319 RVA: 0x00006D31 File Offset: 0x00005D31
		// (set) Token: 0x0600090E RID: 2318 RVA: 0x00006D28 File Offset: 0x00005D28
		public Guid Class9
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

		// Token: 0x17000462 RID: 1122
		// (get) Token: 0x06000911 RID: 2321 RVA: 0x00006D42 File Offset: 0x00005D42
		// (set) Token: 0x06000910 RID: 2320 RVA: 0x00006D39 File Offset: 0x00005D39
		public Guid Class10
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

		// Token: 0x17000463 RID: 1123
		// (get) Token: 0x06000913 RID: 2323 RVA: 0x00006D53 File Offset: 0x00005D53
		// (set) Token: 0x06000912 RID: 2322 RVA: 0x00006D4A File Offset: 0x00005D4A
		public Guid Class11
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

		// Token: 0x17000464 RID: 1124
		// (get) Token: 0x06000915 RID: 2325 RVA: 0x00006D64 File Offset: 0x00005D64
		// (set) Token: 0x06000914 RID: 2324 RVA: 0x00006D5B File Offset: 0x00005D5B
		public Guid Class12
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

		// Token: 0x04000462 RID: 1122
		private Guid _id;

		// Token: 0x04000463 RID: 1123
		private int? _schoolcolumnid;

		// Token: 0x04000464 RID: 1124
		private string _schoolcolumnpath;

		// Token: 0x04000465 RID: 1125
		private Guid _gradeid;

		// Token: 0x04000466 RID: 1126
		private Guid _classid;

		// Token: 0x04000467 RID: 1127
		private Guid _userid;

		// Token: 0x04000468 RID: 1128
		private string _studentcode;

		// Token: 0x04000469 RID: 1129
		private Guid _termid;

		// Token: 0x0400046A RID: 1130
		private string _weekday;

		// Token: 0x0400046B RID: 1131
		private Guid _class1;

		// Token: 0x0400046C RID: 1132
		private Guid _class2;

		// Token: 0x0400046D RID: 1133
		private Guid _class3;

		// Token: 0x0400046E RID: 1134
		private Guid _class4;

		// Token: 0x0400046F RID: 1135
		private Guid _class5;

		// Token: 0x04000470 RID: 1136
		private Guid _class6;

		// Token: 0x04000471 RID: 1137
		private Guid _class7;

		// Token: 0x04000472 RID: 1138
		private Guid _class8;

		// Token: 0x04000473 RID: 1139
		private Guid _class9;

		// Token: 0x04000474 RID: 1140
		private Guid _class10;

		// Token: 0x04000475 RID: 1141
		private Guid _class11;

		// Token: 0x04000476 RID: 1142
		private Guid _class12;

		// Token: 0x04000477 RID: 1143
		private string _schoolYear;
	}
}
