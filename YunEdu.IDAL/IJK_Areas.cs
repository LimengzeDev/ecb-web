using System;
using System.Data;
using YunEdu.Model;

namespace YunEdu.IDAL
{
	// Token: 0x02000042 RID: 66
	public interface IJK_Areas
	{
		// Token: 0x06000379 RID: 889
		bool Exists(Guid Area_ID);

		// Token: 0x0600037A RID: 890
		bool Add(JK_Areas model);

		// Token: 0x0600037B RID: 891
		bool Update(JK_Areas model);

		// Token: 0x0600037C RID: 892
		bool Delete(Guid Area_ID);

		// Token: 0x0600037D RID: 893
		bool DeleteList(string Area_IDlist);

		// Token: 0x0600037E RID: 894
		JK_Areas GetModel(Guid Area_ID);

		// Token: 0x0600037F RID: 895
		JK_Areas DataRowToModel(DataRow row);

		// Token: 0x06000380 RID: 896
		DataSet GetList(string strWhere);

		// Token: 0x06000381 RID: 897
		DataSet GetList(int Top, string strWhere, string filedOrder);

		// Token: 0x06000382 RID: 898
		int GetRecordCount(string strWhere);

		// Token: 0x06000383 RID: 899
		DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex);
	}
}
