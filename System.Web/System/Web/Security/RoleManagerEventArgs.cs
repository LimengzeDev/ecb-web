using System;

namespace System.Web.Security
{
	// Token: 0x020005F0 RID: 1520
	public sealed class RoleManagerEventArgs : EventArgs
	{
		// Token: 0x17001694 RID: 5780
		// (get) Token: 0x06004CBB RID: 19643 RVA: 0x001063A5 File Offset: 0x001045A5
		// (set) Token: 0x06004CBC RID: 19644 RVA: 0x001063AD File Offset: 0x001045AD
		public bool RolesPopulated
		{
			get
			{
				return this._RolesPopulated;
			}
			set
			{
				this._RolesPopulated = value;
			}
		}

		// Token: 0x17001695 RID: 5781
		// (get) Token: 0x06004CBD RID: 19645 RVA: 0x001063B6 File Offset: 0x001045B6
		public HttpContext Context
		{
			get
			{
				return this._Context;
			}
		}

		// Token: 0x06004CBE RID: 19646 RVA: 0x001063BE File Offset: 0x001045BE
		public RoleManagerEventArgs(HttpContext context)
		{
			this._Context = context;
		}

		// Token: 0x04002910 RID: 10512
		private HttpContext _Context;

		// Token: 0x04002911 RID: 10513
		private bool _RolesPopulated;
	}
}
