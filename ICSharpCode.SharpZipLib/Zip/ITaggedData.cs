using System;

namespace ICSharpCode.SharpZipLib.Zip
{
	// Token: 0x02000058 RID: 88
	public interface ITaggedData
	{
		// Token: 0x170000C8 RID: 200
		// (get) Token: 0x06000370 RID: 880
		short TagID { get; }

		// Token: 0x06000371 RID: 881
		void SetData(byte[] data, int offset, int count);

		// Token: 0x06000372 RID: 882
		byte[] GetData();
	}
}
