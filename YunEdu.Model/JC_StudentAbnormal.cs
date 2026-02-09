using System;

namespace YunEdu.Model
{
	// Token: 0x02000037 RID: 55
	[Serializable]
	public class JC_StudentAbnormal
	{
		// Token: 0x170002BB RID: 699
		// (get) Token: 0x060005AC RID: 1452 RVA: 0x00005073 File Offset: 0x00004073
		// (set) Token: 0x060005AB RID: 1451 RVA: 0x0000506A File Offset: 0x0000406A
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

		// Token: 0x170002BC RID: 700
		// (get) Token: 0x060005AE RID: 1454 RVA: 0x00005084 File Offset: 0x00004084
		// (set) Token: 0x060005AD RID: 1453 RVA: 0x0000507B File Offset: 0x0000407B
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

		// Token: 0x170002BD RID: 701
		// (get) Token: 0x060005B0 RID: 1456 RVA: 0x00005095 File Offset: 0x00004095
		// (set) Token: 0x060005AF RID: 1455 RVA: 0x0000508C File Offset: 0x0000408C
		public string AbnormalType
		{
			get
			{
				return this._abnormaltype;
			}
			set
			{
				this._abnormaltype = value;
			}
		}

		// Token: 0x170002BE RID: 702
		// (get) Token: 0x060005B2 RID: 1458 RVA: 0x000050A6 File Offset: 0x000040A6
		// (set) Token: 0x060005B1 RID: 1457 RVA: 0x0000509D File Offset: 0x0000409D
		public string AbnormalReason
		{
			get
			{
				return this._abnormalreason;
			}
			set
			{
				this._abnormalreason = value;
			}
		}

		// Token: 0x170002BF RID: 703
		// (get) Token: 0x060005B4 RID: 1460 RVA: 0x000050B7 File Offset: 0x000040B7
		// (set) Token: 0x060005B3 RID: 1459 RVA: 0x000050AE File Offset: 0x000040AE
		public int? FromSchool
		{
			get
			{
				return this._fromschool;
			}
			set
			{
				this._fromschool = value;
			}
		}

		// Token: 0x170002C0 RID: 704
		// (get) Token: 0x060005B6 RID: 1462 RVA: 0x000050C8 File Offset: 0x000040C8
		// (set) Token: 0x060005B5 RID: 1461 RVA: 0x000050BF File Offset: 0x000040BF
		public int? ToSchool
		{
			get
			{
				return this._toschool;
			}
			set
			{
				this._toschool = value;
			}
		}

		// Token: 0x170002C1 RID: 705
		// (get) Token: 0x060005B8 RID: 1464 RVA: 0x000050D9 File Offset: 0x000040D9
		// (set) Token: 0x060005B7 RID: 1463 RVA: 0x000050D0 File Offset: 0x000040D0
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

		// Token: 0x170002C2 RID: 706
		// (get) Token: 0x060005BA RID: 1466 RVA: 0x000050EA File Offset: 0x000040EA
		// (set) Token: 0x060005B9 RID: 1465 RVA: 0x000050E1 File Offset: 0x000040E1
		public Guid CreateUserId
		{
			get
			{
				return this._createuserid;
			}
			set
			{
				this._createuserid = value;
			}
		}

		// Token: 0x170002C3 RID: 707
		// (get) Token: 0x060005BC RID: 1468 RVA: 0x000050FB File Offset: 0x000040FB
		// (set) Token: 0x060005BB RID: 1467 RVA: 0x000050F2 File Offset: 0x000040F2
		public bool IsPassed
		{
			get
			{
				return this._ispassed;
			}
			set
			{
				this._ispassed = value;
			}
		}

		// Token: 0x170002C4 RID: 708
		// (get) Token: 0x060005BE RID: 1470 RVA: 0x0000510C File Offset: 0x0000410C
		// (set) Token: 0x060005BD RID: 1469 RVA: 0x00005103 File Offset: 0x00004103
		public string UnPassReason
		{
			get
			{
				return this._unpassreason;
			}
			set
			{
				this._unpassreason = value;
			}
		}

