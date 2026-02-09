using System;

namespace ICSharpCode.SharpZipLib.Core
{
	// Token: 0x02000017 RID: 23
	public interface INameTransform
	{
		// Token: 0x060000B6 RID: 182
		string TransformFile(string name);

		// Token: 0x060000B7 RID: 183
		string TransformDirectory(string name);
	}
}
