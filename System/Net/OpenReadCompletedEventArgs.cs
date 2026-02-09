using System;
using System.ComponentModel;
using System.IO;

namespace System.Net
{
	// Token: 0x0200016A RID: 362
	public class OpenReadCompletedEventArgs : AsyncCompletedEventArgs
	{
		// Token: 0x06000DC6 RID: 3526 RVA: 0x000495EC File Offset: 0x000477EC
		internal OpenReadCompletedEventArgs(Stream result, Exception exception, bool cancelled, object userToken) : base(exception, cancelled, userToken)
		{
			this.m_Result = result;
		}

		// Token: 0x17000304 RID: 772
		// (get) Token: 0x06000DC7 RID: 3527 RVA: 0x000495FF File Offset: 0x000477FF
		public Stream Result
		{
			get
			{
				base.RaiseExceptionIfNecessary();
				return this.m_Result;
			}
		}

		// Token: 0x04001200 RID: 4608
		private Stream m_Result;
	}
}
