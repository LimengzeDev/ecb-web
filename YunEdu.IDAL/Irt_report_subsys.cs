using System;
using System.Data;
using YunEdu.Model;

namespace YunEdu.IDAL
{
	// Token: 0x02000066 RID: 102
	public interface Irt_report_subsys
	{
		// Token: 0x0600052D RID: 1325
		int GetMaxId();

		// Token: 0x0600052E RID: 1326
		bool Exists(Guid AppId, int ColumnId, int ReportCode);

		// Token: 0x0600052F RID: 1327
		bool Add(rt_report_subsys model);

		// Token: 0x06000530 RID: 1328
		bool Update(rt_report_subsys model);

		// Token: 0x06000531 RID: 1329
		bool Delete(Guid AppId, int ColumnId, int ReportCode);

		// Token: 0x06000532 RID: 1330
		rt_report_subsys GetModel(Guid AppId, int ColumnId, int ReportCode);

		// Token: 0x06000533 RID: 1331
		rt_report_subsys DataRowToModel(DataRow row);

		// Token: 0x06000534 RID: 1332
		DataSet GetList(string strWhere);

		// Token: 0x06000535 RID: 1333
		DataSet GetList(int Top, string strWhere, string filedOrder);

		// Token: 0x06000536 RID: 1334
		int GetRecordCount(string strWhere);

		// Token: 0x06000537 RID: 1335
		DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex);

		// Token: 0x06000538 RID: 1336
		void MoveUp(Guid AppId, int ColumnId, int ReportCode);

		// Token: 0x06000539 RID: 1337
		void MoveDown(Guid AppId, int ColumnId, int ReportCode);
	}
}
