using System;

namespace System.Data.SqlClient
{
	// Token: 0x02000226 RID: 550
	internal sealed class SqlReturnValue : SqlMetaDataPriv
	{
		// Token: 0x06002238 RID: 8760 RVA: 0x000EE5EC File Offset: 0x000ED9EC
		internal SqlReturnValue()
		{
			this.value = new SqlBuffer();
		}

		// Token: 0x040014A5 RID: 5285
		internal ushort parmIndex;

		// Token: 0x040014A6 RID: 5286
		internal string parameter;

		// Token: 0x040014A7 RID: 5287
		internal readonly SqlBuffer value;
	}
}
