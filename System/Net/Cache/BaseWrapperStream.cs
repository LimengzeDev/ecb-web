using System;
using System.IO;

namespace System.Net.Cache
{
	// Token: 0x0200031A RID: 794
	internal abstract class BaseWrapperStream : Stream, IRequestLifetimeTracker
	{
		// Token: 0x170006ED RID: 1773
		// (get) Token: 0x06001C3F RID: 7231 RVA: 0x00086502 File Offset: 0x00084702
		protected Stream WrappedStream
		{
			get
			{
				return this.m_WrappedStream;
			}
		}

		// Token: 0x06001C40 RID: 7232 RVA: 0x0008650A File Offset: 0x0008470A
		public BaseWrapperStream(Stream wrappedStream)
		{
			this.m_WrappedStream = wrappedStream;
		}

		// Token: 0x06001C41 RID: 7233 RVA: 0x0008651C File Offset: 0x0008471C
		public void TrackRequestLifetime(long requestStartTimestamp)
		{
			IRequestLifetimeTracker requestLifetimeTracker = this.m_WrappedStream as IRequestLifetimeTracker;
			requestLifetimeTracker.TrackRequestLifetime(requestStartTimestamp);
		}

		// Token: 0x04001B76 RID: 7030
		private Stream m_WrappedStream;
	}
}
