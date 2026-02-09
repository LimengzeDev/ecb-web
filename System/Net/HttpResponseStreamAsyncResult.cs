using System;
using System.Runtime.InteropServices;
using System.Threading;

namespace System.Net
{
	// Token: 0x020001C0 RID: 448
	internal class HttpResponseStreamAsyncResult : LazyAsyncResult
	{
		// Token: 0x170003D6 RID: 982
		// (get) Token: 0x06001198 RID: 4504 RVA: 0x0005FB18 File Offset: 0x0005DD18
		internal ushort dataChunkCount
		{
			get
			{
				if (this.m_DataChunks == null)
				{
					return 0;
				}
				return (ushort)this.m_DataChunks.Length;
			}
		}

		// Token: 0x170003D7 RID: 983
		// (get) Token: 0x06001199 RID: 4505 RVA: 0x0005FB2D File Offset: 0x0005DD2D
		internal unsafe UnsafeNclNativeMethods.HttpApi.HTTP_DATA_CHUNK* pDataChunks
		{
			get
			{
				if (this.m_DataChunks == null)
				{
					return null;
				}
				return (UnsafeNclNativeMethods.HttpApi.HTTP_DATA_CHUNK*)((void*)Marshal.UnsafeAddrOfPinnedArrayElement(this.m_DataChunks, 0));
			}
		}

		// Token: 0x0600119A RID: 4506 RVA: 0x0005FB4B File Offset: 0x0005DD4B
		internal HttpResponseStreamAsyncResult(object asyncObject, object userState, AsyncCallback callback) : base(asyncObject, userState, callback)
		{
		}

		// Token: 0x0600119B RID: 4507 RVA: 0x0005FB58 File Offset: 0x0005DD58
		internal unsafe HttpResponseStreamAsyncResult(object asyncObject, object userState, AsyncCallback callback, byte[] buffer, int offset, int size, bool chunked, bool sentHeaders) : base(asyncObject, userState, callback)
		{
			this.m_SentHeaders = sentHeaders;
			Overlapped overlapped = new Overlapped();
			overlapped.AsyncResult = this;
			if (size == 0)
			{
				this.m_DataChunks = null;
				this.m_pOverlapped = overlapped.Pack(HttpResponseStreamAsyncResult.s_IOCallback, null);
				return;
			}
			this.m_DataChunks = new UnsafeNclNativeMethods.HttpApi.HTTP_DATA_CHUNK[chunked ? 3 : 1];
			object[] array = new object[1 + this.m_DataChunks.Length];
			array[this.m_DataChunks.Length] = this.m_DataChunks;
			int num = 0;
			byte[] array2 = null;
			if (chunked)
			{
				array2 = ConnectStream.GetChunkHeader(size, out num);
				this.m_DataChunks[0] = default(UnsafeNclNativeMethods.HttpApi.HTTP_DATA_CHUNK);
				this.m_DataChunks[0].DataChunkType = UnsafeNclNativeMethods.HttpApi.HTTP_DATA_CHUNK_TYPE.HttpDataChunkFromMemory;
				this.m_DataChunks[0].BufferLength = (uint)(array2.Length - num);
				array[0] = array2;
				this.m_DataChunks[1] = default(UnsafeNclNativeMethods.HttpApi.HTTP_DATA_CHUNK);
				this.m_DataChunks[1].DataChunkType = UnsafeNclNativeMethods.HttpApi.HTTP_DATA_CHUNK_TYPE.HttpDataChunkFromMemory;
				this.m_DataChunks[1].BufferLength = (uint)size;
				array[1] = buffer;
				this.m_DataChunks[2] = default(UnsafeNclNativeMethods.HttpApi.HTTP_DATA_CHUNK);
				this.m_DataChunks[2].DataChunkType = UnsafeNclNativeMethods.HttpApi.HTTP_DATA_CHUNK_TYPE.HttpDataChunkFromMemory;
				this.m_DataChunks[2].BufferLength = (uint)NclConstants.CRLF.Length;
				array[2] = NclConstants.CRLF;
			}
			else
			{
				this.m_DataChunks[0] = default(UnsafeNclNativeMethods.HttpApi.HTTP_DATA_CHUNK);
				this.m_DataChunks[0].DataChunkType = UnsafeNclNativeMethods.HttpApi.HTTP_DATA_CHUNK_TYPE.HttpDataChunkFromMemory;
				this.m_DataChunks[0].BufferLength = (uint)size;
				array[0] = buffer;
			}
			this.m_pOverlapped = overlapped.Pack(HttpResponseStreamAsyncResult.s_IOCallback, array);
			if (chunked)
			{
				this.m_DataChunks[0].pBuffer = (byte*)((void*)Marshal.UnsafeAddrOfPinnedArrayElement(array2, num));
				this.m_DataChunks[1].pBuffer = (byte*)((void*)Marshal.UnsafeAddrOfPinnedArrayElement(buffer, offset));
				this.m_DataChunks[2].pBuffer = (byte*)((void*)Marshal.UnsafeAddrOfPinnedArrayElement(NclConstants.CRLF, 0));
				return;
			}
			this.m_DataChunks[0].pBuffer = (byte*)((void*)Marshal.UnsafeAddrOfPinnedArrayElement(buffer, offset));
		}

