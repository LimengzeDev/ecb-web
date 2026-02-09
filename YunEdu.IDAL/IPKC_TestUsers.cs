using System;
using System.Data;
using YunEdu.Model;

namespace YunEdu.IDAL
{
	// Token: 0x02000056 RID: 86
	public interface IPKC_TestUsers
	{
		// Token: 0x06000465 RID: 1125
		bool Exists(Guid TestUserId);

		// Token: 0x06000466 RID: 1126
		bool Add(PKC_TestUsers model);

		// Token: 0x06000467 RID: 1127
		bool Update(PKC_TestUsers model);

		// Token: 0x06000468 RID: 1128
		bool Delete(Guid TestUserId);

		// Token: 0x06000469 RID: 1129
		bool DeleteList(string TestUserIdlist);

		// Token: 0x0600046A RID: 1130
		PKC_TestUsers GetModel(Guid TestUserId);

		// Token: 0x0600046B RID: 1131
		PKC_TestUsers DataRowToModel(DataRow row);

		// Token: 0x0600046C RID: 1132
		DataSet GetList(string strWhere);

		// Token: 0x0600046D RID: 1133
		DataSet GetList(int Top, string strWhere, string filedOrder);

		// Token: 0x0600046E RID: 1134
		int GetRecordCount(string strWhere);

		// Token: 0x0600046F RID: 1135
		DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex);

		// Token: 0x06000470 RID: 1136
		bool DeleteByTestId(Guid guid);

		// Token: 0x06000471 RID: 1137
		DataTable getAllStudent(Guid TestId);
	}
}
