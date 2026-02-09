using System;

namespace YunEdu.Model
{
	// Token: 0x02000053 RID: 83
	[Serializable]
	public class KQ_Records
	{
		// Token: 0x1700048C RID: 1164
		// (get) Token: 0x0600096A RID: 2410 RVA: 0x00007034 File Offset: 0x00006034
		// (set) Token: 0x06000969 RID: 2409 RVA: 0x0000702B File Offset: 0x0000602B
		public Guid KQ_ID
		{
			get
			{
				return this._kq_id;
			}
			set
			{
				this._kq_id = value;
			}
		}

		// Token: 0x1700048D RID: 1165
		// (get) Token: 0x0600096C RID: 2412 RVA: 0x00007045 File Offset: 0x00006045
		// (set) Token: 0x0600096B RID: 2411 RVA: 0x0000703C File Offset: 0x0000603C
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

		// Token: 0x1700048E RID: 1166
		// (get) Token: 0x0600096E RID: 2414 RVA: 0x00007056 File Offset: 0x00006056
		// (set) Token: 0x0600096D RID: 2413 RVA: 0x0000704D File Offset: 0x0000604D
		public DateTime? KQ_Time
		{
			get
			{
				return this._kq_time;
			}
			set
			{
				this._kq_time = value;
			}
		}

		// Token: 0x1700048F RID: 1167
		// (get) Token: 0x06000970 RID: 2416 RVA: 0x00007067 File Offset: 0x00006067
		// (set) Token: 0x0600096F RID: 2415 RVA: 0x0000705E File Offset: 0x0000605E
		public string KQ_Status
		{
			get
			{
				return this._kq_status;
			}
			set
			{
				this._kq_status = value;
			}
		}

		// Token: 0x17000490 RID: 1168
		// (get) Token: 0x06000972 RID: 2418 RVA: 0x00007078 File Offset: 0x00006078
		// (set) Token: 0x06000971 RID: 2417 RVA: 0x0000706F File Offset: 0x0000606F
		public string KQ_TypeCode
		{
			get
			{
				return this._kq_typecode;
			}
			set
			{
				this._kq_typecode = value;
			}
		}

		// Token: 0x17000491 RID: 1169
		// (get) Token: 0x06000974 RID: 2420 RVA: 0x00007089 File Offset: 0x00006089
		// (set) Token: 0x06000973 RID: 2419 RVA: 0x00007080 File Offset: 0x00006080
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

		// Token: 0x17000492 RID: 1170
		// (get) Token: 0x06000976 RID: 2422 RVA: 0x0000709A File Offset: 0x0000609A
		// (set) Token: 0x06000975 RID: 2421 RVA: 0x00007091 File Offset: 0x00006091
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

		// Token: 0x17000493 RID: 1171
		// (get) Token: 0x06000978 RID: 2424 RVA: 0x000070AB File Offset: 0x000060AB
		// (set) Token: 0x06000977 RID: 2423 RVA: 0x000070A2 File Offset: 0x000060A2
		public int? DeptId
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

		// Token: 0x17000494 RID: 1172
		// (get) Token: 0x0600097A RID: 2426 RVA: 0x000070BC File Offset: 0x000060BC
		// (set) Token: 0x06000979 RID: 2425 RVA: 0x000070B3 File Offset: 0x000060B3
		public string DeptPath
		{
			get
			{
				return this._deptpath;
			}
			set
			{
				this._deptpath = value;
			}
		}

		// Token: 0x17000495 RID: 1173
		// (get) Token: 0x0600097B RID: 2427 RVA: 0x000070C4 File Offset: 0x000060C4
		// (set) Token: 0x0600097C RID: 2428 RVA: 0x000070CC File Offset: 0x000060CC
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

		// Token: 0x17000496 RID: 1174
		// (get) Token: 0x0600097D RID: 2429 RVA: 0x000070D5 File Offset: 0x000060D5
		// (set) Token: 0x0600097E RID: 2430 RVA: 0x000070DD File Offset: 0x000060DD
		public Guid TermID
		{
			get
			{
				return this._termID;
			}
			set
			{
				this._termID = value;
			}
		}

		// Token: 0x0400049F RID: 1183
		private Guid _kq_id;

		// Token: 0x040004A0 RID: 1184
		private Guid _userid;

		// Token: 0x040004A1 RID: 1185
		private DateTime? _kq_time;

		// Token: 0x040004A2 RID: 1186
		private string _kq_status;

		// Token: 0x040004A3 RID: 1187
		private string _kq_typecode;

		// Token: 0x040004A4 RID: 1188
		private int? _columnid;

		// Token: 0x040004A5 RID: 1189
		private string _columnpath;

		// Token: 0x040004A6 RID: 1190
		private int? _deptid;

		// Token: 0x040004A7 RID: 1191
		private string _deptpath;

		// Token: 0x040004A8 RID: 1192
		private string _schoolYear;

		// Token: 0x040004A9 RID: 1193
		private Guid _termID;
	}
}
