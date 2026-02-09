using System;
using System.IO;
using NPOI.Util;

namespace NPOI.POIFS.NIO
{
	// Token: 0x0200020E RID: 526
	public class FileBackedDataSource : DataSource
	{
		// Token: 0x0600137C RID: 4988 RVA: 0x0004659A File Offset: 0x0004479A
		public FileBackedDataSource(FileInfo file) : this(file, false)
		{
		}

		// Token: 0x0600137D RID: 4989 RVA: 0x000465A4 File Offset: 0x000447A4
		public FileBackedDataSource(FileInfo file, bool readOnly)
		{
			if (!file.Exists)
			{
				throw new FileNotFoundException(file.FullName);
			}
			this.fileinfo = file;
			FileStream fileStream = new FileStream(file.FullName, FileMode.Open, FileAccess.Read);
			byte[] array = new byte[fileStream.Length];
			fileStream.Read(array, 0, (int)fileStream.Length);
			MemoryStream memoryStream = new MemoryStream(array, 0, array.Length);
			this.fileStream = memoryStream;
			this.writable = !readOnly;
			fileStream.Position = 0L;
		}

		// Token: 0x0600137E RID: 4990 RVA: 0x00046624 File Offset: 0x00044824
		public FileBackedDataSource(FileStream stream, bool readOnly)
		{
			stream.Position = 0L;
			byte[] array = new byte[stream.Length];
			stream.Read(array, 0, (int)stream.Length);
			MemoryStream memoryStream = new MemoryStream(array, 0, array.Length);
			this.fileStream = memoryStream;
			this.writable = !readOnly;
			stream.Position = 0L;
		}

		// Token: 0x0600137F RID: 4991 RVA: 0x00046680 File Offset: 0x00044880
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x06001380 RID: 4992 RVA: 0x0004668F File Offset: 0x0004488F
		private void Dispose(bool disposing)
		{
			if (disposing && this.fileStream != null)
			{
				this.fileStream.Dispose();
				this.fileStream = null;
			}
		}

		// Token: 0x06001381 RID: 4993 RVA: 0x000466B0 File Offset: 0x000448B0
		~FileBackedDataSource()
		{
			this.Dispose(false);
		}

		// Token: 0x17000583 RID: 1411
		// (get) Token: 0x06001382 RID: 4994 RVA: 0x000466E0 File Offset: 0x000448E0
		public bool IsWriteable
		{
			get
			{
				return this.writable;
			}
		}

		// Token: 0x17000584 RID: 1412
		// (get) Token: 0x06001383 RID: 4995 RVA: 0x000466E8 File Offset: 0x000448E8
		public Stream Stream
		{
			get
			{
				return this.fileStream;
			}
		}

		// Token: 0x06001384 RID: 4996 RVA: 0x000466F0 File Offset: 0x000448F0
		public override ByteBuffer Read(int length, long position)
		{
			if (position >= this.Size)
			{
				throw new ArgumentException("Position " + position + " past the end of the file");
			}
			ByteBuffer byteBuffer;
			int num;
			if (this.writable)
			{
				byteBuffer = ByteBuffer.CreateBuffer(length);
				num = 0;
			}
			else
			{
				this.fileStream.Position = position;
				byteBuffer = ByteBuffer.CreateBuffer(length);
				num = IOUtils.ReadFully(this.fileStream, byteBuffer.Buffer);
			}
			if (num == -1)
			{
				throw new ArgumentException("Position " + position + " past the end of the file");
			}
			byteBuffer.Position = 0;
			return byteBuffer;
		}

		// Token: 0x06001385 RID: 4997 RVA: 0x00046782 File Offset: 0x00044982
		public override void Write(ByteBuffer src, long position)
		{
			this.fileStream.Write(src.Buffer, (int)position, src.Length);
		}

		// Token: 0x06001386 RID: 4998 RVA: 0x000467A0 File Offset: 0x000449A0
		public override void CopyTo(Stream stream)
		{
			byte[] array = this.fileStream.ToArray();
			stream.Write(array, 0, array.Length);
		}

		// Token: 0x17000585 RID: 1413
		// (get) Token: 0x06001387 RID: 4999 RVA: 0x000467C4 File Offset: 0x000449C4
		public override long Size
		{
			get
			{
				if (this.fileStream != null)
				{
					return this.fileStream.Length;
				}
				return this.fileinfo.Length;
			}
		}

		// Token: 0x06001388 RID: 5000 RVA: 0x000467E5 File Offset: 0x000449E5
		public override void Close()
		{
			if (this.fileStream != null)
			{
				this.fileStream.Close();
			}
		}

		// Token: 0x04000AE9 RID: 2793
		private MemoryStream fileStream;

		// Token: 0x04000AEA RID: 2794
		private FileInfo fileinfo;

		// Token: 0x04000AEB RID: 2795
		private bool writable;
	}
}
