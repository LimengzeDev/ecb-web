using System;
using System.Data;
using YunEdu.Model;

namespace YunEdu.IDAL
{
	// Token: 0x02000049 RID: 73
	public interface IOAuth_UserLogon
	{
		// Token: 0x060003C9 RID: 969
		bool Exists(int LogonID);

		// Token: 0x060003CA RID: 970
		int Add(OAuth_UserLogon model);

		// Token: 0x060003CB RID: 971
		bool Update(OAuth_UserLogon model);

		// Token: 0x060003CC RID: 972
		bool Delete(int LogonID);

		// Token: 0x060003CD RID: 973
		bool DeleteList(string LogonIDlist);

		// Token: 0x060003CE RID: 974
		OAuth_UserLogon GetModel(int LogonID);

		// Token: 0x060003CF RID: 975
		OAuth_UserLogon DataRowToModel(DataRow row);

		// Token: 0x060003D0 RID: 976
		DataSet GetList(string strWhere);

		// Token: 0x060003D1 RID: 977
		DataSet GetList(int Top, string strWhere, string filedOrder);

		// Token: 0x060003D2 RID: 978
		int GetRecordCount(string strWhere);

		// Token: 0x060003D3 RID: 979
		DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex);
	}
}
