using System;

namespace NXWRZ.Model
{
	// Token: 0x02000013 RID: 19
	[Serializable]
	public class nxwrz_StuAttence_Detailed
	{
		// Token: 0x17000084 RID: 132
		// (get) Token: 0x0600011A RID: 282 RVA: 0x0000299C File Offset: 0x00000B9C
		// (set) Token: 0x06000119 RID: 281 RVA: 0x00002993 File Offset: 0x00000B93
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

		// Token: 0x17000085 RID: 133
		// (get) Token: 0x0600011C RID: 284 RVA: 0x000029AD File Offset: 0x00000BAD
		// (set) Token: 0x0600011B RID: 283 RVA: 0x000029A4 File Offset: 0x00000BA4
		public Guid StuAttenceId
		{
			get
			{
				return this._stuattenceid;
			}
			set
			{
				this._stuattenceid = value;
			}
		}

		// Token: 0x17000086 RID: 134
		// (get) Token: 0x0600011E RID: 286 RVA: 0x000029BE File Offset: 0x00000BBE
		// (set) Token: 0x0600011D RID: 285 RVA: 0x000029B5 File Offset: 0x00000BB5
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

		// Token: 0x17000087 RID: 135
		// (get) Token: 0x06000120 RID: 288 RVA: 0x000029CF File Offset: 0x00000BCF
		// (set) Token: 0x0600011F RID: 287 RVA: 0x000029C6 File Offset: 0x00000BC6
		public Guid StudentId
		{
			get
			{
				return this._studentid;
			}
			set
			{
				this._studentid = value;
			}
		}

		// Token: 0x17000088 RID: 136
		// (get) Token: 0x06000122 RID: 290 RVA: 0x000029E0 File Offset: 0x00000BE0
		// (set) Token: 0x06000121 RID: 289 RVA: 0x000029D7 File Offset: 0x00000BD7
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

		// Token: 0x17000089 RID: 137
		// (get) Token: 0x06000124 RID: 292 RVA: 0x000029F1 File Offset: 0x00000BF1
		// (set) Token: 0x06000123 RID: 291 RVA: 0x000029E8 File Offset: 0x00000BE8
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

		// Token: 0x1700008A RID: 138
		// (get) Token: 0x06000126 RID: 294 RVA: 0x00002A02 File Offset: 0x00000C02
		// (set) Token: 0x06000125 RID: 293 RVA: 0x000029F9 File Offset: 0x00000BF9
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

		// Token: 0x1700008B RID: 139
		// (get) Token: 0x06000128 RID: 296 RVA: 0x00002A13 File Offset: 0x00000C13
		// (set) Token: 0x06000127 RID: 295 RVA: 0x00002A0A File Offset: 0x00000C0A
		public DateTime CreateDate
		{
			get
			{
				return this._createdate;
			}
			set
			{
				this._createdate = value;
			}
		}

		// Token: 0x0400008A RID: 138
		private Guid _id;

		// Token: 0x0400008B RID: 139
		private Guid _stuattenceid;

		// Token: 0x0400008C RID: 140
		private Guid _classid;

		// Token: 0x0400008D RID: 141
		private Guid _studentid;

		// Token: 0x0400008E RID: 142
		private int _columnid;

		// Token: 0x0400008F RID: 143
		private string _columnpath;

		// Token: 0x04000090 RID: 144
		private Guid _createuserid;

		// Token: 0x04000091 RID: 145
		private DateTime _createdate;
	}
}
