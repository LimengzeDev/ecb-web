using System;

namespace MySql.Data.Types
{
	// Token: 0x02000030 RID: 48
	[Serializable]
	public class MySqlConversionException : Exception
	{
		// Token: 0x060002A2 RID: 674 RVA: 0x000102DC File Offset: 0x0000F2DC
		public MySqlConversionException(string msg) : base(msg)
		{
		}
	}
}
