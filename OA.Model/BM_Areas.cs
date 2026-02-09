using System;

namespace OA.Model
{
	// Token: 0x02000010 RID: 16
	[Serializable]
	public class BM_Areas
	{
		// Token: 0x1700006E RID: 110
		// (get) Token: 0x060000EA RID: 234 RVA: 0x0000283C File Offset: 0x00000A3C
		// (set) Token: 0x060000EB RID: 235 RVA: 0x00002844 File Offset: 0x00000A44
		public bool IsMB { get; set; }

		// Token: 0x1700006F RID: 111
		// (get) Token: 0x060000EC RID: 236 RVA: 0x0000284D File Offset: 0x00000A4D
		// (set) Token: 0x060000ED RID: 237 RVA: 0x00002855 File Offset: 0x00000A55
		public int ColumnOrderId { get; set; }

		// Token: 0x17000070 RID: 112
		// (get) Token: 0x060000EE RID: 238 RVA: 0x0000285E File Offset: 0x00000A5E
		// (set) Token: 0x060000EF RID: 239 RVA: 0x00002866 File Offset: 0x00000A66
		public Guid UserId { get; set; }

		// Token: 0x17000071 RID: 113
		// (get) Token: 0x060000F1 RID: 241 RVA: 0x00002878 File Offset: 0x00000A78
		// (set) Token: 0x060000F0 RID: 240 RVA: 0x0000286F File Offset: 0x00000A6F
		public int ColumnID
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

		// Token: 0x17000072 RID: 114
		// (get) Token: 0x060000F3 RID: 243 RVA: 0x00002889 File Offset: 0x00000A89
		// (set) Token: 0x060000F2 RID: 242 RVA: 0x00002880 File Offset: 0x00000A80
		public string AreaId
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

		// Token: 0x17000073 RID: 115
		// (get) Token: 0x060000F5 RID: 245 RVA: 0x0000289A File Offset: 0x00000A9A
		// (set) Token: 0x060000F4 RID: 244 RVA: 0x00002891 File Offset: 0x00000A91
		public string AreaName
		{
			get
			{
				return this._areaname;
			}
			set
			{
				this._areaname = value;
			}
		}

		// Token: 0x17000074 RID: 116
		// (get) Token: 0x060000F7 RID: 247 RVA: 0x000028AB File Offset: 0x00000AAB
		// (set) Token: 0x060000F6 RID: 246 RVA: 0x000028A2 File Offset: 0x00000AA2
		public string UserName
		{
			get
			{
				return this._username;
			}
			set
			{
				this._username = value;
			}
		}

		// Token: 0x17000075 RID: 117
		// (get) Token: 0x060000F9 RID: 249 RVA: 0x000028BC File Offset: 0x00000ABC
		// (set) Token: 0x060000F8 RID: 248 RVA: 0x000028B3 File Offset: 0x00000AB3
		public int? ParentID
		{
			get
			{
				return this._parentid;
			}
			set
			{
				this._parentid = value;
			}
		}

		// Token: 0x17000076 RID: 118
		// (get) Token: 0x060000FB RID: 251 RVA: 0x000028CD File Offset: 0x00000ACD
		// (set) Token: 0x060000FA RID: 250 RVA: 0x000028C4 File Offset: 0x00000AC4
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

		// Token: 0x17000077 RID: 119
		// (get) Token: 0x060000FD RID: 253 RVA: 0x000028DE File Offset: 0x00000ADE
		// (set) Token: 0x060000FC RID: 252 RVA: 0x000028D5 File Offset: 0x00000AD5
		public int? ColumnDepth
		{
			get
			{
				return this._columndepth;
			}
			set
			{
				this._columndepth = value;
			}
		}

		// Token: 0x17000078 RID: 120
		// (get) Token: 0x060000FF RID: 255 RVA: 0x000028EF File Offset: 0x00000AEF
		// (set) Token: 0x060000FE RID: 254 RVA: 0x000028E6 File Offset: 0x00000AE6
		public int? ColumnOrder
		{
			get
			{
				return this._columnorder;
			}
			set
			{
				this._columnorder = value;
			}
		}

		// Token: 0x17000079 RID: 121
		// (get) Token: 0x06000101 RID: 257 RVA: 0x00002900 File Offset: 0x00000B00
		// (set) Token: 0x06000100 RID: 256 RVA: 0x000028F7 File Offset: 0x00000AF7
		public int? ChildNum
		{
			get
			{
				return this._childnum;
			}
			set
			{
				this._childnum = value;
			}
		}

