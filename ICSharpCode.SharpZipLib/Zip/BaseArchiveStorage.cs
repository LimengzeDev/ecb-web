using System;
using System.IO;

namespace ICSharpCode.SharpZipLib.Zip
{
	// Token: 0x02000074 RID: 116
	public abstract class BaseArchiveStorage : IArchiveStorage
	{
		// Token: 0x06000476 RID: 1142 RVA: 0x000184E8 File Offset: 0x000174E8
		protected BaseArchiveStorage(FileUpdateMode updateMode)
		{
			this.updateMode_ = updateMode;
		}

		// Token: 0x06000477 RID: 1143
		public abstract Stream GetTemporaryOutput();

		// Token: 0x06000478 RID: 1144
		public abstract Stream ConvertTemporaryToFinal();

		// Token: 0x06000479 RID: 1145
		public abstract Stream MakeTemporaryCopy(Stream stream);

		// Token: 0x0600047A RID: 1146
		public abstract Stream OpenForDirectUpdate(Stream stream);

		// Token: 0x0600047B RID: 1147
		public abstract void Dispose();

		// Token: 0x17000106 RID: 262
		// (get) Token: 0x0600047C RID: 1148 RVA: 0x00018504 File Offset: 0x00017504
		public FileUpdateMode UpdateMode
		{
			get
			{
				return this.updateMode_;
			}
		}

		// Token: 0x040002F3 RID: 755
		private FileUpdateMode updateMode_;
	}
}
