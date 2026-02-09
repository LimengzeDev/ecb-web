using System;

namespace WXZB.Model
{
	// Token: 0x02000008 RID: 8
	[Serializable]
	public class ZB_Company_MaintainInfo
	{
		// Token: 0x17000039 RID: 57
		// (get) Token: 0x06000078 RID: 120 RVA: 0x00002868 File Offset: 0x00000A68
		// (set) Token: 0x06000079 RID: 121 RVA: 0x00002880 File Offset: 0x00000A80
		public int? CompanyId
		{
			get
			{
				return this._companyid;
			}
			set
			{
				this._companyid = value;
			}
		}

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x0600007B RID: 123 RVA: 0x00002894 File Offset: 0x00000A94
		// (set) Token: 0x0600007A RID: 122 RVA: 0x0000288A File Offset: 0x00000A8A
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

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x0600007D RID: 125 RVA: 0x000028B8 File Offset: 0x00000AB8
		// (set) Token: 0x0600007C RID: 124 RVA: 0x000028AC File Offset: 0x00000AAC
		public Guid MaintainId
		{
			get
			{
				return this._maintainid;
			}
			set
			{
				this._maintainid = value;
			}
		}

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x0600007F RID: 127 RVA: 0x000028DC File Offset: 0x00000ADC
		// (set) Token: 0x0600007E RID: 126 RVA: 0x000028D0 File Offset: 0x00000AD0
		public bool IsApprove
		{
			get
			{
				return this._isapprove;
			}
			set
			{
				this._isapprove = value;
			}
		}

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x06000081 RID: 129 RVA: 0x00002900 File Offset: 0x00000B00
		// (set) Token: 0x06000080 RID: 128 RVA: 0x000028F4 File Offset: 0x00000AF4
		public Guid ApproveUser
		{
			get
			{
				return this._approveuser;
			}
			set
			{
				this._approveuser = value;
			}
		}

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x06000083 RID: 131 RVA: 0x00002924 File Offset: 0x00000B24
		// (set) Token: 0x06000082 RID: 130 RVA: 0x00002918 File Offset: 0x00000B18
		public DateTime? ApproveTime
		{
			get
			{
				return this._approvetime;
			}
			set
			{
				this._approvetime = value;
			}
		}

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x06000085 RID: 133 RVA: 0x00002948 File Offset: 0x00000B48
		// (set) Token: 0x06000084 RID: 132 RVA: 0x0000293C File Offset: 0x00000B3C
		public string ApproveIdea
		{
			get
			{
				return this._approveidea;
			}
			set
			{
				this._approveidea = value;
			}
		}

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x06000087 RID: 135 RVA: 0x0000296C File Offset: 0x00000B6C
		// (set) Token: 0x06000086 RID: 134 RVA: 0x00002960 File Offset: 0x00000B60
		public DateTime? SubmitCompanyTime
		{
			get
			{
				return this._submitcompanytime;
			}
			set
			{
				this._submitcompanytime = value;
			}
		}

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x06000089 RID: 137 RVA: 0x00002990 File Offset: 0x00000B90
		// (set) Token: 0x06000088 RID: 136 RVA: 0x00002984 File Offset: 0x00000B84
		public bool IsCountyApprove
		{
			get
			{
				return this._iscountyapprove;
			}
			set
			{
				this._iscountyapprove = value;
			}
		}

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x0600008B RID: 139 RVA: 0x000029B4 File Offset: 0x00000BB4
		// (set) Token: 0x0600008A RID: 138 RVA: 0x000029A8 File Offset: 0x00000BA8
		public DateTime? CountyApproveTime
		{
			get
			{
				return this._countyapprovetime;
			}
			set
			{
				this._countyapprovetime = value;
			}
		}

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x0600008D RID: 141 RVA: 0x000029D8 File Offset: 0x00000BD8
		// (set) Token: 0x0600008C RID: 140 RVA: 0x000029CC File Offset: 0x00000BCC
		public Guid CountyApproveUser
		{
			get
			{
				return this._countyapproveuser;
			}
			set
			{
				this._countyapproveuser = value;
			}
		}

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x0600008F RID: 143 RVA: 0x000029FC File Offset: 0x00000BFC
		// (set) Token: 0x0600008E RID: 142 RVA: 0x000029F0 File Offset: 0x00000BF0
		public string CountyApproveIdea
		{
			get
			{
				return this._countyapproveidea;
			}
			set
			{
				this._countyapproveidea = value;
			}
		}

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x06000091 RID: 145 RVA: 0x00002A20 File Offset: 0x00000C20
		// (set) Token: 0x06000090 RID: 144 RVA: 0x00002A14 File Offset: 0x00000C14
		public Guid CompaniessId
		{
			get
			{
				return this._companiessid;
			}
			set
			{
				this._companiessid = value;
			}
		}

		// Token: 0x04000039 RID: 57
		private Guid _id;

		// Token: 0x0400003A RID: 58
		private Guid _maintainid;

		// Token: 0x0400003B RID: 59
		private bool _isapprove;

		// Token: 0x0400003C RID: 60
		private Guid _approveuser;

		// Token: 0x0400003D RID: 61
		private DateTime? _approvetime;

		// Token: 0x0400003E RID: 62
		private string _approveidea;

		// Token: 0x0400003F RID: 63
		private int? _companyid;

		// Token: 0x04000040 RID: 64
		private DateTime? _submitcompanytime;

		// Token: 0x04000041 RID: 65
		private bool _iscountyapprove;

		// Token: 0x04000042 RID: 66
		private DateTime? _countyapprovetime;

		// Token: 0x04000043 RID: 67
		private Guid _countyapproveuser;

		// Token: 0x04000044 RID: 68
		private string _countyapproveidea;

		// Token: 0x04000045 RID: 69
		private Guid _companiessid;
	}
}