		// Token: 0x0600119C RID: 4508 RVA: 0x0005FD78 File Offset: 0x0005DF78
		internal void IOCompleted(uint errorCode, uint numBytes)
		{
			HttpResponseStreamAsyncResult.IOCompleted(this, errorCode, numBytes);
		}

		// Token: 0x0600119D RID: 4509 RVA: 0x0005FD84 File Offset: 0x0005DF84
		private unsafe static void IOCompleted(HttpResponseStreamAsyncResult asyncResult, uint errorCode, uint numBytes)
		{
			object result = null;
			try
			{
				if (errorCode != 0U && errorCode != 38U)
				{
					asyncResult.ErrorCode = (int)errorCode;
					result = new HttpListenerException((int)errorCode);
				}
				else if (asyncResult.m_DataChunks == null)
				{
					result = 0U;
					if (Logging.On)
					{
						Logging.Dump(Logging.HttpListener, asyncResult, "Callback", IntPtr.Zero, 0);
					}
				}
				else
				{
					result = ((asyncResult.m_DataChunks.Length == 1) ? asyncResult.m_DataChunks[0].BufferLength : 0U);
					if (Logging.On)
					{
						for (int i = 0; i < asyncResult.m_DataChunks.Length; i++)
						{
							Logging.Dump(Logging.HttpListener, asyncResult, "Callback", (IntPtr)((void*)asyncResult.m_DataChunks[0].pBuffer), (int)asyncResult.m_DataChunks[0].BufferLength);
						}
					}
				}
			}
			catch (Exception ex)
			{
				result = ex;
			}
			asyncResult.InvokeCallback(result);
		}

		// Token: 0x0600119E RID: 4510 RVA: 0x0005FE74 File Offset: 0x0005E074
		private unsafe static void Callback(uint errorCode, uint numBytes, NativeOverlapped* nativeOverlapped)
		{
			Overlapped overlapped = Overlapped.Unpack(nativeOverlapped);
			HttpResponseStreamAsyncResult asyncResult = overlapped.AsyncResult as HttpResponseStreamAsyncResult;
			HttpResponseStreamAsyncResult.IOCompleted(asyncResult, errorCode, numBytes);
		}

		// Token: 0x0600119F RID: 4511 RVA: 0x0005FE9C File Offset: 0x0005E09C
		protected override void Cleanup()
		{
			base.Cleanup();
			if (this.m_pOverlapped != null)
			{
				Overlapped.Free(this.m_pOverlapped);
			}
		}

		// Token: 0x0400144B RID: 5195
		internal unsafe NativeOverlapped* m_pOverlapped;

		// Token: 0x0400144C RID: 5196
		private UnsafeNclNativeMethods.HttpApi.HTTP_DATA_CHUNK[] m_DataChunks;

		// Token: 0x0400144D RID: 5197
		internal bool m_SentHeaders;

		// Token: 0x0400144E RID: 5198
		private static readonly IOCompletionCallback s_IOCallback = new IOCompletionCallback(HttpResponseStreamAsyncResult.Callback);
	}
}
