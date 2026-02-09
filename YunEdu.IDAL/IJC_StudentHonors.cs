using System;
using System.Data;
using YunEdu.Model;

namespace YunEdu.IDAL
{
	// Token: 0x02000030 RID: 48
	public interface IJC_StudentHonors
	{
		// Token: 0x06000251 RID: 593
		bool Exists(Guid ID);

		// Token: 0x06000252 RID: 594
		bool Add(JC_StudentHonors model);

		// Token: 0x06000253 RID: 595
		bool Update(JC_StudentHonors model);

		// Token: 0x06000254 RID: 596
		bool Delete(Guid ID);

		// Token: 0x06000255 RID: 597
		bool DeleteList(string IDlist);

		// Token: 0x06000256 RID: 598
		JC_StudentHonors GetModel(Guid ID);

		// Token: 0x06000257 RID: 599
		JC_StudentHonors DataRowToModel(DataRow row);

		// Token: 0x06000258 RID: 600
		DataSet GetList(string strWhere);

		// Token: 0x06000259 RID: 601
		DataSet GetList(int Top, string strWhere, string filedOrder);

		// Token: 0x0600025A RID: 602
		int GetRecordCount(string strWhere);

		// Token: 0x0600025B RID: 603
		DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex);

		// Token: 0x0600025C RID: 604
		bool DeleteByStudentId(Guid studentId);
	}
}
