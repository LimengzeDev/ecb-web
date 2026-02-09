using System;
using System.Data;
using YunEdu.Model;

namespace YunEdu.IDAL
{
	// Token: 0x02000057 RID: 87
	public interface ISMS_BuyModule
	{
		// Token: 0x06000472 RID: 1138
		bool Exists(Guid Id);

		// Token: 0x06000473 RID: 1139
		bool Add(SMS_BuyModule model);

		// Token: 0x06000474 RID: 1140
		bool Update(SMS_BuyModule model);

		// Token: 0x06000475 RID: 1141
		bool Delete(Guid Id);

		// Token: 0x06000476 RID: 1142
		bool DeleteList(string Idlist);

		// Token: 0x06000477 RID: 1143
		SMS_BuyModule GetModel(Guid Id);

		// Token: 0x06000478 RID: 1144
		SMS_BuyModule DataRowToModel(DataRow row);

		// Token: 0x06000479 RID: 1145
		DataSet GetList(string strWhere);

		// Token: 0x0600047A RID: 1146
		DataSet GetList(int Top, string strWhere, string filedOrder);

		// Token: 0x0600047B RID: 1147
		int GetRecordCount(string strWhere);

		// Token: 0x0600047C RID: 1148
		DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex);

		// Token: 0x0600047D RID: 1149
		SMS_BuyModule GetModel(Guid moduleId, Guid userId);
	}
}
