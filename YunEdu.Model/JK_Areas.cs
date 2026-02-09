using System;

namespace YunEdu.Model
{
	// Token: 0x0200004F RID: 79
	[Serializable]
	public class JK_Areas
	{
		// Token: 0x17000465 RID: 1125
		// (get) Token: 0x06000918 RID: 2328 RVA: 0x00006D7D File Offset: 0x00005D7D
		// (set) Token: 0x06000917 RID: 2327 RVA: 0x00006D74 File Offset: 0x00005D74
		public Guid Area_ID
		{
			get
			{
				return this._area_id;
			}
			set
			{
				this._area_id = value;
			}
		}

		// Token: 0x17000466 RID: 1126
		// (get) Token: 0x0600091A RID: 2330 RVA: 0x00006D8E File Offset: 0x00005D8E
		// (set) Token: 0x06000919 RID: 2329 RVA: 0x00006D85 File Offset: 0x00005D85
		public string Area_Name
		{
			get
			{
				return this._area_name;
			}
			set
			{
				this._area_name = value;
			}
		}

		// Token: 0x17000467 RID: 1127
		// (get) Token: 0x0600091C RID: 2332 RVA: 0x00006D9F File Offset: 0x00005D9F
		// (set) Token: 0x0600091B RID: 2331 RVA: 0x00006D96 File Offset: 0x00005D96
		public string Area_Comment
		{
			get
			{
				return this._area_comment;
			}
			set
			{
				this._area_comment = value;
			}
		}

		// Token: 0x17000468 RID: 1128
		// (get) Token: 0x0600091E RID: 2334 RVA: 0x00006DB0 File Offset: 0x00005DB0
		// (set) Token: 0x0600091D RID: 2333 RVA: 0x00006DA7 File Offset: 0x00005DA7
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

		// Token: 0x17000469 RID: 1129
		// (get) Token: 0x06000920 RID: 2336 RVA: 0x00006DC1 File Offset: 0x00005DC1
		// (set) Token: 0x0600091F RID: 2335 RVA: 0x00006DB8 File Offset: 0x00005DB8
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

		// Token: 0x04000478 RID: 1144
		private Guid _area_id;

		// Token: 0x04000479 RID: 1145
		private string _area_name;

		// Token: 0x0400047A RID: 1146
		private string _area_comment;

		// Token: 0x0400047B RID: 1147
		private int? _columnid;

		// Token: 0x0400047C RID: 1148
		private string _columnpath;
	}
}