		// Token: 0x1700007A RID: 122
		// (get) Token: 0x06000103 RID: 259 RVA: 0x00002911 File Offset: 0x00000B11
		// (set) Token: 0x06000102 RID: 258 RVA: 0x00002908 File Offset: 0x00000B08
		public string AreaComment
		{
			get
			{
				return this._areacomment;
			}
			set
			{
				this._areacomment = value;
			}
		}

		// Token: 0x1700007B RID: 123
		// (get) Token: 0x06000105 RID: 261 RVA: 0x00002922 File Offset: 0x00000B22
		// (set) Token: 0x06000104 RID: 260 RVA: 0x00002919 File Offset: 0x00000B19
		public string AreaPwd
		{
			get
			{
				return this._areapwd;
			}
			set
			{
				this._areapwd = value;
			}
		}

		// Token: 0x1700007C RID: 124
		// (get) Token: 0x06000107 RID: 263 RVA: 0x00002933 File Offset: 0x00000B33
		// (set) Token: 0x06000106 RID: 262 RVA: 0x0000292A File Offset: 0x00000B2A
		public bool IsSchool
		{
			get
			{
				return this._isschool;
			}
			set
			{
				this._isschool = value;
			}
		}

		// Token: 0x1700007D RID: 125
		// (get) Token: 0x06000109 RID: 265 RVA: 0x00002944 File Offset: 0x00000B44
		// (set) Token: 0x06000108 RID: 264 RVA: 0x0000293B File Offset: 0x00000B3B
		public string HigherDepartments
		{
			get
			{
				return this._higherdepartments;
			}
			set
			{
				this._higherdepartments = value;
			}
		}

		// Token: 0x1700007E RID: 126
		// (get) Token: 0x0600010B RID: 267 RVA: 0x00002955 File Offset: 0x00000B55
		// (set) Token: 0x0600010A RID: 266 RVA: 0x0000294C File Offset: 0x00000B4C
		public bool IsDirectlyUnder
		{
			get
			{
				return this._isdirectlyunder;
			}
			set
			{
				this._isdirectlyunder = value;
			}
		}

		// Token: 0x1700007F RID: 127
		// (get) Token: 0x0600010D RID: 269 RVA: 0x00002966 File Offset: 0x00000B66
		// (set) Token: 0x0600010C RID: 268 RVA: 0x0000295D File Offset: 0x00000B5D
		public string SchoolProperties
		{
			get
			{
				return this._schoolproperties;
			}
			set
			{
				this._schoolproperties = value;
			}
		}

		// Token: 0x17000080 RID: 128
		// (get) Token: 0x0600010F RID: 271 RVA: 0x00002977 File Offset: 0x00000B77
		// (set) Token: 0x0600010E RID: 270 RVA: 0x0000296E File Offset: 0x00000B6E
		public string SchoolPeriod
		{
			get
			{
				return this._schoolperiod;
			}
			set
			{
				this._schoolperiod = value;
			}
		}

		// Token: 0x17000081 RID: 129
		// (get) Token: 0x06000111 RID: 273 RVA: 0x00002988 File Offset: 0x00000B88
		// (set) Token: 0x06000110 RID: 272 RVA: 0x0000297F File Offset: 0x00000B7F
		public string Location
		{
			get
			{
				return this._location;
			}
			set
			{
				this._location = value;
			}
		}

		// Token: 0x17000082 RID: 130
		// (get) Token: 0x06000113 RID: 275 RVA: 0x00002999 File Offset: 0x00000B99
		// (set) Token: 0x06000112 RID: 274 RVA: 0x00002990 File Offset: 0x00000B90
		public string Address
		{
			get
			{
				return this._address;
			}
			set
			{
				this._address = value;
			}
		}

		// Token: 0x17000083 RID: 131
		// (get) Token: 0x06000115 RID: 277 RVA: 0x000029AA File Offset: 0x00000BAA
		// (set) Token: 0x06000114 RID: 276 RVA: 0x000029A1 File Offset: 0x00000BA1
		public string Postcode
		{
			get
			{
				return this._postcode;
			}
			set
			{
				this._postcode = value;
			}
		}

		// Token: 0x17000084 RID: 132
		// (get) Token: 0x06000117 RID: 279 RVA: 0x000029BB File Offset: 0x00000BBB
		// (set) Token: 0x06000116 RID: 278 RVA: 0x000029B2 File Offset: 0x00000BB2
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

