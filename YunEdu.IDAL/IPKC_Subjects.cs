using System;
using System.Data;
using YunEdu.Model;

namespace YunEdu.IDAL
{
	// Token: 0x02000051 RID: 81
	public interface IPKC_Subjects
	{
		// Token: 0x0600042A RID: 1066
		bool Exists(Guid ID);

		// Token: 0x0600042B RID: 1067
		bool Add(PKC_Subjects model);

		// Token: 0x0600042C RID: 1068
		bool Update(PKC_Subjects model);

		// Token: 0x0600042D RID: 1069
		bool Delete(Guid ID);

		// Token: 0x0600042E RID: 1070
		bool DeleteList(string IDlist);

		// Token: 0x0600042F RID: 1071
		PKC_Subjects GetModel(Guid ID);

		// Token: 0x06000430 RID: 1072
		PKC_Subjects DataRowToModel(DataRow row);

		// Token: 0x06000431 RID: 1073
		DataSet GetList(string strWhere);

		// Token: 0x06000432 RID: 1074
		DataSet GetList(int Top, string strWhere, string filedOrder);

		// Token: 0x06000433 RID: 1075
		int GetRecordCount(string strWhere);

		// Token: 0x06000434 RID: 1076
		DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex);
	}
}
