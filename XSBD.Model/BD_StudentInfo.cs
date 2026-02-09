using System;

namespace XSBD.Model
{
	// Token: 0x02000007 RID: 7
	[Serializable]
	public class BD_StudentInfo
	{
		// Token: 0x17000024 RID: 36
		// (get) Token: 0x0600004E RID: 78 RVA: 0x00002590 File Offset: 0x00000790
		// (set) Token: 0x0600004D RID: 77 RVA: 0x00002583 File Offset: 0x00000783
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

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x06000050 RID: 80 RVA: 0x000025B4 File Offset: 0x000007B4
		// (set) Token: 0x0600004F RID: 79 RVA: 0x000025A8 File Offset: 0x000007A8
		public Guid RegistrationId
		{
			get
			{
				return this._registrationid;
			}
			set
			{
				this._registrationid = value;
			}
		}

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x06000052 RID: 82 RVA: 0x000025D8 File Offset: 0x000007D8
		// (set) Token: 0x06000051 RID: 81 RVA: 0x000025CC File Offset: 0x000007CC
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

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x06000054 RID: 84 RVA: 0x000025FC File Offset: 0x000007FC
		// (set) Token: 0x06000053 RID: 83 RVA: 0x000025F0 File Offset: 0x000007F0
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

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x06000056 RID: 86 RVA: 0x00002620 File Offset: 0x00000820
		// (set) Token: 0x06000055 RID: 85 RVA: 0x00002614 File Offset: 0x00000814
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

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x06000058 RID: 88 RVA: 0x00002644 File Offset: 0x00000844
		// (set) Token: 0x06000057 RID: 87 RVA: 0x00002638 File Offset: 0x00000838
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

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x0600005A RID: 90 RVA: 0x00002668 File Offset: 0x00000868
		// (set) Token: 0x06000059 RID: 89 RVA: 0x0000265C File Offset: 0x0000085C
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

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x0600005C RID: 92 RVA: 0x0000268C File Offset: 0x0000088C
		// (set) Token: 0x0600005B RID: 91 RVA: 0x00002680 File Offset: 0x00000880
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

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x0600005E RID: 94 RVA: 0x000026B0 File Offset: 0x000008B0
		// (set) Token: 0x0600005D RID: 93 RVA: 0x000026A4 File Offset: 0x000008A4
		public string PoliticsCode
		{
			get
			{
				return this._politicscode;
			}
			set
			{
				this._politicscode = value;
			}
		}

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x06000060 RID: 96 RVA: 0x000026D4 File Offset: 0x000008D4
		// (set) Token: 0x0600005F RID: 95 RVA: 0x000026C8 File Offset: 0x000008C8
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

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x06000062 RID: 98 RVA: 0x000026F8 File Offset: 0x000008F8
		// (set) Token: 0x06000061 RID: 97 RVA: 0x000026EC File Offset: 0x000008EC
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

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x06000064 RID: 100 RVA: 0x0000271C File Offset: 0x0000091C
		// (set) Token: 0x06000063 RID: 99 RVA: 0x00002710 File Offset: 0x00000910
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

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x06000066 RID: 102 RVA: 0x00002740 File Offset: 0x00000940
		// (set) Token: 0x06000065 RID: 101 RVA: 0x00002734 File Offset: 0x00000934
		public string NationCode
		{
			get
			{
				return this._nationcode;
			}
			set
			{
				this._nationcode = value;
			}
		}

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x06000068 RID: 104 RVA: 0x00002764 File Offset: 0x00000964
		// (set) Token: 0x06000067 RID: 103 RVA: 0x00002758 File Offset: 0x00000958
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

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x0600006A RID: 106 RVA: 0x00002788 File Offset: 0x00000988
		// (set) Token: 0x06000069 RID: 105 RVA: 0x0000277C File Offset: 0x0000097C
		public DateTime? ToSchoolYear
		{
			get
			{
				return this._toschoolyear;
			}
			set
			{
				this._toschoolyear = value;
			}
		}

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x0600006C RID: 108 RVA: 0x000027AC File Offset: 0x000009AC
		// (set) Token: 0x0600006B RID: 107 RVA: 0x000027A0 File Offset: 0x000009A0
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

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x0600006E RID: 110 RVA: 0x000027D0 File Offset: 0x000009D0
		// (set) Token: 0x0600006D RID: 109 RVA: 0x000027C4 File Offset: 0x000009C4
		public string Phone
		{
			get
			{
				return this._phone;
			}
			set
			{
				this._phone = value;
			}
		}

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x06000070 RID: 112 RVA: 0x000027F4 File Offset: 0x000009F4
		// (set) Token: 0x0600006F RID: 111 RVA: 0x000027E8 File Offset: 0x000009E8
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

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x06000072 RID: 114 RVA: 0x00002818 File Offset: 0x00000A18
		// (set) Token: 0x06000071 RID: 113 RVA: 0x0000280C File Offset: 0x00000A0C
		public string HeadTeacher
		{
			get
			{
				return this._headteacher;
			}
			set
			{
				this._headteacher = value;
			}
		}

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x06000074 RID: 116 RVA: 0x0000283C File Offset: 0x00000A3C
		// (set) Token: 0x06000073 RID: 115 RVA: 0x00002830 File Offset: 0x00000A30
		public string RegisterNo
		{
			get
			{
				return this._registerno;
			}
			set
			{
				this._registerno = value;
			}
		}

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x06000076 RID: 118 RVA: 0x00002860 File Offset: 0x00000A60
		// (set) Token: 0x06000075 RID: 117 RVA: 0x00002854 File Offset: 0x00000A54
		public string PersonalDetail
		{
			get
			{
				return this._personaldetail;
			}
			set
			{
				this._personaldetail = value;
			}
		}

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x06000078 RID: 120 RVA: 0x00002884 File Offset: 0x00000A84
		// (set) Token: 0x06000077 RID: 119 RVA: 0x00002878 File Offset: 0x00000A78
		public string Specialty
		{
			get
			{
				return this._specialty;
			}
			set
			{
				this._specialty = value;
			}
		}

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x0600007A RID: 122 RVA: 0x000028A8 File Offset: 0x00000AA8
		// (set) Token: 0x06000079 RID: 121 RVA: 0x0000289C File Offset: 0x00000A9C
		public string StuAssistNo
		{
			get
			{
				return this._stuassistno;
			}
			set
			{
				this._stuassistno = value;
			}
		}

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x0600007C RID: 124 RVA: 0x000028CC File Offset: 0x00000ACC
		// (set) Token: 0x0600007B RID: 123 RVA: 0x000028C0 File Offset: 0x00000AC0
		public string StuInClassNo
		{
			get
			{
				return this._stuinclassno;
			}
			set
			{
				this._stuinclassno = value;
			}
		}

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x0600007E RID: 126 RVA: 0x000028F0 File Offset: 0x00000AF0
		// (set) Token: 0x0600007D RID: 125 RVA: 0x000028E4 File Offset: 0x00000AE4
		public decimal? GradeOneMiddleScore
		{
			get
			{
				return this._gradeonemiddlescore;
			}
			set
			{
				this._gradeonemiddlescore = value;
			}
		}

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x06000080 RID: 128 RVA: 0x00002914 File Offset: 0x00000B14
		// (set) Token: 0x0600007F RID: 127 RVA: 0x00002908 File Offset: 0x00000B08
		public decimal? GradeOneFinalScore
		{
			get
			{
				return this._gradeonefinalscore;
			}
			set
			{
				this._gradeonefinalscore = value;
			}
		}

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x06000082 RID: 130 RVA: 0x00002938 File Offset: 0x00000B38
		// (set) Token: 0x06000081 RID: 129 RVA: 0x0000292C File Offset: 0x00000B2C
		public bool IsRegistered
		{
			get
			{
				return this._isregistered;
			}
			set
			{
				this._isregistered = value;
			}
		}

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x06000084 RID: 132 RVA: 0x0000295C File Offset: 0x00000B5C
		// (set) Token: 0x06000083 RID: 131 RVA: 0x00002950 File Offset: 0x00000B50
		public DateTime? RegisteredTime
		{
			get
			{
				return this._registeredtime;
			}
			set
			{
				this._registeredtime = value;
			}
		}

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x06000086 RID: 134 RVA: 0x00002980 File Offset: 0x00000B80
		// (set) Token: 0x06000085 RID: 133 RVA: 0x00002974 File Offset: 0x00000B74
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

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x06000088 RID: 136 RVA: 0x000029A4 File Offset: 0x00000BA4
		// (set) Token: 0x06000087 RID: 135 RVA: 0x00002998 File Offset: 0x00000B98
		public string Contacts
		{
			get
			{
				return this._contacts;
			}
			set
			{
				this._contacts = value;
			}
		}

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x0600008A RID: 138 RVA: 0x000029C8 File Offset: 0x00000BC8
		// (set) Token: 0x06000089 RID: 137 RVA: 0x000029BC File Offset: 0x00000BBC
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

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x0600008C RID: 140 RVA: 0x000029EC File Offset: 0x00000BEC
		// (set) Token: 0x0600008B RID: 139 RVA: 0x000029E0 File Offset: 0x00000BE0
		public bool IsSendResisterInfo
		{
			get
			{
				return this._issendresisterinfo;
			}
			set
			{
				this._issendresisterinfo = value;
			}
		}

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x0600008E RID: 142 RVA: 0x00002A10 File Offset: 0x00000C10
		// (set) Token: 0x0600008D RID: 141 RVA: 0x00002A04 File Offset: 0x00000C04
		public DateTime? SendRegisterTime
		{
			get
			{
				return this._sendregistertime;
			}
			set
			{
				this._sendregistertime = value;
			}
		}

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x06000090 RID: 144 RVA: 0x00002A34 File Offset: 0x00000C34
		// (set) Token: 0x0600008F RID: 143 RVA: 0x00002A28 File Offset: 0x00000C28
		public bool IsSendSuccessInfo
		{
			get
			{
				return this._issendsuccessinfo;
			}
			set
			{
				this._issendsuccessinfo = value;
			}
		}

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x06000092 RID: 146 RVA: 0x00002A58 File Offset: 0x00000C58
		// (set) Token: 0x06000091 RID: 145 RVA: 0x00002A4C File Offset: 0x00000C4C
		public DateTime? SendSuccessTime
		{
			get
			{
				return this._sendsuccesstime;
			}
			set
			{
				this._sendsuccesstime = value;
			}
		}

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x06000094 RID: 148 RVA: 0x00002A7C File Offset: 0x00000C7C
		// (set) Token: 0x06000093 RID: 147 RVA: 0x00002A70 File Offset: 0x00000C70
		public Guid Creator
		{
			get
			{
				return this._creator;
			}
			set
			{
				this._creator = value;
			}
		}

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x06000096 RID: 150 RVA: 0x00002AA0 File Offset: 0x00000CA0
		// (set) Token: 0x06000095 RID: 149 RVA: 0x00002A94 File Offset: 0x00000C94
		public DateTime? CreateTime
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

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x06000097 RID: 151 RVA: 0x00002AB8 File Offset: 0x00000CB8
		// (set) Token: 0x06000098 RID: 152 RVA: 0x00002AD0 File Offset: 0x00000CD0
		public int CastResult
		{
			get
			{
				return this._castresult;
			}
			set
			{
				this._castresult = value;
			}
		}

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x06000099 RID: 153 RVA: 0x00002ADC File Offset: 0x00000CDC
		// (set) Token: 0x0600009A RID: 154 RVA: 0x00002AF4 File Offset: 0x00000CF4
		public string EnrollWay
		{
			get
			{
				return this._enrollway;
			}
			set
			{
				this._enrollway = value;
			}
		}

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x0600009B RID: 155 RVA: 0x00002B00 File Offset: 0x00000D00
		// (set) Token: 0x0600009C RID: 156 RVA: 0x00002B18 File Offset: 0x00000D18
		public string AdmissionTicket
		{
			get
			{
				return this._admissionticket;
			}
			set
			{
				this._admissionticket = value;
			}
		}

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x0600009D RID: 157 RVA: 0x00002B24 File Offset: 0x00000D24
		// (set) Token: 0x0600009E RID: 158 RVA: 0x00002B3C File Offset: 0x00000D3C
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

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x0600009F RID: 159 RVA: 0x00002B48 File Offset: 0x00000D48
		// (set) Token: 0x060000A0 RID: 160 RVA: 0x00002B60 File Offset: 0x00000D60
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

