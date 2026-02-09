using System;
using System.ComponentModel;

namespace System.Web.Http.WebHost
{
	// Token: 0x02000011 RID: 17
	[EditorBrowsable(EditorBrowsableState.Never)]
	public static class PreApplicationStartCode
	{
		// Token: 0x06000072 RID: 114 RVA: 0x00003FD3 File Offset: 0x000021D3
		public static void Start()
		{
			if (PreApplicationStartCode._startWasCalled)
			{
				return;
			}
			PreApplicationStartCode._startWasCalled = true;
			SuppressFormsAuthRedirectModule.Register();
		}

		// Token: 0x0400000D RID: 13
		private static bool _startWasCalled;
	}
}
