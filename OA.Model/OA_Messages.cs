using System;

namespace OA.Model
{
	// Token: 0x0200005C RID: 92
	[Serializable]
	public class OA_Messages
	{
		// Token: 0x170003DD RID: 989
		// (get) Token: 0x06000815 RID: 2069 RVA: 0x00006568 File Offset: 0x00004768
		// (set) Token: 0x06000814 RID: 2068 RVA: 0x0000655F File Offset: 0x0000475F
		public int MessageID
		{
			get
			{
				return this._messageid;
			}
			set
			{
				this._messageid = value;
			}
		}

		// Token: 0x170003DE RID: 990
		// (get) Token: 0x06000817 RID: 2071 RVA: 0x00006579 File Offset: 0x00004779
		// (set) Token: 0x06000816 RID: 2070 RVA: 0x00006570 File Offset: 0x00004770
		public string MsgTitle
		{
			get
			{
				return this._msgtitle;
			}
			set
			{
				this._msgtitle = value;
			}
		}

		// Token: 0x170003DF RID: 991
		// (get) Token: 0x06000819 RID: 2073 RVA: 0x0000658A File Offset: 0x0000478A
		// (set) Token: 0x06000818 RID: 2072 RVA: 0x00006581 File Offset: 0x00004781
		public string MsgContent
		{
			get
			{
				return this._msgcontent;
			}
			set
			{
				this._msgcontent = value;
			}
		}

		// Token: 0x170003E0 RID: 992
		// (get) Token: 0x0600081B RID: 2075 RVA: 0x0000659B File Offset: 0x0000479B
		// (set) Token: 0x0600081A RID: 2074 RVA: 0x00006592 File Offset: 0x00004792
		public Guid FromUser
		{
			get
			{
				return this._fromuser;
			}
			set
			{
				this._fromuser = value;
			}
		}

		// Token: 0x170003E1 RID: 993
		// (get) Token: 0x0600081D RID: 2077 RVA: 0x000065AC File Offset: 0x000047AC
		// (set) Token: 0x0600081C RID: 2076 RVA: 0x000065A3 File Offset: 0x000047A3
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

		// Token: 0x170003E2 RID: 994
		// (get) Token: 0x0600081F RID: 2079 RVA: 0x000065BD File Offset: 0x000047BD
		// (set) Token: 0x0600081E RID: 2078 RVA: 0x000065B4 File Offset: 0x000047B4
		public bool IsGlobal
		{
			get
			{
				return this._isglobal;
			}
			set
			{
				this._isglobal = value;
			}
		}

		// Token: 0x170003E3 RID: 995
		// (get) Token: 0x06000821 RID: 2081 RVA: 0x000065CE File Offset: 0x000047CE
		// (set) Token: 0x06000820 RID: 2080 RVA: 0x000065C5 File Offset: 0x000047C5
		public bool IsImportant
		{
			get
			{
				return this._isimportant;
			}
			set
			{
				this._isimportant = value;
			}
		}

		// Token: 0x170003E4 RID: 996
		// (get) Token: 0x06000823 RID: 2083 RVA: 0x000065DF File Offset: 0x000047DF
		// (set) Token: 0x06000822 RID: 2082 RVA: 0x000065D6 File Offset: 0x000047D6
		public bool IsAdmin
		{
			get
			{
				return this._isadmin;
			}
			set
			{
				this._isadmin = value;
			}
		}

		// Token: 0x170003E5 RID: 997
		// (get) Token: 0x06000825 RID: 2085 RVA: 0x000065F0 File Offset: 0x000047F0
		// (set) Token: 0x06000824 RID: 2084 RVA: 0x000065E7 File Offset: 0x000047E7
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

		// Token: 0x040003DD RID: 989
		private int _messageid;

		// Token: 0x040003DE RID: 990
		private string _msgtitle;

		// Token: 0x040003DF RID: 991
		private string _msgcontent;

		// Token: 0x040003E0 RID: 992
		private Guid _fromuser;

		// Token: 0x040003E1 RID: 993
		private DateTime? _createtime;

		// Token: 0x040003E2 RID: 994
		private bool _isglobal;

		// Token: 0x040003E3 RID: 995
		private bool _isimportant;

		// Token: 0x040003E4 RID: 996
		private bool _isadmin;

		// Token: 0x040003E5 RID: 997
		private bool _isdelete;
	}
}
