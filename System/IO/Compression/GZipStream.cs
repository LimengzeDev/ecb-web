using System;
using System.Security.Permissions;

namespace System.IO.Compression
{
	// Token: 0x0200042D RID: 1069
	[__DynamicallyInvokable]
	public class GZipStream : Stream
	{
		// Token: 0x0600280D RID: 10253 RVA: 0x000B7F59 File Offset: 0x000B6159
		[__DynamicallyInvokable]
		public GZipStream(Stream stream, CompressionMode mode) : this(stream, mode, false)
		{
		}

		// Token: 0x0600280E RID: 10254 RVA: 0x000B7F64 File Offset: 0x000B6164
		[__DynamicallyInvokable]
		public GZipStream(Stream stream, CompressionMode mode, bool leaveOpen)
		{
			if (mode == CompressionMode.Decompress)
			{
				this.deflateStream = new DeflateStream(stream, leaveOpen, new GZipDecoder());
				return;
			}
			this.deflateStream = new DeflateStream(stream, mode, leaveOpen);
			this.deflateStream.SetFileFormatWriter(new GZipFormatter());
		}

		// Token: 0x0600280F RID: 10255 RVA: 0x000B7FA0 File Offset: 0x000B61A0
		[__DynamicallyInvokable]
		public GZipStream(Stream stream, CompressionLevel compressionLevel) : this(stream, compressionLevel, false)
		{
		}

		// Token: 0x06002810 RID: 10256 RVA: 0x000B7FAB File Offset: 0x000B61AB
		[__DynamicallyInvokable]
		public GZipStream(Stream stream, CompressionLevel compressionLevel, bool leaveOpen)
		{
			this.deflateStream = new DeflateStream(stream, compressionLevel, leaveOpen);
			this.deflateStream.SetFileFormatWriter(new GZipFormatter());
		}

		// Token: 0x170009D7 RID: 2519
		// (get) Token: 0x06002811 RID: 10257 RVA: 0x000B7FD1 File Offset: 0x000B61D1
		[__DynamicallyInvokable]
		public override bool CanRead
		{
			[__DynamicallyInvokable]
			get
			{
				return this.deflateStream != null && this.deflateStream.CanRead;
			}
		}

		// Token: 0x170009D8 RID: 2520
		// (get) Token: 0x06002812 RID: 10258 RVA: 0x000B7FE8 File Offset: 0x000B61E8
		[__DynamicallyInvokable]
		public override bool CanWrite
		{
			[__DynamicallyInvokable]
			get
			{
				return this.deflateStream != null && this.deflateStream.CanWrite;
			}
		}

		// Token: 0x170009D9 RID: 2521
		// (get) Token: 0x06002813 RID: 10259 RVA: 0x000B7FFF File Offset: 0x000B61FF
		[__DynamicallyInvokable]
		public override bool CanSeek
		{
			[__DynamicallyInvokable]
			get
			{
				return this.deflateStream != null && this.deflateStream.CanSeek;
			}
		}

		// Token: 0x170009DA RID: 2522
		// (get) Token: 0x06002814 RID: 10260 RVA: 0x000B8016 File Offset: 0x000B6216
		[__DynamicallyInvokable]
		public override long Length
		{
			[__DynamicallyInvokable]
			get
			{
				throw new NotSupportedException(SR.GetString("NotSupported"));
			}
		}

		// Token: 0x170009DB RID: 2523
		// (get) Token: 0x06002815 RID: 10261 RVA: 0x000B8027 File Offset: 0x000B6227
		// (set) Token: 0x06002816 RID: 10262 RVA: 0x000B8038 File Offset: 0x000B6238
		[__DynamicallyInvokable]
		public override long Position
		{
			[__DynamicallyInvokable]
			get
			{
				throw new NotSupportedException(SR.GetString("NotSupported"));
			}
			[__DynamicallyInvokable]
			set
			{
				throw new NotSupportedException(SR.GetString("NotSupported"));
			}
		}

		// Token: 0x06002817 RID: 10263 RVA: 0x000B8049 File Offset: 0x000B6249
		[__DynamicallyInvokable]
		public override void Flush()
		{
			if (this.deflateStream == null)
			{
				throw new ObjectDisposedException(null, SR.GetString("ObjectDisposed_StreamClosed"));
			}
			this.deflateStream.Flush();
		}

