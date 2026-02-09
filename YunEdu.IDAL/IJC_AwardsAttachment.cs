using System;
using System.Data;
using YunEdu.Model;

namespace YunEdu.IDAL
{
	// Token: 0x02000009 RID: 9
	public interface IJC_AwardsAttachment
	{
		// Token: 0x06000069 RID: 105
		bool Exists(Guid ID);

		// Token: 0x0600006A RID: 106
		bool Add(JC_AwardsAttachment model);

		// Token: 0x0600006B RID: 107
		bool Update(JC_AwardsAttachment model);

		// Token: 0x0600006C RID: 108
		bool Delete(Guid HonorCode, string idlist);

		// Token: 0x0600006D RID: 109
		bool DeleteList(string idlist);

		// Token: 0x0600006E RID: 110
		JC_AwardsAttachment GetModel(Guid ID);

		// Token: 0x0600006F RID: 111
		JC_AwardsAttachment DataRowToModel(DataRow row);

		// Token: 0x06000070 RID: 112
		DataSet GetList(string strWhere);

		// Token: 0x06000071 RID: 113
		DataSet GetList(int Top, string strWhere, string filedOrder);

		// Token: 0x06000072 RID: 114
		int GetRecordCount(string strWhere);

		// Token: 0x06000073 RID: 115
		DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex);
	}
}
