using System;

namespace System.Web
{
	// Token: 0x0200006D RID: 109
	internal sealed class FileChangeEvent : EventArgs
	{
		// Token: 0x06000680 RID: 1664 RVA: 0x0000A8F5 File Offset: 0x00008AF5
		internal FileChangeEvent(FileAction action, string fileName)
		{
			this.Action = action;
			this.FileName = fileName;
		}

		// Token: 0x040001F9 RID: 505
		internal FileAction Action;

		// Token: 0x040001FA RID: 506
		internal string FileName;
	}
}