		// Token: 0x06002818 RID: 10264 RVA: 0x000B806F File Offset: 0x000B626F
		[__DynamicallyInvokable]
		public override long Seek(long offset, SeekOrigin origin)
		{
			throw new NotSupportedException(SR.GetString("NotSupported"));
		}

		// Token: 0x06002819 RID: 10265 RVA: 0x000B8080 File Offset: 0x000B6280
		[__DynamicallyInvokable]
		public override void SetLength(long value)
		{
			throw new NotSupportedException(SR.GetString("NotSupported"));
		}

		// Token: 0x0600281A RID: 10266 RVA: 0x000B8091 File Offset: 0x000B6291
		[__DynamicallyInvokable]
		[HostProtection(SecurityAction.LinkDemand, ExternalThreading = true)]
		public override IAsyncResult BeginRead(byte[] array, int offset, int count, AsyncCallback asyncCallback, object asyncState)
		{
			if (this.deflateStream == null)
			{
				throw new InvalidOperationException(SR.GetString("ObjectDisposed_StreamClosed"));
			}
			return this.deflateStream.BeginRead(array, offset, count, asyncCallback, asyncState);
		}

		// Token: 0x0600281B RID: 10267 RVA: 0x000B80BD File Offset: 0x000B62BD
		[__DynamicallyInvokable]
		public override int EndRead(IAsyncResult asyncResult)
		{
			if (this.deflateStream == null)
			{
				throw new InvalidOperationException(SR.GetString("ObjectDisposed_StreamClosed"));
			}
			return this.deflateStream.EndRead(asyncResult);
		}

		// Token: 0x0600281C RID: 10268 RVA: 0x000B80E3 File Offset: 0x000B62E3
		[__DynamicallyInvokable]
		[HostProtection(SecurityAction.LinkDemand, ExternalThreading = true)]
		public override IAsyncResult BeginWrite(byte[] array, int offset, int count, AsyncCallback asyncCallback, object asyncState)
		{
			if (this.deflateStream == null)
			{
				throw new InvalidOperationException(SR.GetString("ObjectDisposed_StreamClosed"));
			}
			return this.deflateStream.BeginWrite(array, offset, count, asyncCallback, asyncState);
		}

		// Token: 0x0600281D RID: 10269 RVA: 0x000B810F File Offset: 0x000B630F
		[__DynamicallyInvokable]
		public override void EndWrite(IAsyncResult asyncResult)
		{
			if (this.deflateStream == null)
			{
				throw new InvalidOperationException(SR.GetString("ObjectDisposed_StreamClosed"));
			}
			this.deflateStream.EndWrite(asyncResult);
		}

		// Token: 0x0600281E RID: 10270 RVA: 0x000B8135 File Offset: 0x000B6335
		[__DynamicallyInvokable]
		public override int Read(byte[] array, int offset, int count)
		{
			if (this.deflateStream == null)
			{
				throw new ObjectDisposedException(null, SR.GetString("ObjectDisposed_StreamClosed"));
			}
			return this.deflateStream.Read(array, offset, count);
		}

		// Token: 0x0600281F RID: 10271 RVA: 0x000B815E File Offset: 0x000B635E
		[__DynamicallyInvokable]
		public override void Write(byte[] array, int offset, int count)
		{
			if (this.deflateStream == null)
			{
				throw new ObjectDisposedException(null, SR.GetString("ObjectDisposed_StreamClosed"));
			}
			this.deflateStream.Write(array, offset, count);
		}

		// Token: 0x06002820 RID: 10272 RVA: 0x000B8188 File Offset: 0x000B6388
		[__DynamicallyInvokable]
		protected override void Dispose(bool disposing)
		{
			try
			{
				if (disposing && this.deflateStream != null)
				{
					this.deflateStream.Close();
				}
				this.deflateStream = null;
			}
			finally
			{
				base.Dispose(disposing);
			}
		}

		// Token: 0x170009DC RID: 2524
		// (get) Token: 0x06002821 RID: 10273 RVA: 0x000B81CC File Offset: 0x000B63CC
		[__DynamicallyInvokable]
		public Stream BaseStream
		{
			[__DynamicallyInvokable]
			get
			{
				if (this.deflateStream != null)
				{
					return this.deflateStream.BaseStream;
				}
				return null;
			}
		}

		// Token: 0x040021BE RID: 8638
		private DeflateStream deflateStream;
	}
}
