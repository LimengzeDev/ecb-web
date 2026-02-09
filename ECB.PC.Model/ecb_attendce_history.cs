using System;

namespace ECB.PC.Model
{
	// Token: 0x02000007 RID: 7
	[Serializable]
	public class ecb_attendce_history
	{
		// Token: 0x17000042 RID: 66
		// (get) Token: 0x0600008A RID: 138 RVA: 0x00002964 File Offset: 0x00000B64
		// (set) Token: 0x06000089 RID: 137 RVA: 0x00002958 File Offset: 0x00000B58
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

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x0600008C RID: 140 RVA: 0x00002988 File Offset: 0x00000B88
		// (set) Token: 0x0600008B RID: 139 RVA: 0x0000297C File Offset: 0x00000B7C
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

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x0600008E RID: 142 RVA: 0x000029AC File Offset: 0x00000BAC
		// (set) Token: 0x0600008D RID: 141 RVA: 0x000029A0 File Offset: 0x00000BA0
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

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x06000090 RID: 144 RVA: 0x000029D0 File Offset: 0x00000BD0
		// (set) Token: 0x0600008F RID: 143 RVA: 0x000029C4 File Offset: 0x00000BC4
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

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x06000092 RID: 146 RVA: 0x000029F4 File Offset: 0x00000BF4
		// (set) Token: 0x06000091 RID: 145 RVA: 0x000029E8 File Offset: 0x00000BE8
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

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x06000094 RID: 148 RVA: 0x00002A18 File Offset: 0x00000C18
		// (set) Token: 0x06000093 RID: 147 RVA: 0x00002A0C File Offset: 0x00000C0C
		public int? Normal
		{
			get
			{
				return this._normal;
			}
			set
			{
				this._normal = value;
			}
		}

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x06000096 RID: 150 RVA: 0x00002A3C File Offset: 0x00000C3C
		// (set) Token: 0x06000095 RID: 149 RVA: 0x00002A30 File Offset: 0x00000C30
		public int? Lack
		{
			get
			{
				return this._lack;
			}
			set
			{
				this._lack = value;
			}
		}

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x06000098 RID: 152 RVA: 0x00002A60 File Offset: 0x00000C60
		// (set) Token: 0x06000097 RID: 151 RVA: 0x00002A54 File Offset: 0x00000C54
		public int? Leave
		{
			get
			{
				return this._leave;
			}
			set
			{
				this._leave = value;
			}
		}

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x0600009A RID: 154 RVA: 0x00002A84 File Offset: 0x00000C84
		// (set) Token: 0x06000099 RID: 153 RVA: 0x00002A78 File Offset: 0x00000C78
		public int? Late
		{
			get
			{
				return this._late;
			}
			set
			{
				this._late = value;
			}
		}

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x0600009C RID: 156 RVA: 0x00002AA8 File Offset: 0x00000CA8
		// (set) Token: 0x0600009B RID: 155 RVA: 0x00002A9C File Offset: 0x00000C9C
		public int? ALL
		{
			get
			{
				return this._all;
			}
			set
			{
				this._all = value;
			}
		}

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x0600009E RID: 158 RVA: 0x00002ACC File Offset: 0x00000CCC
		// (set) Token: 0x0600009D RID: 157 RVA: 0x00002AC0 File Offset: 0x00000CC0
		public DateTime? RecordDate
		{
			get
			{
				return this._recorddate;
			}
			set
			{
				this._recorddate = value;
			}
		}

		// Token: 0x04000048 RID: 72
		private Guid _id;

		// Token: 0x04000049 RID: 73
		private int? _columnid;

		// Token: 0x0400004A RID: 74
		private string _columnpath;

		// Token: 0x0400004B RID: 75
		private Guid _gradeid;

		// Token: 0x0400004C RID: 76
		private Guid _classid;

		// Token: 0x0400004D RID: 77
		private int? _normal;

		// Token: 0x0400004E RID: 78
		private int? _lack;

		// Token: 0x0400004F RID: 79
		private int? _leave;

		// Token: 0x04000050 RID: 80
		private int? _late;

		// Token: 0x04000051 RID: 81
		private int? _all;

		// Token: 0x04000052 RID: 82
		private DateTime? _recorddate;
	}
}
