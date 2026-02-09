using System;

namespace System.Data.Odbc
{
	// Token: 0x02000288 RID: 648
	internal sealed class DbSchemaInfo
	{
		// Token: 0x06002715 RID: 10005 RVA: 0x00109B64 File Offset: 0x00108F64
		internal DbSchemaInfo()
		{
		}

		// Token: 0x040019E8 RID: 6632
		internal string _name;

		// Token: 0x040019E9 RID: 6633
		internal string _typename;

		// Token: 0x040019EA RID: 6634
		internal Type _type;

		// Token: 0x040019EB RID: 6635
		internal ODBC32.SQL_TYPE? _dbtype;

		// Token: 0x040019EC RID: 6636
		internal object _scale;

		// Token: 0x040019ED RID: 6637
		internal object _precision;

		// Token: 0x040019EE RID: 6638
		internal int _columnlength;

		// Token: 0x040019EF RID: 6639
		internal int _valueOffset;

		// Token: 0x040019F0 RID: 6640
		internal int _lengthOffset;

		// Token: 0x040019F1 RID: 6641
		internal ODBC32.SQL_C _sqlctype;

		// Token: 0x040019F2 RID: 6642
		internal ODBC32.SQL_TYPE _sql_type;
	}
}
