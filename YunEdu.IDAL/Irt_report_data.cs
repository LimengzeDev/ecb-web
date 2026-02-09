using System;
using System.Data;
using YunEdu.Model;

namespace YunEdu.IDAL
{
	// Token: 0x02000064 RID: 100
	public interface Irt_report_data
	{
		// Token: 0x06000516 RID: 1302
		int GetMaxId();

		// Token: 0x06000517 RID: 1303
		bool Exists(Guid AppId, int ColumnId, int ReportCode);

		// Token: 0x06000518 RID: 1304
		bool Add(rt_report_data model);

		// Token: 0x06000519 RID: 1305
		bool Update(rt_report_data model);

		// Token: 0x0600051A RID: 1306
		bool Delete(Guid AppId, int ColumnId, int ReportCode);

		// Token: 0x0600051B RID: 1307
		rt_report_data GetModel(Guid AppId, int ColumnId, int ReportCode);

		// Token: 0x0600051C RID: 1308
		rt_report_data DataRowToModel(DataRow row);

		// Token: 0x0600051D RID: 1309
		DataSet GetList(string strWhere);

		// Token: 0x0600051E RID: 1310
		DataSet GetList(int Top, string strWhere, string filedOrder);

		// Token: 0x0600051F RID: 1311
		int GetRecordCount(string strWhere);

		// Token: 0x06000520 RID: 1312
		DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex);
	}
}
