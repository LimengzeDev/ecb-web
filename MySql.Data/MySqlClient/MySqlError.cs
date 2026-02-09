using System;

namespace MySql.Data.MySqlClient
{
	// Token: 0x02000063 RID: 99
	public class MySqlError
	{
		// Token: 0x0600053E RID: 1342 RVA: 0x0001F871 File Offset: 0x0001E871
		public MySqlError(string level, int code, string message)
		{
			this.level = level;
			this.code = code;
			this.message = message;
		}

		// Token: 0x17000190 RID: 400
		// (get) Token: 0x0600053F RID: 1343 RVA: 0x0001F88E File Offset: 0x0001E88E
		public string Level
		{
			get
			{
				return this.level;
			}
		}

		// Token: 0x17000191 RID: 401
		// (get) Token: 0x06000540 RID: 1344 RVA: 0x0001F896 File Offset: 0x0001E896
		public int Code
		{
			get
			{
				return this.code;
			}
		}

		// Token: 0x17000192 RID: 402
		// (get) Token: 0x06000541 RID: 1345 RVA: 0x0001F89E File Offset: 0x0001E89E
		public string Message
		{
			get
			{
				return this.message;
			}
		}

		// Token: 0x04000357 RID: 855
		private string level;

		// Token: 0x04000358 RID: 856
		private int code;

		// Token: 0x04000359 RID: 857
		private string message;
	}
}
