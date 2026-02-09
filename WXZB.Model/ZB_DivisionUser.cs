using System;

namespace WXZB.Model
{
	// Token: 0x02000010 RID: 16
	[Serializable]
	public class ZB_DivisionUser
	{
		// Token: 0x1700009E RID: 158
		// (get) Token: 0x0600014B RID: 331 RVA: 0x000036FC File Offset: 0x000018FC
		// (set) Token: 0x0600014A RID: 330 RVA: 0x000036F1 File Offset: 0x000018F1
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

		// Token: 0x1700009F RID: 159
		// (get) Token: 0x0600014D RID: 333 RVA: 0x00003720 File Offset: 0x00001920
		// (set) Token: 0x0600014C RID: 332 RVA: 0x00003714 File Offset: 0x00001914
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

		// Token: 0x170000A0 RID: 160
		// (get) Token: 0x0600014F RID: 335 RVA: 0x00003744 File Offset: 0x00001944
		// (set) Token: 0x0600014E RID: 334 RVA: 0x00003738 File Offset: 0x00001938
		public string Name
		{
			get
			{
				return this._name;
			}
			set
			{
				this._name = value;
			}
		}

		// Token: 0x170000A1 RID: 161
		// (get) Token: 0x06000151 RID: 337 RVA: 0x00003768 File Offset: 0x00001968
		// (set) Token: 0x06000150 RID: 336 RVA: 0x0000375C File Offset: 0x0000195C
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

		// Token: 0x170000A2 RID: 162
		// (get) Token: 0x06000153 RID: 339 RVA: 0x0000378C File Offset: 0x0000198C
		// (set) Token: 0x06000152 RID: 338 RVA: 0x00003780 File Offset: 0x00001980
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

		// Token: 0x170000A3 RID: 163
		// (get) Token: 0x06000155 RID: 341 RVA: 0x000037B0 File Offset: 0x000019B0
		// (set) Token: 0x06000154 RID: 340 RVA: 0x000037A4 File Offset: 0x000019A4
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

		// Token: 0x170000A4 RID: 164
		// (get) Token: 0x06000157 RID: 343 RVA: 0x000037D4 File Offset: 0x000019D4
		// (set) Token: 0x06000156 RID: 342 RVA: 0x000037C8 File Offset: 0x000019C8
		public Guid CreatorId
		{
			get
			{
				return this._creatorid;
			}
			set
			{
				this._creatorid = value;
			}
		}

		// Token: 0x170000A5 RID: 165
		// (get) Token: 0x06000159 RID: 345 RVA: 0x000037F8 File Offset: 0x000019F8
		// (set) Token: 0x06000158 RID: 344 RVA: 0x000037EC File Offset: 0x000019EC
		public DateTime? CreateDate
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

		// Token: 0x0400009E RID: 158
		private Guid _id;

		// Token: 0x0400009F RID: 159
		private Guid _groupid;

		// Token: 0x040000A0 RID: 160
		private string _name;

		// Token: 0x040000A1 RID: 161
		private Guid _userid;

		// Token: 0x040000A2 RID: 162
		private int? _columnid;

		// Token: 0x040000A3 RID: 163
		private string _columnpath;

		// Token: 0x040000A4 RID: 164
		private Guid _creatorid;

		// Token: 0x040000A5 RID: 165
		private DateTime? _createdate;

		// Token: 0x040000A6 RID: 166
		public string UserName;
	}
}
