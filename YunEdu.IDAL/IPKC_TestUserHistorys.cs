using System;
using System.Data;
using YunEdu.Model;

namespace YunEdu.IDAL
{
	// Token: 0x02000055 RID: 85
	public interface IPKC_TestUserHistorys
	{
		// Token: 0x0600045A RID: 1114
		bool Exists(Guid TestUserId);

		// Token: 0x0600045B RID: 1115
		bool Add(PKC_TestUserHistorys model);

		// Token: 0x0600045C RID: 1116
		bool Update(PKC_TestUserHistorys model);

		// Token: 0x0600045D RID: 1117
		bool Delete(Guid TestUserId);

		// Token: 0x0600045E RID: 1118
		bool DeleteList(string TestUserIdlist);

		// Token: 0x0600045F RID: 1119
		PKC_TestUserHistorys GetModel(Guid TestUserId);

		// Token: 0x06000460 RID: 1120
		PKC_TestUserHistorys DataRowToModel(DataRow row);

		// Token: 0x06000461 RID: 1121
		DataSet GetList(string strWhere);

		// Token: 0x06000462 RID: 1122
		DataSet GetList(int Top, string strWhere, string filedOrder);

		// Token: 0x06000463 RID: 1123
		int GetRecordCount(string strWhere);

		// Token: 0x06000464 RID: 1124
		DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex);
	}
}
