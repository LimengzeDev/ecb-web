using System;

namespace System.Web.UI.WebControls
{
	// Token: 0x02000375 RID: 885
	public class AuthenticateEventArgs : EventArgs
	{
		// Token: 0x060028D9 RID: 10457 RVA: 0x000841E9 File Offset: 0x000823E9
		public AuthenticateEventArgs() : this(false)
		{
		}

		// Token: 0x060028DA RID: 10458 RVA: 0x000841F2 File Offset: 0x000823F2
		public AuthenticateEventArgs(bool authenticated)
		{
			this._authenticated = authenticated;
		}

		// Token: 0x17000B52 RID: 2898
		// (get) Token: 0x060028DB RID: 10459 RVA: 0x00084201 File Offset: 0x00082401
		// (set) Token: 0x060028DC RID: 10460 RVA: 0x00084209 File Offset: 0x00082409
		public bool Authenticated
		{
			get
			{
				return this._authenticated;
			}
			set
			{
				this._authenticated = value;
			}
		}

		// Token: 0x04001E1B RID: 7707
		private bool _authenticated;
	}
}
