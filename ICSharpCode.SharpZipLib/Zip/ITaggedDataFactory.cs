using System;

namespace ICSharpCode.SharpZipLib.Zip
{
	// Token: 0x0200005D RID: 93
	internal interface ITaggedDataFactory
	{
		// Token: 0x06000392 RID: 914
		ITaggedData Create(short tag, byte[] data, int offset, int count);
	}
}
