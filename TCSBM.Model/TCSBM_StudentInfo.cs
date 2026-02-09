using System;

namespace TCSBM.Model
{
	// Token: 0x02000005 RID: 5
	[Serializable]
	public class TCSBM_StudentInfo
	{
		// Token: 0x1700001C RID: 28
		// (get) Token: 0x0600003B RID: 59 RVA: 0x0000244C File Offset: 0x0000064C
		// (set) Token: 0x0600003C RID: 60 RVA: 0x00002464 File Offset: 0x00000664
		public string ClassName
		{
			get
			{
				return this._classname;
			}
			set
			{
				this._classname = value;
			}
		}

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x0600003E RID: 62 RVA: 0x00002478 File Offset: 0x00000678
		// (set) Token: 0x0600003D RID: 61 RVA: 0x0000246E File Offset: 0x0000066E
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

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x06000040 RID: 64 RVA: 0x0000249C File Offset: 0x0000069C
		// (set) Token: 0x0600003F RID: 63 RVA: 0x00002490 File Offset: 0x00000690
		public Guid RecordId
		{
			get
			{
				return this._recordid;
			}
			set
			{
				this._recordid = value;
			}
		}

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x06000042 RID: 66 RVA: 0x000024C0 File Offset: 0x000006C0
		// (set) Token: 0x06000041 RID: 65 RVA: 0x000024B4 File Offset: 0x000006B4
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

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x06000044 RID: 68 RVA: 0x000024E4 File Offset: 0x000006E4
		// (set) Token: 0x06000043 RID: 67 RVA: 0x000024D8 File Offset: 0x000006D8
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

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x06000046 RID: 70 RVA: 0x00002508 File Offset: 0x00000708
		// (set) Token: 0x06000045 RID: 69 RVA: 0x000024FC File Offset: 0x000006FC
		public string StudentName
		{
			get
			{
				return this._studentname;
			}
			set
			{
				this._studentname = value;
			}
		}

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x06000048 RID: 72 RVA: 0x0000252C File Offset: 0x0000072C
		// (set) Token: 0x06000047 RID: 71 RVA: 0x00002520 File Offset: 0x00000720
		public string Sex
		{
			get
			{
				return this._sex;
			}
			set
			{
				this._sex = value;
			}
		}

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x0600004A RID: 74 RVA: 0x00002550 File Offset: 0x00000750
		// (set) Token: 0x06000049 RID: 73 RVA: 0x00002544 File Offset: 0x00000744
		public DateTime? BirthDay
		{
			get
			{
				return this._birthday;
			}
			set
			{
				this._birthday = value;
			}
		}

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x0600004C RID: 76 RVA: 0x00002574 File Offset: 0x00000774
		// (set) Token: 0x0600004B RID: 75 RVA: 0x00002568 File Offset: 0x00000768
		public string Photo
		{
			get
			{
				return this._photo;
			}
			set
			{
				this._photo = value;
			}
		}

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x0600004E RID: 78 RVA: 0x00002598 File Offset: 0x00000798
		// (set) Token: 0x0600004D RID: 77 RVA: 0x0000258C File Offset: 0x0000078C
		public string GraduateSchool
		{
			get
			{
				return this._graduateschool;
			}
			set
			{
				this._graduateschool = value;
			}
		}

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x06000050 RID: 80 RVA: 0x000025BC File Offset: 0x000007BC
		// (set) Token: 0x0600004F RID: 79 RVA: 0x000025B0 File Offset: 0x000007B0
		public string EnrolNo
		{
			get
			{
				return this._enrolno;
			}
			set
			{
				this._enrolno = value;
			}
		}

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x06000052 RID: 82 RVA: 0x000025E0 File Offset: 0x000007E0
		// (set) Token: 0x06000051 RID: 81 RVA: 0x000025D4 File Offset: 0x000007D4
		public string IdCardNo
		{
			get
			{
				return this._idcardno;
			}
			set
			{
				this._idcardno = value;
			}
		}

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x06000054 RID: 84 RVA: 0x00002604 File Offset: 0x00000804
		// (set) Token: 0x06000053 RID: 83 RVA: 0x000025F8 File Offset: 0x000007F8
		public string EnrolItem
		{
			get
			{
				return this._enrolitem;
			}
			set
			{
				this._enrolitem = value;
			}
		}

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x06000056 RID: 86 RVA: 0x00002628 File Offset: 0x00000828
		// (set) Token: 0x06000055 RID: 85 RVA: 0x0000261C File Offset: 0x0000081C
		public string HomeAddress
		{
			get
			{
				return this._homeaddress;
			}
			set
			{
				this._homeaddress = value;
			}
		}

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x06000058 RID: 88 RVA: 0x0000264C File Offset: 0x0000084C
		// (set) Token: 0x06000057 RID: 87 RVA: 0x00002640 File Offset: 0x00000840
		public string TelPhone
		{
			get
			{
				return this._telphone;
			}
			set
			{
				this._telphone = value;
			}
		}

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x0600005A RID: 90 RVA: 0x00002670 File Offset: 0x00000870
		// (set) Token: 0x06000059 RID: 89 RVA: 0x00002664 File Offset: 0x00000864
		public string PermitNo
		{
			get
			{
				return this._permitno;
			}
			set
			{
				this._permitno = value;
			}
		}

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x0600005C RID: 92 RVA: 0x00002694 File Offset: 0x00000894
		// (set) Token: 0x0600005B RID: 91 RVA: 0x00002688 File Offset: 0x00000888
		public bool IsChecked
		{
			get
			{
				return this._ischecked;
			}
			set
			{
				this._ischecked = value;
			}
		}

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x0600005E RID: 94 RVA: 0x000026B8 File Offset: 0x000008B8
		// (set) Token: 0x0600005D RID: 93 RVA: 0x000026AC File Offset: 0x000008AC
		public DateTime? CheckTime
		{
			get
			{
				return this._checktime;
			}
			set
			{
				this._checktime = value;
			}
		}

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x06000060 RID: 96 RVA: 0x000026DC File Offset: 0x000008DC
		// (set) Token: 0x0600005F RID: 95 RVA: 0x000026D0 File Offset: 0x000008D0
		public Guid CheckUserId
		{
			get
			{
				return this._checkuserid;
			}
			set
			{
				this._checkuserid = value;
			}
		}

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x06000062 RID: 98 RVA: 0x00002700 File Offset: 0x00000900
		// (set) Token: 0x06000061 RID: 97 RVA: 0x000026F4 File Offset: 0x000008F4
		public bool CheckResult
		{
			get
			{
				return this._checkresult;
			}
			set
			{
				this._checkresult = value;
			}
		}

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x06000064 RID: 100 RVA: 0x00002724 File Offset: 0x00000924
		// (set) Token: 0x06000063 RID: 99 RVA: 0x00002718 File Offset: 0x00000918
		public bool IsMatriculate
		{
			get
			{
				return this._ismatriculate;
			}
			set
			{
				this._ismatriculate = value;
			}
		}

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x06000066 RID: 102 RVA: 0x00002748 File Offset: 0x00000948
		// (set) Token: 0x06000065 RID: 101 RVA: 0x0000273C File Offset: 0x0000093C
		public Guid MatriculateUserId
		{
			get
			{
				return this._matriculateuserid;
			}
			set
			{
				this._matriculateuserid = value;
			}
		}

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x06000068 RID: 104 RVA: 0x0000276C File Offset: 0x0000096C
		// (set) Token: 0x06000067 RID: 103 RVA: 0x00002760 File Offset: 0x00000960
		public DateTime? MatriculateTime
		{
			get
			{
				return this._matriculatetime;
			}
			set
			{
				this._matriculatetime = value;
			}
		}

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x0600006A RID: 106 RVA: 0x00002790 File Offset: 0x00000990
		// (set) Token: 0x06000069 RID: 105 RVA: 0x00002784 File Offset: 0x00000984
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

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x0600006C RID: 108 RVA: 0x000027B4 File Offset: 0x000009B4
		// (set) Token: 0x0600006B RID: 107 RVA: 0x000027A8 File Offset: 0x000009A8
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

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x0600006E RID: 110 RVA: 0x000027D8 File Offset: 0x000009D8
		// (set) Token: 0x0600006D RID: 109 RVA: 0x000027CC File Offset: 0x000009CC
		public bool IsExistInSystem
		{
			get
			{
				return this._isexistinsystem;
			}
			set
			{
				this._isexistinsystem = value;
			}
		}

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x06000070 RID: 112 RVA: 0x000027FC File Offset: 0x000009FC
		// (set) Token: 0x0600006F RID: 111 RVA: 0x000027F0 File Offset: 0x000009F0
		public bool IsNeedSms
		{
			get
			{
				return this._isneedsms;
			}
			set
			{
				this._isneedsms = value;
			}
		}

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x06000072 RID: 114 RVA: 0x00002820 File Offset: 0x00000A20
		// (set) Token: 0x06000071 RID: 113 RVA: 0x00002814 File Offset: 0x00000A14
		public bool IsSendCheckResult
		{
			get
			{
				return this._issendcheckresult;
			}
			set
			{
				this._issendcheckresult = value;
			}
		}

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x06000074 RID: 116 RVA: 0x00002844 File Offset: 0x00000A44
		// (set) Token: 0x06000073 RID: 115 RVA: 0x00002838 File Offset: 0x00000A38
		public DateTime? SendCheckResultTime
		{
			get
			{
				return this._sendcheckresulttime;
			}
			set
			{
				this._sendcheckresulttime = value;
			}
		}

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x06000076 RID: 118 RVA: 0x00002868 File Offset: 0x00000A68
		// (set) Token: 0x06000075 RID: 117 RVA: 0x0000285C File Offset: 0x00000A5C
		public bool IsSendEnrolResult
		{
			get
			{
				return this._issendenrolresult;
			}
			set
			{
				this._issendenrolresult = value;
			}
		}

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x06000078 RID: 120 RVA: 0x0000288C File Offset: 0x00000A8C
		// (set) Token: 0x06000077 RID: 119 RVA: 0x00002880 File Offset: 0x00000A80
		public DateTime? SendEnrolResultTime
		{
			get
			{
				return this._sendenrolresulttime;
			}
			set
			{
				this._sendenrolresulttime = value;
			}
		}

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x0600007A RID: 122 RVA: 0x000028B0 File Offset: 0x00000AB0
		// (set) Token: 0x06000079 RID: 121 RVA: 0x000028A4 File Offset: 0x00000AA4
		public decimal? TotalScore
		{
			get
			{
				return this._totalscore;
			}
			set
			{
				this._totalscore = value;
			}
		}

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x0600007C RID: 124 RVA: 0x000028D4 File Offset: 0x00000AD4
		// (set) Token: 0x0600007B RID: 123 RVA: 0x000028C8 File Offset: 0x00000AC8
		public string LoginPassword
		{
			get
			{
				return this._loginpassword;
			}
			set
			{
				this._loginpassword = value;
			}
		}

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x0600007E RID: 126 RVA: 0x000028F8 File Offset: 0x00000AF8
		// (set) Token: 0x0600007D RID: 125 RVA: 0x000028EC File Offset: 0x00000AEC
		public string SchoolNo
		{
			get
			{
				return this._schoolno;
			}
			set
			{
				this._schoolno = value;
			}
		}

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x06000080 RID: 128 RVA: 0x0000291C File Offset: 0x00000B1C
		// (set) Token: 0x0600007F RID: 127 RVA: 0x00002910 File Offset: 0x00000B10
		public string ClassNo
		{
			get
			{
				return this._classno;
			}
			set
			{
				this._classno = value;
			}
		}

