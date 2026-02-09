using System;

namespace System.Net.Sockets
{
	// Token: 0x02000377 RID: 887
	internal class ConnectAsyncResult : ContextAwareResult
	{
		// Token: 0x0600211E RID: 8478 RVA: 0x0009EBA3 File Offset: 0x0009CDA3
		internal ConnectAsyncResult(object myObject, EndPoint endPoint, object myState, AsyncCallback myCallBack) : base(myObject, myState, myCallBack)
		{
			this.m_EndPoint = endPoint;
		}

		// Token: 0x17000882 RID: 2178
		// (get) Token: 0x0600211F RID: 8479 RVA: 0x0009EBB6 File Offset: 0x0009CDB6
		internal EndPoint RemoteEndPoint
		{
			get
			{
				return this.m_EndPoint;
			}
		}

		// Token: 0x04001E46 RID: 7750
		private EndPoint m_EndPoint;
	}
}
