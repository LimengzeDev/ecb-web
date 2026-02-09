using System;
using System.Data;
using YunEdu.Model;

namespace YunEdu.IDAL
{
	// Token: 0x02000033 RID: 51
	public interface IJC_StudentScoreCustom
	{
		// Token: 0x06000285 RID: 645
		bool Exists(Guid ID);

		// Token: 0x06000286 RID: 646
		bool Add(JC_StudentScoreCustom model);

		// Token: 0x06000287 RID: 647
		bool Update(JC_StudentScoreCustom model);

		// Token: 0x06000288 RID: 648
		bool Delete(Guid ID);

		// Token: 0x06000289 RID: 649
		bool DeleteList(string IDlist);

		// Token: 0x0600028A RID: 650
		JC_StudentScoreCustom GetModel(Guid ID);

		// Token: 0x0600028B RID: 651
		JC_StudentScoreCustom DataRowToModel(DataRow row);

		// Token: 0x0600028C RID: 652
		DataSet GetList(string strWhere);

		// Token: 0x0600028D RID: 653
		DataSet GetList(int Top, string strWhere, string filedOrder);

		// Token: 0x0600028E RID: 654
		int GetRecordCount(string strWhere);

		// Token: 0x0600028F RID: 655
		DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex);
	}
}