		// Token: 0x170002C5 RID: 709
		// (get) Token: 0x060005C0 RID: 1472 RVA: 0x0000511D File Offset: 0x0000411D
		// (set) Token: 0x060005BF RID: 1471 RVA: 0x00005114 File Offset: 0x00004114
		public DateTime? PassDate
		{
			get
			{
				return this._passdate;
			}
			set
			{
				this._passdate = value;
			}
		}

		// Token: 0x170002C6 RID: 710
		// (get) Token: 0x060005C2 RID: 1474 RVA: 0x0000512E File Offset: 0x0000412E
		// (set) Token: 0x060005C1 RID: 1473 RVA: 0x00005125 File Offset: 0x00004125
		public Guid PassByUserId
		{
			get
			{
				return this._passbyuserid;
			}
			set
			{
				this._passbyuserid = value;
			}
		}

		// Token: 0x170002C7 RID: 711
		// (get) Token: 0x060005C4 RID: 1476 RVA: 0x0000513F File Offset: 0x0000413F
		// (set) Token: 0x060005C3 RID: 1475 RVA: 0x00005136 File Offset: 0x00004136
		public Guid FromTermId
		{
			get
			{
				return this._fromtermid;
			}
			set
			{
				this._fromtermid = value;
			}
		}

		// Token: 0x170002C8 RID: 712
		// (get) Token: 0x060005C6 RID: 1478 RVA: 0x00005150 File Offset: 0x00004150
		// (set) Token: 0x060005C5 RID: 1477 RVA: 0x00005147 File Offset: 0x00004147
		public Guid FromGradeId
		{
			get
			{
				return this._fromgradeid;
			}
			set
			{
				this._fromgradeid = value;
			}
		}

		// Token: 0x170002C9 RID: 713
		// (get) Token: 0x060005C8 RID: 1480 RVA: 0x00005161 File Offset: 0x00004161
		// (set) Token: 0x060005C7 RID: 1479 RVA: 0x00005158 File Offset: 0x00004158
		public Guid FromClassId
		{
			get
			{
				return this._fromclassid;
			}
			set
			{
				this._fromclassid = value;
			}
		}

		// Token: 0x170002CA RID: 714
		// (get) Token: 0x060005CA RID: 1482 RVA: 0x00005172 File Offset: 0x00004172
		// (set) Token: 0x060005C9 RID: 1481 RVA: 0x00005169 File Offset: 0x00004169
		public Guid ToTermId
		{
			get
			{
				return this._totermid;
			}
			set
			{
				this._totermid = value;
			}
		}

		// Token: 0x170002CB RID: 715
		// (get) Token: 0x060005CC RID: 1484 RVA: 0x00005183 File Offset: 0x00004183
		// (set) Token: 0x060005CB RID: 1483 RVA: 0x0000517A File Offset: 0x0000417A
		public Guid ToGradeId
		{
			get
			{
				return this._togradeid;
			}
			set
			{
				this._togradeid = value;
			}
		}

		// Token: 0x170002CC RID: 716
		// (get) Token: 0x060005CE RID: 1486 RVA: 0x00005194 File Offset: 0x00004194
		// (set) Token: 0x060005CD RID: 1485 RVA: 0x0000518B File Offset: 0x0000418B
		public Guid ToClassId
		{
			get
			{
				return this._toclassid;
			}
			set
			{
				this._toclassid = value;
			}
		}

		// Token: 0x170002CD RID: 717
		// (get) Token: 0x060005D0 RID: 1488 RVA: 0x000051A5 File Offset: 0x000041A5
		// (set) Token: 0x060005CF RID: 1487 RVA: 0x0000519C File Offset: 0x0000419C
		public DateTime? AbnormalStartTime
		{
			get
			{
				return this._abnormalstarttime;
			}
			set
			{
				this._abnormalstarttime = value;
			}
		}

