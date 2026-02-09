using System;
using System.Runtime.InteropServices;
using System.Security;
using System.Threading;

namespace System.IO.Compression
{
	// Token: 0x02000422 RID: 1058
	internal class InflaterZlib : IInflater, IDisposable
	{
		// Token: 0x0600278B RID: 10123 RVA: 0x000B5E68 File Offset: 0x000B4068
		internal InflaterZlib(int windowBits)
		{
			this._finished = false;
			this._isDisposed = false;
			this.InflateInit(windowBits);
		}

		// Token: 0x170009C2 RID: 2498
		// (get) Token: 0x0600278C RID: 10124 RVA: 0x000B5E90 File Offset: 0x000B4090
		public int AvailableOutput
		{
			get
			{
				return (int)this._zlibStream.AvailOut;
			}
		}

		// Token: 0x0600278D RID: 10125 RVA: 0x000B5E9D File Offset: 0x000B409D
		public bool Finished()
		{
			return this._finished;
		}

		// Token: 0x0600278E RID: 10126 RVA: 0x000B5EA8 File Offset: 0x000B40A8
		public int Inflate(byte[] bytes, int offset, int length)
		{
			if (length == 0)
			{
				return 0;
			}
			int result;
			try
			{
				int num;
				ZLibNative.ErrorCode errorCode = this.ReadInflateOutput(bytes, offset, length, ZLibNative.FlushCode.NoFlush, out num);
				if (errorCode == ZLibNative.ErrorCode.StreamEnd)
				{
					this._finished = true;
				}
				result = num;
			}
			finally
			{
				if (this._zlibStream.AvailIn == 0U && this._inputBufferHandle.IsAllocated)
				{
					this.DeallocateInputBufferHandle();
				}
			}
			return result;
		}

		// Token: 0x0600278F RID: 10127 RVA: 0x000B5F0C File Offset: 0x000B410C
		public bool NeedsInput()
		{
			return this._zlibStream.AvailIn == 0U;
		}

		// Token: 0x06002790 RID: 10128 RVA: 0x000B5F1C File Offset: 0x000B411C
		public void SetInput(byte[] inputBuffer, int startIndex, int count)
		{
			if (count == 0)
			{
				return;
			}
			object syncLock = this._syncLock;
			lock (syncLock)
			{
				this._inputBufferHandle = GCHandle.Alloc(inputBuffer, GCHandleType.Pinned);
				this._isValid = 1;
				this._zlibStream.NextIn = this._inputBufferHandle.AddrOfPinnedObject() + startIndex;
				this._zlibStream.AvailIn = (uint)count;
				this._finished = false;
			}
		}

		// Token: 0x06002791 RID: 10129 RVA: 0x000B5FA0 File Offset: 0x000B41A0
		[SecuritySafeCritical]
		protected virtual void Dispose(bool disposing)
		{
			if (!this._isDisposed)
			{
				if (disposing)
				{
					this._zlibStream.Dispose();
				}
				if (this._inputBufferHandle.IsAllocated)
				{
					this.DeallocateInputBufferHandle();
				}
				this._isDisposed = true;
			}
		}

		// Token: 0x06002792 RID: 10130 RVA: 0x000B5FD2 File Offset: 0x000B41D2
		void IDisposable.Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x06002793 RID: 10131 RVA: 0x000B5FE4 File Offset: 0x000B41E4
		~InflaterZlib()
		{
			if (!Environment.HasShutdownStarted)
			{
				this.Dispose(false);
			}
		}

