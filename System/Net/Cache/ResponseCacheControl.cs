using System;
using System.Text;

namespace System.Net.Cache
{
	// Token: 0x0200030B RID: 779
	internal class ResponseCacheControl
	{
		// Token: 0x06001BC1 RID: 7105 RVA: 0x00083FD0 File Offset: 0x000821D0
		internal ResponseCacheControl()
		{
			this.MaxAge = (this.SMaxAge = -1);
		}

		// Token: 0x170006C3 RID: 1731
		// (get) Token: 0x06001BC2 RID: 7106 RVA: 0x00083FF4 File Offset: 0x000821F4
		internal bool IsNotEmpty
		{
			get
			{
				return this.Public || this.Private || this.NoCache || this.NoStore || this.MustRevalidate || this.ProxyRevalidate || this.MaxAge != -1 || this.SMaxAge != -1;
			}
		}

		// Token: 0x06001BC3 RID: 7107 RVA: 0x00084048 File Offset: 0x00082248
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (this.Public)
			{
				stringBuilder.Append(" public");
			}
			if (this.Private)
			{
				stringBuilder.Append(" private");
				if (this.PrivateHeaders != null)
				{
					stringBuilder.Append('=');
					for (int i = 0; i < this.PrivateHeaders.Length - 1; i++)
					{
						stringBuilder.Append(this.PrivateHeaders[i]).Append(',');
					}
					stringBuilder.Append(this.PrivateHeaders[this.PrivateHeaders.Length - 1]);
				}
			}
			if (this.NoCache)
			{
				stringBuilder.Append(" no-cache");
				if (this.NoCacheHeaders != null)
				{
					stringBuilder.Append('=');
					for (int j = 0; j < this.NoCacheHeaders.Length - 1; j++)
					{
						stringBuilder.Append(this.NoCacheHeaders[j]).Append(',');
					}
					stringBuilder.Append(this.NoCacheHeaders[this.NoCacheHeaders.Length - 1]);
				}
			}
			if (this.NoStore)
			{
				stringBuilder.Append(" no-store");
			}
			if (this.MustRevalidate)
			{
				stringBuilder.Append(" must-revalidate");
			}
			if (this.ProxyRevalidate)
			{
				stringBuilder.Append(" proxy-revalidate");
			}
			if (this.MaxAge != -1)
			{
				stringBuilder.Append(" max-age=").Append(this.MaxAge);
			}
			if (this.SMaxAge != -1)
			{
				stringBuilder.Append(" s-maxage=").Append(this.SMaxAge);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x04001B13 RID: 6931
		internal bool Public;

		// Token: 0x04001B14 RID: 6932
		internal bool Private;

		// Token: 0x04001B15 RID: 6933
		internal string[] PrivateHeaders;

		// Token: 0x04001B16 RID: 6934
		internal bool NoCache;

		// Token: 0x04001B17 RID: 6935
		internal string[] NoCacheHeaders;

		// Token: 0x04001B18 RID: 6936
		internal bool NoStore;

		// Token: 0x04001B19 RID: 6937
		internal bool MustRevalidate;

		// Token: 0x04001B1A RID: 6938
		internal bool ProxyRevalidate;

		// Token: 0x04001B1B RID: 6939
		internal int MaxAge;

		// Token: 0x04001B1C RID: 6940
		internal int SMaxAge;
	}
}
