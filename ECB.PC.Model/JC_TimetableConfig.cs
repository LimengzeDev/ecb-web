using System;

namespace ECB.PC.Model
{
	// Token: 0x0200004B RID: 75
	[Serializable]
	public class JC_TimetableConfig
	{
		// Token: 0x170002D4 RID: 724
		// (get) Token: 0x060005F2 RID: 1522 RVA: 0x00008530 File Offset: 0x00006730
		// (set) Token: 0x060005F1 RID: 1521 RVA: 0x00008524 File Offset: 0x00006724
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

		// Token: 0x170002D5 RID: 725
		// (get) Token: 0x060005F4 RID: 1524 RVA: 0x00008554 File Offset: 0x00006754
		// (set) Token: 0x060005F3 RID: 1523 RVA: 0x00008548 File Offset: 0x00006748
		public int SchoolColumnID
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

		// Token: 0x170002D6 RID: 726
		// (get) Token: 0x060005F6 RID: 1526 RVA: 0x00008578 File Offset: 0x00006778
		// (set) Token: 0x060005F5 RID: 1525 RVA: 0x0000856C File Offset: 0x0000676C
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

		// Token: 0x170002D7 RID: 727
		// (get) Token: 0x060005F8 RID: 1528 RVA: 0x0000859C File Offset: 0x0000679C
		// (set) Token: 0x060005F7 RID: 1527 RVA: 0x00008590 File Offset: 0x00006790
		public Guid TermID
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

		// Token: 0x170002D8 RID: 728
		// (get) Token: 0x060005FA RID: 1530 RVA: 0x000085C0 File Offset: 0x000067C0
		// (set) Token: 0x060005F9 RID: 1529 RVA: 0x000085B4 File Offset: 0x000067B4
		public string Weekday
		{
			get
			{
				return this._weekday;
			}
			set
			{
				this._weekday = value;
			}
		}

		// Token: 0x170002D9 RID: 729
		// (get) Token: 0x060005FC RID: 1532 RVA: 0x000085E4 File Offset: 0x000067E4
		// (set) Token: 0x060005FB RID: 1531 RVA: 0x000085D8 File Offset: 0x000067D8
		public int Number
		{
			get
			{
				return this._number;
			}
			set
			{
				this._number = value;
			}
		}

		// Token: 0x170002DA RID: 730
		// (get) Token: 0x060005FE RID: 1534 RVA: 0x00008608 File Offset: 0x00006808
		// (set) Token: 0x060005FD RID: 1533 RVA: 0x000085FC File Offset: 0x000067FC
		public DateTime StartTime
		{
			get
			{
				return this._starttime;
			}
			set
			{
				this._starttime = value;
			}
		}

		// Token: 0x170002DB RID: 731
		// (get) Token: 0x06000600 RID: 1536 RVA: 0x0000862C File Offset: 0x0000682C
		// (set) Token: 0x060005FF RID: 1535 RVA: 0x00008620 File Offset: 0x00006820
		public DateTime EndTime
		{
			get
			{
				return this._endtime;
			}
			set
			{
				this._endtime = value;
			}
		}

		// Token: 0x170002DC RID: 732
		// (get) Token: 0x06000602 RID: 1538 RVA: 0x00008650 File Offset: 0x00006850
		// (set) Token: 0x06000601 RID: 1537 RVA: 0x00008644 File Offset: 0x00006844
		public int LessonType
		{
			get
			{
				return this._lessontype;
			}
			set
			{
				this._lessontype = value;
			}
		}

		// Token: 0x040002DF RID: 735
		private Guid _id;

		// Token: 0x040002E0 RID: 736
		private int _schoolcolumnid;

		// Token: 0x040002E1 RID: 737
		private string _schoolcolumnpath;

		// Token: 0x040002E2 RID: 738
		private Guid _termid;

		// Token: 0x040002E3 RID: 739
		private string _weekday;

		// Token: 0x040002E4 RID: 740
		private int _number;

		// Token: 0x040002E5 RID: 741
		private DateTime _starttime;

		// Token: 0x040002E6 RID: 742
		private DateTime _endtime;

		// Token: 0x040002E7 RID: 743
		private int _lessontype;
	}
}
