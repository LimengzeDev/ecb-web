using System;

namespace System.Net
{
	// Token: 0x020000E7 RID: 231
	internal class FileWebRequestCreator : IWebRequestCreate
	{
		// Token: 0x060007EF RID: 2031 RVA: 0x0002BF5D File Offset: 0x0002A15D
		internal FileWebRequestCreator()
		{
		}

		// Token: 0x060007F0 RID: 2032 RVA: 0x0002BF65 File Offset: 0x0002A165
		public WebRequest Create(Uri uri)
		{
			return new FileWebRequest(uri);
		}
	}
}
