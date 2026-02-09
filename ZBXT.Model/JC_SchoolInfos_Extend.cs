using System;

namespace ZBXT.Model
{
	// Token: 0x02000003 RID: 3
	[Serializable]
	public class JC_SchoolInfos_Extend
	{
		// Token: 0x17000012 RID: 18
		// (get) Token: 0x06000026 RID: 38 RVA: 0x0000218A File Offset: 0x0000038A
		// (set) Token: 0x06000025 RID: 37 RVA: 0x00002181 File Offset: 0x00000381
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

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x06000028 RID: 40 RVA: 0x0000219B File Offset: 0x0000039B
		// (set) Token: 0x06000027 RID: 39 RVA: 0x00002192 File Offset: 0x00000392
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

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x0600002A RID: 42 RVA: 0x000021AC File Offset: 0x000003AC
		// (set) Token: 0x06000029 RID: 41 RVA: 0x000021A3 File Offset: 0x000003A3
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

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x0600002C RID: 44 RVA: 0x000021BD File Offset: 0x000003BD
		// (set) Token: 0x0600002B RID: 43 RVA: 0x000021B4 File Offset: 0x000003B4
		public int? GradeNum
		{
			get
			{
				return this._gradenum;
			}
			set
			{
				this._gradenum = value;
			}
		}

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x0600002E RID: 46 RVA: 0x000021CE File Offset: 0x000003CE
		// (set) Token: 0x0600002D RID: 45 RVA: 0x000021C5 File Offset: 0x000003C5
		public int? ClassNum
		{
			get
			{
				return this._classnum;
			}
			set
			{
				this._classnum = value;
			}
		}

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x06000030 RID: 48 RVA: 0x000021DF File Offset: 0x000003DF
		// (set) Token: 0x0600002F RID: 47 RVA: 0x000021D6 File Offset: 0x000003D6
		public int? TeaNum
		{
			get
			{
				return this._teanum;
			}
			set
			{
				this._teanum = value;
			}
		}

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x06000032 RID: 50 RVA: 0x000021F0 File Offset: 0x000003F0
		// (set) Token: 0x06000031 RID: 49 RVA: 0x000021E7 File Offset: 0x000003E7
		public int? StuNum
		{
			get
			{
				return this._stunum;
			}
			set
			{
				this._stunum = value;
			}
		}

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x06000034 RID: 52 RVA: 0x00002201 File Offset: 0x00000401
		// (set) Token: 0x06000033 RID: 51 RVA: 0x000021F8 File Offset: 0x000003F8
		public decimal? BuildArea
		{
			get
			{
				return this._buildarea;
			}
			set
			{
				this._buildarea = value;
			}
		}

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x06000036 RID: 54 RVA: 0x00002212 File Offset: 0x00000412
		// (set) Token: 0x06000035 RID: 53 RVA: 0x00002209 File Offset: 0x00000409
		public decimal? TotalArea
		{
			get
			{
				return this._totalarea;
			}
			set
			{
				this._totalarea = value;
			}
		}

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x06000038 RID: 56 RVA: 0x00002223 File Offset: 0x00000423
		// (set) Token: 0x06000037 RID: 55 RVA: 0x0000221A File Offset: 0x0000041A
		public decimal? SportArea
		{
			get
			{
				return this._sportarea;
			}
			set
			{
				this._sportarea = value;
			}
		}

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x0600003A RID: 58 RVA: 0x00002234 File Offset: 0x00000434
		// (set) Token: 0x06000039 RID: 57 RVA: 0x0000222B File Offset: 0x0000042B
		public decimal? LifeArea
		{
			get
			{
				return this._lifearea;
			}
			set
			{
				this._lifearea = value;
			}
		}

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x0600003C RID: 60 RVA: 0x00002245 File Offset: 0x00000445
		// (set) Token: 0x0600003B RID: 59 RVA: 0x0000223C File Offset: 0x0000043C
		public decimal? WorkArea
		{
			get
			{
				return this._workarea;
			}
			set
			{
				this._workarea = value;
			}
		}

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x0600003E RID: 62 RVA: 0x00002256 File Offset: 0x00000456
		// (set) Token: 0x0600003D RID: 61 RVA: 0x0000224D File Offset: 0x0000044D
		public decimal? CanteenArea
		{
			get
			{
				return this._canteenarea;
			}
			set
			{
				this._canteenarea = value;
			}
		}

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x06000040 RID: 64 RVA: 0x00002267 File Offset: 0x00000467
		// (set) Token: 0x0600003F RID: 63 RVA: 0x0000225E File Offset: 0x0000045E
		public int? ClassRoomNum
		{
			get
			{
				return this._classroomnum;
			}
			set
			{
				this._classroomnum = value;
			}
		}

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x06000042 RID: 66 RVA: 0x00002278 File Offset: 0x00000478
		// (set) Token: 0x06000041 RID: 65 RVA: 0x0000226F File Offset: 0x0000046F
		public decimal? ClassRoomArea
		{
			get
			{
				return this._classroomarea;
			}
			set
			{
				this._classroomarea = value;
			}
		}

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x06000044 RID: 68 RVA: 0x00002289 File Offset: 0x00000489
		// (set) Token: 0x06000043 RID: 67 RVA: 0x00002280 File Offset: 0x00000480
		public int? FunctionNum
		{
			get
			{
				return this._functionnum;
			}
			set
			{
				this._functionnum = value;
			}
		}

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x06000046 RID: 70 RVA: 0x0000229A File Offset: 0x0000049A
		// (set) Token: 0x06000045 RID: 69 RVA: 0x00002291 File Offset: 0x00000491
		public decimal? FunctionArea
		{
			get
			{
				return this._functionarea;
			}
			set
			{
				this._functionarea = value;
			}
		}

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x06000048 RID: 72 RVA: 0x000022AB File Offset: 0x000004AB
		// (set) Token: 0x06000047 RID: 71 RVA: 0x000022A2 File Offset: 0x000004A2
		public decimal? WCAreaWom
		{
			get
			{
				return this._wcareawom;
			}
			set
			{
				this._wcareawom = value;
			}
		}

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x0600004A RID: 74 RVA: 0x000022BC File Offset: 0x000004BC
		// (set) Token: 0x06000049 RID: 73 RVA: 0x000022B3 File Offset: 0x000004B3
		public decimal? WCAreaMan
		{
			get
			{
				return this._wcareaman;
			}
			set
			{
				this._wcareaman = value;
			}
		}

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x0600004C RID: 76 RVA: 0x000022CD File Offset: 0x000004CD
		// (set) Token: 0x0600004B RID: 75 RVA: 0x000022C4 File Offset: 0x000004C4
		public int? PitWomNum
		{
			get
			{
				return this._pitwomnum;
			}
			set
			{
				this._pitwomnum = value;
			}
		}

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x0600004E RID: 78 RVA: 0x000022DE File Offset: 0x000004DE
		// (set) Token: 0x0600004D RID: 77 RVA: 0x000022D5 File Offset: 0x000004D5
		public int? PitManNum
		{
			get
			{
				return this._pitmannum;
			}
			set
			{
				this._pitmannum = value;
			}
		}

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x06000050 RID: 80 RVA: 0x000022EF File Offset: 0x000004EF
		// (set) Token: 0x0600004F RID: 79 RVA: 0x000022E6 File Offset: 0x000004E6
		public int? PCNum
		{
			get
			{
				return this._pcnum;
			}
			set
			{
				this._pcnum = value;
			}
		}

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x06000052 RID: 82 RVA: 0x00002300 File Offset: 0x00000500
		// (set) Token: 0x06000051 RID: 81 RVA: 0x000022F7 File Offset: 0x000004F7
		public int? BookNum
		{
			get
			{
				return this._booknum;
			}
			set
			{
				this._booknum = value;
			}
		}

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x06000054 RID: 84 RVA: 0x00002311 File Offset: 0x00000511
		// (set) Token: 0x06000053 RID: 83 RVA: 0x00002308 File Offset: 0x00000508
		public int? HeathyStuNum
		{
			get
			{
				return this._heathystunum;
			}
			set
			{
				this._heathystunum = value;
			}
		}

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x06000056 RID: 86 RVA: 0x00002322 File Offset: 0x00000522
		// (set) Token: 0x06000055 RID: 85 RVA: 0x00002319 File Offset: 0x00000519
		public int? TaskTeaNum
		{
			get
			{
				return this._taskteanum;
			}
			set
			{
				this._taskteanum = value;
			}
		}

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x06000058 RID: 88 RVA: 0x00002333 File Offset: 0x00000533
		// (set) Token: 0x06000057 RID: 87 RVA: 0x0000232A File Offset: 0x0000052A
		public int? CollegeTeaNum
		{
			get
			{
				return this._collegeteanum;
			}
			set
			{
				this._collegeteanum = value;
			}
		}

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x0600005A RID: 90 RVA: 0x00002344 File Offset: 0x00000544
		// (set) Token: 0x06000059 RID: 89 RVA: 0x0000233B File Offset: 0x0000053B
		public int? SeniorTeaNum
		{
			get
			{
				return this._seniorteanum;
			}
			set
			{
				this._seniorteanum = value;
			}
		}

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x0600005C RID: 92 RVA: 0x00002355 File Offset: 0x00000555
		// (set) Token: 0x0600005B RID: 91 RVA: 0x0000234C File Offset: 0x0000054C
		public int? GraduationNum
		{
			get
			{
				return this._graduationnum;
			}
			set
			{
				this._graduationnum = value;
			}
		}

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x0600005E RID: 94 RVA: 0x00002366 File Offset: 0x00000566
		// (set) Token: 0x0600005D RID: 93 RVA: 0x0000235D File Offset: 0x0000055D
		public int? EnrolStuNum
		{
			get
			{
				return this._enrolstunum;
			}
			set
			{
				this._enrolstunum = value;
			}
		}

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x06000060 RID: 96 RVA: 0x00002377 File Offset: 0x00000577
		// (set) Token: 0x0600005F RID: 95 RVA: 0x0000236E File Offset: 0x0000056E
		public int? DeviceNum
		{
			get
			{
				return this._devicenum;
			}
			set
			{
				this._devicenum = value;
			}
		}

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x06000062 RID: 98 RVA: 0x00002388 File Offset: 0x00000588
		// (set) Token: 0x06000061 RID: 97 RVA: 0x0000237F File Offset: 0x0000057F
		public int? ProTeaNum
		{
			get
			{
				return this._proteanum;
			}
			set
			{
				this._proteanum = value;
			}
		}

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x06000064 RID: 100 RVA: 0x00002399 File Offset: 0x00000599
		// (set) Token: 0x06000063 RID: 99 RVA: 0x00002390 File Offset: 0x00000590
		public int? ArtTeaNum
		{
			get
			{
				return this._artteanum;
			}
			set
			{
				this._artteanum = value;
			}
		}

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x06000066 RID: 102 RVA: 0x000023AA File Offset: 0x000005AA
		// (set) Token: 0x06000065 RID: 101 RVA: 0x000023A1 File Offset: 0x000005A1
		public int? MediaRoomNum
		{
			get
			{
				return this._mediaroomnum;
			}
			set
			{
				this._mediaroomnum = value;
			}
		}

