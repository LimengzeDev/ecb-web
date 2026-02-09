using System;

namespace WXZB.Model
{
	// Token: 0x02000007 RID: 7
	[Serializable]
	public class ZB_Companiess
	{
		// Token: 0x17000023 RID: 35
		// (get) Token: 0x0600004C RID: 76 RVA: 0x00002550 File Offset: 0x00000750
		// (set) Token: 0x0600004B RID: 75 RVA: 0x00002543 File Offset: 0x00000743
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

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x0600004E RID: 78 RVA: 0x00002574 File Offset: 0x00000774
		// (set) Token: 0x0600004D RID: 77 RVA: 0x00002568 File Offset: 0x00000768
		public int ColumnId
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

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x06000050 RID: 80 RVA: 0x00002598 File Offset: 0x00000798
		// (set) Token: 0x0600004F RID: 79 RVA: 0x0000258C File Offset: 0x0000078C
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

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x06000052 RID: 82 RVA: 0x000025BC File Offset: 0x000007BC
		// (set) Token: 0x06000051 RID: 81 RVA: 0x000025B0 File Offset: 0x000007B0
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

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x06000054 RID: 84 RVA: 0x000025E0 File Offset: 0x000007E0
		// (set) Token: 0x06000053 RID: 83 RVA: 0x000025D4 File Offset: 0x000007D4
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

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x06000056 RID: 86 RVA: 0x00002604 File Offset: 0x00000804
		// (set) Token: 0x06000055 RID: 85 RVA: 0x000025F8 File Offset: 0x000007F8
		public string Name
		{
			get
			{
				return this._name;
			}
			set
			{
				this._name = value;
			}
		}

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x06000058 RID: 88 RVA: 0x00002628 File Offset: 0x00000828
		// (set) Token: 0x06000057 RID: 87 RVA: 0x0000261C File Offset: 0x0000081C
		public string CorporateRepresentative
		{
			get
			{
				return this._corporaterepresentative;
			}
			set
			{
				this._corporaterepresentative = value;
			}
		}

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x0600005A RID: 90 RVA: 0x0000264C File Offset: 0x0000084C
		// (set) Token: 0x06000059 RID: 89 RVA: 0x00002640 File Offset: 0x00000840
		public string OrgCode
		{
			get
			{
				return this._orgcode;
			}
			set
			{
				this._orgcode = value;
			}
		}

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x0600005C RID: 92 RVA: 0x00002670 File Offset: 0x00000870
		// (set) Token: 0x0600005B RID: 91 RVA: 0x00002664 File Offset: 0x00000864
		public string OrgCodeImg
		{
			get
			{
				return this._orgcodeimg;
			}
			set
			{
				this._orgcodeimg = value;
			}
		}

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x0600005E RID: 94 RVA: 0x00002694 File Offset: 0x00000894
		// (set) Token: 0x0600005D RID: 93 RVA: 0x00002688 File Offset: 0x00000888
		public string BusinessLicenceImg
		{
			get
			{
				return this._businesslicenceimg;
			}
			set
			{
				this._businesslicenceimg = value;
			}
		}

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x06000060 RID: 96 RVA: 0x000026B8 File Offset: 0x000008B8
		// (set) Token: 0x0600005F RID: 95 RVA: 0x000026AC File Offset: 0x000008AC
		public string ContactPhone
		{
			get
			{
				return this._contactphone;
			}
			set
			{
				this._contactphone = value;
			}
		}

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x06000062 RID: 98 RVA: 0x000026DC File Offset: 0x000008DC
		// (set) Token: 0x06000061 RID: 97 RVA: 0x000026D0 File Offset: 0x000008D0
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

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x06000064 RID: 100 RVA: 0x00002700 File Offset: 0x00000900
		// (set) Token: 0x06000063 RID: 99 RVA: 0x000026F4 File Offset: 0x000008F4
		public string ContactUserCName
		{
			get
			{
				return this._contactusercname;
			}
			set
			{
				this._contactusercname = value;
			}
		}

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x06000066 RID: 102 RVA: 0x00002724 File Offset: 0x00000924
		// (set) Token: 0x06000065 RID: 101 RVA: 0x00002718 File Offset: 0x00000918
		public string MobilePhone
		{
			get
			{
				return this._mobilephone;
			}
			set
			{
				this._mobilephone = value;
			}
		}

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x06000068 RID: 104 RVA: 0x00002748 File Offset: 0x00000948
		// (set) Token: 0x06000067 RID: 103 RVA: 0x0000273C File Offset: 0x0000093C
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

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x0600006A RID: 106 RVA: 0x0000276C File Offset: 0x0000096C
		// (set) Token: 0x06000069 RID: 105 RVA: 0x00002760 File Offset: 0x00000960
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

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x0600006C RID: 108 RVA: 0x00002790 File Offset: 0x00000990
		// (set) Token: 0x0600006B RID: 107 RVA: 0x00002784 File Offset: 0x00000984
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

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x0600006E RID: 110 RVA: 0x000027B4 File Offset: 0x000009B4
		// (set) Token: 0x0600006D RID: 109 RVA: 0x000027A8 File Offset: 0x000009A8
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

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x06000070 RID: 112 RVA: 0x000027D8 File Offset: 0x000009D8
		// (set) Token: 0x0600006F RID: 111 RVA: 0x000027CC File Offset: 0x000009CC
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

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x06000072 RID: 114 RVA: 0x000027FC File Offset: 0x000009FC
		// (set) Token: 0x06000071 RID: 113 RVA: 0x000027F0 File Offset: 0x000009F0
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

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x06000074 RID: 116 RVA: 0x00002820 File Offset: 0x00000A20
		// (set) Token: 0x06000073 RID: 115 RVA: 0x00002814 File Offset: 0x00000A14
		public string ThreeInOneImg
		{
			get
			{
				return this._threeInOneImg;
			}
			set
			{
				this._threeInOneImg = value;
			}
		}

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x06000075 RID: 117 RVA: 0x00002838 File Offset: 0x00000A38
		// (set) Token: 0x06000076 RID: 118 RVA: 0x00002850 File Offset: 0x00000A50
		public int RegAddress
		{
			get
			{
				return this._regAddress;
			}
			set
			{
				this._regAddress = value;
			}
		}

