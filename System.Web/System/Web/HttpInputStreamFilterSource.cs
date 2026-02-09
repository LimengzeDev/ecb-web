using System;

namespace System.Web
{
	// Token: 0x020000A3 RID: 163
	internal class HttpInputStreamFilterSource : HttpInputStream
	{
		// Token: 0x06000A53 RID: 2643 RVA: 0x00017DD3 File Offset: 0x00015FD3
		internal HttpInputStreamFilterSource() : base(null, 0, 0)
		{
		}

		// Token: 0x06000A54 RID: 2644 RVA: 0x00017DDE File Offset: 0x00015FDE
		internal void SetContent(HttpRawUploadedContent data)
		{
			if (data != null)
			{
				base.Init(data, 0, data.Length);
				return;
			}
			base.Uninit();
		}
	}
}