		// Token: 0x04000012 RID: 18
		private int _columnid;

		// Token: 0x04000013 RID: 19
		private string _columnpath;

		// Token: 0x04000014 RID: 20
		private int? _stagetype;

		// Token: 0x04000015 RID: 21
		private int? _gradenum;

		// Token: 0x04000016 RID: 22
		private int? _classnum;

		// Token: 0x04000017 RID: 23
		private int? _teanum;

		// Token: 0x04000018 RID: 24
		private int? _stunum;

		// Token: 0x04000019 RID: 25
		private decimal? _buildarea;

		// Token: 0x0400001A RID: 26
		private decimal? _totalarea;

		// Token: 0x0400001B RID: 27
		private decimal? _sportarea;

		// Token: 0x0400001C RID: 28
		private decimal? _lifearea;

		// Token: 0x0400001D RID: 29
		private decimal? _workarea;

		// Token: 0x0400001E RID: 30
		private decimal? _canteenarea;

		// Token: 0x0400001F RID: 31
		private int? _classroomnum;

		// Token: 0x04000020 RID: 32
		private decimal? _classroomarea;

		// Token: 0x04000021 RID: 33
		private int? _functionnum;

		// Token: 0x04000022 RID: 34
		private decimal? _functionarea;

		// Token: 0x04000023 RID: 35
		private decimal? _wcareawom;

		// Token: 0x04000024 RID: 36
		private decimal? _wcareaman;

		// Token: 0x04000025 RID: 37
		private int? _pitwomnum;

		// Token: 0x04000026 RID: 38
		private int? _pitmannum;

		// Token: 0x04000027 RID: 39
		private int? _pcnum;

		// Token: 0x04000028 RID: 40
		private int? _booknum;

		// Token: 0x04000029 RID: 41
		private int? _heathystunum;

		// Token: 0x0400002A RID: 42
		private int? _taskteanum;

		// Token: 0x0400002B RID: 43
		private int? _collegeteanum;

		// Token: 0x0400002C RID: 44
		private int? _seniorteanum;

		// Token: 0x0400002D RID: 45
		private int? _graduationnum;

		// Token: 0x0400002E RID: 46
		private int? _enrolstunum;

		// Token: 0x0400002F RID: 47
		private int? _devicenum;

		// Token: 0x04000030 RID: 48
		private int? _proteanum;

		// Token: 0x04000031 RID: 49
		private int? _artteanum;

		// Token: 0x04000032 RID: 50
		private int? _mediaroomnum;

		// Token: 0x04000033 RID: 51
		public decimal? AssistArea;
	}
}
