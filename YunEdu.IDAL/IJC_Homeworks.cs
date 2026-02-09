using System;
using System.Data;
using YunEdu.Model;

namespace YunEdu.IDAL
{
	// Token: 0x0200001B RID: 27
	public interface IJC_Homeworks
	{
		// Token: 0x0600015D RID: 349
		bool Exists(Guid ID);

		// Token: 0x0600015E RID: 350
		bool Add(JC_Homeworks model);

		// Token: 0x0600015F RID: 351
		bool Update(JC_Homeworks model);

		// Token: 0x06000160 RID: 352
		bool Delete(Guid ID);

		// Token: 0x06000161 RID: 353
		bool DeleteList(string IDlist);

		// Token: 0x06000162 RID: 354
		JC_Homeworks GetModel(Guid ID);

		// Token: 0x06000163 RID: 355
		JC_Homeworks DataRowToModel(DataRow row);

		// Token: 0x06000164 RID: 356
		DataSet GetList(string strWhere);

		// Token: 0x06000165 RID: 357
		DataSet GetList(int Top, string strWhere, string filedOrder);

		// Token: 0x06000166 RID: 358
		int GetRecordCount(string strWhere);

		// Token: 0x06000167 RID: 359
		DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex);
	}
}
