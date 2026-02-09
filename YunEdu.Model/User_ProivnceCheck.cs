using System;

namespace YunEdu.Model
{
	// Token: 0x0200009D RID: 157
	[Serializable]
	public class User_ProivnceCheck
	{
		// Token: 0x17000892 RID: 2194
		// (get) Token: 0x060011C0 RID: 4544 RVA: 0x0000B7F4 File Offset: 0x0000A7F4
		// (set) Token: 0x060011BF RID: 4543 RVA: 0x0000B7EB File Offset: 0x0000A7EB
		public int CheckID
		{
			get
			{
				return this._checkid;
			}
			set
			{
				this._checkid = value;
			}
		}

		// Token: 0x17000893 RID: 2195
		// (get) Token: 0x060011C2 RID: 4546 RVA: 0x0000B805 File Offset: 0x0000A805
		// (set) Token: 0x060011C1 RID: 4545 RVA: 0x0000B7FC File Offset: 0x0000A7FC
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

		// Token: 0x17000894 RID: 2196
		// (get) Token: 0x060011C4 RID: 4548 RVA: 0x0000B816 File Offset: 0x0000A816
		// (set) Token: 0x060011C3 RID: 4547 RVA: 0x0000B80D File Offset: 0x0000A80D
		public DateTime CreateTime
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

		// Token: 0x17000895 RID: 2197
		// (get) Token: 0x060011C6 RID: 4550 RVA: 0x0000B827 File Offset: 0x0000A827
		// (set) Token: 0x060011C5 RID: 4549 RVA: 0x0000B81E File Offset: 0x0000A81E
		public int CheckType
		{
			get
			{
				return this._checktype;
			}
			set
			{
				this._checktype = value;
			}
		}

		// Token: 0x17000896 RID: 2198
		// (get) Token: 0x060011C8 RID: 4552 RVA: 0x0000B838 File Offset: 0x0000A838
		// (set) Token: 0x060011C7 RID: 4551 RVA: 0x0000B82F File Offset: 0x0000A82F
		public int? CheckLevel
		{
			get
			{
				return this._checklevel;
			}
			set
			{
				this._checklevel = value;
			}
		}

		// Token: 0x17000897 RID: 2199
		// (get) Token: 0x060011CA RID: 4554 RVA: 0x0000B849 File Offset: 0x0000A849
		// (set) Token: 0x060011C9 RID: 4553 RVA: 0x0000B840 File Offset: 0x0000A840
		public bool IsOver
		{
			get
			{
				return this._isover;
			}
			set
			{
				this._isover = value;
			}
		}

		// Token: 0x040008A9 RID: 2217
		private int _checkid;

		// Token: 0x040008AA RID: 2218
		private string _username;

		// Token: 0x040008AB RID: 2219
		private DateTime _createtime;

		// Token: 0x040008AC RID: 2220
		private int _checktype;

		// Token: 0x040008AD RID: 2221
		private int? _checklevel;

		// Token: 0x040008AE RID: 2222
		private bool _isover;
	}
}
