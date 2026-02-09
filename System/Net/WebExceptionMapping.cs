using System;
using System.Threading;

namespace System.Net
{
	// Token: 0x02000180 RID: 384
	internal static class WebExceptionMapping
	{
		// Token: 0x06000E11 RID: 3601 RVA: 0x000498AC File Offset: 0x00047AAC
		internal static string GetWebStatusString(WebExceptionStatus status)
		{
			int num = (int)status;
			if (num >= WebExceptionMapping.s_Mapping.Length || num < 0)
			{
				throw new InternalException();
			}
			string text = Volatile.Read<string>(ref WebExceptionMapping.s_Mapping[num]);
			if (text == null)
			{
				text = "net_webstatus_" + status.ToString();
				Volatile.Write<string>(ref WebExceptionMapping.s_Mapping[num], text);
			}
			return text;
		}

		// Token: 0x0400122C RID: 4652
		private static readonly string[] s_Mapping = new string[21];
	}
}
