using System;
using System.Data;
using YunEdu.Model;

namespace YunEdu.IDAL
{
	// Token: 0x0200000C RID: 12
	public interface IJC_ClassLogs
	{
		// Token: 0x06000090 RID: 144
		bool Exists(Guid ID);

		// Token: 0x06000091 RID: 145
		bool Add(JC_ClassLogs model);

		// Token: 0x06000092 RID: 146
		bool Update(JC_ClassLogs model);

		// Token: 0x06000093 RID: 147
		bool Delete(Guid ID);

		// Token: 0x06000094 RID: 148
		bool DeleteList(string IDlist);

		// Token: 0x06000095 RID: 149
		JC_ClassLogs GetModel(Guid ID);

		// Token: 0x06000096 RID: 150
		JC_ClassLogs DataRowToModel(DataRow row);

		// Token: 0x06000097 RID: 151
		DataSet GetList(string strWhere);

		// Token: 0x06000098 RID: 152
		DataSet GetList(int Top, string strWhere, string filedOrder);

		// Token: 0x06000099 RID: 153
		int GetRecordCount(string strWhere);

		// Token: 0x0600009A RID: 154
		DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex);
	}
}
