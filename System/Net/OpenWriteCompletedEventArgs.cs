using System;
using System.ComponentModel;
using System.IO;

namespace System.Net
{
	// Token: 0x0200016C RID: 364
	public class OpenWriteCompletedEventArgs : AsyncCompletedEventArgs
	{
		// Token: 0x06000DCC RID: 3532 RVA: 0x0004960D File Offset: 0x0004780D
		internal OpenWriteCompletedEventArgs(Stream result, Exception exception, bool cancelled, object userToken) : base(exception, cancelled, userToken)
		{
			this.m_Result = result;
		}

		// Token: 0x17000305 RID: 773
		// (get) Token: 0x06000DCD RID: 3533 RVA: 0x00049620 File Offset: 0x00047820
		public Stream Result
		{
			get
			{
				base.RaiseExceptionIfNecessary();
				return this.m_Result;
			}
		}

		// Token: 0x04001201 RID: 4609
		private Stream m_Result;
	}
}
