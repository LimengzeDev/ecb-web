using System;
using System.Runtime.InteropServices;
using System.Security;
using System.Threading;

namespace System.IO.Compression
{
	// Token: 0x02000421 RID: 1057
	internal class DeflaterZLib : IDeflater, IDisposable
	{
		// Token: 0x0600277D RID: 10109 RVA: 0x000B59D1 File Offset: 0x000B3BD1
		internal DeflaterZLib() : this(CompressionLevel.Optimal)
		{
		}

		// Token: 0x0600277E RID: 10110 RVA: 0x000B59DC File Offset: 0x000B3BDC
		internal DeflaterZLib(CompressionLevel compressionLevel)
		{
			ZLibNative.CompressionLevel compressionLevel2;
			int windowBits;
			int memLevel;
			ZLibNative.CompressionStrategy strategy;
			switch (compressionLevel)
			{
			case CompressionLevel.Optimal:
				compressionLevel2 = (ZLibNative.CompressionLevel)6;
				windowBits = -15;
				memLevel = 8;
				strategy = ZLibNative.CompressionStrategy.DefaultStrategy;
				break;
			case CompressionLevel.Fastest:
				compressionLevel2 = ZLibNative.CompressionLevel.BestSpeed;
				windowBits = -15;
				memLevel = 8;
				strategy = ZLibNative.CompressionStrategy.DefaultStrategy;
				break;
			case CompressionLevel.NoCompression:
				compressionLevel2 = ZLibNative.CompressionLevel.NoCompression;
				windowBits = -15;
				memLevel = 7;
				strategy = ZLibNative.CompressionStrategy.DefaultStrategy;
				break;
			default:
				throw new ArgumentOutOfRangeException("compressionLevel");
			}
			this._isDisposed = false;
			this.DeflateInit(compressionLevel2, windowBits, memLevel, strategy);
		}

		// Token: 0x0600277F RID: 10111 RVA: 0x000B5A4C File Offset: 0x000B3C4C
		~DeflaterZLib()
		{
			if (!Environment.HasShutdownStarted)
			{
				this.Dispose(false);
			}
		}

		// Token: 0x06002780 RID: 10112 RVA: 0x000B5A84 File Offset: 0x000B3C84
		void IDisposable.Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x06002781 RID: 10113 RVA: 0x000B5A93 File Offset: 0x000B3C93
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

		// Token: 0x06002782 RID: 10114 RVA: 0x000B5AC5 File Offset: 0x000B3CC5
		private bool NeedsInput()
		{
			return ((IDeflater)this).NeedsInput();
		}

		// Token: 0x06002783 RID: 10115 RVA: 0x000B5ACD File Offset: 0x000B3CCD
		[SecuritySafeCritical]
		bool IDeflater.NeedsInput()
		{
			return this._zlibStream.AvailIn == 0U;
		}

		// Token: 0x06002784 RID: 10116 RVA: 0x000B5AE0 File Offset: 0x000B3CE0
		[SecuritySafeCritical]
		void IDeflater.SetInput(byte[] inputBuffer, int startIndex, int count)
		{
			if (count == 0)
			{
				return;
			}
			object obj = this.syncLock;
			lock (obj)
			{
				this._inputBufferHandle = GCHandle.Alloc(inputBuffer, GCHandleType.Pinned);
				this._isValid = 1;
				this._zlibStream.NextIn = this._inputBufferHandle.AddrOfPinnedObject() + startIndex;
				this._zlibStream.AvailIn = (uint)count;
			}
		}

