using System;
using System.Data;
using YunEdu.Model;

namespace YunEdu.IDAL
{
	// Token: 0x02000065 RID: 101
	public interface Irt_report_params
	{
		// Token: 0x06000521 RID: 1313
		bool Exists(Guid ID);

		// Token: 0x06000522 RID: 1314
		bool Add(rt_report_params model);

		// Token: 0x06000523 RID: 1315
		bool Update(rt_report_params model);

		// Token: 0x06000524 RID: 1316
		bool Delete(Guid ID);

		// Token: 0x06000525 RID: 1317
		bool DeleteList(string IDlist);

		// Token: 0x06000526 RID: 1318
		rt_report_params GetModel(Guid ID);

		// Token: 0x06000527 RID: 1319
		rt_report_params DataRowToModel(DataRow row);

		// Token: 0x06000528 RID: 1320
		DataSet GetList(string strWhere);

		// Token: 0x06000529 RID: 1321
		DataSet GetList(int Top, string strWhere, string filedOrder);

		// Token: 0x0600052A RID: 1322
		int GetRecordCount(string strWhere);

		// Token: 0x0600052B RID: 1323
		DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex);

		// Token: 0x0600052C RID: 1324
		bool Delete(Guid appId, int columnId, int repairCode);
	}
}
