using System;
using System.Collections.Generic;
using Microsoft.SqlServer.Server;

namespace System.Data.SqlClient
{
	// Token: 0x02000231 RID: 561
	internal class ParameterPeekAheadValue
	{
		// Token: 0x04001524 RID: 5412
		internal IEnumerator<SqlDataRecord> Enumerator;

		// Token: 0x04001525 RID: 5413
		internal SqlDataRecord FirstRecord;
	}
}
