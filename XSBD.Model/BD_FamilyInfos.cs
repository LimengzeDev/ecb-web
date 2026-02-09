using System;

namespace XSBD.Model
{
	// Token: 0x02000003 RID: 3
	[Serializable]
	public class BD_FamilyInfos
	{
		// Token: 0x17000005 RID: 5
		// (get) Token: 0x0600000C RID: 12 RVA: 0x00002104 File Offset: 0x00000304
		// (set) Token: 0x0600000B RID: 11 RVA: 0x000020F7 File Offset: 0x000002F7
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

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x0600000E RID: 14 RVA: 0x00002128 File Offset: 0x00000328
		// (set) Token: 0x0600000D RID: 13 RVA: 0x0000211C File Offset: 0x0000031C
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

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000010 RID: 16 RVA: 0x0000214C File Offset: 0x0000034C
		// (set) Token: 0x0600000F RID: 15 RVA: 0x00002140 File Offset: 0x00000340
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

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000012 RID: 18 RVA: 0x00002170 File Offset: 0x00000370
		// (set) Token: 0x06000011 RID: 17 RVA: 0x00002164 File Offset: 0x00000364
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

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000014 RID: 20 RVA: 0x00002194 File Offset: 0x00000394
		// (set) Token: 0x06000013 RID: 19 RVA: 0x00002188 File Offset: 0x00000388
		public string SchoolYear
		{
			get
			{
				return this._schoolyear;
			}
			set
			{
				this._schoolyear = value;
			}
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x06000016 RID: 22 RVA: 0x000021B8 File Offset: 0x000003B8
		// (set) Token: 0x06000015 RID: 21 RVA: 0x000021AC File Offset: 0x000003AC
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

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000018 RID: 24 RVA: 0x000021DC File Offset: 0x000003DC
		// (set) Token: 0x06000017 RID: 23 RVA: 0x000021D0 File Offset: 0x000003D0
		public string RelationCode
		{
			get
			{
				return this._relationcode;
			}
			set
			{
				this._relationcode = value;
			}
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x0600001A RID: 26 RVA: 0x00002200 File Offset: 0x00000400
		// (set) Token: 0x06000019 RID: 25 RVA: 0x000021F4 File Offset: 0x000003F4
		public string WorkUnit
		{
			get
			{
				return this._workunit;
			}
			set
			{
				this._workunit = value;
			}
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x0600001C RID: 28 RVA: 0x00002224 File Offset: 0x00000424
		// (set) Token: 0x0600001B RID: 27 RVA: 0x00002218 File Offset: 0x00000418
		public string Duty
		{
			get
			{
				return this._duty;
			}
			set
			{
				this._duty = value;
			}
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x0600001E RID: 30 RVA: 0x00002248 File Offset: 0x00000448
		// (set) Token: 0x0600001D RID: 29 RVA: 0x0000223C File Offset: 0x0000043C
		public string TelPhone
		{
			get
			{
				return this._telphone;
			}
			set
			{
				this._telphone = value;
			}
		}

		// Token: 0x04000005 RID: 5
		private Guid _id;

		// Token: 0x04000006 RID: 6
		private Guid _studentid;

		// Token: 0x04000007 RID: 7
		private int? _columnid;

		// Token: 0x04000008 RID: 8
		private string _columnpath;

		// Token: 0x04000009 RID: 9
		private string _schoolyear;

		// Token: 0x0400000A RID: 10
		private string _name;

		// Token: 0x0400000B RID: 11
		private string _relationcode;

		// Token: 0x0400000C RID: 12
		private string _workunit;

		// Token: 0x0400000D RID: 13
		private string _duty;

		// Token: 0x0400000E RID: 14
		private string _telphone;
	}
}
