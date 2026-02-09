using System;
using System.Data;
using YunEdu.Model;

namespace YunEdu.IDAL
{
	// Token: 0x0200000A RID: 10
	public interface IJC_ChangeClass
	{
		// Token: 0x06000074 RID: 116
		bool Exists(Guid Id);

		// Token: 0x06000075 RID: 117
		bool Add(JC_ChangeClass model);

		// Token: 0x06000076 RID: 118
		bool Update(JC_ChangeClass model);

		// Token: 0x06000077 RID: 119
		bool Delete(Guid Id);

		// Token: 0x06000078 RID: 120
		bool DeleteList(string Idlist);

		// Token: 0x06000079 RID: 121
		JC_ChangeClass GetModel(Guid Id);

		// Token: 0x0600007A RID: 122
		JC_ChangeClass DataRowToModel(DataRow row);

		// Token: 0x0600007B RID: 123
		DataSet GetList(string strWhere);

		// Token: 0x0600007C RID: 124
		DataSet GetList(int Top, string strWhere, string filedOrder);

		// Token: 0x0600007D RID: 125
		int GetRecordCount(string strWhere);

		// Token: 0x0600007E RID: 126
		DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex);
	}
}
