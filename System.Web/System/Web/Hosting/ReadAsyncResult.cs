using System;
using System.Web.Util;

namespace System.Web.Hosting
{
	// Token: 0x020007E6 RID: 2022
	internal class ReadAsyncResult : AsyncResultBase
	{
		// Token: 0x06006089 RID: 24713 RVA: 0x0014D854 File Offset: 0x0014BA54
		internal ReadAsyncResult(AsyncCallback cb, object state, byte[] buffer, int offset, int count, bool updatePerfCounter) : base(cb, state)
		{
			this._buffer = buffer;
			this._offset = offset;
			this._count = count;
			this._updatePerfCounter = updatePerfCounter;
		}

		// Token: 0x0600608A RID: 24714 RVA: 0x0014D87D File Offset: 0x0014BA7D
		internal override void Complete(int bytesRead, int hresult, IntPtr pbAsyncReceiveBuffer, bool synchronous)
		{
			if (this._updatePerfCounter && bytesRead > 0)
			{
				PerfCounters.IncrementCounterEx(AppPerfCounter.REQUEST_BYTES_IN, bytesRead);
			}
			if (bytesRead != 0)
			{
				this.CopyBytes(pbAsyncReceiveBuffer, bytesRead);
			}
			this._bytesRead = bytesRead;
			base.Complete(hresult, synchronous);
		}

		// Token: 0x0600608B RID: 24715 RVA: 0x0014D8B0 File Offset: 0x0014BAB0
		private unsafe void CopyBytes(IntPtr pbAsyncReceiveBuffer, int bytesRead)
		{
			byte* src = (byte*)((void*)pbAsyncReceiveBuffer);
			fixed (byte* buffer = this._buffer)
			{
				StringUtil.memcpyimpl(src, buffer + this._offset, bytesRead);
			}
		}

		// Token: 0x17001B83 RID: 7043
		// (get) Token: 0x0600608C RID: 24716 RVA: 0x0014D8F3 File Offset: 0x0014BAF3
		// (set) Token: 0x0600608D RID: 24717 RVA: 0x0014D8FB File Offset: 0x0014BAFB
		internal int BytesRead
		{
			get
			{
				return this._bytesRead;
			}
			set
			{
				this._bytesRead = value;
			}
		}

		// Token: 0x04003256 RID: 12886
		private int _bytesRead;

		// Token: 0x04003257 RID: 12887
		private byte[] _buffer;

		// Token: 0x04003258 RID: 12888
		private int _offset;

		// Token: 0x04003259 RID: 12889
		private int _count;

		// Token: 0x0400325A RID: 12890
		private bool _updatePerfCounter;
	}
}
