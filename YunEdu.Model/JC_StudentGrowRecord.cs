using System;

namespace YunEdu.Model
{
	// Token: 0x0200003C RID: 60
	[Serializable]
	public class JC_StudentGrowRecord
	{
		// Token: 0x170002F1 RID: 753
		// (get) Token: 0x0600061C RID: 1564 RVA: 0x00005428 File Offset: 0x00004428
		// (set) Token: 0x0600061D RID: 1565 RVA: 0x00005430 File Offset: 0x00004430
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

		// Token: 0x170002F2 RID: 754
		// (get) Token: 0x0600061F RID: 1567 RVA: 0x00005442 File Offset: 0x00004442
		// (set) Token: 0x0600061E RID: 1566 RVA: 0x00005439 File Offset: 0x00004439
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

		// Token: 0x170002F3 RID: 755
		// (get) Token: 0x06000621 RID: 1569 RVA: 0x00005453 File Offset: 0x00004453
		// (set) Token: 0x06000620 RID: 1568 RVA: 0x0000544A File Offset: 0x0000444A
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

		// Token: 0x170002F4 RID: 756
		// (get) Token: 0x06000623 RID: 1571 RVA: 0x00005464 File Offset: 0x00004464
		// (set) Token: 0x06000622 RID: 1570 RVA: 0x0000545B File Offset: 0x0000445B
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

		// Token: 0x170002F5 RID: 757
		// (get) Token: 0x06000625 RID: 1573 RVA: 0x00005475 File Offset: 0x00004475
		// (set) Token: 0x06000624 RID: 1572 RVA: 0x0000546C File Offset: 0x0000446C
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

		// Token: 0x170002F6 RID: 758
		// (get) Token: 0x06000627 RID: 1575 RVA: 0x00005486 File Offset: 0x00004486
		// (set) Token: 0x06000626 RID: 1574 RVA: 0x0000547D File Offset: 0x0000447D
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

		// Token: 0x170002F7 RID: 759
		// (get) Token: 0x06000629 RID: 1577 RVA: 0x00005497 File Offset: 0x00004497
		// (set) Token: 0x06000628 RID: 1576 RVA: 0x0000548E File Offset: 0x0000448E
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

		// Token: 0x170002F8 RID: 760
		// (get) Token: 0x0600062B RID: 1579 RVA: 0x000054A8 File Offset: 0x000044A8
		// (set) Token: 0x0600062A RID: 1578 RVA: 0x0000549F File Offset: 0x0000449F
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

		// Token: 0x170002F9 RID: 761
		// (get) Token: 0x0600062D RID: 1581 RVA: 0x000054B9 File Offset: 0x000044B9
		// (set) Token: 0x0600062C RID: 1580 RVA: 0x000054B0 File Offset: 0x000044B0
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

		// Token: 0x170002FA RID: 762
		// (get) Token: 0x0600062F RID: 1583 RVA: 0x000054CA File Offset: 0x000044CA
		// (set) Token: 0x0600062E RID: 1582 RVA: 0x000054C1 File Offset: 0x000044C1
		public DateTime? RecordTime
		{
			get
			{
				return this._recordtime;
			}
			set
			{
				this._recordtime = value;
			}
		}

		// Token: 0x170002FB RID: 763
		// (get) Token: 0x06000631 RID: 1585 RVA: 0x000054DB File Offset: 0x000044DB
		// (set) Token: 0x06000630 RID: 1584 RVA: 0x000054D2 File Offset: 0x000044D2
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

		// Token: 0x170002FC RID: 764
		// (get) Token: 0x06000633 RID: 1587 RVA: 0x000054EC File Offset: 0x000044EC
		// (set) Token: 0x06000632 RID: 1586 RVA: 0x000054E3 File Offset: 0x000044E3
		public string ContentCode
		{
			get
			{
				return this._contentcode;
			}
			set
			{
				this._contentcode = value;
			}
		}

		// Token: 0x170002FD RID: 765
		// (get) Token: 0x06000635 RID: 1589 RVA: 0x000054FD File Offset: 0x000044FD
		// (set) Token: 0x06000634 RID: 1588 RVA: 0x000054F4 File Offset: 0x000044F4
		public string Attachment
		{
			get
			{
				return this._attachment;
			}
			set
			{
				this._attachment = value;
			}
		}

		// Token: 0x170002FE RID: 766
		// (get) Token: 0x06000637 RID: 1591 RVA: 0x0000550E File Offset: 0x0000450E
		// (set) Token: 0x06000636 RID: 1590 RVA: 0x00005505 File Offset: 0x00004505
		public string Comments
		{
			get
			{
				return this._comments;
			}
			set
			{
				this._comments = value;
			}
		}

		// Token: 0x04000302 RID: 770
		private Guid _id;

		// Token: 0x04000303 RID: 771
		private int? _schoolcolumnid;

		// Token: 0x04000304 RID: 772
		private string _schoolcolumnpath;

		// Token: 0x04000305 RID: 773
		private Guid _termid;

		// Token: 0x04000306 RID: 774
		private Guid _gradeid;

		// Token: 0x04000307 RID: 775
		private Guid _classid;

		// Token: 0x04000308 RID: 776
		private Guid _studentid;

		// Token: 0x04000309 RID: 777
		private Guid _teacherid;

		// Token: 0x0400030A RID: 778
		private DateTime? _recordtime;

		// Token: 0x0400030B RID: 779
		private string _typecode;

		// Token: 0x0400030C RID: 780
		private string _contentcode;

		// Token: 0x0400030D RID: 781
		private string _attachment;

		// Token: 0x0400030E RID: 782
		private string _comments;

		// Token: 0x0400030F RID: 783
		private string _schoolYear;
	}
}
