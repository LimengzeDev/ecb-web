using System;

namespace YunEdu.Model
{
	// Token: 0x0200003D RID: 61
	[Serializable]
	public class JC_StudentHonors
	{
		// Token: 0x170002FF RID: 767
		// (get) Token: 0x0600063A RID: 1594 RVA: 0x00005527 File Offset: 0x00004527
		// (set) Token: 0x06000639 RID: 1593 RVA: 0x0000551E File Offset: 0x0000451E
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

		// Token: 0x17000300 RID: 768
		// (get) Token: 0x0600063C RID: 1596 RVA: 0x00005538 File Offset: 0x00004538
		// (set) Token: 0x0600063B RID: 1595 RVA: 0x0000552F File Offset: 0x0000452F
		public int? ColumnID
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

		// Token: 0x17000301 RID: 769
		// (get) Token: 0x0600063E RID: 1598 RVA: 0x00005549 File Offset: 0x00004549
		// (set) Token: 0x0600063D RID: 1597 RVA: 0x00005540 File Offset: 0x00004540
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

		// Token: 0x17000302 RID: 770
		// (get) Token: 0x06000640 RID: 1600 RVA: 0x0000555A File Offset: 0x0000455A
		// (set) Token: 0x0600063F RID: 1599 RVA: 0x00005551 File Offset: 0x00004551
		public string AwardsName
		{
			get
			{
				return this._awardsname;
			}
			set
			{
				this._awardsname = value;
			}
		}

		// Token: 0x17000303 RID: 771
		// (get) Token: 0x06000642 RID: 1602 RVA: 0x0000556B File Offset: 0x0000456B
		// (set) Token: 0x06000641 RID: 1601 RVA: 0x00005562 File Offset: 0x00004562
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

		// Token: 0x17000304 RID: 772
		// (get) Token: 0x06000644 RID: 1604 RVA: 0x0000557C File Offset: 0x0000457C
		// (set) Token: 0x06000643 RID: 1603 RVA: 0x00005573 File Offset: 0x00004573
		public Guid GradeID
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

		// Token: 0x17000305 RID: 773
		// (get) Token: 0x06000646 RID: 1606 RVA: 0x0000558D File Offset: 0x0000458D
		// (set) Token: 0x06000645 RID: 1605 RVA: 0x00005584 File Offset: 0x00004584
		public Guid ClassID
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

		// Token: 0x17000306 RID: 774
		// (get) Token: 0x06000648 RID: 1608 RVA: 0x0000559E File Offset: 0x0000459E
		// (set) Token: 0x06000647 RID: 1607 RVA: 0x00005595 File Offset: 0x00004595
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

		// Token: 0x17000307 RID: 775
		// (get) Token: 0x0600064A RID: 1610 RVA: 0x000055AF File Offset: 0x000045AF
		// (set) Token: 0x06000649 RID: 1609 RVA: 0x000055A6 File Offset: 0x000045A6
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

		// Token: 0x17000308 RID: 776
		// (get) Token: 0x0600064C RID: 1612 RVA: 0x000055C0 File Offset: 0x000045C0
		// (set) Token: 0x0600064B RID: 1611 RVA: 0x000055B7 File Offset: 0x000045B7
		public string LeveCode
		{
			get
			{
				return this._levecode;
			}
			set
			{
				this._levecode = value;
			}
		}

		// Token: 0x17000309 RID: 777
		// (get) Token: 0x0600064E RID: 1614 RVA: 0x000055D1 File Offset: 0x000045D1
		// (set) Token: 0x0600064D RID: 1613 RVA: 0x000055C8 File Offset: 0x000045C8
		public string RankCode
		{
			get
			{
				return this._rankcode;
			}
			set
			{
				this._rankcode = value;
			}
		}

		// Token: 0x1700030A RID: 778
		// (get) Token: 0x06000650 RID: 1616 RVA: 0x000055E2 File Offset: 0x000045E2
		// (set) Token: 0x0600064F RID: 1615 RVA: 0x000055D9 File Offset: 0x000045D9
		public DateTime? AwardsDate
		{
			get
			{
				return this._awardsdate;
			}
			set
			{
				this._awardsdate = value;
			}
		}

