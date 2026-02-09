using System;

namespace YunEdu.Model
{
	// Token: 0x02000005 RID: 5
	[Serializable]
	public class aspnet_AppUpdateRecords
	{
		// Token: 0x17000024 RID: 36
		// (get) Token: 0x0600004C RID: 76 RVA: 0x000022CC File Offset: 0x000012CC
		// (set) Token: 0x0600004B RID: 75 RVA: 0x000022C3 File Offset: 0x000012C3
		public Guid id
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

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x0600004E RID: 78 RVA: 0x000022DD File Offset: 0x000012DD
		// (set) Token: 0x0600004D RID: 77 RVA: 0x000022D4 File Offset: 0x000012D4
		public Guid AppId
		{
			get
			{
				return this._appid;
			}
			set
			{
				this._appid = value;
			}
		}

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x06000050 RID: 80 RVA: 0x000022EE File Offset: 0x000012EE
		// (set) Token: 0x0600004F RID: 79 RVA: 0x000022E5 File Offset: 0x000012E5
		public string VersionNo
		{
			get
			{
				return this._versionno;
			}
			set
			{
				this._versionno = value;
			}
		}

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x06000052 RID: 82 RVA: 0x000022FF File Offset: 0x000012FF
		// (set) Token: 0x06000051 RID: 81 RVA: 0x000022F6 File Offset: 0x000012F6
		public string UpdateContent
		{
			get
			{
				return this._updatecontent;
			}
			set
			{
				this._updatecontent = value;
			}
		}

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x06000054 RID: 84 RVA: 0x00002310 File Offset: 0x00001310
		// (set) Token: 0x06000053 RID: 83 RVA: 0x00002307 File Offset: 0x00001307
		public DateTime UpdateTime
		{
			get
			{
				return this._updatetime;
			}
			set
			{
				this._updatetime = value;
			}
		}

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x06000056 RID: 86 RVA: 0x00002321 File Offset: 0x00001321
		// (set) Token: 0x06000055 RID: 85 RVA: 0x00002318 File Offset: 0x00001318
		public string UpdateTitle
		{
			get
			{
				return this._updatetitle;
			}
			set
			{
				this._updatetitle = value;
			}
		}

		// Token: 0x04000024 RID: 36
		private Guid _id;

		// Token: 0x04000025 RID: 37
		private Guid _appid;

		// Token: 0x04000026 RID: 38
		private string _versionno;

		// Token: 0x04000027 RID: 39
		private string _updatecontent;

		// Token: 0x04000028 RID: 40
		private DateTime _updatetime;

		// Token: 0x04000029 RID: 41
		private string _updatetitle;
	}
}
