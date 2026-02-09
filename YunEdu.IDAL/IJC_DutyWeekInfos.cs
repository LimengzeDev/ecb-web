using System;
using System.Data;
using YunEdu.Model;

namespace YunEdu.IDAL
{
	// Token: 0x02000011 RID: 17
	public interface IJC_DutyWeekInfos
	{
		// Token: 0x060000D5 RID: 213
		bool Exists(Guid ID);

		// Token: 0x060000D6 RID: 214
		bool Add(JC_DutyWeekInfos model);

		// Token: 0x060000D7 RID: 215
		bool Update(JC_DutyWeekInfos model);

		// Token: 0x060000D8 RID: 216
		bool Delete(Guid ID);

		// Token: 0x060000D9 RID: 217
		bool DeleteList(string IDlist);

		// Token: 0x060000DA RID: 218
		JC_DutyWeekInfos GetModel(Guid ID);

		// Token: 0x060000DB RID: 219
		JC_DutyWeekInfos DataRowToModel(DataRow row);

		// Token: 0x060000DC RID: 220
		DataSet GetList(string strWhere);

		// Token: 0x060000DD RID: 221
		DataSet GetList(int Top, string strWhere, string filedOrder);

		// Token: 0x060000DE RID: 222
		int GetRecordCount(string strWhere);

		// Token: 0x060000DF RID: 223
		DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex);

		// Token: 0x060000E0 RID: 224
		bool DeleteByWhere(string strWhere);
	}
}
