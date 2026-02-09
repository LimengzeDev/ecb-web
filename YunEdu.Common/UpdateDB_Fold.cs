using System;
using YunEdu.DBUtility;

namespace YunEdu.Common
{
	// Token: 0x02000034 RID: 52
	public class UpdateDB_Fold
	{
		// Token: 0x060001B7 RID: 439 RVA: 0x00011594 File Offset: 0x00010594
		public static void UpdateFold(string foldName, string value, string tableName, string flagName, string ids)
		{
			string sqlstring = string.Concat(new string[]
			{
				"Update ",
				tableName,
				" set ",
				foldName,
				"=",
				value,
				" where ",
				flagName,
				" in (",
				ids,
				")"
			});
			DbHelperSQL.ExecuteSql(sqlstring, null);
		}

		// Token: 0x060001B8 RID: 440 RVA: 0x00011600 File Offset: 0x00010600
		public static void DeleteByIds(string tableName, string flagName, string ids, string queryString)
		{
			string sqlstring = string.Concat(new string[]
			{
				"delete from ",
				tableName,
				" where ",
				flagName,
				" in (",
				ids,
				")"
			});
			bool flag = queryString != "";
			if (flag)
			{
				sqlstring = " and " + queryString;
			}
			DbHelperSQL.ExecuteSql(sqlstring, null);
		}
	}
}
