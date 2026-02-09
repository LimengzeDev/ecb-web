using System;

namespace YunEdu.Model
{
	// Token: 0x0200009B RID: 155
	[Serializable]
	public class User_Cultivates
	{
		// Token: 0x1700087E RID: 2174
		// (get) Token: 0x06001196 RID: 4502 RVA: 0x0000B685 File Offset: 0x0000A685
		// (set) Token: 0x06001195 RID: 4501 RVA: 0x0000B67C File Offset: 0x0000A67C
		public Guid CultivateID
		{
			get
			{
				return this._cultivateid;
			}
			set
			{
				this._cultivateid = value;
			}
		}

		// Token: 0x1700087F RID: 2175
		// (get) Token: 0x06001198 RID: 4504 RVA: 0x0000B696 File Offset: 0x0000A696
		// (set) Token: 0x06001197 RID: 4503 RVA: 0x0000B68D File Offset: 0x0000A68D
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

		// Token: 0x17000880 RID: 2176
		// (get) Token: 0x0600119A RID: 4506 RVA: 0x0000B6A7 File Offset: 0x0000A6A7
		// (set) Token: 0x06001199 RID: 4505 RVA: 0x0000B69E File Offset: 0x0000A69E
		public string LevelName
		{
			get
			{
				return this._levelname;
			}
			set
			{
				this._levelname = value;
			}
		}

		// Token: 0x17000881 RID: 2177
		// (get) Token: 0x0600119C RID: 4508 RVA: 0x0000B6B8 File Offset: 0x0000A6B8
		// (set) Token: 0x0600119B RID: 4507 RVA: 0x0000B6AF File Offset: 0x0000A6AF
		public string CultivateClasses
		{
			get
			{
				return this._cultivateclasses;
			}
			set
			{
				this._cultivateclasses = value;
			}
		}

		// Token: 0x17000882 RID: 2178
		// (get) Token: 0x0600119E RID: 4510 RVA: 0x0000B6C9 File Offset: 0x0000A6C9
		// (set) Token: 0x0600119D RID: 4509 RVA: 0x0000B6C0 File Offset: 0x0000A6C0
		public DateTime CultivateTime
		{
			get
			{
				return this._cultivatetime;
			}
			set
			{
				this._cultivatetime = value;
			}
		}

		// Token: 0x17000883 RID: 2179
		// (get) Token: 0x060011A0 RID: 4512 RVA: 0x0000B6DA File Offset: 0x0000A6DA
		// (set) Token: 0x0600119F RID: 4511 RVA: 0x0000B6D1 File Offset: 0x0000A6D1
		public int ClassHour
		{
			get
			{
				return this._classhour;
			}
			set
			{
				this._classhour = value;
			}
		}

		// Token: 0x17000884 RID: 2180
		// (get) Token: 0x060011A2 RID: 4514 RVA: 0x0000B6EB File Offset: 0x0000A6EB
		// (set) Token: 0x060011A1 RID: 4513 RVA: 0x0000B6E2 File Offset: 0x0000A6E2
		public string CultivateCollege
		{
			get
			{
				return this._cultivatecollege;
			}
			set
			{
				this._cultivatecollege = value;
			}
		}

		// Token: 0x17000885 RID: 2181
		// (get) Token: 0x060011A4 RID: 4516 RVA: 0x0000B6FC File Offset: 0x0000A6FC
		// (set) Token: 0x060011A3 RID: 4515 RVA: 0x0000B6F3 File Offset: 0x0000A6F3
		public string Remark
		{
			get
			{
				return this._remark;
			}
			set
			{
				this._remark = value;
			}
		}

		// Token: 0x17000886 RID: 2182
		// (get) Token: 0x060011A6 RID: 4518 RVA: 0x0000B70D File Offset: 0x0000A70D
		// (set) Token: 0x060011A5 RID: 4517 RVA: 0x0000B704 File Offset: 0x0000A704
		public bool IsDelete
		{
			get
			{
				return this._isdelete;
			}
			set
			{
				this._isdelete = value;
			}
		}

		// Token: 0x17000887 RID: 2183
		// (get) Token: 0x060011A8 RID: 4520 RVA: 0x0000B71E File Offset: 0x0000A71E
		// (set) Token: 0x060011A7 RID: 4519 RVA: 0x0000B715 File Offset: 0x0000A715
		public Guid LastEditBy
		{
			get
			{
				return this._lasteditby;
			}
			set
			{
				this._lasteditby = value;
			}
		}

		// Token: 0x17000888 RID: 2184
		// (get) Token: 0x060011AA RID: 4522 RVA: 0x0000B72F File Offset: 0x0000A72F
		// (set) Token: 0x060011A9 RID: 4521 RVA: 0x0000B726 File Offset: 0x0000A726
		public DateTime LastEditDate
		{
			get
			{
				return this._lasteditdate;
			}
			set
			{
				this._lasteditdate = value;
			}
		}

		// Token: 0x04000895 RID: 2197
		private Guid _cultivateid;

		// Token: 0x04000896 RID: 2198
		private Guid _userid;

		// Token: 0x04000897 RID: 2199
		private string _levelname;

		// Token: 0x04000898 RID: 2200
		private string _cultivateclasses;

		// Token: 0x04000899 RID: 2201
		private DateTime _cultivatetime;

		// Token: 0x0400089A RID: 2202
		private int _classhour;

		// Token: 0x0400089B RID: 2203
		private string _cultivatecollege;

		// Token: 0x0400089C RID: 2204
		private string _remark;

		// Token: 0x0400089D RID: 2205
		private bool _isdelete;

		// Token: 0x0400089E RID: 2206
		private Guid _lasteditby;

		// Token: 0x0400089F RID: 2207
		private DateTime _lasteditdate = DateTime.Now;
	}
}
