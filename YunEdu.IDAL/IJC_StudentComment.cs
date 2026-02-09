using System;
using System.Data;
using YunEdu.Model;

namespace YunEdu.IDAL
{
	// Token: 0x0200002D RID: 45
	public interface IJC_StudentComment
	{
		// Token: 0x0600022D RID: 557
		bool Exists(Guid ID);

		// Token: 0x0600022E RID: 558
		bool Add(JC_StudentComment model);

		// Token: 0x0600022F RID: 559
		bool Update(JC_StudentComment model);

		// Token: 0x06000230 RID: 560
		bool Delete(Guid ID);

		// Token: 0x06000231 RID: 561
		bool DeleteList(string IDlist);

		// Token: 0x06000232 RID: 562
		JC_StudentComment GetModel(Guid ID);

		// Token: 0x06000233 RID: 563
		JC_StudentComment DataRowToModel(DataRow row);

		// Token: 0x06000234 RID: 564
		DataSet GetList(string strWhere);

		// Token: 0x06000235 RID: 565
		DataSet GetList(int Top, string strWhere, string filedOrder);

		// Token: 0x06000236 RID: 566
		int GetRecordCount(string strWhere);

		// Token: 0x06000237 RID: 567
		DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex);

		// Token: 0x06000238 RID: 568
		bool DeleteByStudentId(Guid studentId);
	}
}
