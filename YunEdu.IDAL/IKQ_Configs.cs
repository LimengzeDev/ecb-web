using System;
using System.Data;
using YunEdu.Model;

namespace YunEdu.IDAL
{
	// Token: 0x02000045 RID: 69
	public interface IKQ_Configs
	{
		// Token: 0x0600039A RID: 922
		bool Exists(Guid ConfigID);

		// Token: 0x0600039B RID: 923
		bool Add(KQ_Configs model);

		// Token: 0x0600039C RID: 924
		bool Update(KQ_Configs model);

		// Token: 0x0600039D RID: 925
		bool Delete(Guid ConfigID);

		// Token: 0x0600039E RID: 926
		bool DeleteList(string ConfigIDlist);

		// Token: 0x0600039F RID: 927
		KQ_Configs GetModel(Guid ConfigID);

		// Token: 0x060003A0 RID: 928
		KQ_Configs DataRowToModel(DataRow row);

		// Token: 0x060003A1 RID: 929
		DataSet GetList(string strWhere);

		// Token: 0x060003A2 RID: 930
		DataSet GetList(int Top, string strWhere, string filedOrder);

		// Token: 0x060003A3 RID: 931
		int GetRecordCount(string strWhere);

		// Token: 0x060003A4 RID: 932
		DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex);

		// Token: 0x060003A5 RID: 933
		DataSet GetUsersByDeptId(string deptId);
	}
}
