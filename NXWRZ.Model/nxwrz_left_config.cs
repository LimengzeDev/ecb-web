using System;

namespace NXWRZ.Model
{
	// Token: 0x0200000A RID: 10
	[Serializable]
	public class nxwrz_left_config
	{
		// Token: 0x1700003E RID: 62
		// (get) Token: 0x06000085 RID: 133 RVA: 0x000024AE File Offset: 0x000006AE
		// (set) Token: 0x06000084 RID: 132 RVA: 0x000024A5 File Offset: 0x000006A5
		public Guid Id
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

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x06000087 RID: 135 RVA: 0x000024BF File Offset: 0x000006BF
		// (set) Token: 0x06000086 RID: 134 RVA: 0x000024B6 File Offset: 0x000006B6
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

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x06000089 RID: 137 RVA: 0x000024D0 File Offset: 0x000006D0
		// (set) Token: 0x06000088 RID: 136 RVA: 0x000024C7 File Offset: 0x000006C7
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

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x0600008B RID: 139 RVA: 0x000024E1 File Offset: 0x000006E1
		// (set) Token: 0x0600008A RID: 138 RVA: 0x000024D8 File Offset: 0x000006D8
		public Guid DutyMonthId
		{
			get
			{
				return this._dutymonthid;
			}
			set
			{
				this._dutymonthid = value;
			}
		}

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x0600008D RID: 141 RVA: 0x000024F2 File Offset: 0x000006F2
		// (set) Token: 0x0600008C RID: 140 RVA: 0x000024E9 File Offset: 0x000006E9
		public Guid GradeId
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

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x0600008F RID: 143 RVA: 0x00002503 File Offset: 0x00000703
		// (set) Token: 0x0600008E RID: 142 RVA: 0x000024FA File Offset: 0x000006FA
		public Guid ClassId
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

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x06000091 RID: 145 RVA: 0x00002514 File Offset: 0x00000714
		// (set) Token: 0x06000090 RID: 144 RVA: 0x0000250B File Offset: 0x0000070B
		public int? Counts
		{
			get
			{
				return this._counts;
			}
			set
			{
				this._counts = value;
			}
		}

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x06000093 RID: 147 RVA: 0x00002525 File Offset: 0x00000725
		// (set) Token: 0x06000092 RID: 146 RVA: 0x0000251C File Offset: 0x0000071C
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

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x06000095 RID: 149 RVA: 0x00002536 File Offset: 0x00000736
		// (set) Token: 0x06000094 RID: 148 RVA: 0x0000252D File Offset: 0x0000072D
		public Guid CreateUserId
		{
			get
			{
				return this._createuserid;
			}
			set
			{
				this._createuserid = value;
			}
		}

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x06000096 RID: 150 RVA: 0x0000253E File Offset: 0x0000073E
		// (set) Token: 0x06000097 RID: 151 RVA: 0x00002546 File Offset: 0x00000746
		public int? Total
		{
			get
			{
				return this.total;
			}
			set
			{
				this.total = value;
			}
		}

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x06000098 RID: 152 RVA: 0x0000254F File Offset: 0x0000074F
		// (set) Token: 0x06000099 RID: 153 RVA: 0x00002557 File Offset: 0x00000757
		public int? Leader
		{
			get
			{
				return this.leader;
			}
			set
			{
				this.leader = value;
			}
		}

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x0600009A RID: 154 RVA: 0x00002560 File Offset: 0x00000760
		// (set) Token: 0x0600009B RID: 155 RVA: 0x00002568 File Offset: 0x00000768
		public int? StuRadio
		{
			get
			{
				return this.stuRadio;
			}
			set
			{
				this.stuRadio = value;
			}
		}

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x0600009C RID: 156 RVA: 0x00002571 File Offset: 0x00000771
		// (set) Token: 0x0600009D RID: 157 RVA: 0x00002579 File Offset: 0x00000779
		public int? StuUnion
		{
			get
			{
				return this.stuUnion;
			}
			set
			{
				this.stuUnion = value;
			}
		}

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x0600009E RID: 158 RVA: 0x00002582 File Offset: 0x00000782
		// (set) Token: 0x0600009F RID: 159 RVA: 0x0000258A File Offset: 0x0000078A
		public bool? IsEnable
		{
			get
			{
				return this.isenable;
			}
			set
			{
				this.isenable = value;
			}
		}

		// Token: 0x0400003E RID: 62
		private Guid _id;

		// Token: 0x0400003F RID: 63
		private int? _columnid;

		// Token: 0x04000040 RID: 64
		private string _columnpath;

		// Token: 0x04000041 RID: 65
		private Guid _dutymonthid;

		// Token: 0x04000042 RID: 66
		private Guid _gradeid;

		// Token: 0x04000043 RID: 67
		private Guid _classid;

		// Token: 0x04000044 RID: 68
		private int? _counts;

		// Token: 0x04000045 RID: 69
		private DateTime? _createtime;

		// Token: 0x04000046 RID: 70
		private Guid _createuserid;

		// Token: 0x04000047 RID: 71
		private int? total;

		// Token: 0x04000048 RID: 72
		private int? leader;

		// Token: 0x04000049 RID: 73
		private int? stuRadio;

		// Token: 0x0400004A RID: 74
		private int? stuUnion;

		// Token: 0x0400004B RID: 75
		private bool? isenable;

		// Token: 0x0400004C RID: 76
		public int? Other;
	}
}
