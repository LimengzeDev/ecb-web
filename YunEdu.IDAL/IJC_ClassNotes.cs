using System;
using System.Data;
using YunEdu.Model;

namespace YunEdu.IDAL
{
	// Token: 0x0200000D RID: 13
	public interface IJC_ClassNotes
	{
		// Token: 0x0600009B RID: 155
		bool Exists(Guid ID);

		// Token: 0x0600009C RID: 156
		bool Add(JC_ClassNotes model);

		// Token: 0x0600009D RID: 157
		bool Update(JC_ClassNotes model);

		// Token: 0x0600009E RID: 158
		bool Delete(Guid ID);

		// Token: 0x0600009F RID: 159
		bool DeleteList(string IDlist);

		// Token: 0x060000A0 RID: 160
		JC_ClassNotes GetModel(Guid ID);

		// Token: 0x060000A1 RID: 161
		JC_ClassNotes DataRowToModel(DataRow row);

		// Token: 0x060000A2 RID: 162
		DataSet GetList(string strWhere);

		// Token: 0x060000A3 RID: 163
		DataSet GetList(int Top, string strWhere, string filedOrder);

		// Token: 0x060000A4 RID: 164
		int GetRecordCount(string strWhere);

		// Token: 0x060000A5 RID: 165
		DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex);

		// Token: 0x060000A6 RID: 166
		DataSet GetDetailInfo(Guid id);
	}
}
