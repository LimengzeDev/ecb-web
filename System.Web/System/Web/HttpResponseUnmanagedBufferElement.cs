using System;
using System.Text;
using System.Threading;
using System.Web.Hosting;
using System.Web.Util;

namespace System.Web
{
	// Token: 0x020000C4 RID: 196
	internal sealed class HttpResponseUnmanagedBufferElement : HttpBaseMemoryResponseBufferElement, IHttpResponseElement
	{
		// Token: 0x06000D6F RID: 3439 RVA: 0x00025898 File Offset: 0x00023A98
		static HttpResponseUnmanagedBufferElement()
		{
			if (HttpRuntime.UseIntegratedPipeline)
			{
				HttpResponseUnmanagedBufferElement.s_Pool = UnsafeIISMethods.MgdGetBufferPool(BufferingParams.INTEGRATED_MODE_BUFFER_SIZE);
				return;
			}
			HttpResponseUnmanagedBufferElement.s_Pool = UnsafeNativeMethods.BufferPoolGetPool(31744, 64);
		}

		// Token: 0x06000D70 RID: 3440 RVA: 0x000258C4 File Offset: 0x00023AC4
		internal HttpResponseUnmanagedBufferElement()
		{
			if (HttpRuntime.UseIntegratedPipeline)
			{
				this._data = UnsafeIISMethods.MgdGetBuffer(HttpResponseUnmanagedBufferElement.s_Pool);
				this._size = BufferingParams.INTEGRATED_MODE_BUFFER_SIZE;
			}
			else
			{
				this._data = UnsafeNativeMethods.BufferPoolGetBuffer(HttpResponseUnmanagedBufferElement.s_Pool);
				this._size = 31744;
			}
			if (this._data == IntPtr.Zero)
			{
				throw new OutOfMemoryException();
			}
			this._free = this._size;
			this._recycle = true;
		}

		// Token: 0x06000D71 RID: 3441 RVA: 0x00025944 File Offset: 0x00023B44
		protected override void Finalize()
		{
			try
			{
				IntPtr intPtr = Interlocked.Exchange(ref this._data, IntPtr.Zero);
				if (intPtr != IntPtr.Zero)
				{
					if (HttpRuntime.UseIntegratedPipeline)
					{
						UnsafeIISMethods.MgdReturnBuffer(intPtr);
					}
					else
					{
						UnsafeNativeMethods.BufferPoolReleaseBuffer(intPtr);
					}
				}
			}
			finally
			{
				base.Finalize();
			}
		}

		// Token: 0x06000D72 RID: 3442 RVA: 0x000259A0 File Offset: 0x00023BA0
		internal override HttpResponseBufferElement Clone()
		{
			int num = this._size - this._free;
			byte[] array = new byte[num];
			Misc.CopyMemory(this._data, 0, array, 0, num);
			return new HttpResponseBufferElement(array, num);
		}

		// Token: 0x06000D73 RID: 3443 RVA: 0x000259D8 File Offset: 0x00023BD8
		internal override void Recycle()
		{
			if (this._recycle)
			{
				this.ForceRecycle();
			}
		}

		// Token: 0x06000D74 RID: 3444 RVA: 0x000259E8 File Offset: 0x00023BE8
		private void ForceRecycle()
		{
			IntPtr intPtr = Interlocked.Exchange(ref this._data, IntPtr.Zero);
			if (intPtr != IntPtr.Zero)
			{
				this._free = 0;
				this._recycle = false;
				if (HttpRuntime.UseIntegratedPipeline)
				{
					UnsafeIISMethods.MgdReturnBuffer(intPtr);
				}
				else
				{
					UnsafeNativeMethods.BufferPoolReleaseBuffer(intPtr);
				}
				GC.SuppressFinalize(this);
			}
		}

		// Token: 0x06000D75 RID: 3445 RVA: 0x00025A40 File Offset: 0x00023C40
		internal override int Append(byte[] data, int offset, int size)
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

		// Token: 0x06000D76 RID: 3446 RVA: 0x00025A98 File Offset: 0x00023C98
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

		// Token: 0x06000D77 RID: 3447 RVA: 0x00025AEF File Offset: 0x00023CEF
		internal void AdjustSize(int size)
		{
			this._free -= size;
		}

		// Token: 0x06000D78 RID: 3448 RVA: 0x00025B00 File Offset: 0x00023D00
		internal override void AppendEncodedChars(char[] data, int offset, int size, Encoder encoder, bool flushEncoder)
		{
			int num = HttpResponseUnmanagedBufferElement.UnsafeAppendEncodedChars(data, offset, size, this._data, this._size - this._free, this._free, encoder, flushEncoder);
			this._free -= num;
		}

		// Token: 0x06000D79 RID: 3449 RVA: 0x00025B44 File Offset: 0x00023D44
		private unsafe static int UnsafeAppendEncodedChars(char[] src, int srcOffset, int srcSize, IntPtr dest, int destOffset, int destSize, Encoder encoder, bool flushEncoder)
		{
			byte* bytes = (byte*)((void*)dest) + destOffset;
			int bytes2;
			fixed (char* ptr = src)
			{
				bytes2 = encoder.GetBytes(ptr + srcOffset, srcSize, bytes, destSize, flushEncoder);
			}
			return bytes2;
		}

		// Token: 0x06000D7A RID: 3450 RVA: 0x00025853 File Offset: 0x00023A53
		long IHttpResponseElement.GetSize()
		{
			return (long)(this._size - this._free);
		}

		// Token: 0x06000D7B RID: 3451 RVA: 0x00025B90 File Offset: 0x00023D90
		byte[] IHttpResponseElement.GetBytes()
		{
			int num = this._size - this._free;
			if (num > 0)
			{
				byte[] array = new byte[num];
				Misc.CopyMemory(this._data, 0, array, 0, num);
				return array;
			}
			return null;
		}

		// Token: 0x06000D7C RID: 3452 RVA: 0x00025BC8 File Offset: 0x00023DC8
		void IHttpResponseElement.Send(HttpWorkerRequest wr)
		{
			int num = this._size - this._free;
			if (num > 0)
			{
				wr.SendResponseFromMemory(this._data, num, true);
			}
		}

		// Token: 0x170004CE RID: 1230
		// (get) Token: 0x06000D7D RID: 3453 RVA: 0x00025BF8 File Offset: 0x00023DF8
		internal unsafe IntPtr FreeLocation
		{
			get
			{
				int num = this._size - this._free;
				byte* ptr = (byte*)this._data.ToPointer();
				ptr += num;
				return new IntPtr((void*)ptr);
			}
		}

		// Token: 0x040004F9 RID: 1273
		private IntPtr _data;

		// Token: 0x040004FA RID: 1274
		private static IntPtr s_Pool;
	}
}
