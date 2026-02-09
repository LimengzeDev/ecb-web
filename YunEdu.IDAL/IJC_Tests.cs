using System;
using System.Data;
using YunEdu.Model;

namespace YunEdu.IDAL
{
	// Token: 0x0200003E RID: 62
	public interface IJC_Tests
	{
		// Token: 0x06000323 RID: 803
		bool Exists(Guid ID);

		// Token: 0x06000324 RID: 804
		bool Add(JC_Tests model);

		// Token: 0x06000325 RID: 805
		bool Update(JC_Tests model);

		// Token: 0x06000326 RID: 806
		bool Delete(Guid ID);

		// Token: 0x06000327 RID: 807
		bool DeleteList(string IDlist);

		// Token: 0x06000328 RID: 808
		JC_Tests GetModel(Guid ID);

		// Token: 0x06000329 RID: 809
		JC_Tests GetModel(Guid ID, Guid ClassID);

		// Token: 0x0600032A RID: 810
		JC_Tests DataRowToModel(DataRow row);

		// Token: 0x0600032B RID: 811
		DataSet GetList(string strWhere);

		// Token: 0x0600032C RID: 812
		DataSet GetList(int Top, string strWhere, string filedOrder);

		// Token: 0x0600032D RID: 813
		int GetRecordCount(string strWhere);

		// Token: 0x0600032E RID: 814
		DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex);

		// Token: 0x0600032F RID: 815
		bool DeleteByTestIdOrClassId(Guid testId, Guid classId);

		// Token: 0x06000330 RID: 816
		DataSet GetDistinctTestInfos(string strWhere);

		// Token: 0x06000331 RID: 817
		DataSet GetExistTestScore(string strWhere);
	}
}
