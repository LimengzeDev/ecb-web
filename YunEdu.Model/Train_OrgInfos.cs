using System;

namespace YunEdu.Model
{
	// Token: 0x0200008D RID: 141
	[Serializable]
	public class Train_OrgInfos
	{
		// Token: 0x170007AF RID: 1967
		// (get) Token: 0x06000FEA RID: 4074 RVA: 0x0000A7F5 File Offset: 0x000097F5
		// (set) Token: 0x06000FE9 RID: 4073 RVA: 0x0000A7EC File Offset: 0x000097EC
		public Guid OrgInfoID
		{
			get
			{
				return this._orginfoid;
			}
			set
			{
				this._orginfoid = value;
			}
		}

		// Token: 0x170007B0 RID: 1968
		// (get) Token: 0x06000FEC RID: 4076 RVA: 0x0000A806 File Offset: 0x00009806
		// (set) Token: 0x06000FEB RID: 4075 RVA: 0x0000A7FD File Offset: 0x000097FD
		public Guid OrgID
		{
			get
			{
				return this._orgid;
			}
			set
			{
				this._orgid = value;
			}
		}

		// Token: 0x170007B1 RID: 1969
		// (get) Token: 0x06000FEE RID: 4078 RVA: 0x0000A817 File Offset: 0x00009817
		// (set) Token: 0x06000FED RID: 4077 RVA: 0x0000A80E File Offset: 0x0000980E
		public Guid ProjectId
		{
			get
			{
				return this._projectid;
			}
			set
			{
				this._projectid = value;
			}
		}

		// Token: 0x170007B2 RID: 1970
		// (get) Token: 0x06000FF0 RID: 4080 RVA: 0x0000A828 File Offset: 0x00009828
		// (set) Token: 0x06000FEF RID: 4079 RVA: 0x0000A81F File Offset: 0x0000981F
		public Guid ParentProjectId
		{
			get
			{
				return this._parentProjectId;
			}
			set
			{
				this._parentProjectId = value;
			}
		}

		// Token: 0x170007B3 RID: 1971
		// (get) Token: 0x06000FF2 RID: 4082 RVA: 0x0000A839 File Offset: 0x00009839
		// (set) Token: 0x06000FF1 RID: 4081 RVA: 0x0000A830 File Offset: 0x00009830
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

		// Token: 0x040007C3 RID: 1987
		private Guid _orginfoid;

		// Token: 0x040007C4 RID: 1988
		private Guid _orgid;

		// Token: 0x040007C5 RID: 1989
		private Guid _projectid;

		// Token: 0x040007C6 RID: 1990
		private DateTime? _createtime;

		// Token: 0x040007C7 RID: 1991
		private Guid _parentProjectId;
	}
}
