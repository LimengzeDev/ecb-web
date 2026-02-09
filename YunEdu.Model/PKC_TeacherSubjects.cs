using System;

namespace YunEdu.Model
{
	// Token: 0x0200005F RID: 95
	[Serializable]
	public class PKC_TeacherSubjects
	{
		// Token: 0x17000522 RID: 1314
		// (get) Token: 0x06000AA2 RID: 2722 RVA: 0x00007AAA File Offset: 0x00006AAA
		// (set) Token: 0x06000AA1 RID: 2721 RVA: 0x00007AA1 File Offset: 0x00006AA1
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

		// Token: 0x17000523 RID: 1315
		// (get) Token: 0x06000AA4 RID: 2724 RVA: 0x00007ABB File Offset: 0x00006ABB
		// (set) Token: 0x06000AA3 RID: 2723 RVA: 0x00007AB2 File Offset: 0x00006AB2
		public Guid TeacherId
		{
			get
			{
				return this._teacherid;
			}
			set
			{
				this._teacherid = value;
			}
		}

		// Token: 0x17000524 RID: 1316
		// (get) Token: 0x06000AA6 RID: 2726 RVA: 0x00007ACC File Offset: 0x00006ACC
		// (set) Token: 0x06000AA5 RID: 2725 RVA: 0x00007AC3 File Offset: 0x00006AC3
		public Guid RoomId
		{
			get
			{
				return this._roomid;
			}
			set
			{
				this._roomid = value;
			}
		}

		// Token: 0x17000525 RID: 1317
		// (get) Token: 0x06000AA8 RID: 2728 RVA: 0x00007ADD File Offset: 0x00006ADD
		// (set) Token: 0x06000AA7 RID: 2727 RVA: 0x00007AD4 File Offset: 0x00006AD4
		public Guid SubjectId
		{
			get
			{
				return this._subjectid;
			}
			set
			{
				this._subjectid = value;
			}
		}

		// Token: 0x17000526 RID: 1318
		// (get) Token: 0x06000AAA RID: 2730 RVA: 0x00007AEE File Offset: 0x00006AEE
		// (set) Token: 0x06000AA9 RID: 2729 RVA: 0x00007AE5 File Offset: 0x00006AE5
		public int? SameNum
		{
			get
			{
				return this._samenum;
			}
			set
			{
				this._samenum = value;
			}
		}

		// Token: 0x17000527 RID: 1319
		// (get) Token: 0x06000AAC RID: 2732 RVA: 0x00007AFF File Offset: 0x00006AFF
		// (set) Token: 0x06000AAB RID: 2731 RVA: 0x00007AF6 File Offset: 0x00006AF6
		public Guid TestId
		{
			get
			{
				return this._testid;
			}
			set
			{
				this._testid = value;
			}
		}

		// Token: 0x17000528 RID: 1320
		// (get) Token: 0x06000AAE RID: 2734 RVA: 0x00007B10 File Offset: 0x00006B10
		// (set) Token: 0x06000AAD RID: 2733 RVA: 0x00007B07 File Offset: 0x00006B07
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

		// Token: 0x17000529 RID: 1321
		// (get) Token: 0x06000AB0 RID: 2736 RVA: 0x00007B21 File Offset: 0x00006B21
		// (set) Token: 0x06000AAF RID: 2735 RVA: 0x00007B18 File Offset: 0x00006B18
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

		// Token: 0x04000535 RID: 1333
		private Guid _id;

		// Token: 0x04000536 RID: 1334
		private Guid _teacherid;

		// Token: 0x04000537 RID: 1335
		private Guid _roomid;

		// Token: 0x04000538 RID: 1336
		private Guid _subjectid;

		// Token: 0x04000539 RID: 1337
		private int? _samenum;

		// Token: 0x0400053A RID: 1338
		private Guid _testid;

		// Token: 0x0400053B RID: 1339
		private DateTime? _createtime;

		// Token: 0x0400053C RID: 1340
		private string _schoolyear;
	}
}