		// Token: 0x06002794 RID: 10132 RVA: 0x000B601C File Offset: 0x000B421C
		[SecuritySafeCritical]
		private void InflateInit(int windowBits)
		{
			ZLibNative.ErrorCode zlibErrorCode;
			try
			{
				zlibErrorCode = ZLibNative.CreateZLibStreamForInflate(out this._zlibStream, windowBits);
			}
			catch (Exception inner)
			{
				throw new ZLibException(SR.GetString("ZLibErrorDLLLoadError"), inner);
			}
			switch (zlibErrorCode)
			{
			case ZLibNative.ErrorCode.VersionError:
				throw new ZLibException(SR.GetString("ZLibErrorVersionMismatch"), "inflateInit2_", (int)zlibErrorCode, this._zlibStream.GetErrorMessage());
			case ZLibNative.ErrorCode.MemError:
				throw new ZLibException(SR.GetString("ZLibErrorNotEnoughMemory"), "inflateInit2_", (int)zlibErrorCode, this._zlibStream.GetErrorMessage());
			case ZLibNative.ErrorCode.StreamError:
				throw new ZLibException(SR.GetString("ZLibErrorIncorrectInitParameters"), "inflateInit2_", (int)zlibErrorCode, this._zlibStream.GetErrorMessage());
			case ZLibNative.ErrorCode.Ok:
				return;
			}
			throw new ZLibException(SR.GetString("ZLibErrorUnexpected"), "inflateInit2_", (int)zlibErrorCode, this._zlibStream.GetErrorMessage());
		}

		// Token: 0x06002795 RID: 10133 RVA: 0x000B6108 File Offset: 0x000B4308
		private unsafe ZLibNative.ErrorCode ReadInflateOutput(byte[] outputBuffer, int offset, int length, ZLibNative.FlushCode flushCode, out int bytesRead)
		{
			object syncLock = this._syncLock;
			ZLibNative.ErrorCode result;
			lock (syncLock)
			{
				fixed (byte* ptr = outputBuffer)
				{
					this._zlibStream.NextOut = (IntPtr)((void*)ptr) + offset;
					this._zlibStream.AvailOut = (uint)length;
					ZLibNative.ErrorCode errorCode = this.Inflate(flushCode);
					bytesRead = length - (int)this._zlibStream.AvailOut;
					result = errorCode;
				}
			}
			return result;
		}

		// Token: 0x06002796 RID: 10134 RVA: 0x000B61A0 File Offset: 0x000B43A0
		[SecuritySafeCritical]
		private ZLibNative.ErrorCode Inflate(ZLibNative.FlushCode flushCode)
		{
			ZLibNative.ErrorCode errorCode;
			try
			{
				errorCode = this._zlibStream.Inflate(flushCode);
			}
			catch (Exception inner)
			{
				throw new ZLibException(SR.GetString("ZLibErrorDLLLoadError"), inner);
			}
			switch (errorCode)
			{
			case ZLibNative.ErrorCode.BufError:
				return errorCode;
			case ZLibNative.ErrorCode.MemError:
				throw new ZLibException(SR.GetString("ZLibErrorNotEnoughMemory"), "inflate_", (int)errorCode, this._zlibStream.GetErrorMessage());
			case ZLibNative.ErrorCode.DataError:
				throw new InvalidDataException(SR.GetString("GenericInvalidData"));
			case ZLibNative.ErrorCode.StreamError:
				throw new ZLibException(SR.GetString("ZLibErrorInconsistentStream"), "inflate_", (int)errorCode, this._zlibStream.GetErrorMessage());
			case ZLibNative.ErrorCode.Ok:
			case ZLibNative.ErrorCode.StreamEnd:
				return errorCode;
			}
			throw new ZLibException(SR.GetString("ZLibErrorUnexpected"), "inflate_", (int)errorCode, this._zlibStream.GetErrorMessage());
		}

		// Token: 0x06002797 RID: 10135 RVA: 0x000B627C File Offset: 0x000B447C
		private void DeallocateInputBufferHandle()
		{
			object syncLock = this._syncLock;
			lock (syncLock)
			{
				this._zlibStream.AvailIn = 0U;
				this._zlibStream.NextIn = ZLibNative.ZNullPtr;
				if (Interlocked.Exchange(ref this._isValid, 0) != 0)
				{
					this._inputBufferHandle.Free();
				}
			}
		}

		// Token: 0x04002164 RID: 8548
		private bool _finished;

		// Token: 0x04002165 RID: 8549
		private bool _isDisposed;

		// Token: 0x04002166 RID: 8550
		private ZLibNative.ZLibStreamHandle _zlibStream;

		// Token: 0x04002167 RID: 8551
		private GCHandle _inputBufferHandle;

		// Token: 0x04002168 RID: 8552
		private readonly object _syncLock = new object();

		// Token: 0x04002169 RID: 8553
		private int _isValid;
	}
}
