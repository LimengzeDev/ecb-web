using System;
using System.ComponentModel;
using System.Security;
using System.Security.Permissions;
using System.Web;

namespace Microsoft.Web.Infrastructure
{
	// Token: 0x0200001F RID: 31
	[EditorBrowsable(EditorBrowsableState.Never)]
	public static class HttpContextHelper
	{
		// Token: 0x06000096 RID: 150 RVA: 0x00004114 File Offset: 0x00002314
		[SecuritySafeCritical]
		public static void ExecuteInNullContext(Action action)
		{
			HttpContext currentContext = HttpContext.Current;
			try
			{
				HttpContextHelper.SetCurrentContext(null);
				action();
			}
			finally
			{
				HttpContextHelper.SetCurrentContext(currentContext);
			}
		}

		// Token: 0x06000097 RID: 151 RVA: 0x0000414C File Offset: 0x0000234C
		[SecurityCritical]
		[PermissionSet(SecurityAction.Assert, Unrestricted = true)]
		private static void SetCurrentContext(HttpContext context)
		{
			HttpContext.Current = context;
		}
	}
}
