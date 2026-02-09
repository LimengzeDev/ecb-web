using System;

namespace YunEdu.Model
{
	// Token: 0x02000085 RID: 133
	[Serializable]
	public class Site_Logs
	{
		// Token: 0x17000701 RID: 1793
		// (get) Token: 0x06000E86 RID: 3718 RVA: 0x00009BEB File Offset: 0x00008BEB
		// (set) Token: 0x06000E85 RID: 3717 RVA: 0x00009BE2 File Offset: 0x00008BE2
		public int logID
		{
			get
			{
				return this._logid;
			}
			set
			{
				this._logid = value;
			}
		}

		// Token: 0x17000702 RID: 1794
		// (get) Token: 0x06000E88 RID: 3720 RVA: 0x00009BFC File Offset: 0x00008BFC
		// (set) Token: 0x06000E87 RID: 3719 RVA: 0x00009BF3 File Offset: 0x00008BF3
		public string TbName
		{
			get
			{
				return this._tbname;
			}
			set
			{
				this._tbname = value;
			}
		}

		// Token: 0x17000703 RID: 1795
		// (get) Token: 0x06000E8A RID: 3722 RVA: 0x00009C0D File Offset: 0x00008C0D
		// (set) Token: 0x06000E89 RID: 3721 RVA: 0x00009C04 File Offset: 0x00008C04
		public string PrimaryKeyValue
		{
			get
			{
				return this._primarykeyvalue;
			}
			set
			{
				this._primarykeyvalue = value;
			}
		}

		// Token: 0x17000704 RID: 1796
		// (get) Token: 0x06000E8C RID: 3724 RVA: 0x00009C1E File Offset: 0x00008C1E
		// (set) Token: 0x06000E8B RID: 3723 RVA: 0x00009C15 File Offset: 0x00008C15
		public string OtherKeyValue
		{
			get
			{
				return this._otherkeyvalue;
			}
			set
			{
				this._otherkeyvalue = value;
			}
		}

		// Token: 0x17000705 RID: 1797
		// (get) Token: 0x06000E8E RID: 3726 RVA: 0x00009C2F File Offset: 0x00008C2F
		// (set) Token: 0x06000E8D RID: 3725 RVA: 0x00009C26 File Offset: 0x00008C26
		public string ModifyFields
		{
			get
			{
				return this._modifyfields;
			}
			set
			{
				this._modifyfields = value;
			}
		}

		// Token: 0x17000706 RID: 1798
		// (get) Token: 0x06000E90 RID: 3728 RVA: 0x00009C40 File Offset: 0x00008C40
		// (set) Token: 0x06000E8F RID: 3727 RVA: 0x00009C37 File Offset: 0x00008C37
		public string BeforeValue
		{
			get
			{
				return this._beforevalue;
			}
			set
			{
				this._beforevalue = value;
			}
		}

		// Token: 0x17000707 RID: 1799
		// (get) Token: 0x06000E92 RID: 3730 RVA: 0x00009C51 File Offset: 0x00008C51
		// (set) Token: 0x06000E91 RID: 3729 RVA: 0x00009C48 File Offset: 0x00008C48
		public string ModifiedValue
		{
			get
			{
				return this._modifiedvalue;
			}
			set
			{
				this._modifiedvalue = value;
			}
		}

		// Token: 0x17000708 RID: 1800
		// (get) Token: 0x06000E94 RID: 3732 RVA: 0x00009C62 File Offset: 0x00008C62
		// (set) Token: 0x06000E93 RID: 3731 RVA: 0x00009C59 File Offset: 0x00008C59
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

		// Token: 0x17000709 RID: 1801
		// (get) Token: 0x06000E96 RID: 3734 RVA: 0x00009C73 File Offset: 0x00008C73
		// (set) Token: 0x06000E95 RID: 3733 RVA: 0x00009C6A File Offset: 0x00008C6A
		public string Module
		{
			get
			{
				return this._module;
			}
			set
			{
				this._module = value;
			}
		}

		// Token: 0x1700070A RID: 1802
		// (get) Token: 0x06000E98 RID: 3736 RVA: 0x00009C84 File Offset: 0x00008C84
		// (set) Token: 0x06000E97 RID: 3735 RVA: 0x00009C7B File Offset: 0x00008C7B
		public DateTime time
		{
			get
			{
				return this._time;
			}
			set
			{
				this._time = value;
			}
		}

		// Token: 0x1700070B RID: 1803
		// (get) Token: 0x06000E9A RID: 3738 RVA: 0x00009C95 File Offset: 0x00008C95
		// (set) Token: 0x06000E99 RID: 3737 RVA: 0x00009C8C File Offset: 0x00008C8C
		public string UserIP
		{
			get
			{
				return this._userip;
			}
			set
			{
				this._userip = value;
			}
		}

		// Token: 0x04000715 RID: 1813
		private int _logid;

		// Token: 0x04000716 RID: 1814
		private string _tbname;

		// Token: 0x04000717 RID: 1815
		private string _primarykeyvalue;

		// Token: 0x04000718 RID: 1816
		private string _otherkeyvalue;

		// Token: 0x04000719 RID: 1817
		private string _modifyfields;

		// Token: 0x0400071A RID: 1818
		private string _beforevalue;

		// Token: 0x0400071B RID: 1819
		private string _modifiedvalue;

		// Token: 0x0400071C RID: 1820
		private Guid _userid;

		// Token: 0x0400071D RID: 1821
		private string _module;

		// Token: 0x0400071E RID: 1822
		private DateTime _time = DateTime.Now;

		// Token: 0x0400071F RID: 1823
		private string _userip;
	}
}
