using System;
using System.Data;
using YunEdu.Model;

namespace YunEdu.IDAL
{
	// Token: 0x02000053 RID: 83
	public interface IPKC_Tests
	{
		// Token: 0x06000443 RID: 1091
		bool Exists(Guid TestId);

		// Token: 0x06000444 RID: 1092
		bool Add(PKC_Tests model);

		// Token: 0x06000445 RID: 1093
		bool Update(PKC_Tests model);

		// Token: 0x06000446 RID: 1094
		bool Delete(Guid TestId);

		// Token: 0x06000447 RID: 1095
		bool DeleteList(string TestIdlist);

		// Token: 0x06000448 RID: 1096
		PKC_Tests GetModel(Guid TestId);

		// Token: 0x06000449 RID: 1097
		PKC_Tests DataRowToModel(DataRow row);

		// Token: 0x0600044A RID: 1098
		DataSet GetList(string strWhere);

		// Token: 0x0600044B RID: 1099
		DataSet GetList(int Top, string strWhere, string filedOrder);

		// Token: 0x0600044C RID: 1100
		int GetRecordCount(string strWhere);

		// Token: 0x0600044D RID: 1101
		DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex);
	}
}