		// Token: 0x170002CE RID: 718
		// (get) Token: 0x060005D2 RID: 1490 RVA: 0x000051B6 File Offset: 0x000041B6
		// (set) Token: 0x060005D1 RID: 1489 RVA: 0x000051AD File Offset: 0x000041AD
		public DateTime? AbnormalEndTime
		{
			get
			{
				return this._abnormalendtime;
			}
			set
			{
				this._abnormalendtime = value;
			}
		}

		// Token: 0x170002CF RID: 719
		// (get) Token: 0x060005D4 RID: 1492 RVA: 0x000051C7 File Offset: 0x000041C7
		// (set) Token: 0x060005D3 RID: 1491 RVA: 0x000051BE File Offset: 0x000041BE
		public string ApprovalNumber
		{
			get
			{
				return this._approvalnumber;
			}
			set
			{
				this._approvalnumber = value;
			}
		}

		// Token: 0x170002D0 RID: 720
		// (get) Token: 0x060005D6 RID: 1494 RVA: 0x000051D8 File Offset: 0x000041D8
		// (set) Token: 0x060005D5 RID: 1493 RVA: 0x000051CF File Offset: 0x000041CF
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

		// Token: 0x170002D1 RID: 721
		// (get) Token: 0x060005D8 RID: 1496 RVA: 0x000051E9 File Offset: 0x000041E9
		// (set) Token: 0x060005D7 RID: 1495 RVA: 0x000051E0 File Offset: 0x000041E0
		public string ToPlace
		{
			get
			{
				return this._toplace;
			}
			set
			{
				this._toplace = value;
			}
		}

		// Token: 0x170002D2 RID: 722
		// (get) Token: 0x060005D9 RID: 1497 RVA: 0x000051F1 File Offset: 0x000041F1
		// (set) Token: 0x060005DA RID: 1498 RVA: 0x000051F9 File Offset: 0x000041F9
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

		// Token: 0x040002CC RID: 716
		private Guid _id;

		// Token: 0x040002CD RID: 717
		private Guid _userid;

		// Token: 0x040002CE RID: 718
		private string _abnormaltype;

		// Token: 0x040002CF RID: 719
		private string _abnormalreason;

		// Token: 0x040002D0 RID: 720
		private int? _fromschool;

		// Token: 0x040002D1 RID: 721
		private int? _toschool;

		// Token: 0x040002D2 RID: 722
		private DateTime? _createdate;

		// Token: 0x040002D3 RID: 723
		private Guid _createuserid;

		// Token: 0x040002D4 RID: 724
		private bool _ispassed;

		// Token: 0x040002D5 RID: 725
		private string _unpassreason;

		// Token: 0x040002D6 RID: 726
		private DateTime? _passdate;

		// Token: 0x040002D7 RID: 727
		private Guid _passbyuserid;

		// Token: 0x040002D8 RID: 728
		private Guid _fromtermid;

		// Token: 0x040002D9 RID: 729
		private Guid _fromgradeid;

		// Token: 0x040002DA RID: 730
		private Guid _fromclassid;

		// Token: 0x040002DB RID: 731
		private Guid _totermid;

		// Token: 0x040002DC RID: 732
		private Guid _togradeid;

		// Token: 0x040002DD RID: 733
		private Guid _toclassid;

		// Token: 0x040002DE RID: 734
		private DateTime? _abnormalstarttime;

		// Token: 0x040002DF RID: 735
		private DateTime? _abnormalendtime;

		// Token: 0x040002E0 RID: 736
		private string _approvalnumber;

		// Token: 0x040002E1 RID: 737
		private string _remark;

		// Token: 0x040002E2 RID: 738
		private string _toplace;

		// Token: 0x040002E3 RID: 739
		private string _schoolYear;
	}
}
