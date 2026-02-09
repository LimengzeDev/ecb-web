using System;
using System.ComponentModel;

namespace System.Net
{
	// Token: 0x0200017C RID: 380
	public class UploadProgressChangedEventArgs : ProgressChangedEventArgs
	{
		// Token: 0x06000DFD RID: 3581 RVA: 0x0004971D File Offset: 0x0004791D
		internal UploadProgressChangedEventArgs(int progressPercentage, object userToken, long bytesSent, long totalBytesToSend, long bytesReceived, long totalBytesToReceive) : base(progressPercentage, userToken)
		{
			this.m_BytesReceived = bytesReceived;
			this.m_TotalBytesToReceive = totalBytesToReceive;
			this.m_BytesSent = bytesSent;
			this.m_TotalBytesToSend = totalBytesToSend;
		}

		// Token: 0x1700030E RID: 782
		// (get) Token: 0x06000DFE RID: 3582 RVA: 0x00049746 File Offset: 0x00047946
		public long BytesReceived
		{
			get
			{
				return this.m_BytesReceived;
			}
		}

		// Token: 0x1700030F RID: 783
		// (get) Token: 0x06000DFF RID: 3583 RVA: 0x0004974E File Offset: 0x0004794E
		public long TotalBytesToReceive
		{
			get
			{
				return this.m_TotalBytesToReceive;
			}
		}

		// Token: 0x17000310 RID: 784
		// (get) Token: 0x06000E00 RID: 3584 RVA: 0x00049756 File Offset: 0x00047956
		public long BytesSent
		{
			get
			{
				return this.m_BytesSent;
			}
		}

		// Token: 0x17000311 RID: 785
		// (get) Token: 0x06000E01 RID: 3585 RVA: 0x0004975E File Offset: 0x0004795E
		public long TotalBytesToSend
		{
			get
			{
				return this.m_TotalBytesToSend;
			}
		}

		// Token: 0x0400120A RID: 4618
		private long m_BytesReceived;

		// Token: 0x0400120B RID: 4619
		private long m_TotalBytesToReceive;

		// Token: 0x0400120C RID: 4620
		private long m_BytesSent;

		// Token: 0x0400120D RID: 4621
		private long m_TotalBytesToSend;
	}
}
