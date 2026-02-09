using System;
using System.IO;

namespace System.Net
{
	// Token: 0x020000E8 RID: 232
	internal sealed class FileWebStream : FileStream, ICloseEx
	{
		// Token: 0x060007F1 RID: 2033 RVA: 0x0002BF6D File Offset: 0x0002A16D
		public FileWebStream(FileWebRequest request, string path, FileMode mode, FileAccess access, FileShare sharing) : base(path, mode, access, sharing)
		{
			this.m_request = request;
		}

		// Token: 0x060007F2 RID: 2034 RVA: 0x0002BF82 File Offset: 0x0002A182
		public FileWebStream(FileWebRequest request, string path, FileMode mode, FileAccess access, FileShare sharing, int length, bool async) : base(path, mode, access, sharing, length, async)
		{
			this.m_request = request;
		}

		// Token: 0x060007F3 RID: 2035 RVA: 0x0002BF9C File Offset: 0x0002A19C
		protected override void Dispose(bool disposing)
		{
			try
			{
				if (disposing && this.m_request != null)
				{
					this.m_request.UnblockReader();
				}
			}
			finally
			{
				base.Dispose(disposing);
			}
		}

		// Token: 0x060007F4 RID: 2036 RVA: 0x0002BFDC File Offset: 0x0002A1DC
		void ICloseEx.CloseEx(CloseExState closeState)
		{
			if ((closeState & CloseExState.Abort) != CloseExState.Normal)
			{
				this.SafeFileHandle.Close();
				return;
			}
			this.Close();
		}

		// Token: 0x060007F5 RID: 2037 RVA: 0x0002BFF8 File Offset: 0x0002A1F8
		public override int Read(byte[] buffer, int offset, int size)
		{
			this.CheckError();
			int result;
			try
			{
				result = base.Read(buffer, offset, size);
			}
			catch
			{
				this.CheckError();
				throw;
			}
			return result;
		}

		// Token: 0x060007F6 RID: 2038 RVA: 0x0002C034 File Offset: 0x0002A234
		public override void Write(byte[] buffer, int offset, int size)
		{
			this.CheckError();
			try
			{
				base.Write(buffer, offset, size);
			}
			catch
			{
				this.CheckError();
				throw;
			}
		}

		// Token: 0x060007F7 RID: 2039 RVA: 0x0002C06C File Offset: 0x0002A26C
		public override IAsyncResult BeginRead(byte[] buffer, int offset, int size, AsyncCallback callback, object state)
		{
			this.CheckError();
			IAsyncResult result;
			try
			{
				result = base.BeginRead(buffer, offset, size, callback, state);
			}
			catch
			{
				this.CheckError();
				throw;
			}
			return result;
		}

		// Token: 0x060007F8 RID: 2040 RVA: 0x0002C0AC File Offset: 0x0002A2AC
		public override int EndRead(IAsyncResult ar)
		{
			int result;
			try
			{
				result = base.EndRead(ar);
			}
			catch
			{
				this.CheckError();
				throw;
			}
			return result;
		}

		// Token: 0x060007F9 RID: 2041 RVA: 0x0002C0E0 File Offset: 0x0002A2E0
		public override IAsyncResult BeginWrite(byte[] buffer, int offset, int size, AsyncCallback callback, object state)
		{
			this.CheckError();
			IAsyncResult result;
			try
			{
				result = base.BeginWrite(buffer, offset, size, callback, state);
			}
			catch
			{
				this.CheckError();
				throw;
			}
			return result;
		}

		// Token: 0x060007FA RID: 2042 RVA: 0x0002C120 File Offset: 0x0002A320
		public override void EndWrite(IAsyncResult ar)
		{
			try
			{
				base.EndWrite(ar);
			}
			catch
			{
				this.CheckError();
				throw;
			}
		}

		// Token: 0x060007FB RID: 2043 RVA: 0x0002C150 File Offset: 0x0002A350
		private void CheckError()
		{
			if (this.m_request.Aborted)
			{
				throw new WebException(NetRes.GetWebStatusString("net_requestaborted", WebExceptionStatus.RequestCanceled), WebExceptionStatus.RequestCanceled);
			}
		}

		// Token: 0x04000D4C RID: 3404
		private FileWebRequest m_request;
	}
}
