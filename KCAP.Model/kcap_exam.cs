using System;

namespace KCAP.Model
{
	// Token: 0x02000002 RID: 2
	[Serializable]
	public class kcap_exam
	{
		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000003 RID: 3 RVA: 0x00002068 File Offset: 0x00000268
		// (set) Token: 0x06000002 RID: 2 RVA: 0x0000205B File Offset: 0x0000025B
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

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000005 RID: 5 RVA: 0x0000208C File Offset: 0x0000028C
		// (set) Token: 0x06000004 RID: 4 RVA: 0x00002080 File Offset: 0x00000280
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

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000007 RID: 7 RVA: 0x000020B0 File Offset: 0x000002B0
		// (set) Token: 0x06000006 RID: 6 RVA: 0x000020A4 File Offset: 0x000002A4
		public string Columnpath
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

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000009 RID: 9 RVA: 0x000020D4 File Offset: 0x000002D4
		// (set) Token: 0x06000008 RID: 8 RVA: 0x000020C8 File Offset: 0x000002C8
		public DateTime? TimeBegin
		{
			get
			{
				return this._timebegin;
			}
			set
			{
				this._timebegin = value;
			}
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x0600000B RID: 11 RVA: 0x000020F8 File Offset: 0x000002F8
		// (set) Token: 0x0600000A RID: 10 RVA: 0x000020EC File Offset: 0x000002EC
		public DateTime? TimeEnd
		{
			get
			{
				return this._timeend;
			}
			set
			{
				this._timeend = value;
			}
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x0600000D RID: 13 RVA: 0x0000211C File Offset: 0x0000031C
		// (set) Token: 0x0600000C RID: 12 RVA: 0x00002110 File Offset: 0x00000310
		public string ExamName
		{
			get
			{
				return this._examname;
			}
			set
			{
				this._examname = value;
			}
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x0600000F RID: 15 RVA: 0x00002140 File Offset: 0x00000340
		// (set) Token: 0x0600000E RID: 14 RVA: 0x00002134 File Offset: 0x00000334
		public Guid GradeId
		{
			get
			{
				return this._gradeid;
			}
			set
			{
				this._gradeid = value;
			}
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000011 RID: 17 RVA: 0x00002164 File Offset: 0x00000364
		// (set) Token: 0x06000010 RID: 16 RVA: 0x00002158 File Offset: 0x00000358
		public Guid TermId
		{
			get
			{
				return this._termid;
			}
			set
			{
				this._termid = value;
			}
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000013 RID: 19 RVA: 0x00002188 File Offset: 0x00000388
		// (set) Token: 0x06000012 RID: 18 RVA: 0x0000217C File Offset: 0x0000037C
		public Guid Creater
		{
			get
			{
				return this._creater;
			}
			set
			{
				this._creater = value;
			}
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x06000015 RID: 21 RVA: 0x000021AC File Offset: 0x000003AC
		// (set) Token: 0x06000014 RID: 20 RVA: 0x000021A0 File Offset: 0x000003A0
		public DateTime? CreatTime
		{
			get
			{
				return this._creattime;
			}
			set
			{
				this._creattime = value;
			}
		}

		// Token: 0x04000001 RID: 1
		private Guid _id;

		// Token: 0x04000002 RID: 2
		private int? _columnid;

		// Token: 0x04000003 RID: 3
		private string _columnpath;

		// Token: 0x04000004 RID: 4
		private DateTime? _timebegin;

		// Token: 0x04000005 RID: 5
		private DateTime? _timeend;

		// Token: 0x04000006 RID: 6
		private string _examname;

		// Token: 0x04000007 RID: 7
		private Guid _gradeid;

		// Token: 0x04000008 RID: 8
		private Guid _termid;

		// Token: 0x04000009 RID: 9
		private Guid _creater;

		// Token: 0x0400000A RID: 10
		private DateTime? _creattime;
	}
}
