using System;

namespace ECB.PC.Model
{
	// Token: 0x02000045 RID: 69
	[Serializable]
	public class JC_Homework_Config
	{
		// Token: 0x17000286 RID: 646
		// (get) Token: 0x06000550 RID: 1360 RVA: 0x00007A38 File Offset: 0x00005C38
		// (set) Token: 0x0600054F RID: 1359 RVA: 0x00007A2C File Offset: 0x00005C2C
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

		// Token: 0x17000287 RID: 647
		// (get) Token: 0x06000552 RID: 1362 RVA: 0x00007A5C File Offset: 0x00005C5C
		// (set) Token: 0x06000551 RID: 1361 RVA: 0x00007A50 File Offset: 0x00005C50
		public int ColumnId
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

		// Token: 0x17000288 RID: 648
		// (get) Token: 0x06000554 RID: 1364 RVA: 0x00007A80 File Offset: 0x00005C80
		// (set) Token: 0x06000553 RID: 1363 RVA: 0x00007A74 File Offset: 0x00005C74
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

		// Token: 0x17000289 RID: 649
		// (get) Token: 0x06000556 RID: 1366 RVA: 0x00007AA4 File Offset: 0x00005CA4
		// (set) Token: 0x06000555 RID: 1365 RVA: 0x00007A98 File Offset: 0x00005C98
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

		// Token: 0x1700028A RID: 650
		// (get) Token: 0x06000558 RID: 1368 RVA: 0x00007AC8 File Offset: 0x00005CC8
		// (set) Token: 0x06000557 RID: 1367 RVA: 0x00007ABC File Offset: 0x00005CBC
		public Guid ClassId
		{
			get
			{
				return this._classid;
			}
			set
			{
				this._classid = value;
			}
		}

		// Token: 0x1700028B RID: 651
		// (get) Token: 0x0600055A RID: 1370 RVA: 0x00007AEC File Offset: 0x00005CEC
		// (set) Token: 0x06000559 RID: 1369 RVA: 0x00007AE0 File Offset: 0x00005CE0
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

		// Token: 0x1700028C RID: 652
		// (get) Token: 0x0600055C RID: 1372 RVA: 0x00007B10 File Offset: 0x00005D10
		// (set) Token: 0x0600055B RID: 1371 RVA: 0x00007B04 File Offset: 0x00005D04
		public string SubjectCode
		{
			get
			{
				return this._subjectcode;
			}
			set
			{
				this._subjectcode = value;
			}
		}

		// Token: 0x1700028D RID: 653
		// (get) Token: 0x0600055E RID: 1374 RVA: 0x00007B34 File Offset: 0x00005D34
		// (set) Token: 0x0600055D RID: 1373 RVA: 0x00007B28 File Offset: 0x00005D28
		public int Type
		{
			get
			{
				return this._type;
			}
			set
			{
				this._type = value;
			}
		}

		// Token: 0x1700028E RID: 654
		// (get) Token: 0x06000560 RID: 1376 RVA: 0x00007B58 File Offset: 0x00005D58
		// (set) Token: 0x0600055F RID: 1375 RVA: 0x00007B4C File Offset: 0x00005D4C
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

		// Token: 0x1700028F RID: 655
		// (get) Token: 0x06000562 RID: 1378 RVA: 0x00007B7C File Offset: 0x00005D7C
		// (set) Token: 0x06000561 RID: 1377 RVA: 0x00007B70 File Offset: 0x00005D70
		public DateTime LastEditTime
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

		// Token: 0x04000291 RID: 657
		private Guid _id;

		// Token: 0x04000292 RID: 658
		private int _columnid;

		// Token: 0x04000293 RID: 659
		private string _columnpath;

		// Token: 0x04000294 RID: 660
		private Guid _gradeid;

		// Token: 0x04000295 RID: 661
		private Guid _classid;

		// Token: 0x04000296 RID: 662
		private Guid _userid;

		// Token: 0x04000297 RID: 663
		private string _subjectcode;

		// Token: 0x04000298 RID: 664
		private int _type;

		// Token: 0x04000299 RID: 665
		private Guid _lasteditor;

		// Token: 0x0400029A RID: 666
		private DateTime _lastedittime;
	}
}