		// Token: 0x1700030B RID: 779
		// (get) Token: 0x06000652 RID: 1618 RVA: 0x000055F3 File Offset: 0x000045F3
		// (set) Token: 0x06000651 RID: 1617 RVA: 0x000055EA File Offset: 0x000045EA
		public string AwardsDesc
		{
			get
			{
				return this._awardsdesc;
			}
			set
			{
				this._awardsdesc = value;
			}
		}

		// Token: 0x1700030C RID: 780
		// (get) Token: 0x06000654 RID: 1620 RVA: 0x00005604 File Offset: 0x00004604
		// (set) Token: 0x06000653 RID: 1619 RVA: 0x000055FB File Offset: 0x000045FB
		public string ToAwardsUnit
		{
			get
			{
				return this._toawardsunit;
			}
			set
			{
				this._toawardsunit = value;
			}
		}

		// Token: 0x1700030D RID: 781
		// (get) Token: 0x06000656 RID: 1622 RVA: 0x00005615 File Offset: 0x00004615
		// (set) Token: 0x06000655 RID: 1621 RVA: 0x0000560C File Offset: 0x0000460C
		public bool IsPassSchool
		{
			get
			{
				return this._ispassschool;
			}
			set
			{
				this._ispassschool = value;
			}
		}

		// Token: 0x1700030E RID: 782
		// (get) Token: 0x06000658 RID: 1624 RVA: 0x00005626 File Offset: 0x00004626
		// (set) Token: 0x06000657 RID: 1623 RVA: 0x0000561D File Offset: 0x0000461D
		public DateTime? SchoolPassTime
		{
			get
			{
				return this._schoolpasstime;
			}
			set
			{
				this._schoolpasstime = value;
			}
		}

		// Token: 0x1700030F RID: 783
		// (get) Token: 0x0600065A RID: 1626 RVA: 0x00005637 File Offset: 0x00004637
		// (set) Token: 0x06000659 RID: 1625 RVA: 0x0000562E File Offset: 0x0000462E
		public Guid SchoolPassBy
		{
			get
			{
				return this._schoolpassby;
			}
			set
			{
				this._schoolpassby = value;
			}
		}

		// Token: 0x17000310 RID: 784
		// (get) Token: 0x0600065C RID: 1628 RVA: 0x00005648 File Offset: 0x00004648
		// (set) Token: 0x0600065B RID: 1627 RVA: 0x0000563F File Offset: 0x0000463F
		public bool IsPassCounty
		{
			get
			{
				return this._ispasscounty;
			}
			set
			{
				this._ispasscounty = value;
			}
		}

		// Token: 0x17000311 RID: 785
		// (get) Token: 0x0600065E RID: 1630 RVA: 0x00005659 File Offset: 0x00004659
		// (set) Token: 0x0600065D RID: 1629 RVA: 0x00005650 File Offset: 0x00004650
		public DateTime? CountyPassTime
		{
			get
			{
				return this._countypasstime;
			}
			set
			{
				this._countypasstime = value;
			}
		}

		// Token: 0x17000312 RID: 786
		// (get) Token: 0x06000660 RID: 1632 RVA: 0x0000566A File Offset: 0x0000466A
		// (set) Token: 0x0600065F RID: 1631 RVA: 0x00005661 File Offset: 0x00004661
		public Guid CountyPassBy
		{
			get
			{
				return this._countypassby;
			}
			set
			{
				this._countypassby = value;
			}
		}

		// Token: 0x17000313 RID: 787
		// (get) Token: 0x06000662 RID: 1634 RVA: 0x0000567B File Offset: 0x0000467B
		// (set) Token: 0x06000661 RID: 1633 RVA: 0x00005672 File Offset: 0x00004672
		public bool IsPassCity
		{
			get
			{
				return this._ispasscity;
			}
			set
			{
				this._ispasscity = value;
			}
		}

		// Token: 0x17000314 RID: 788
		// (get) Token: 0x06000664 RID: 1636 RVA: 0x0000568C File Offset: 0x0000468C
		// (set) Token: 0x06000663 RID: 1635 RVA: 0x00005683 File Offset: 0x00004683
		public DateTime? CitylPassTime
		{
			get
			{
				return this._citylpasstime;
			}
			set
			{
				this._citylpasstime = value;
			}
		}

