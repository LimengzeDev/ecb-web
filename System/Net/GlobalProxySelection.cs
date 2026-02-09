using System;

namespace System.Net
{
	// Token: 0x020000F2 RID: 242
	[Obsolete("This class has been deprecated. Please use WebRequest.DefaultWebProxy instead to access and set the global default proxy. Use 'null' instead of GetEmptyWebProxy. http://go.microsoft.com/fwlink/?linkid=14202")]
	public class GlobalProxySelection
	{
		// Token: 0x170001A5 RID: 421
		// (get) Token: 0x06000876 RID: 2166 RVA: 0x0002F4B4 File Offset: 0x0002D6B4
		// (set) Token: 0x06000877 RID: 2167 RVA: 0x0002F4E2 File Offset: 0x0002D6E2
		public static IWebProxy Select
		{
			get
			{
				IWebProxy defaultWebProxy = WebRequest.DefaultWebProxy;
				if (defaultWebProxy == null)
				{
					return GlobalProxySelection.GetEmptyWebProxy();
				}
				WebRequest.WebProxyWrapper webProxyWrapper = defaultWebProxy as WebRequest.WebProxyWrapper;
				if (webProxyWrapper != null)
				{
					return webProxyWrapper.WebProxy;
				}
				return defaultWebProxy;
			}
			set
			{
				WebRequest.DefaultWebProxy = value;
			}
		}

		// Token: 0x06000878 RID: 2168 RVA: 0x0002F4EA File Offset: 0x0002D6EA
		public static IWebProxy GetEmptyWebProxy()
		{
			return new EmptyWebProxy();
		}
	}
}
