using System;
using System.Web;

namespace CKFinder.Settings
{
	// Token: 0x0200001E RID: 30
	public class Thumbnails
	{
		// Token: 0x060000A0 RID: 160 RVA: 0x000066B0 File Offset: 0x000056B0
		public Thumbnails()
		{
			this.Url = "";
			this.Dir = "";
			this.Enabled = true;
			this.DirectAccess = false;
			this.MaxWidth = 100;
			this.MaxHeight = 100;
			this.Quality = 80;
		}

		// Token: 0x060000A1 RID: 161 RVA: 0x00006704 File Offset: 0x00005704
		public string GetTargetDirectory()
		{
			string result;
			if (this.Dir.Length == 0)
			{
				result = HttpContext.Current.Server.MapPath(this.Url);
			}
			else
			{
				result = this.Dir;
			}
			return result;
		}

		// Token: 0x04000068 RID: 104
		public string Url;

		// Token: 0x04000069 RID: 105
		public string Dir;

		// Token: 0x0400006A RID: 106
		public bool Enabled;

		// Token: 0x0400006B RID: 107
		public bool DirectAccess;

		// Token: 0x0400006C RID: 108
		public int MaxWidth;

		// Token: 0x0400006D RID: 109
		public int MaxHeight;

		// Token: 0x0400006E RID: 110
		public int Quality;
	}
}
