using System;
using System.Data;
using YunEdu.Model;

namespace YunEdu.IDAL
{
	// Token: 0x02000016 RID: 22
	public interface IJC_GradeLeader
	{
		// Token: 0x0600011B RID: 283
		bool Exists(Guid ID);

		// Token: 0x0600011C RID: 284
		bool Add(JC_GradeLeader model);

		// Token: 0x0600011D RID: 285
		bool Update(JC_GradeLeader model);

		// Token: 0x0600011E RID: 286
		bool Delete(Guid ID);

		// Token: 0x0600011F RID: 287
		bool DeleteList(string IDlist);

		// Token: 0x06000120 RID: 288
		JC_GradeLeader GetModel(Guid ID);

		// Token: 0x06000121 RID: 289
		JC_GradeLeader DataRowToModel(DataRow row);

		// Token: 0x06000122 RID: 290
		DataSet GetList(string strWhere);

		// Token: 0x06000123 RID: 291
		DataSet GetList(int Top, string strWhere, string filedOrder);

		// Token: 0x06000124 RID: 292
		int GetRecordCount(string strWhere);

		// Token: 0x06000125 RID: 293
		DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex);
	}
}
