using System;

namespace ECB.PC.Model
{
	// Token: 0x0200000D RID: 13
	[Serializable]
	public class ecb_ClassGroupConfig
	{
		// Token: 0x1700007A RID: 122
		// (get) Token: 0x06000100 RID: 256 RVA: 0x00003144 File Offset: 0x00001344
		// (set) Token: 0x060000FF RID: 255 RVA: 0x00003138 File Offset: 0x00001338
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

		// Token: 0x1700007B RID: 123
		// (get) Token: 0x06000102 RID: 258 RVA: 0x00003168 File Offset: 0x00001368
		// (set) Token: 0x06000101 RID: 257 RVA: 0x0000315C File Offset: 0x0000135C
		public Guid GroupId
		{
			get
			{
				return this._groupid;
			}
			set
			{
				this._groupid = value;
			}
		}

		// Token: 0x1700007C RID: 124
		// (get) Token: 0x06000104 RID: 260 RVA: 0x0000318C File Offset: 0x0000138C
		// (set) Token: 0x06000103 RID: 259 RVA: 0x00003180 File Offset: 0x00001380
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

		// Token: 0x1700007D RID: 125
		// (get) Token: 0x06000106 RID: 262 RVA: 0x000031B0 File Offset: 0x000013B0
		// (set) Token: 0x06000105 RID: 261 RVA: 0x000031A4 File Offset: 0x000013A4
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

		// Token: 0x1700007E RID: 126
		// (get) Token: 0x06000108 RID: 264 RVA: 0x000031D4 File Offset: 0x000013D4
		// (set) Token: 0x06000107 RID: 263 RVA: 0x000031C8 File Offset: 0x000013C8
		public int Type
		{
			get
			{
				return this._type;
			}
			set
			{
				this._type = value;
			}
		}

		// Token: 0x1700007F RID: 127
		// (get) Token: 0x0600010A RID: 266 RVA: 0x000031F8 File Offset: 0x000013F8
		// (set) Token: 0x06000109 RID: 265 RVA: 0x000031EC File Offset: 0x000013EC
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

		// Token: 0x17000080 RID: 128
		// (get) Token: 0x0600010C RID: 268 RVA: 0x0000321C File Offset: 0x0000141C
		// (set) Token: 0x0600010B RID: 267 RVA: 0x00003210 File Offset: 0x00001410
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

		// Token: 0x17000081 RID: 129
		// (get) Token: 0x0600010E RID: 270 RVA: 0x00003240 File Offset: 0x00001440
		// (set) Token: 0x0600010D RID: 269 RVA: 0x00003234 File Offset: 0x00001434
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

		// Token: 0x17000082 RID: 130
		// (get) Token: 0x06000110 RID: 272 RVA: 0x00003264 File Offset: 0x00001464
		// (set) Token: 0x0600010F RID: 271 RVA: 0x00003258 File Offset: 0x00001458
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

		// Token: 0x04000080 RID: 128
		private Guid _id;

		// Token: 0x04000081 RID: 129
		private Guid _groupid;

		// Token: 0x04000082 RID: 130
		private Guid _classid;

		// Token: 0x04000083 RID: 131
		private Guid _studentid;

		// Token: 0x04000084 RID: 132
		private int _type;

		// Token: 0x04000085 RID: 133
		private DateTime _createdate;

		// Token: 0x04000086 RID: 134
		private Guid _createuserid;

		// Token: 0x04000087 RID: 135
		private int _columnid;

		// Token: 0x04000088 RID: 136
		private string _columnpath;
	}
}
