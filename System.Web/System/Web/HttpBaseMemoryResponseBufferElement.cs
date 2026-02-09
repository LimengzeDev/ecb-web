using System;
using System.Text;

namespace System.Web
{
	// Token: 0x020000C2 RID: 194
	internal abstract class HttpBaseMemoryResponseBufferElement
	{
		// Token: 0x170004CD RID: 1229
		// (get) Token: 0x06000D5E RID: 3422 RVA: 0x000256FA File Offset: 0x000238FA
		internal int FreeBytes
		{
			get
			{
				return this._free;
			}
		}

		// Token: 0x06000D5F RID: 3423 RVA: 0x00025702 File Offset: 0x00023902
		internal void DisableRecycling()
		{
			this._recycle = false;
		}

		// Token: 0x06000D60 RID: 3424
		internal abstract void Recycle();

		// Token: 0x06000D61 RID: 3425
		internal abstract HttpResponseBufferElement Clone();

		// Token: 0x06000D62 RID: 3426
		internal abstract int Append(byte[] data, int offset, int size);

		// Token: 0x06000D63 RID: 3427
		internal abstract int Append(IntPtr data, int offset, int size);

		// Token: 0x06000D64 RID: 3428
		internal abstract void AppendEncodedChars(char[] data, int offset, int size, Encoder encoder, bool flushEncoder);

		// Token: 0x040004F5 RID: 1269
		protected int _size;

		// Token: 0x040004F6 RID: 1270
		protected int _free;

		// Token: 0x040004F7 RID: 1271
		protected bool _recycle;
	}
}
