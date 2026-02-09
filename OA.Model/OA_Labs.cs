using System;

namespace OA.Model
{
	// Token: 0x02000046 RID: 70
	[Serializable]
	public class OA_Labs
	{
		// Token: 0x170002E7 RID: 743
		// (get) Token: 0x06000613 RID: 1555 RVA: 0x00005462 File Offset: 0x00003662
		// (set) Token: 0x06000612 RID: 1554 RVA: 0x00005459 File Offset: 0x00003659
		public int LabID
		{
			get
			{
				return this._labid;
			}
			set
			{
				this._labid = value;
			}
		}

		// Token: 0x170002E8 RID: 744
		// (get) Token: 0x06000615 RID: 1557 RVA: 0x00005473 File Offset: 0x00003673
		// (set) Token: 0x06000614 RID: 1556 RVA: 0x0000546A File Offset: 0x0000366A
		public string LabNo
		{
			get
			{
				return this._labno;
			}
			set
			{
				this._labno = value;
			}
		}

		// Token: 0x170002E9 RID: 745
		// (get) Token: 0x06000617 RID: 1559 RVA: 0x00005484 File Offset: 0x00003684
		// (set) Token: 0x06000616 RID: 1558 RVA: 0x0000547B File Offset: 0x0000367B
		public string LabName
		{
			get
			{
				return this._labname;
			}
			set
			{
				this._labname = value;
			}
		}

		// Token: 0x170002EA RID: 746
		// (get) Token: 0x06000619 RID: 1561 RVA: 0x00005495 File Offset: 0x00003695
		// (set) Token: 0x06000618 RID: 1560 RVA: 0x0000548C File Offset: 0x0000368C
		public string ManagerName
		{
			get
			{
				return this._managername;
			}
			set
			{
				this._managername = value;
			}
		}

		// Token: 0x170002EB RID: 747
		// (get) Token: 0x0600061B RID: 1563 RVA: 0x000054A6 File Offset: 0x000036A6
		// (set) Token: 0x0600061A RID: 1562 RVA: 0x0000549D File Offset: 0x0000369D
		public Guid ManagerID
		{
			get
			{
				return this._managerid;
			}
			set
			{
				this._managerid = value;
			}
		}

		// Token: 0x170002EC RID: 748
		// (get) Token: 0x0600061D RID: 1565 RVA: 0x000054B7 File Offset: 0x000036B7
		// (set) Token: 0x0600061C RID: 1564 RVA: 0x000054AE File Offset: 0x000036AE
		public int? Accommodate
		{
			get
			{
				return this._accommodate;
			}
			set
			{
				this._accommodate = value;
			}
		}

		// Token: 0x170002ED RID: 749
		// (get) Token: 0x0600061F RID: 1567 RVA: 0x000054C8 File Offset: 0x000036C8
		// (set) Token: 0x0600061E RID: 1566 RVA: 0x000054BF File Offset: 0x000036BF
		public string Infomation
		{
			get
			{
				return this._infomation;
			}
			set
			{
				this._infomation = value;
			}
		}

		// Token: 0x170002EE RID: 750
		// (get) Token: 0x06000621 RID: 1569 RVA: 0x000054D9 File Offset: 0x000036D9
		// (set) Token: 0x06000620 RID: 1568 RVA: 0x000054D0 File Offset: 0x000036D0
		public string LabPlace
		{
			get
			{
				return this._labplace;
			}
			set
			{
				this._labplace = value;
			}
		}

		// Token: 0x170002EF RID: 751
		// (get) Token: 0x06000623 RID: 1571 RVA: 0x000054EA File Offset: 0x000036EA
		// (set) Token: 0x06000622 RID: 1570 RVA: 0x000054E1 File Offset: 0x000036E1
		public int? LabStatus
		{
			get
			{
				return this._labstatus;
			}
			set
			{
				this._labstatus = value;
			}
		}

		// Token: 0x170002F0 RID: 752
		// (get) Token: 0x06000625 RID: 1573 RVA: 0x000054FB File Offset: 0x000036FB
		// (set) Token: 0x06000624 RID: 1572 RVA: 0x000054F2 File Offset: 0x000036F2
		public int? AreaId
		{
			get
			{
				return this._areaid;
			}
			set
			{
				this._areaid = value;
			}
		}

		// Token: 0x170002F1 RID: 753
		// (get) Token: 0x06000627 RID: 1575 RVA: 0x0000550C File Offset: 0x0000370C
		// (set) Token: 0x06000626 RID: 1574 RVA: 0x00005503 File Offset: 0x00003703
		public string AreaPath
		{
			get
			{
				return this._areapath;
			}
			set
			{
				this._areapath = value;
			}
		}

		// Token: 0x040002E7 RID: 743
		private int _labid;

		// Token: 0x040002E8 RID: 744
		private string _labno;

		// Token: 0x040002E9 RID: 745
		private string _labname;

		// Token: 0x040002EA RID: 746
		private string _managername;

		// Token: 0x040002EB RID: 747
		private Guid _managerid;

		// Token: 0x040002EC RID: 748
		private int? _accommodate;

		// Token: 0x040002ED RID: 749
		private string _infomation;

		// Token: 0x040002EE RID: 750
		private string _labplace;

		// Token: 0x040002EF RID: 751
		private int? _labstatus;

		// Token: 0x040002F0 RID: 752
		private int? _areaid;

		// Token: 0x040002F1 RID: 753
		private string _areapath;
	}
}
