using System;
using System.Data;
using YunEdu.Model;

namespace YunEdu.IDAL
{
	// Token: 0x0200002F RID: 47
	public interface IJC_StudentGrowRecord
	{
		// Token: 0x06000245 RID: 581
		bool Exists(Guid ID);

		// Token: 0x06000246 RID: 582
		bool Add(JC_StudentGrowRecord model);

		// Token: 0x06000247 RID: 583
		bool Update(JC_StudentGrowRecord model);

		// Token: 0x06000248 RID: 584
		bool Delete(Guid ID);

		// Token: 0x06000249 RID: 585
		bool DeleteList(string IDlist);

		// Token: 0x0600024A RID: 586
		JC_StudentGrowRecord GetModel(Guid ID);

		// Token: 0x0600024B RID: 587
		JC_StudentGrowRecord DataRowToModel(DataRow row);

		// Token: 0x0600024C RID: 588
		DataSet GetList(string strWhere);

		// Token: 0x0600024D RID: 589
		DataSet GetList(int Top, string strWhere, string filedOrder);

		// Token: 0x0600024E RID: 590
		int GetRecordCount(string strWhere);

		// Token: 0x0600024F RID: 591
		DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex);

		// Token: 0x06000250 RID: 592
		bool DeleteByStudentId(Guid studentId);
	}
}
