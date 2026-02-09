using System;
using System.Data;
using YunEdu.Model;

namespace YunEdu.IDAL
{
	// Token: 0x02000040 RID: 64
	public interface IJC_TimetableConfig
	{
		// Token: 0x06000361 RID: 865
		bool Exists(Guid ID);

		// Token: 0x06000362 RID: 866
		bool Add(JC_TimetableConfig model);

		// Token: 0x06000363 RID: 867
		bool Update(JC_TimetableConfig model);

		// Token: 0x06000364 RID: 868
		bool Delete(Guid ID);

		// Token: 0x06000365 RID: 869
		bool DeleteList(string IDlist);

		// Token: 0x06000366 RID: 870
		JC_TimetableConfig GetModel(Guid ID);

		// Token: 0x06000367 RID: 871
		JC_TimetableConfig DataRowToModel(DataRow row);

		// Token: 0x06000368 RID: 872
		DataSet GetList(string strWhere);

		// Token: 0x06000369 RID: 873
		DataSet GetList(int Top, string strWhere, string filedOrder);

		// Token: 0x0600036A RID: 874
		int GetRecordCount(string strWhere);

		// Token: 0x0600036B RID: 875
		DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex);

		// Token: 0x0600036C RID: 876
		DataTable GetGradeAttendceTime(Guid GradeId, int Week);
	}
}
