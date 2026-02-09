using System;

namespace YunEdu.Model
{
	// Token: 0x02000018 RID: 24
	[Serializable]
	public class JC_ClassLogs
	{
		// Token: 0x17000144 RID: 324
		// (get) Token: 0x0600029F RID: 671 RVA: 0x00003694 File Offset: 0x00002694
		// (set) Token: 0x0600029E RID: 670 RVA: 0x0000368B File Offset: 0x0000268B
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

		// Token: 0x17000145 RID: 325
		// (get) Token: 0x060002A1 RID: 673 RVA: 0x000036A5 File Offset: 0x000026A5
		// (set) Token: 0x060002A0 RID: 672 RVA: 0x0000369C File Offset: 0x0000269C
		public int? SchoolColumnID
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

		// Token: 0x17000146 RID: 326
		// (get) Token: 0x060002A3 RID: 675 RVA: 0x000036B6 File Offset: 0x000026B6
		// (set) Token: 0x060002A2 RID: 674 RVA: 0x000036AD File Offset: 0x000026AD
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

		// Token: 0x17000147 RID: 327
		// (get) Token: 0x060002A5 RID: 677 RVA: 0x000036C7 File Offset: 0x000026C7
		// (set) Token: 0x060002A4 RID: 676 RVA: 0x000036BE File Offset: 0x000026BE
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

		// Token: 0x17000148 RID: 328
		// (get) Token: 0x060002A7 RID: 679 RVA: 0x000036D8 File Offset: 0x000026D8
		// (set) Token: 0x060002A6 RID: 678 RVA: 0x000036CF File Offset: 0x000026CF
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

		// Token: 0x17000149 RID: 329
		// (get) Token: 0x060002A9 RID: 681 RVA: 0x000036E9 File Offset: 0x000026E9
		// (set) Token: 0x060002A8 RID: 680 RVA: 0x000036E0 File Offset: 0x000026E0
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

		// Token: 0x1700014A RID: 330
		// (get) Token: 0x060002AB RID: 683 RVA: 0x000036FA File Offset: 0x000026FA
		// (set) Token: 0x060002AA RID: 682 RVA: 0x000036F1 File Offset: 0x000026F1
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

		// Token: 0x1700014B RID: 331
		// (get) Token: 0x060002AD RID: 685 RVA: 0x0000370B File Offset: 0x0000270B
		// (set) Token: 0x060002AC RID: 684 RVA: 0x00003702 File Offset: 0x00002702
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

		// Token: 0x1700014C RID: 332
		// (get) Token: 0x060002AF RID: 687 RVA: 0x0000371C File Offset: 0x0000271C
		// (set) Token: 0x060002AE RID: 686 RVA: 0x00003713 File Offset: 0x00002713
		public DateTime? LogTime
		{
			get
			{
				return this._logtime;
			}
			set
			{
				this._logtime = value;
			}
		}

		// Token: 0x1700014D RID: 333
		// (get) Token: 0x060002B1 RID: 689 RVA: 0x0000372D File Offset: 0x0000272D
		// (set) Token: 0x060002B0 RID: 688 RVA: 0x00003724 File Offset: 0x00002724
		public string TypeCode
		{
			get
			{
				return this._typecode;
			}
			set
			{
				this._typecode = value;
			}
		}

		// Token: 0x1700014E RID: 334
		// (get) Token: 0x060002B3 RID: 691 RVA: 0x0000373E File Offset: 0x0000273E
		// (set) Token: 0x060002B2 RID: 690 RVA: 0x00003735 File Offset: 0x00002735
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

		// Token: 0x04000144 RID: 324
		private Guid _id;

		// Token: 0x04000145 RID: 325
		private int? _schoolcolumnid;

		// Token: 0x04000146 RID: 326
		private string _schoolcolumnpath;

		// Token: 0x04000147 RID: 327
		private Guid _termid;

		// Token: 0x04000148 RID: 328
		private Guid _gradeid;

		// Token: 0x04000149 RID: 329
		private Guid _classid;

		// Token: 0x0400014A RID: 330
		private Guid _studentid;

		// Token: 0x0400014B RID: 331
		private Guid _teacherid;

		// Token: 0x0400014C RID: 332
		private DateTime? _logtime;

		// Token: 0x0400014D RID: 333
		private string _typecode;

		// Token: 0x0400014E RID: 334
		private string _contents;

		// Token: 0x0400014F RID: 335
		public string SchoolYear;
	}
}