		// Token: 0x0400001D RID: 29
		private Guid _id;

		// Token: 0x0400001E RID: 30
		private Guid _recordid;

		// Token: 0x0400001F RID: 31
		private int? _columnid;

		// Token: 0x04000020 RID: 32
		private string _columnpath;

		// Token: 0x04000021 RID: 33
		private string _studentname;

		// Token: 0x04000022 RID: 34
		private string _sex;

		// Token: 0x04000023 RID: 35
		private DateTime? _birthday;

		// Token: 0x04000024 RID: 36
		private string _photo;

		// Token: 0x04000025 RID: 37
		private string _graduateschool;

		// Token: 0x04000026 RID: 38
		private string _enrolno;

		// Token: 0x04000027 RID: 39
		private string _idcardno;

		// Token: 0x04000028 RID: 40
		private string _enrolitem;

		// Token: 0x04000029 RID: 41
		private string _homeaddress;

		// Token: 0x0400002A RID: 42
		private string _telphone;

		// Token: 0x0400002B RID: 43
		private string _permitno;

		// Token: 0x0400002C RID: 44
		private bool _ischecked;

		// Token: 0x0400002D RID: 45
		private DateTime? _checktime;

		// Token: 0x0400002E RID: 46
		private Guid _checkuserid;

		// Token: 0x0400002F RID: 47
		private bool _checkresult;

		// Token: 0x04000030 RID: 48
		private bool _ismatriculate;

		// Token: 0x04000031 RID: 49
		private Guid _matriculateuserid;

		// Token: 0x04000032 RID: 50
		private DateTime? _matriculatetime;

		// Token: 0x04000033 RID: 51
		private Guid _classid;

		// Token: 0x04000034 RID: 52
		private Guid _gradeid;

		// Token: 0x04000035 RID: 53
		private bool _isexistinsystem;

		// Token: 0x04000036 RID: 54
		private bool _isneedsms;

		// Token: 0x04000037 RID: 55
		private bool _issendcheckresult;

		// Token: 0x04000038 RID: 56
		private DateTime? _sendcheckresulttime;

		// Token: 0x04000039 RID: 57
		private bool _issendenrolresult;

		// Token: 0x0400003A RID: 58
		private DateTime? _sendenrolresulttime;

		// Token: 0x0400003B RID: 59
		private decimal? _totalscore;

		// Token: 0x0400003C RID: 60
		private string _loginpassword;

		// Token: 0x0400003D RID: 61
		private string _schoolno;

		// Token: 0x0400003E RID: 62
		private string _classno;

		// Token: 0x0400003F RID: 63
		private string _classname;
	}
}
