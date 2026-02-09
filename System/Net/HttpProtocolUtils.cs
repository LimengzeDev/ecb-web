using System;
using System.Globalization;

namespace System.Net
{
	// Token: 0x02000143 RID: 323
	internal class HttpProtocolUtils
	{
		// Token: 0x06000B5E RID: 2910 RVA: 0x0003E0C5 File Offset: 0x0003C2C5
		private HttpProtocolUtils()
		{
		}

		// Token: 0x06000B5F RID: 2911 RVA: 0x0003E0D0 File Offset: 0x0003C2D0
		internal static DateTime string2date(string S)
		{
			DateTime result;
			if (HttpDateParse.ParseHttpDate(S, out result))
			{
				return result;
			}
			throw new ProtocolViolationException(SR.GetString("net_baddate"));
		}

		// Token: 0x06000B60 RID: 2912 RVA: 0x0003E0F8 File Offset: 0x0003C2F8
		internal static string date2string(DateTime D)
		{
			DateTimeFormatInfo provider = new DateTimeFormatInfo();
			return D.ToUniversalTime().ToString("R", provider);
		}
	}
}
