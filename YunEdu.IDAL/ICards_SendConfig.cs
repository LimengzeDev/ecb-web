using System;
using System.Data;
using YunEdu.Model;

namespace YunEdu.IDAL
{
	// Token: 0x02000008 RID: 8
	public interface ICards_SendConfig
	{
		// Token: 0x0600005D RID: 93
		bool Exists(Guid ID);

		// Token: 0x0600005E RID: 94
		bool Add(Cards_SendConfig model);

		// Token: 0x0600005F RID: 95
		bool Update(Cards_SendConfig model);

		// Token: 0x06000060 RID: 96
		bool Delete(Guid ID);

		// Token: 0x06000061 RID: 97
		bool DeleteList(string IDlist);

		// Token: 0x06000062 RID: 98
		Cards_SendConfig GetModel(Guid ID);

		// Token: 0x06000063 RID: 99
		Cards_SendConfig DataRowToModel(DataRow row);

		// Token: 0x06000064 RID: 100
		DataSet GetList(string strWhere);

		// Token: 0x06000065 RID: 101
		DataSet GetList(int Top, string strWhere, string filedOrder);

		// Token: 0x06000066 RID: 102
		int GetRecordCount(string strWhere);

		// Token: 0x06000067 RID: 103
		DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex);

		// Token: 0x06000068 RID: 104
		bool Delete(string strWhere);
	}
}
