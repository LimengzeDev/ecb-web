using System;
using System.Data;
using YunEdu.Model;

namespace YunEdu.IDAL
{
	// Token: 0x02000019 RID: 25
	public interface IJC_HoliDay
	{
		// Token: 0x06000142 RID: 322
		bool Exists(Guid ID);

		// Token: 0x06000143 RID: 323
		bool Add(JC_HoliDay model);

		// Token: 0x06000144 RID: 324
		bool Update(JC_HoliDay model);

		// Token: 0x06000145 RID: 325
		bool Delete(Guid ID);

		// Token: 0x06000146 RID: 326
		bool DeleteList(string IDlist);

		// Token: 0x06000147 RID: 327
		JC_HoliDay GetModel(Guid ID);

		// Token: 0x06000148 RID: 328
		JC_HoliDay DataRowToModel(DataRow row);

		// Token: 0x06000149 RID: 329
		DataSet GetList(string strWhere);

		// Token: 0x0600014A RID: 330
		DataSet GetList(int Top, string strWhere, string filedOrder);

		// Token: 0x0600014B RID: 331
		int GetRecordCount(string strWhere);

		// Token: 0x0600014C RID: 332
		DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex);

		// Token: 0x0600014D RID: 333
		DataSet GetDaysByMonth(Guid gradeId, int month);

		// Token: 0x0600014E RID: 334
		int SetHoliday(int columnid, string columnpath, Guid gradeid, int month, string daylist);
	}
}
