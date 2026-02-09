using System;

namespace MySql.Data.MySqlClient
{
	// Token: 0x02000027 RID: 39
	internal class CharacterSet
	{
		// Token: 0x060001B0 RID: 432 RVA: 0x0000A701 File Offset: 0x00009701
		public CharacterSet(string name, int byteCount)
		{
			this.name = name;
			this.byteCount = byteCount;
		}

		// Token: 0x04000186 RID: 390
		public string name;

		// Token: 0x04000187 RID: 391
		public int byteCount;
	}
}
