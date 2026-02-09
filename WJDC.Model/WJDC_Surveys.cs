using System;

namespace WJDC.Model
{
	// Token: 0x02000008 RID: 8
	[Serializable]
	public class WJDC_Surveys
	{
		// Token: 0x17000036 RID: 54
		// (get) Token: 0x06000073 RID: 115 RVA: 0x00002820 File Offset: 0x00000A20
		// (set) Token: 0x06000072 RID: 114 RVA: 0x00002813 File Offset: 0x00000A13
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

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x06000075 RID: 117 RVA: 0x00002844 File Offset: 0x00000A44
		// (set) Token: 0x06000074 RID: 116 RVA: 0x00002838 File Offset: 0x00000A38
		public string Title
		{
			get
			{
				return this._title;
			}
			set
			{
				this._title = value;
			}
		}

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x06000077 RID: 119 RVA: 0x00002868 File Offset: 0x00000A68
		// (set) Token: 0x06000076 RID: 118 RVA: 0x0000285C File Offset: 0x00000A5C
		public string Memo
		{
			get
			{
				return this._memo;
			}
			set
			{
				this._memo = value;
			}
		}

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x06000079 RID: 121 RVA: 0x0000288C File Offset: 0x00000A8C
		// (set) Token: 0x06000078 RID: 120 RVA: 0x00002880 File Offset: 0x00000A80
		public int? ViewType
		{
			get
			{
				return this._viewtype;
			}
			set
			{
				this._viewtype = value;
			}
		}

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x0600007B RID: 123 RVA: 0x000028B0 File Offset: 0x00000AB0
		// (set) Token: 0x0600007A RID: 122 RVA: 0x000028A4 File Offset: 0x00000AA4
		public string RoelObjects
		{
			get
			{
				return this._roelobjects;
			}
			set
			{
				this._roelobjects = value;
			}
		}

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x0600007D RID: 125 RVA: 0x000028D4 File Offset: 0x00000AD4
		// (set) Token: 0x0600007C RID: 124 RVA: 0x000028C8 File Offset: 0x00000AC8
		public DateTime StartDate
		{
			get
			{
				return this._startdate;
			}
			set
			{
				this._startdate = value;
			}
		}

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x0600007F RID: 127 RVA: 0x000028F8 File Offset: 0x00000AF8
		// (set) Token: 0x0600007E RID: 126 RVA: 0x000028EC File Offset: 0x00000AEC
		public DateTime EndDate
		{
			get
			{
				return this._enddate;
			}
			set
			{
				this._enddate = value;
			}
		}

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x06000081 RID: 129 RVA: 0x0000291C File Offset: 0x00000B1C
		// (set) Token: 0x06000080 RID: 128 RVA: 0x00002910 File Offset: 0x00000B10
		public bool IsAnonymity
		{
			get
			{
				return this._isanonymity;
			}
			set
			{
				this._isanonymity = value;
			}
		}

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x06000083 RID: 131 RVA: 0x00002940 File Offset: 0x00000B40
		// (set) Token: 0x06000082 RID: 130 RVA: 0x00002934 File Offset: 0x00000B34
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

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x06000085 RID: 133 RVA: 0x00002964 File Offset: 0x00000B64
		// (set) Token: 0x06000084 RID: 132 RVA: 0x00002958 File Offset: 0x00000B58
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

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x06000087 RID: 135 RVA: 0x00002988 File Offset: 0x00000B88
		// (set) Token: 0x06000086 RID: 134 RVA: 0x0000297C File Offset: 0x00000B7C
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

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x06000089 RID: 137 RVA: 0x000029AC File Offset: 0x00000BAC
		// (set) Token: 0x06000088 RID: 136 RVA: 0x000029A0 File Offset: 0x00000BA0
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

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x0600008B RID: 139 RVA: 0x000029D0 File Offset: 0x00000BD0
		// (set) Token: 0x0600008A RID: 138 RVA: 0x000029C4 File Offset: 0x00000BC4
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

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x0600008D RID: 141 RVA: 0x000029F4 File Offset: 0x00000BF4
		// (set) Token: 0x0600008C RID: 140 RVA: 0x000029E8 File Offset: 0x00000BE8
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

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x0600008E RID: 142 RVA: 0x00002A0C File Offset: 0x00000C0C
		// (set) Token: 0x0600008F RID: 143 RVA: 0x00002A24 File Offset: 0x00000C24
		public string Status
		{
			get
			{
				return this._status;
			}
			set
			{
				this._status = value;
			}
		}

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x06000090 RID: 144 RVA: 0x00002A30 File Offset: 0x00000C30
		// (set) Token: 0x06000091 RID: 145 RVA: 0x00002A48 File Offset: 0x00000C48
		public int AnswerNum
		{
			get
			{
				return this._answerNum;
			}
			set
			{
				this._answerNum = value;
			}
		}

		// Token: 0x04000036 RID: 54
		private Guid _id;

		// Token: 0x04000037 RID: 55
		private string _title;

		// Token: 0x04000038 RID: 56
		private string _memo;

		// Token: 0x04000039 RID: 57
		private int? _viewtype;

		// Token: 0x0400003A RID: 58
		private string _roelobjects;

		// Token: 0x0400003B RID: 59
		private DateTime _startdate;

		// Token: 0x0400003C RID: 60
		private DateTime _enddate;

		// Token: 0x0400003D RID: 61
		private bool _isanonymity;

		// Token: 0x0400003E RID: 62
		private DateTime? _createdate;

		// Token: 0x0400003F RID: 63
		private Guid _createuserid;

		// Token: 0x04000040 RID: 64
		private int? _columnid;

		// Token: 0x04000041 RID: 65
		private string _columnpath;

		// Token: 0x04000042 RID: 66
		private Guid _termid;

		// Token: 0x04000043 RID: 67
		private string _schoolyear;

		// Token: 0x04000044 RID: 68
		private string _status;

		// Token: 0x04000045 RID: 69
		private int _answerNum;
	}
}
