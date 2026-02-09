using System;
using System.IO;
using System.Runtime.InteropServices;

namespace System.Net.Sockets
{
	// Token: 0x0200039D RID: 925
	internal class TransmitFileOverlappedAsyncResult : BaseOverlappedAsyncResult
	{
		// Token: 0x0600227E RID: 8830 RVA: 0x000A4470 File Offset: 0x000A2670
		internal TransmitFileOverlappedAsyncResult(Socket socket, object asyncState, AsyncCallback asyncCallback) : base(socket, asyncState, asyncCallback)
		{
		}

		// Token: 0x0600227F RID: 8831 RVA: 0x000A447B File Offset: 0x000A267B
		internal TransmitFileOverlappedAsyncResult(Socket socket) : base(socket)
		{
		}

		// Token: 0x06002280 RID: 8832 RVA: 0x000A4484 File Offset: 0x000A2684
		internal void SetUnmanagedStructures(byte[] preBuffer, byte[] postBuffer, FileStream fileStream, TransmitFileOptions flags, bool sync)
		{
			this.m_fileStream = fileStream;
			this.m_flags = flags;
			this.m_buffers = null;
			int num = 0;
			if (preBuffer != null && preBuffer.Length != 0)
			{
				num++;
			}
			if (postBuffer != null && postBuffer.Length != 0)
			{
				num++;
			}
			if (num != 0)
			{
				num++;
				object[] array = new object[num];
				this.m_buffers = new TransmitFileBuffers();
				array[--num] = this.m_buffers;
				if (preBuffer != null && preBuffer.Length != 0)
				{
					this.m_buffers.preBufferLength = preBuffer.Length;
					array[--num] = preBuffer;
				}
				if (postBuffer != null && postBuffer.Length != 0)
				{
					this.m_buffers.postBufferLength = postBuffer.Length;
					array[num - 1] = postBuffer;
				}
				if (sync)
				{
					base.PinUnmanagedObjects(array);
				}
				else
				{
					base.SetUnmanagedStructures(array);
				}
				if (preBuffer != null && preBuffer.Length != 0)
				{
					this.m_buffers.preBuffer = Marshal.UnsafeAddrOfPinnedArrayElement(preBuffer, 0);
				}
				if (postBuffer != null && postBuffer.Length != 0)
				{
					this.m_buffers.postBuffer = Marshal.UnsafeAddrOfPinnedArrayElement(postBuffer, 0);
					return;
				}
			}
			else if (!sync)
			{
				base.SetUnmanagedStructures(null);
			}
		}

		// Token: 0x06002281 RID: 8833 RVA: 0x000A4576 File Offset: 0x000A2776
		internal void SetUnmanagedStructures(byte[] preBuffer, byte[] postBuffer, FileStream fileStream, TransmitFileOptions flags, ref OverlappedCache overlappedCache)
		{
			base.SetupCache(ref overlappedCache);
			this.SetUnmanagedStructures(preBuffer, postBuffer, fileStream, flags, false);
		}

		// Token: 0x06002282 RID: 8834 RVA: 0x000A458C File Offset: 0x000A278C
		protected override void ForceReleaseUnmanagedStructures()
		{
			if (this.m_fileStream != null)
			{
				this.m_fileStream.Close();
				this.m_fileStream = null;
			}
			base.ForceReleaseUnmanagedStructures();
		}

		// Token: 0x06002283 RID: 8835 RVA: 0x000A45AE File Offset: 0x000A27AE
		internal void SyncReleaseUnmanagedStructures()
		{
			this.ForceReleaseUnmanagedStructures();
		}

		// Token: 0x170008BF RID: 2239
		// (get) Token: 0x06002284 RID: 8836 RVA: 0x000A45B6 File Offset: 0x000A27B6
		internal TransmitFileBuffers TransmitFileBuffers
		{
			get
			{
				return this.m_buffers;
			}
		}

		// Token: 0x170008C0 RID: 2240
		// (get) Token: 0x06002285 RID: 8837 RVA: 0x000A45BE File Offset: 0x000A27BE
		internal TransmitFileOptions Flags
		{
			get
			{
				return this.m_flags;
			}
		}

		// Token: 0x04001F6A RID: 8042
		private FileStream m_fileStream;

		// Token: 0x04001F6B RID: 8043
		private TransmitFileOptions m_flags;

		// Token: 0x04001F6C RID: 8044
		private TransmitFileBuffers m_buffers;
	}
}
