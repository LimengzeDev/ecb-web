using System;

namespace CKFinder.Settings
{
	// Token: 0x02000002 RID: 2
	public class Images
	{
		// Token: 0x06000001 RID: 1 RVA: 0x000020D0 File Offset: 0x000010D0
		public Images()
		{
			this.MaxWidth = 1600;
			this.MaxHeight = 1200;
			this.Quality = 80;
		}

		// Token: 0x04000001 RID: 1
		public int MaxWidth;

		// Token: 0x04000002 RID: 2
		public int MaxHeight;

		// Token: 0x04000003 RID: 3
		public int Quality;
	}
}
