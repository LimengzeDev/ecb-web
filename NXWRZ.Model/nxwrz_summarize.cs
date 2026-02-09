using System;

namespace NXWRZ.Model
{
	// Token: 0x02000014 RID: 20
	[Serializable]
	public class nxwrz_summarize
	{
		// Token: 0x1700008C RID: 140
		// (get) Token: 0x0600012B RID: 299 RVA: 0x00002A2C File Offset: 0x00000C2C
		// (set) Token: 0x0600012A RID: 298 RVA: 0x00002A23 File Offset: 0x00000C23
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

		// Token: 0x1700008D RID: 141
		// (get) Token: 0x0600012D RID: 301 RVA: 0x00002A3D File Offset: 0x00000C3D
		// (set) Token: 0x0600012C RID: 300 RVA: 0x00002A34 File Offset: 0x00000C34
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

		// Token: 0x1700008E RID: 142
		// (get) Token: 0x0600012F RID: 303 RVA: 0x00002A4E File Offset: 0x00000C4E
		// (set) Token: 0x0600012E RID: 302 RVA: 0x00002A45 File Offset: 0x00000C45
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

		// Token: 0x1700008F RID: 143
		// (get) Token: 0x06000131 RID: 305 RVA: 0x00002A5F File Offset: 0x00000C5F
		// (set) Token: 0x06000130 RID: 304 RVA: 0x00002A56 File Offset: 0x00000C56
		public Guid DutyId
		{
			get
			{
				return this._dutyid;
			}
			set
			{
				this._dutyid = value;
			}
		}

		// Token: 0x17000090 RID: 144
		// (get) Token: 0x06000133 RID: 307 RVA: 0x00002A70 File Offset: 0x00000C70
		// (set) Token: 0x06000132 RID: 306 RVA: 0x00002A67 File Offset: 0x00000C67
		public string Content
		{
			get
			{
				return this._content;
			}
			set
			{
				this._content = value;
			}
		}

		// Token: 0x17000091 RID: 145
		// (get) Token: 0x06000135 RID: 309 RVA: 0x00002A81 File Offset: 0x00000C81
		// (set) Token: 0x06000134 RID: 308 RVA: 0x00002A78 File Offset: 0x00000C78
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

		// Token: 0x17000092 RID: 146
		// (get) Token: 0x06000137 RID: 311 RVA: 0x00002A92 File Offset: 0x00000C92
		// (set) Token: 0x06000136 RID: 310 RVA: 0x00002A89 File Offset: 0x00000C89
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

		// Token: 0x04000092 RID: 146
		private Guid _id;

		// Token: 0x04000093 RID: 147
		private int? _columnid;

		// Token: 0x04000094 RID: 148
		private string _columnpath;

		// Token: 0x04000095 RID: 149
		private Guid _dutyid;

		// Token: 0x04000096 RID: 150
		private string _content;

		// Token: 0x04000097 RID: 151
		private Guid _userid;

		// Token: 0x04000098 RID: 152
		private DateTime? _createtime;
	}
}