		// Token: 0x04000024 RID: 36
		private Guid _id;

		// Token: 0x04000025 RID: 37
		private Guid _registrationid;

		// Token: 0x04000026 RID: 38
		private int? _columnid;

		// Token: 0x04000027 RID: 39
		private string _columnpath;

		// Token: 0x04000028 RID: 40
		private string _schoolyear;

		// Token: 0x04000029 RID: 41
		private string _studentname;

		// Token: 0x0400002A RID: 42
		private string _sex;

		// Token: 0x0400002B RID: 43
		private DateTime? _birthday;

		// Token: 0x0400002C RID: 44
		private string _politicscode;

		// Token: 0x0400002D RID: 45
		private string _idcardno;

		// Token: 0x0400002E RID: 46
		private Guid _classid;

		// Token: 0x0400002F RID: 47
		private Guid _gradeid;

		// Token: 0x04000030 RID: 48
		private string _nationcode;

		// Token: 0x04000031 RID: 49
		private string _studentcode;

		// Token: 0x04000032 RID: 50
		private DateTime? _toschoolyear;

		// Token: 0x04000033 RID: 51
		private string _homeaddress;

		// Token: 0x04000034 RID: 52
		private string _phone;

		// Token: 0x04000035 RID: 53
		private string _graduateschool;

