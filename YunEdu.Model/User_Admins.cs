using System;

namespace YunEdu.Model
{
	// Token: 0x0200009A RID: 154
	[Serializable]
	public class User_Admins
	{
		// Token: 0x1700086E RID: 2158
		// (get) Token: 0x06001174 RID: 4468 RVA: 0x0000B559 File Offset: 0x0000A559
		// (set) Token: 0x06001175 RID: 4469 RVA: 0x0000B561 File Offset: 0x0000A561
		public int UserTypeId { get; set; }

		// Token: 0x1700086F RID: 2159
		// (get) Token: 0x06001176 RID: 4470 RVA: 0x0000B56A File Offset: 0x0000A56A
		// (set) Token: 0x06001177 RID: 4471 RVA: 0x0000B572 File Offset: 0x0000A572
		public int ColumnId { get; set; }

		// Token: 0x17000870 RID: 2160
		// (get) Token: 0x06001178 RID: 4472 RVA: 0x0000B57B File Offset: 0x0000A57B
		// (set) Token: 0x06001179 RID: 4473 RVA: 0x0000B583 File Offset: 0x0000A583
		public string ColumnPath { get; set; }

		// Token: 0x17000871 RID: 2161
		// (get) Token: 0x0600117B RID: 4475 RVA: 0x0000B595 File Offset: 0x0000A595
		// (set) Token: 0x0600117A RID: 4474 RVA: 0x0000B58C File Offset: 0x0000A58C
		public Guid AdminID
		{
			get
			{
				return this._adminid;
			}
			set
			{
				this._adminid = value;
			}
		}

		// Token: 0x17000872 RID: 2162
		// (get) Token: 0x0600117D RID: 4477 RVA: 0x0000B5A6 File Offset: 0x0000A5A6
		// (set) Token: 0x0600117C RID: 4476 RVA: 0x0000B59D File Offset: 0x0000A59D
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

		// Token: 0x17000873 RID: 2163
		// (get) Token: 0x0600117F RID: 4479 RVA: 0x0000B5B7 File Offset: 0x0000A5B7
		// (set) Token: 0x0600117E RID: 4478 RVA: 0x0000B5AE File Offset: 0x0000A5AE
		public string TName
		{
			get
			{
				return this._tname;
			}
			set
			{
				this._tname = value;
			}
		}

		// Token: 0x17000874 RID: 2164
		// (get) Token: 0x06001181 RID: 4481 RVA: 0x0000B5C8 File Offset: 0x0000A5C8
		// (set) Token: 0x06001180 RID: 4480 RVA: 0x0000B5BF File Offset: 0x0000A5BF
		public string WorkDepartment
		{
			get
			{
				return this._workdepartment;
			}
			set
			{
				this._workdepartment = value;
			}
		}

		// Token: 0x17000875 RID: 2165
		// (get) Token: 0x06001183 RID: 4483 RVA: 0x0000B5D9 File Offset: 0x0000A5D9
		// (set) Token: 0x06001182 RID: 4482 RVA: 0x0000B5D0 File Offset: 0x0000A5D0
		public string OfficePhone
		{
			get
			{
				return this._officephone;
			}
			set
			{
				this._officephone = value;
			}
		}

		// Token: 0x17000876 RID: 2166
		// (get) Token: 0x06001185 RID: 4485 RVA: 0x0000B5EA File Offset: 0x0000A5EA
		// (set) Token: 0x06001184 RID: 4484 RVA: 0x0000B5E1 File Offset: 0x0000A5E1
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

		// Token: 0x17000877 RID: 2167
		// (get) Token: 0x06001187 RID: 4487 RVA: 0x0000B5FB File Offset: 0x0000A5FB
		// (set) Token: 0x06001186 RID: 4486 RVA: 0x0000B5F2 File Offset: 0x0000A5F2
		public string Email
		{
			get
			{
				return this._email;
			}
			set
			{
				this._email = value;
			}
		}

		// Token: 0x17000878 RID: 2168
		// (get) Token: 0x06001189 RID: 4489 RVA: 0x0000B60C File Offset: 0x0000A60C
		// (set) Token: 0x06001188 RID: 4488 RVA: 0x0000B603 File Offset: 0x0000A603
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

		// Token: 0x17000879 RID: 2169
		// (get) Token: 0x0600118B RID: 4491 RVA: 0x0000B61D File Offset: 0x0000A61D
		// (set) Token: 0x0600118A RID: 4490 RVA: 0x0000B614 File Offset: 0x0000A614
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

		// Token: 0x1700087A RID: 2170
		// (get) Token: 0x0600118D RID: 4493 RVA: 0x0000B62E File Offset: 0x0000A62E
		// (set) Token: 0x0600118C RID: 4492 RVA: 0x0000B625 File Offset: 0x0000A625
		public string QQ
		{
			get
			{
				return this._qq;
			}
			set
			{
				this._qq = value;
			}
		}

		// Token: 0x1700087B RID: 2171
		// (get) Token: 0x0600118F RID: 4495 RVA: 0x0000B63F File Offset: 0x0000A63F
		// (set) Token: 0x0600118E RID: 4494 RVA: 0x0000B636 File Offset: 0x0000A636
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

		// Token: 0x1700087C RID: 2172
		// (get) Token: 0x06001191 RID: 4497 RVA: 0x0000B650 File Offset: 0x0000A650
		// (set) Token: 0x06001190 RID: 4496 RVA: 0x0000B647 File Offset: 0x0000A647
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

		// Token: 0x1700087D RID: 2173
		// (get) Token: 0x06001193 RID: 4499 RVA: 0x0000B661 File Offset: 0x0000A661
		// (set) Token: 0x06001192 RID: 4498 RVA: 0x0000B658 File Offset: 0x0000A658
		public DateTime LastEditDate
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

		// Token: 0x04000885 RID: 2181
		private Guid _adminid;

		// Token: 0x04000886 RID: 2182
		private string _username;

		// Token: 0x04000887 RID: 2183
		private string _tname;

		// Token: 0x04000888 RID: 2184
		private string _workdepartment;

		// Token: 0x04000889 RID: 2185
		private string _officephone;

		// Token: 0x0400088A RID: 2186
		private string _mobilephone;

		// Token: 0x0400088B RID: 2187
		private string _email;

		// Token: 0x0400088C RID: 2188
		private string _address;

		// Token: 0x0400088D RID: 2189
		private string _postcode;

		// Token: 0x0400088E RID: 2190
		private string _qq;

		// Token: 0x0400088F RID: 2191
		private bool _isdelete;

		// Token: 0x04000890 RID: 2192
		private Guid _lasteditby;

		// Token: 0x04000891 RID: 2193
		private DateTime _lasteditdate = DateTime.Now;
	}
}
