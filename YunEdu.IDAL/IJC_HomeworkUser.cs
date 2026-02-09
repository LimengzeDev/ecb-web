using System;
using System.Data;
using YunEdu.Model;

namespace YunEdu.IDAL
{
	// Token: 0x0200001C RID: 28
	public interface IJC_HomeworkUser
	{
		// Token: 0x06000168 RID: 360
		bool Exists(Guid ID);

		// Token: 0x06000169 RID: 361
		bool Add(JC_HomeworkUser model);

		// Token: 0x0600016A RID: 362
		bool Update(JC_HomeworkUser model);

		// Token: 0x0600016B RID: 363
		bool Delete(Guid ID);

		// Token: 0x0600016C RID: 364
		bool DeleteList(string IDlist);

		// Token: 0x0600016D RID: 365
		JC_HomeworkUser GetModel(Guid ID);

		// Token: 0x0600016E RID: 366
		JC_HomeworkUser DataRowToModel(DataRow row);

		// Token: 0x0600016F RID: 367
		DataSet GetList(string strWhere);

		// Token: 0x06000170 RID: 368
		DataSet GetList(int Top, string strWhere, string filedOrder);

		// Token: 0x06000171 RID: 369
		int GetRecordCount(string strWhere);

		// Token: 0x06000172 RID: 370
		DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex);
	}
}
