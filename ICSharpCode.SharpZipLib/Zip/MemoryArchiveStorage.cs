using System;
using System.IO;
using ICSharpCode.SharpZipLib.Core;

namespace ICSharpCode.SharpZipLib.Zip
{
	// Token: 0x02000076 RID: 118
	public class MemoryArchiveStorage : BaseArchiveStorage
	{
		// Token: 0x06000485 RID: 1157 RVA: 0x000187BC File Offset: 0x000177BC
		public MemoryArchiveStorage() : base(FileUpdateMode.Direct)
		{
		}

		// Token: 0x06000486 RID: 1158 RVA: 0x000187D0 File Offset: 0x000177D0
		public MemoryArchiveStorage(FileUpdateMode updateMode) : base(updateMode)
		{
		}

		// Token: 0x17000107 RID: 263
		// (get) Token: 0x06000487 RID: 1159 RVA: 0x000187E4 File Offset: 0x000177E4
		public MemoryStream FinalStream
		{
			get
			{
				return this.finalStream_;
			}
		}

		// Token: 0x06000488 RID: 1160 RVA: 0x000187F8 File Offset: 0x000177F8
		public override Stream GetTemporaryOutput()
		{
			this.temporaryStream_ = new MemoryStream();
			return this.temporaryStream_;
		}

		// Token: 0x06000489 RID: 1161 RVA: 0x00018818 File Offset: 0x00017818
		public override Stream ConvertTemporaryToFinal()
		{
			if (this.temporaryStream_ == null)
			{
				throw new ZipException("No temporary stream has been created");
			}
			this.finalStream_ = new MemoryStream(this.temporaryStream_.ToArray());
			return this.finalStream_;
		}

		// Token: 0x0600048A RID: 1162 RVA: 0x00018854 File Offset: 0x00017854
		public override Stream MakeTemporaryCopy(Stream stream)
		{
			this.temporaryStream_ = new MemoryStream();
			stream.Position = 0L;
			StreamUtils.Copy(stream, this.temporaryStream_, new byte[4096]);
			return this.temporaryStream_;
		}

		// Token: 0x0600048B RID: 1163 RVA: 0x00018890 File Offset: 0x00017890
		public override Stream OpenForDirectUpdate(Stream stream)
		{
			Stream stream2;
			if (stream == null || !stream.CanWrite)
			{
				stream2 = new MemoryStream();
				if (stream != null)
				{
					stream.Position = 0L;
					StreamUtils.Copy(stream, stream2, new byte[4096]);
					stream.Close();
				}
			}
			else
			{
				stream2 = stream;
			}
			return stream2;
		}

		// Token: 0x0600048C RID: 1164 RVA: 0x000188D8 File Offset: 0x000178D8
		public override void Dispose()
		{
			if (this.temporaryStream_ != null)
			{
				this.temporaryStream_.Close();
			}
		}

		// Token: 0x040002F7 RID: 759
		private MemoryStream temporaryStream_;

		// Token: 0x040002F8 RID: 760
		private MemoryStream finalStream_;
	}
}
