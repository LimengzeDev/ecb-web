using System;

namespace ECB.PC.Model
{
	// Token: 0x02000046 RID: 70
	[Serializable]
	public class JC_Homework_NoPost
	{
		// Token: 0x17000290 RID: 656
		// (get) Token: 0x06000565 RID: 1381 RVA: 0x00007BA0 File Offset: 0x00005DA0
		// (set) Token: 0x06000564 RID: 1380 RVA: 0x00007B94 File Offset: 0x00005D94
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

		// Token: 0x17000291 RID: 657
		// (get) Token: 0x06000567 RID: 1383 RVA: 0x00007BC4 File Offset: 0x00005DC4
		// (set) Token: 0x06000566 RID: 1382 RVA: 0x00007BB8 File Offset: 0x00005DB8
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

		// Token: 0x17000292 RID: 658
		// (get) Token: 0x06000569 RID: 1385 RVA: 0x00007BE8 File Offset: 0x00005DE8
		// (set) Token: 0x06000568 RID: 1384 RVA: 0x00007BDC File Offset: 0x00005DDC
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

		// Token: 0x17000293 RID: 659
		// (get) Token: 0x0600056B RID: 1387 RVA: 0x00007C0C File Offset: 0x00005E0C
		// (set) Token: 0x0600056A RID: 1386 RVA: 0x00007C00 File Offset: 0x00005E00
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

		// Token: 0x17000294 RID: 660
		// (get) Token: 0x0600056D RID: 1389 RVA: 0x00007C30 File Offset: 0x00005E30
		// (set) Token: 0x0600056C RID: 1388 RVA: 0x00007C24 File Offset: 0x00005E24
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

		// Token: 0x17000295 RID: 661
		// (get) Token: 0x0600056F RID: 1391 RVA: 0x00007C54 File Offset: 0x00005E54
		// (set) Token: 0x0600056E RID: 1390 RVA: 0x00007C48 File Offset: 0x00005E48
		public Guid HomeworkID
		{
			get
			{
				return this._homeworkid;
			}
			set
			{
				this._homeworkid = value;
			}
		}

		// Token: 0x17000296 RID: 662
		// (get) Token: 0x06000571 RID: 1393 RVA: 0x00007C78 File Offset: 0x00005E78
		// (set) Token: 0x06000570 RID: 1392 RVA: 0x00007C6C File Offset: 0x00005E6C
		public Guid UserID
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

		// Token: 0x17000297 RID: 663
		// (get) Token: 0x06000573 RID: 1395 RVA: 0x00007C9C File Offset: 0x00005E9C
		// (set) Token: 0x06000572 RID: 1394 RVA: 0x00007C90 File Offset: 0x00005E90
		public DateTime CreateTime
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

		// Token: 0x17000298 RID: 664
		// (get) Token: 0x06000575 RID: 1397 RVA: 0x00007CC0 File Offset: 0x00005EC0
		// (set) Token: 0x06000574 RID: 1396 RVA: 0x00007CB4 File Offset: 0x00005EB4
		public string Remark
		{
			get
			{
				return this._remark;
			}
			set
			{
				this._remark = value;
			}
		}

		// Token: 0x0400029B RID: 667
		private Guid _id;

		// Token: 0x0400029C RID: 668
		private int _columnid;

		// Token: 0x0400029D RID: 669
		private string _columnpath;

		// Token: 0x0400029E RID: 670
		private Guid _gradeid;

		// Token: 0x0400029F RID: 671
		private Guid _classid;

		// Token: 0x040002A0 RID: 672
		private Guid _homeworkid;

		// Token: 0x040002A1 RID: 673
		private Guid _userid;

		// Token: 0x040002A2 RID: 674
		private DateTime _createtime;

		// Token: 0x040002A3 RID: 675
		private string _remark;
	}
}