		// Token: 0x04000036 RID: 54
		private string _headteacher;

		// Token: 0x04000037 RID: 55
		private string _registerno;

		// Token: 0x04000038 RID: 56
		private string _personaldetail;

		// Token: 0x04000039 RID: 57
		private string _specialty;

		// Token: 0x0400003A RID: 58
		private string _stuassistno;

		// Token: 0x0400003B RID: 59
		private string _stuinclassno;

		// Token: 0x0400003C RID: 60
		private decimal? _gradeonemiddlescore;

		// Token: 0x0400003D RID: 61
		private decimal? _gradeonefinalscore;

		// Token: 0x0400003E RID: 62
		private bool _isregistered;

		// Token: 0x0400003F RID: 63
		private DateTime? _registeredtime;

		// Token: 0x04000040 RID: 64
		private string _telphone;

		// Token: 0x04000041 RID: 65
		private string _contacts;

		// Token: 0x04000042 RID: 66
		private bool _isexistinsystem;

		// Token: 0x04000043 RID: 67
		private bool _issendresisterinfo;

		// Token: 0x04000044 RID: 68
		private DateTime? _sendregistertime;

		// Token: 0x04000045 RID: 69
		private bool _issendsuccessinfo;

		// Token: 0x04000046 RID: 70
		private DateTime? _sendsuccesstime;

		// Token: 0x04000047 RID: 71
		private Guid _creator;

		// Token: 0x04000048 RID: 72
		private DateTime? _createtime;

		// Token: 0x04000049 RID: 73
		private int _castresult;

		// Token: 0x0400004A RID: 74
		private string _enrollway;

		// Token: 0x0400004B RID: 75
		private string _admissionticket;

		// Token: 0x0400004C RID: 76
		public string Photo;

		// Token: 0x0400004D RID: 77
		private string _schoolno;

		// Token: 0x0400004E RID: 78
		private string _classno;

		// Token: 0x0400004F RID: 79
		public string SummerSize;

		// Token: 0x04000050 RID: 80
		public int? SummerNum;

		// Token: 0x04000051 RID: 81
		public string AutumnSize;

		// Token: 0x04000052 RID: 82
		public int? AutumnNum;

		// Token: 0x04000053 RID: 83
		public bool IsStay;
	}
}
