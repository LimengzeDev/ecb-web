using System;
using System.Data;
using YunEdu.Model;

namespace YunEdu.IDAL
{
	// Token: 0x02000041 RID: 65
	public interface IJC_UserTimeTable
	{
		// Token: 0x0600036D RID: 877
		bool Exists(Guid ID);

		// Token: 0x0600036E RID: 878
		bool Add(JC_UserTimeTable model);

		// Token: 0x0600036F RID: 879
		bool Update(JC_UserTimeTable model);

		// Token: 0x06000370 RID: 880
		bool Delete(Guid ID);

		// Token: 0x06000371 RID: 881
		bool DeleteList(string IDlist);

		// Token: 0x06000372 RID: 882
		JC_UserTimeTable GetModel(Guid ID);

		// Token: 0x06000373 RID: 883
		JC_UserTimeTable DataRowToModel(DataRow row);

		// Token: 0x06000374 RID: 884
		DataSet GetList(string strWhere);

		// Token: 0x06000375 RID: 885
		DataSet GetList(int Top, string strWhere, string filedOrder);

		// Token: 0x06000376 RID: 886
		int GetRecordCount(string strWhere);

		// Token: 0x06000377 RID: 887
		DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex);

		// Token: 0x06000378 RID: 888
		bool Delete(Guid UserID, Guid TermID);
	}
}
