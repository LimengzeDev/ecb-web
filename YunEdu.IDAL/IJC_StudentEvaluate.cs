using System;
using System.Data;
using YunEdu.Model;

namespace YunEdu.IDAL
{
	// Token: 0x0200002E RID: 46
	public interface IJC_StudentEvaluate
	{
		// Token: 0x06000239 RID: 569
		bool Exists(Guid ID);

		// Token: 0x0600023A RID: 570
		bool Add(JC_StudentEvaluate model);

		// Token: 0x0600023B RID: 571
		bool Update(JC_StudentEvaluate model);

		// Token: 0x0600023C RID: 572
		bool Delete(Guid ID);

		// Token: 0x0600023D RID: 573
		bool DeleteList(string IDlist);

		// Token: 0x0600023E RID: 574
		JC_StudentEvaluate GetModel(Guid ID);

		// Token: 0x0600023F RID: 575
		JC_StudentEvaluate DataRowToModel(DataRow row);

		// Token: 0x06000240 RID: 576
		DataSet GetList(string strWhere);

		// Token: 0x06000241 RID: 577
		DataSet GetList(int Top, string strWhere, string filedOrder);

		// Token: 0x06000242 RID: 578
		int GetRecordCount(string strWhere);

		// Token: 0x06000243 RID: 579
		DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex);

		// Token: 0x06000244 RID: 580
		bool DeleteByStudentId(Guid studentId);
	}
}
