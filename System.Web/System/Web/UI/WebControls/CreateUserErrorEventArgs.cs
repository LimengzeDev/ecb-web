using System;
using System.Web.Security;

namespace System.Web.UI.WebControls
{
	// Token: 0x020003A7 RID: 935
	public class CreateUserErrorEventArgs : EventArgs
	{
		// Token: 0x06002C85 RID: 11397 RVA: 0x00090F90 File Offset: 0x0008F190
		public CreateUserErrorEventArgs(MembershipCreateStatus s)
		{
			this._error = s;
		}

		// Token: 0x17000C99 RID: 3225
		// (get) Token: 0x06002C86 RID: 11398 RVA: 0x00090F9F File Offset: 0x0008F19F
		// (set) Token: 0x06002C87 RID: 11399 RVA: 0x00090FA7 File Offset: 0x0008F1A7
		public MembershipCreateStatus CreateUserError
		{
			get
			{
				return this._error;
			}
			set
			{
				this._error = value;
			}
		}

		// Token: 0x04001F37 RID: 7991
		private MembershipCreateStatus _error;
	}
}