		// Token: 0x06002785 RID: 10117 RVA: 0x000B5B5C File Offset: 0x000B3D5C
		[SecuritySafeCritical]
		int IDeflater.GetDeflateOutput(byte[] outputBuffer)
		{
			int result;
			try
			{
				int num;
				this.ReadDeflateOutput(outputBuffer, ZLibNative.FlushCode.NoFlush, out num);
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

		// Token: 0x06002786 RID: 10118 RVA: 0x000B5BAC File Offset: 0x000B3DAC
		private unsafe ZLibNative.ErrorCode ReadDeflateOutput(byte[] outputBuffer, ZLibNative.FlushCode flushCode, out int bytesRead)
		{
			object obj = this.syncLock;
			ZLibNative.ErrorCode result;
			lock (obj)
			{
				fixed (byte* ptr = outputBuffer)
				{
					this._zlibStream.NextOut = (IntPtr)((void*)ptr);
					this._zlibStream.AvailOut = (uint)outputBuffer.Length;
					ZLibNative.ErrorCode errorCode = this.Deflate(flushCode);
					bytesRead = outputBuffer.Length - (int)this._zlibStream.AvailOut;
					result = errorCode;
				}
			}
			return result;
		}

		// Token: 0x06002787 RID: 10119 RVA: 0x000B5C40 File Offset: 0x000B3E40
		bool IDeflater.Finish(byte[] outputBuffer, out int bytesRead)
		{
			ZLibNative.ErrorCode errorCode = this.ReadDeflateOutput(outputBuffer, ZLibNative.FlushCode.Finish, out bytesRead);
			return errorCode == ZLibNative.ErrorCode.StreamEnd;
		}

		// Token: 0x06002788 RID: 10120 RVA: 0x000B5C5C File Offset: 0x000B3E5C
		private void DeallocateInputBufferHandle()
		{
			object obj = this.syncLock;
			lock (obj)
			{
				this._zlibStream.AvailIn = 0U;
				this._zlibStream.NextIn = ZLibNative.ZNullPtr;
				if (Interlocked.Exchange(ref this._isValid, 0) != 0)
				{
					this._inputBufferHandle.Free();
				}
			}
		}

		// Token: 0x06002789 RID: 10121 RVA: 0x000B5CCC File Offset: 0x000B3ECC
		[SecuritySafeCritical]
		private void DeflateInit(ZLibNative.CompressionLevel compressionLevel, int windowBits, int memLevel, ZLibNative.CompressionStrategy strategy)
		{
			ZLibNative.ErrorCode zlibErrorCode;
			try
			{
				zlibErrorCode = ZLibNative.CreateZLibStreamForDeflate(out this._zlibStream, compressionLevel, windowBits, memLevel, strategy);
			}
			catch (Exception inner)
			{
				throw new ZLibException(SR.GetString("ZLibErrorDLLLoadError"), inner);
			}
			switch (zlibErrorCode)
			{
			case ZLibNative.ErrorCode.VersionError:
				throw new ZLibException(SR.GetString("ZLibErrorVersionMismatch"), "deflateInit2_", (int)zlibErrorCode, this._zlibStream.GetErrorMessage());
			case ZLibNative.ErrorCode.MemError:
				throw new ZLibException(SR.GetString("ZLibErrorNotEnoughMemory"), "deflateInit2_", (int)zlibErrorCode, this._zlibStream.GetErrorMessage());
			case ZLibNative.ErrorCode.StreamError:
				throw new ZLibException(SR.GetString("ZLibErrorIncorrectInitParameters"), "deflateInit2_", (int)zlibErrorCode, this._zlibStream.GetErrorMessage());
			case ZLibNative.ErrorCode.Ok:
				return;
			}
			throw new ZLibException(SR.GetString("ZLibErrorUnexpected"), "deflateInit2_", (int)zlibErrorCode, this._zlibStream.GetErrorMessage());
		}

		// Token: 0x0600278A RID: 10122 RVA: 0x000B5DBC File Offset: 0x000B3FBC
		[SecuritySafeCritical]
		private ZLibNative.ErrorCode Deflate(ZLibNative.FlushCode flushCode)
		{
			ZLibNative.ErrorCode errorCode;
			try
			{
				errorCode = this._zlibStream.Deflate(flushCode);
			}
			catch (Exception inner)
			{
				throw new ZLibException(SR.GetString("ZLibErrorDLLLoadError"), inner);
			}
			switch (errorCode)
			{
			case ZLibNative.ErrorCode.BufError:
				return errorCode;
			case ZLibNative.ErrorCode.StreamError:
				throw new ZLibException(SR.GetString("ZLibErrorInconsistentStream"), "deflate", (int)errorCode, this._zlibStream.GetErrorMessage());
			case ZLibNative.ErrorCode.Ok:
			case ZLibNative.ErrorCode.StreamEnd:
				return errorCode;
			}
			throw new ZLibException(SR.GetString("ZLibErrorUnexpected"), "deflate", (int)errorCode, this._zlibStream.GetErrorMessage());
		}

		// Token: 0x0400215F RID: 8543
		private ZLibNative.ZLibStreamHandle _zlibStream;

		// Token: 0x04002160 RID: 8544
		private GCHandle _inputBufferHandle;

		// Token: 0x04002161 RID: 8545
		private bool _isDisposed;

		// Token: 0x04002162 RID: 8546
		private int _isValid;

		// Token: 0x04002163 RID: 8547
		private readonly object syncLock = new object();
	}
}