		// Token: 0x17000315 RID: 789
		// (get) Token: 0x06000666 RID: 1638 RVA: 0x0000569D File Offset: 0x0000469D
		// (set) Token: 0x06000665 RID: 1637 RVA: 0x00005694 File Offset: 0x00004694
		public Guid CityPassBy
		{
			get
			{
				return this._citypassby;
			}
			set
			{
				this._citypassby = value;
			}
		}

		// Token: 0x17000316 RID: 790
		// (get) Token: 0x06000668 RID: 1640 RVA: 0x000056AE File Offset: 0x000046AE
		// (set) Token: 0x06000667 RID: 1639 RVA: 0x000056A5 File Offset: 0x000046A5
		public bool IsPassProvince
		{
			get
			{
				return this._ispassprovince;
			}
			set
			{
				this._ispassprovince = value;
			}
		}

		// Token: 0x17000317 RID: 791
		// (get) Token: 0x0600066A RID: 1642 RVA: 0x000056BF File Offset: 0x000046BF
		// (set) Token: 0x06000669 RID: 1641 RVA: 0x000056B6 File Offset: 0x000046B6
		public DateTime? ProvincePassTime
		{
			get
			{
				return this._provincepasstime;
			}
			set
			{
				this._provincepasstime = value;
			}
		}

		// Token: 0x17000318 RID: 792
		// (get) Token: 0x0600066C RID: 1644 RVA: 0x000056D0 File Offset: 0x000046D0
		// (set) Token: 0x0600066B RID: 1643 RVA: 0x000056C7 File Offset: 0x000046C7
		public Guid ProvincePassBy
		{
			get
			{
				return this._provincepassby;
			}
			set
			{
				this._provincepassby = value;
			}
		}

		// Token: 0x17000319 RID: 793
		// (get) Token: 0x0600066E RID: 1646 RVA: 0x000056E1 File Offset: 0x000046E1
		// (set) Token: 0x0600066D RID: 1645 RVA: 0x000056D8 File Offset: 0x000046D8
		public DateTime? CreateDate
		{
			get
			{
				return this._createdate;
			}
			set
			{
				this._createdate = value;
			}
		}

		// Token: 0x1700031A RID: 794
		// (get) Token: 0x06000670 RID: 1648 RVA: 0x000056F2 File Offset: 0x000046F2
		// (set) Token: 0x0600066F RID: 1647 RVA: 0x000056E9 File Offset: 0x000046E9
		public DateTime? LastEditDate
		{
			get
			{
				return this._lasteditdate;
			}
			set
			{
				this._lasteditdate = value;
			}
		}

		// Token: 0x1700031B RID: 795
		// (get) Token: 0x06000672 RID: 1650 RVA: 0x00005703 File Offset: 0x00004703
		// (set) Token: 0x06000671 RID: 1649 RVA: 0x000056FA File Offset: 0x000046FA
		public Guid LastEditBy
		{
			get
			{
				return this._lasteditby;
			}
			set
			{
				this._lasteditby = value;
			}
		}

		// Token: 0x1700031C RID: 796
		// (get) Token: 0x06000674 RID: 1652 RVA: 0x00005714 File Offset: 0x00004714
		// (set) Token: 0x06000673 RID: 1651 RVA: 0x0000570B File Offset: 0x0000470B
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

		// Token: 0x1700031D RID: 797
		// (get) Token: 0x06000676 RID: 1654 RVA: 0x00005725 File Offset: 0x00004725
		// (set) Token: 0x06000675 RID: 1653 RVA: 0x0000571C File Offset: 0x0000471C
		public bool IsPassTeacher
		{
			get
			{
				return this._ispassteacher;
			}
			set
			{
				this._ispassteacher = value;
			}
		}

		// Token: 0x1700031E RID: 798
		// (get) Token: 0x06000678 RID: 1656 RVA: 0x00005736 File Offset: 0x00004736
		// (set) Token: 0x06000677 RID: 1655 RVA: 0x0000572D File Offset: 0x0000472D
		public Guid TeacherPassBy
		{
			get
			{
				return this._teacherpassby;
			}
			set
			{
				this._teacherpassby = value;
			}
		}

