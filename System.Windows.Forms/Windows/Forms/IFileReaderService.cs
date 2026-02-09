using System;
using System.IO;

namespace System.Windows.Forms
{
	// Token: 0x0200027F RID: 639
	public interface IFileReaderService
	{
		// Token: 0x0600265B RID: 9819
		Stream OpenFileFromSource(string relativePath);
	}
}
