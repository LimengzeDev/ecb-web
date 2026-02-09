using System;

namespace NXWRZ.Model
{
	// Token: 0x02000012 RID: 18
	[Serializable]
	public class nxwrz_StuAttence
	{
		// Token: 0x1700007D RID: 125
		// (get) Token: 0x0600010B RID: 267 RVA: 0x0000291D File Offset: 0x00000B1D
		// (set) Token: 0x0600010A RID: 266 RVA: 0x00002914 File Offset: 0x00000B14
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

		// Token: 0x1700007E RID: 126
		// (get) Token: 0x0600010D RID: 269 RVA: 0x0000292E File Offset: 0x00000B2E
		// (set) Token: 0x0600010C RID: 268 RVA: 0x00002925 File Offset: 0x00000B25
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

		// Token: 0x1700007F RID: 127
		// (get) Token: 0x0600010F RID: 271 RVA: 0x0000293F File Offset: 0x00000B3F
		// (set) Token: 0x0600010E RID: 270 RVA: 0x00002936 File Offset: 0x00000B36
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

		// Token: 0x17000080 RID: 128
		// (get) Token: 0x06000111 RID: 273 RVA: 0x00002950 File Offset: 0x00000B50
		// (set) Token: 0x06000110 RID: 272 RVA: 0x00002947 File Offset: 0x00000B47
		public int? LeftCount
		{
			get
			{
				return this._leftcount;
			}
			set
			{
				this._leftcount = value;
			}
		}

		// Token: 0x17000081 RID: 129
		// (get) Token: 0x06000113 RID: 275 RVA: 0x00002961 File Offset: 0x00000B61
		// (set) Token: 0x06000112 RID: 274 RVA: 0x00002958 File Offset: 0x00000B58
		public string Reason
		{
			get
			{
				return this._reason;
			}
			set
			{
				this._reason = value;
			}
		}

		// Token: 0x17000082 RID: 130
		// (get) Token: 0x06000115 RID: 277 RVA: 0x00002972 File Offset: 0x00000B72
		// (set) Token: 0x06000114 RID: 276 RVA: 0x00002969 File Offset: 0x00000B69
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

		// Token: 0x17000083 RID: 131
		// (get) Token: 0x06000117 RID: 279 RVA: 0x00002983 File Offset: 0x00000B83
		// (set) Token: 0x06000116 RID: 278 RVA: 0x0000297A File Offset: 0x00000B7A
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

		// Token: 0x04000083 RID: 131
		private Guid _id;

		// Token: 0x04000084 RID: 132
		private Guid _classid;

		// Token: 0x04000085 RID: 133
		private Guid _dutymonthid;

		// Token: 0x04000086 RID: 134
		private int? _leftcount;

		// Token: 0x04000087 RID: 135
		private string _reason;

		// Token: 0x04000088 RID: 136
		private DateTime? _createtime;

		// Token: 0x04000089 RID: 137
		private Guid _createuserid;
	}
}
