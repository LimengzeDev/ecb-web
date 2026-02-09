using System;

namespace YunEdu.Model
{
	// Token: 0x02000034 RID: 52
	[Serializable]
	public class JC_SocialServices
	{
		// Token: 0x170002A1 RID: 673
		// (get) Token: 0x06000574 RID: 1396 RVA: 0x00004E98 File Offset: 0x00003E98
		// (set) Token: 0x06000575 RID: 1397 RVA: 0x00004EA0 File Offset: 0x00003EA0
		public string SchoolYear
		{
			get
			{
				return this._schoolYear;
			}
			set
			{
				this._schoolYear = value;
			}
		}

		// Token: 0x170002A2 RID: 674
		// (get) Token: 0x06000577 RID: 1399 RVA: 0x00004EB2 File Offset: 0x00003EB2
		// (set) Token: 0x06000576 RID: 1398 RVA: 0x00004EA9 File Offset: 0x00003EA9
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

		// Token: 0x170002A3 RID: 675
		// (get) Token: 0x06000579 RID: 1401 RVA: 0x00004EC3 File Offset: 0x00003EC3
		// (set) Token: 0x06000578 RID: 1400 RVA: 0x00004EBA File Offset: 0x00003EBA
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

		// Token: 0x170002A4 RID: 676
		// (get) Token: 0x0600057B RID: 1403 RVA: 0x00004ED4 File Offset: 0x00003ED4
		// (set) Token: 0x0600057A RID: 1402 RVA: 0x00004ECB File Offset: 0x00003ECB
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

		// Token: 0x170002A5 RID: 677
		// (get) Token: 0x0600057D RID: 1405 RVA: 0x00004EE5 File Offset: 0x00003EE5
		// (set) Token: 0x0600057C RID: 1404 RVA: 0x00004EDC File Offset: 0x00003EDC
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

		// Token: 0x170002A6 RID: 678
		// (get) Token: 0x0600057F RID: 1407 RVA: 0x00004EF6 File Offset: 0x00003EF6
		// (set) Token: 0x0600057E RID: 1406 RVA: 0x00004EED File Offset: 0x00003EED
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

		// Token: 0x170002A7 RID: 679
		// (get) Token: 0x06000581 RID: 1409 RVA: 0x00004F07 File Offset: 0x00003F07
		// (set) Token: 0x06000580 RID: 1408 RVA: 0x00004EFE File Offset: 0x00003EFE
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

		// Token: 0x170002A8 RID: 680
		// (get) Token: 0x06000583 RID: 1411 RVA: 0x00004F18 File Offset: 0x00003F18
		// (set) Token: 0x06000582 RID: 1410 RVA: 0x00004F0F File Offset: 0x00003F0F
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

		// Token: 0x170002A9 RID: 681
		// (get) Token: 0x06000585 RID: 1413 RVA: 0x00004F29 File Offset: 0x00003F29
		// (set) Token: 0x06000584 RID: 1412 RVA: 0x00004F20 File Offset: 0x00003F20
		public string StudentCode
		{
			get
			{
				return this._studentcode;
			}
			set
			{
				this._studentcode = value;
			}
		}

		// Token: 0x170002AA RID: 682
		// (get) Token: 0x06000587 RID: 1415 RVA: 0x00004F3A File Offset: 0x00003F3A
		// (set) Token: 0x06000586 RID: 1414 RVA: 0x00004F31 File Offset: 0x00003F31
		public string Project
		{
			get
			{
				return this._project;
			}
			set
			{
				this._project = value;
			}
		}

		// Token: 0x170002AB RID: 683
		// (get) Token: 0x06000589 RID: 1417 RVA: 0x00004F4B File Offset: 0x00003F4B
		// (set) Token: 0x06000588 RID: 1416 RVA: 0x00004F42 File Offset: 0x00003F42
		public string Count
		{
			get
			{
				return this._count;
			}
			set
			{
				this._count = value;
			}
		}

		// Token: 0x170002AC RID: 684
		// (get) Token: 0x0600058B RID: 1419 RVA: 0x00004F5C File Offset: 0x00003F5C
		// (set) Token: 0x0600058A RID: 1418 RVA: 0x00004F53 File Offset: 0x00003F53
		public string Comment
		{
			get
			{
				return this._comment;
			}
			set
			{
				this._comment = value;
			}
		}

		// Token: 0x040002B1 RID: 689
		private Guid _id;

		// Token: 0x040002B2 RID: 690
		private int? _columnid;

		// Token: 0x040002B3 RID: 691
		private string _columnpath;

		// Token: 0x040002B4 RID: 692
		private Guid _termid;

		// Token: 0x040002B5 RID: 693
		private Guid _gradeid;

		// Token: 0x040002B6 RID: 694
		private Guid _classid;

		// Token: 0x040002B7 RID: 695
		private Guid _studentid;

		// Token: 0x040002B8 RID: 696
		private string _studentcode;

		// Token: 0x040002B9 RID: 697
		private string _project;

		// Token: 0x040002BA RID: 698
		private string _count;

		// Token: 0x040002BB RID: 699
		private string _comment;

		// Token: 0x040002BC RID: 700
		private string _schoolYear;
	}
}
