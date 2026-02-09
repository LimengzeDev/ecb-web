using System;

namespace DBSX.Model
{
	// Token: 0x02000004 RID: 4
	[Serializable]
	public class Users
	{
		// Token: 0x1700001B RID: 27
		// (get) Token: 0x06000038 RID: 56 RVA: 0x00002222 File Offset: 0x00000422
		// (set) Token: 0x06000039 RID: 57 RVA: 0x0000222A File Offset: 0x0000042A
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

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x0600003A RID: 58 RVA: 0x00002233 File Offset: 0x00000433
		// (set) Token: 0x0600003B RID: 59 RVA: 0x0000223B File Offset: 0x0000043B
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

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x0600003C RID: 60 RVA: 0x00002244 File Offset: 0x00000444
		// (set) Token: 0x0600003D RID: 61 RVA: 0x0000224C File Offset: 0x0000044C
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

		// Token: 0x0400001B RID: 27
		private string _name;

		// Token: 0x0400001C RID: 28
		private string _Phone;

		// Token: 0x0400001D RID: 29
		private string _userName;
	}
}
