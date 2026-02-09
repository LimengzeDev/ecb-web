using System;
using System.Data;
using YunEdu.Model;

namespace YunEdu.IDAL
{
	// Token: 0x0200003C RID: 60
	public interface IJC_TestSubject
	{
		// Token: 0x06000308 RID: 776
		bool Exists(Guid TestID);

		// Token: 0x06000309 RID: 777
		bool Add(JC_TestSubject model);

		// Token: 0x0600030A RID: 778
		bool Update(JC_TestSubject model);

		// Token: 0x0600030B RID: 779
		bool Delete(Guid TestID);

		// Token: 0x0600030C RID: 780
		bool Delete(Guid TestID, Guid ClassID);

		// Token: 0x0600030D RID: 781
		bool DeleteList(string TestIDlist);

		// Token: 0x0600030E RID: 782
		JC_TestSubject GetModel(Guid TestID);

		// Token: 0x0600030F RID: 783
		JC_TestSubject DataRowToModel(DataRow row);

		// Token: 0x06000310 RID: 784
		DataSet GetList(string strWhere);

		// Token: 0x06000311 RID: 785
		DataSet GetList(int Top, string strWhere, string filedOrder);

		// Token: 0x06000312 RID: 786
		int GetRecordCount(string strWhere);

		// Token: 0x06000313 RID: 787
		DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex);

		// Token: 0x06000314 RID: 788
		DataTable GetTestSubject(Guid TestId);
	}
}
