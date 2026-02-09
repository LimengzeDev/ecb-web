using System;
using System.Text;
using System.Web.Util;

namespace System.Web
{
	// Token: 0x020000C3 RID: 195
	internal sealed class HttpResponseBufferElement : HttpBaseMemoryResponseBufferElement, IHttpResponseElement
	{
		// Token: 0x06000D66 RID: 3430 RVA: 0x0002570B File Offset: 0x0002390B
		internal HttpResponseBufferElement(byte[] data, int size)
		{
			this._data = data;
			this._size = size;
			this._free = 0;
			this._recycle = false;
		}

		// Token: 0x06000D67 RID: 3431 RVA: 0x00025730 File Offset: 0x00023930
		internal override HttpResponseBufferElement Clone()
		{
			int num = this._size - this._free;
			byte[] array = new byte[num];
			Buffer.BlockCopy(this._data, 0, array, 0, num);
			return new HttpResponseBufferElement(array, num);
		}

		// Token: 0x06000D68 RID: 3432 RVA: 0x00003A85 File Offset: 0x00001C85
		internal override void Recycle()
		{
		}

		// Token: 0x06000D69 RID: 3433 RVA: 0x00025768 File Offset: 0x00023968
		internal override int Append(byte[] data, int offset, int size)
		{
			if (this._free == 0 || size == 0)
			{
				return 0;
			}
			int num = (this._free >= size) ? size : this._free;
			Buffer.BlockCopy(data, offset, this._data, this._size - this._free, num);
			this._free -= num;
			return num;
		}

		// Token: 0x06000D6A RID: 3434 RVA: 0x000257C0 File Offset: 0x000239C0
		internal override int Append(IntPtr data, int offset, int size)
		{
			if (this._free == 0 || size == 0)
			{
				return 0;
			}
			int num = (this._free >= size) ? size : this._free;
			Misc.CopyMemory(data, offset, this._data, this._size - this._free, num);
			this._free -= num;
			return num;
		}

		// Token: 0x06000D6B RID: 3435 RVA: 0x00025818 File Offset: 0x00023A18
		internal override void AppendEncodedChars(char[] data, int offset, int size, Encoder encoder, bool flushEncoder)
		{
			int bytes = encoder.GetBytes(data, offset, size, this._data, this._size - this._free, flushEncoder);
			this._free -= bytes;
		}

		// Token: 0x06000D6C RID: 3436 RVA: 0x00025853 File Offset: 0x00023A53
		long IHttpResponseElement.GetSize()
		{
			return (long)(this._size - this._free);
		}

		// Token: 0x06000D6D RID: 3437 RVA: 0x00025863 File Offset: 0x00023A63
		byte[] IHttpResponseElement.GetBytes()
		{
			return this._data;
		}

		// Token: 0x06000D6E RID: 3438 RVA: 0x0002586C File Offset: 0x00023A6C
		void IHttpResponseElement.Send(HttpWorkerRequest wr)
		{
			int num = this._size - this._free;
			if (num > 0)
			{
				wr.SendResponseFromMemory(this._data, num);
			}
		}

		// Token: 0x040004F8 RID: 1272
		private byte[] _data;
	}
}
