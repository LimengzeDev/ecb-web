using System;

namespace XSDA.Model
{
	// Token: 0x02000007 RID: 7
	[Serializable]
	public class DA_XS_MasterCommen
	{
		// Token: 0x1700002A RID: 42
		// (get) Token: 0x0600005B RID: 91 RVA: 0x00002392 File Offset: 0x00000592
		// (set) Token: 0x0600005A RID: 90 RVA: 0x00002389 File Offset: 0x00000589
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

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x0600005D RID: 93 RVA: 0x000023A3 File Offset: 0x000005A3
		// (set) Token: 0x0600005C RID: 92 RVA: 0x0000239A File Offset: 0x0000059A
		public int? SchoolColumnId
		{
			get
			{
				return this._schoolcolumnid;
			}
			set
			{
				this._schoolcolumnid = value;
			}
		}

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x0600005F RID: 95 RVA: 0x000023B4 File Offset: 0x000005B4
		// (set) Token: 0x0600005E RID: 94 RVA: 0x000023AB File Offset: 0x000005AB
		public string SchoolColumnPath
		{
			get
			{
				return this._schoolcolumnpath;
			}
			set
			{
				this._schoolcolumnpath = value;
			}
		}

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x06000061 RID: 97 RVA: 0x000023C5 File Offset: 0x000005C5
		// (set) Token: 0x06000060 RID: 96 RVA: 0x000023BC File Offset: 0x000005BC
		public Guid CreatorUserId
		{
			get
			{
				return this._creatoruserid;
			}
			set
			{
				this._creatoruserid = value;
			}
		}

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x06000063 RID: 99 RVA: 0x000023D6 File Offset: 0x000005D6
		// (set) Token: 0x06000062 RID: 98 RVA: 0x000023CD File Offset: 0x000005CD
		public DateTime? CommentTime
		{
			get
			{
				return this._commenttime;
			}
			set
			{
				this._commenttime = value;
			}
		}

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x06000065 RID: 101 RVA: 0x000023E7 File Offset: 0x000005E7
		// (set) Token: 0x06000064 RID: 100 RVA: 0x000023DE File Offset: 0x000005DE
		public string Contents
		{
			get
			{
				return this._contents;
			}
			set
			{
				this._contents = value;
			}
		}

		// Token: 0x0400002A RID: 42
		private Guid _id;

		// Token: 0x0400002B RID: 43
		private int? _schoolcolumnid;

		// Token: 0x0400002C RID: 44
		private string _schoolcolumnpath;

		// Token: 0x0400002D RID: 45
		private Guid _creatoruserid;

		// Token: 0x0400002E RID: 46
		private DateTime? _commenttime;

		// Token: 0x0400002F RID: 47
		private string _contents;
	}
}