		// Token: 0x17000085 RID: 133
		// (get) Token: 0x06000118 RID: 280 RVA: 0x000029C3 File Offset: 0x00000BC3
		// (set) Token: 0x06000119 RID: 281 RVA: 0x000029CB File Offset: 0x00000BCB
		public string AreaCode
		{
			get
			{
				return this._areaCode;
			}
			set
			{
				this._areaCode = value;
			}
		}

		// Token: 0x17000086 RID: 134
		// (get) Token: 0x0600011B RID: 283 RVA: 0x000029DD File Offset: 0x00000BDD
		// (set) Token: 0x0600011A RID: 282 RVA: 0x000029D4 File Offset: 0x00000BD4
		public int PropeCode
		{
			get
			{
				return this._propecode;
			}
			set
			{
				this._propecode = value;
			}
		}

		// Token: 0x17000087 RID: 135
		// (get) Token: 0x0600011D RID: 285 RVA: 0x000029EE File Offset: 0x00000BEE
		// (set) Token: 0x0600011C RID: 284 RVA: 0x000029E5 File Offset: 0x00000BE5
		public bool IsDelete
		{
			get
			{
				return this._isdelete;
			}
			set
			{
				this._isdelete = value;
			}
		}

		// Token: 0x17000088 RID: 136
		// (get) Token: 0x0600011F RID: 287 RVA: 0x000029FF File Offset: 0x00000BFF
		// (set) Token: 0x0600011E RID: 286 RVA: 0x000029F6 File Offset: 0x00000BF6
		public int? IsSub
		{
			get
			{
				return this._issub;
			}
			set
			{
				this._issub = value;
			}
		}

		// Token: 0x17000089 RID: 137
		// (get) Token: 0x06000121 RID: 289 RVA: 0x00002A10 File Offset: 0x00000C10
		// (set) Token: 0x06000120 RID: 288 RVA: 0x00002A07 File Offset: 0x00000C07
		public int? DeptId
		{
			get
			{
				return this._deptid;
			}
			set
			{
				this._deptid = value;
			}
		}

		// Token: 0x1700008A RID: 138
		// (get) Token: 0x06000123 RID: 291 RVA: 0x00002A21 File Offset: 0x00000C21
		// (set) Token: 0x06000122 RID: 290 RVA: 0x00002A18 File Offset: 0x00000C18
		public string DeptPath
		{
			get
			{
				return this._deptpath;
			}
			set
			{
				this._deptpath = value;
			}
		}

		// Token: 0x0400006E RID: 110
		private int _columnid;

		// Token: 0x0400006F RID: 111
		private string _areaid;

		// Token: 0x04000070 RID: 112
		private string _areaname;

		// Token: 0x04000071 RID: 113
		private string _username;

		// Token: 0x04000072 RID: 114
		private int? _parentid;

		// Token: 0x04000073 RID: 115
		private string _columnpath;

		// Token: 0x04000074 RID: 116
		private int? _columndepth;

		// Token: 0x04000075 RID: 117
		private int? _columnorder;

		// Token: 0x04000076 RID: 118
		private int? _childnum;

		// Token: 0x04000077 RID: 119
		private string _areacomment;

		// Token: 0x04000078 RID: 120
		private string _areapwd;

		// Token: 0x04000079 RID: 121
		private bool _isschool;

		// Token: 0x0400007A RID: 122
		private string _higherdepartments;

		// Token: 0x0400007B RID: 123
		private bool _isdirectlyunder;

		// Token: 0x0400007C RID: 124
		private string _schoolproperties;

		// Token: 0x0400007D RID: 125
		private string _schoolperiod;

		// Token: 0x0400007E RID: 126
		private string _location;

		// Token: 0x0400007F RID: 127
		private string _address;

		// Token: 0x04000080 RID: 128
		private string _postcode;

		// Token: 0x04000081 RID: 129
		private string _phone;

		// Token: 0x04000082 RID: 130
		private string _areaCode;

		// Token: 0x04000083 RID: 131
		private int _propecode;

		// Token: 0x04000084 RID: 132
		private bool _isdelete;

		// Token: 0x04000085 RID: 133
		private int? _issub;

		// Token: 0x04000086 RID: 134
		private int? _deptid;

		// Token: 0x04000087 RID: 135
		private string _deptpath;
	}
}
