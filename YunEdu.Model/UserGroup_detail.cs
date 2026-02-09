using System;

namespace YunEdu.Model
{
	// Token: 0x02000093 RID: 147
	[Serializable]
	public class UserGroup_detail
	{
		// Token: 0x170007F1 RID: 2033
		// (get) Token: 0x06001074 RID: 4212 RVA: 0x0000AC9F File Offset: 0x00009C9F
		// (set) Token: 0x06001073 RID: 4211 RVA: 0x0000AC96 File Offset: 0x00009C96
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

		// Token: 0x170007F2 RID: 2034
		// (get) Token: 0x06001076 RID: 4214 RVA: 0x0000ACB0 File Offset: 0x00009CB0
		// (set) Token: 0x06001075 RID: 4213 RVA: 0x0000ACA7 File Offset: 0x00009CA7
		public int? ColumnID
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

		// Token: 0x170007F3 RID: 2035
		// (get) Token: 0x06001078 RID: 4216 RVA: 0x0000ACC1 File Offset: 0x00009CC1
		// (set) Token: 0x06001077 RID: 4215 RVA: 0x0000ACB8 File Offset: 0x00009CB8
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

		// Token: 0x170007F4 RID: 2036
		// (get) Token: 0x0600107A RID: 4218 RVA: 0x0000ACD2 File Offset: 0x00009CD2
		// (set) Token: 0x06001079 RID: 4217 RVA: 0x0000ACC9 File Offset: 0x00009CC9
		public Guid GroupId
		{
			get
			{
				return this._groupid;
			}
			set
			{
				this._groupid = value;
			}
		}

		// Token: 0x170007F5 RID: 2037
		// (get) Token: 0x0600107C RID: 4220 RVA: 0x0000ACE3 File Offset: 0x00009CE3
		// (set) Token: 0x0600107B RID: 4219 RVA: 0x0000ACDA File Offset: 0x00009CDA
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

		// Token: 0x170007F6 RID: 2038
		// (get) Token: 0x0600107E RID: 4222 RVA: 0x0000ACF4 File Offset: 0x00009CF4
		// (set) Token: 0x0600107D RID: 4221 RVA: 0x0000ACEB File Offset: 0x00009CEB
		public string UserCName
		{
			get
			{
				return this._usercname;
			}
			set
			{
				this._usercname = value;
			}
		}

		// Token: 0x04000805 RID: 2053
		private Guid _id;

		// Token: 0x04000806 RID: 2054
		private int? _columnid;

		// Token: 0x04000807 RID: 2055
		private string _columnpath;

		// Token: 0x04000808 RID: 2056
		private Guid _groupid;

		// Token: 0x04000809 RID: 2057
		private Guid _userid;

		// Token: 0x0400080A RID: 2058
		private string _usercname;
	}
}
