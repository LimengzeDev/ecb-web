using System;
using System.Data;
using YunEdu.Model;

namespace YunEdu.IDAL
{
	// Token: 0x02000012 RID: 18
	public interface IJC_EC_User
	{
		// Token: 0x060000E1 RID: 225
		bool Exists(Guid ID);

		// Token: 0x060000E2 RID: 226
		bool Add(JC_EC_User model);

		// Token: 0x060000E3 RID: 227
		bool Update(JC_EC_User model);

		// Token: 0x060000E4 RID: 228
		bool Delete(Guid ID);

		// Token: 0x060000E5 RID: 229
		bool DeleteList(string IDlist);

		// Token: 0x060000E6 RID: 230
		JC_EC_User GetModel(Guid ID);

		// Token: 0x060000E7 RID: 231
		JC_EC_User DataRowToModel(DataRow row);

		// Token: 0x060000E8 RID: 232
		DataSet GetList(string strWhere);

		// Token: 0x060000E9 RID: 233
		DataSet GetList(int Top, string strWhere, string filedOrder);

		// Token: 0x060000EA RID: 234
		int GetRecordCount(string strWhere);

		// Token: 0x060000EB RID: 235
		DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex);

		// Token: 0x060000EC RID: 236
		bool Delete(Guid UserID, Guid TermID);
	}
}
