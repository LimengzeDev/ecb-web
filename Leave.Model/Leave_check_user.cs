using System;

namespace Leave.Model
{
	// Token: 0x02000004 RID: 4
	[Serializable]
	public class Leave_check_user
	{
		// Token: 0x17000012 RID: 18
		// (get) Token: 0x06000027 RID: 39 RVA: 0x000022E0 File Offset: 0x000004E0
		// (set) Token: 0x06000026 RID: 38 RVA: 0x000022D3 File Offset: 0x000004D3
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

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x06000029 RID: 41 RVA: 0x00002304 File Offset: 0x00000504
		// (set) Token: 0x06000028 RID: 40 RVA: 0x000022F8 File Offset: 0x000004F8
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

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x0600002B RID: 43 RVA: 0x00002328 File Offset: 0x00000528
		// (set) Token: 0x0600002A RID: 42 RVA: 0x0000231C File Offset: 0x0000051C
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

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x0600002D RID: 45 RVA: 0x0000234C File Offset: 0x0000054C
		// (set) Token: 0x0600002C RID: 44 RVA: 0x00002340 File Offset: 0x00000540
		public Guid CheckUserId
		{
			get
			{
				return this._checkuserid;
			}
			set
			{
				this._checkuserid = value;
			}
		}

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x0600002F RID: 47 RVA: 0x00002370 File Offset: 0x00000570
		// (set) Token: 0x0600002E RID: 46 RVA: 0x00002364 File Offset: 0x00000564
		public Guid FlowGroupId
		{
			get
			{
				return this._flowgroupid;
			}
			set
			{
				this._flowgroupid = value;
			}
		}

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x06000031 RID: 49 RVA: 0x00002394 File Offset: 0x00000594
		// (set) Token: 0x06000030 RID: 48 RVA: 0x00002388 File Offset: 0x00000588
		public string FlowCode
		{
			get
			{
				return this._flowcode;
			}
			set
			{
				this._flowcode = value;
			}
		}

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x06000033 RID: 51 RVA: 0x000023B8 File Offset: 0x000005B8
		// (set) Token: 0x06000032 RID: 50 RVA: 0x000023AC File Offset: 0x000005AC
		public Guid LastEditor
		{
			get
			{
				return this._lasteditor;
			}
			set
			{
				this._lasteditor = value;
			}
		}

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x06000035 RID: 53 RVA: 0x000023DC File Offset: 0x000005DC
		// (set) Token: 0x06000034 RID: 52 RVA: 0x000023D0 File Offset: 0x000005D0
		public DateTime? LastEditTime
		{
			get
			{
				return this._lastedittime;
			}
			set
			{
				this._lastedittime = value;
			}
		}

		// Token: 0x04000012 RID: 18
		private Guid _id;

		// Token: 0x04000013 RID: 19
		private int? _columnid;

		// Token: 0x04000014 RID: 20
		private string _columnpath;

		// Token: 0x04000015 RID: 21
		private Guid _checkuserid;

		// Token: 0x04000016 RID: 22
		private Guid _flowgroupid;

		// Token: 0x04000017 RID: 23
		private string _flowcode;

		// Token: 0x04000018 RID: 24
		private Guid _lasteditor;

		// Token: 0x04000019 RID: 25
		private DateTime? _lastedittime;
	}
}