		// Token: 0x1700031F RID: 799
		// (get) Token: 0x0600067A RID: 1658 RVA: 0x00005747 File Offset: 0x00004747
		// (set) Token: 0x06000679 RID: 1657 RVA: 0x0000573E File Offset: 0x0000473E
		public DateTime? TeacherPassTime
		{
			get
			{
				return this._teacherpasstime;
			}
			set
			{
				this._teacherpasstime = value;
			}
		}

		// Token: 0x17000320 RID: 800
		// (get) Token: 0x0600067C RID: 1660 RVA: 0x00005758 File Offset: 0x00004758
		// (set) Token: 0x0600067B RID: 1659 RVA: 0x0000574F File Offset: 0x0000474F
		public bool IsShowInClass
		{
			get
			{
				return this._isshowinclass;
			}
			set
			{
				this._isshowinclass = value;
			}
		}

		// Token: 0x17000321 RID: 801
		// (get) Token: 0x0600067E RID: 1662 RVA: 0x00005769 File Offset: 0x00004769
		// (set) Token: 0x0600067D RID: 1661 RVA: 0x00005760 File Offset: 0x00004760
		public bool IsShowInSchool
		{
			get
			{
				return this._isshowinschool;
			}
			set
			{
				this._isshowinschool = value;
			}
		}

		// Token: 0x17000322 RID: 802
		// (get) Token: 0x06000680 RID: 1664 RVA: 0x0000577A File Offset: 0x0000477A
		// (set) Token: 0x0600067F RID: 1663 RVA: 0x00005771 File Offset: 0x00004771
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

		// Token: 0x04000310 RID: 784
		private Guid _id;

		// Token: 0x04000311 RID: 785
		private int? _columnid;

		// Token: 0x04000312 RID: 786
		private string _columnpath;

		// Token: 0x04000313 RID: 787
		private string _awardsname;

		// Token: 0x04000314 RID: 788
		private Guid _userid;

		// Token: 0x04000315 RID: 789
		private Guid _gradeid;

		// Token: 0x04000316 RID: 790
		private Guid _classid;

		// Token: 0x04000317 RID: 791
		private string _studentcode;

		// Token: 0x04000318 RID: 792
		private string _typecode;

		// Token: 0x04000319 RID: 793
		private string _levecode;

		// Token: 0x0400031A RID: 794
		private string _rankcode;

		// Token: 0x0400031B RID: 795
		private DateTime? _awardsdate;

		// Token: 0x0400031C RID: 796
		private string _awardsdesc;

		// Token: 0x0400031D RID: 797
		private string _toawardsunit;

		// Token: 0x0400031E RID: 798
		private bool _ispassschool;

		// Token: 0x0400031F RID: 799
		private DateTime? _schoolpasstime;

		// Token: 0x04000320 RID: 800
		private Guid _schoolpassby;

		// Token: 0x04000321 RID: 801
		private bool _ispasscounty;

		// Token: 0x04000322 RID: 802
		private DateTime? _countypasstime;

		// Token: 0x04000323 RID: 803
		private Guid _countypassby;

		// Token: 0x04000324 RID: 804
		private bool _ispasscity;

		// Token: 0x04000325 RID: 805
		private DateTime? _citylpasstime;

		// Token: 0x04000326 RID: 806
		private Guid _citypassby;

		// Token: 0x04000327 RID: 807
		private bool _ispassprovince;

		// Token: 0x04000328 RID: 808
		private DateTime? _provincepasstime;

		// Token: 0x04000329 RID: 809
		private Guid _provincepassby;

		// Token: 0x0400032A RID: 810
		private DateTime? _createdate;

		// Token: 0x0400032B RID: 811
		private DateTime? _lasteditdate;

		// Token: 0x0400032C RID: 812
		private Guid _lasteditby;

		// Token: 0x0400032D RID: 813
		private string _schoolyear;

		// Token: 0x0400032E RID: 814
		private bool _ispassteacher;

		// Token: 0x0400032F RID: 815
		private Guid _teacherpassby;

		// Token: 0x04000330 RID: 816
		private DateTime? _teacherpasstime;

		// Token: 0x04000331 RID: 817
		private bool _isshowinclass;

		// Token: 0x04000332 RID: 818
		private bool _isshowinschool;

		// Token: 0x04000333 RID: 819
		private Guid _termid;

		// Token: 0x04000334 RID: 820
		public Guid Tutor;
	}
}
