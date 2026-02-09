using System;
using System.Data;
using YunEdu.Model;

namespace YunEdu.IDAL
{
	// Token: 0x02000010 RID: 16
	public interface IJC_DutyScore
	{
		// Token: 0x060000C9 RID: 201
		bool Exists(Guid ID);

		// Token: 0x060000CA RID: 202
		bool Add(JC_DutyScore model);

		// Token: 0x060000CB RID: 203
		bool Update(JC_DutyScore model);

		// Token: 0x060000CC RID: 204
		bool Delete(Guid ID);

		// Token: 0x060000CD RID: 205
		bool DeleteList(string IDlist);

		// Token: 0x060000CE RID: 206
		JC_DutyScore GetModel(Guid ID);

		// Token: 0x060000CF RID: 207
		JC_DutyScore DataRowToModel(DataRow row);

		// Token: 0x060000D0 RID: 208
		DataSet GetList(string strWhere);

		// Token: 0x060000D1 RID: 209
		DataSet GetList(int Top, string strWhere, string filedOrder);

		// Token: 0x060000D2 RID: 210
		int GetRecordCount(string strWhere);

		// Token: 0x060000D3 RID: 211
		DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex);

		// Token: 0x060000D4 RID: 212
		bool DeleteByWhere(string strWhere);
	}
}