		// Token: 0x04000023 RID: 35
		private Guid _id;

		// Token: 0x04000024 RID: 36
		private int _columnid;

		// Token: 0x04000025 RID: 37
		private string _columnpath;

		// Token: 0x04000026 RID: 38
		private Guid _userid;

		// Token: 0x04000027 RID: 39
		private string _username;

		// Token: 0x04000028 RID: 40
		private string _name;

		// Token: 0x04000029 RID: 41
		private string _corporaterepresentative;

		// Token: 0x0400002A RID: 42
		private string _orgcode;

		// Token: 0x0400002B RID: 43
		private string _orgcodeimg;

		// Token: 0x0400002C RID: 44
		private string _businesslicenceimg;

		// Token: 0x0400002D RID: 45
		private string _contactphone;

		// Token: 0x0400002E RID: 46
		private string _address;

		// Token: 0x0400002F RID: 47
		private string _contactusercname;

		// Token: 0x04000030 RID: 48
		private string _mobilephone;

		// Token: 0x04000031 RID: 49
		private DateTime? _createtime;

		// Token: 0x04000032 RID: 50
		private bool _ischecked;

		// Token: 0x04000033 RID: 51
		private bool _ispassed;

		// Token: 0x04000034 RID: 52
		private Guid _checkuserid;

		// Token: 0x04000035 RID: 53
		private DateTime? _checktime;

		// Token: 0x04000036 RID: 54
		private string _comments;

		// Token: 0x04000037 RID: 55
		private string _threeInOneImg;

		// Token: 0x04000038 RID: 56
		private int _regAddress;
	}
}
