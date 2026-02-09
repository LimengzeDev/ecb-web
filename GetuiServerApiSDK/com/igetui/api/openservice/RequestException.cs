using System;

namespace com.igetui.api.openservice
{
	// Token: 0x02000035 RID: 53
	public class RequestException : ApplicationException
	{
		// Token: 0x060004C9 RID: 1225 RVA: 0x0000B60B File Offset: 0x0000980B
		public RequestException(string requestId, Exception e) : this(requestId, null, e)
		{
		}

		// Token: 0x060004CA RID: 1226 RVA: 0x0000B616 File Offset: 0x00009816
		public RequestException(string requestId, string message) : this(requestId, message, null)
		{
		}

		// Token: 0x060004CB RID: 1227 RVA: 0x0000B621 File Offset: 0x00009821
		public RequestException(string requestId, string message, Exception e) : base(message, e)
		{
			this.requestId = requestId;
		}

		// Token: 0x1700021D RID: 541
		// (get) Token: 0x060004CC RID: 1228 RVA: 0x0000B632 File Offset: 0x00009832
		public string RequestId
		{
			get
			{
				return this.requestId;
			}
		}

		// Token: 0x040002C5 RID: 709
		private string requestId;
	}
}
