using System;
using System.IO;

namespace ICSharpCode.SharpZipLib.Zip
{
	// Token: 0x02000073 RID: 115
	public interface IArchiveStorage
	{
		// Token: 0x17000105 RID: 261
		// (get) Token: 0x06000470 RID: 1136
		FileUpdateMode UpdateMode { get; }

		// Token: 0x06000471 RID: 1137
		Stream GetTemporaryOutput();

		// Token: 0x06000472 RID: 1138
		Stream ConvertTemporaryToFinal();

		// Token: 0x06000473 RID: 1139
		Stream MakeTemporaryCopy(Stream stream);

		// Token: 0x06000474 RID: 1140
		Stream OpenForDirectUpdate(Stream stream);

		// Token: 0x06000475 RID: 1141
		void Dispose();
	}
}
