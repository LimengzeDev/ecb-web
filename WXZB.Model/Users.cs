using System;

namespace WXZB.Model
{
	// Token: 0x02000003 RID: 3
	[Serializable]
	public class Users
	{
		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000009 RID: 9 RVA: 0x000020C4 File Offset: 0x000002C4
		// (set) Token: 0x0600000A RID: 10 RVA: 0x000020DC File Offset: 0x000002DC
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

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x0600000B RID: 11 RVA: 0x000020E8 File Offset: 0x000002E8
		// (set) Token: 0x0600000C RID: 12 RVA: 0x00002100 File Offset: 0x00000300
		public string Phone
		{
			get
			{
				return this._Phone;
			}
			set
			{
				this._Phone = value;
			}
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x0600000D RID: 13 RVA: 0x0000210C File Offset: 0x0000030C
		// (set) Token: 0x0600000E RID: 14 RVA: 0x00002124 File Offset: 0x00000324
		public string UserName
		{
			get
			{
				return this._userName;
			}
			set
			{
				this._userName = value;
			}
		}

		// Token: 0x04000004 RID: 4
		private string _name;

		// Token: 0x04000005 RID: 5
		private string _Phone;

		// Token: 0x04000006 RID: 6
		private string _userName;
	}
}
