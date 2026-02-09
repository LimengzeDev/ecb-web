using System;
using System.Data;
using YunEdu.Model;

namespace YunEdu.IDAL
{
	// Token: 0x02000058 RID: 88
	public interface ISMS_Config
	{
		// Token: 0x0600047E RID: 1150
		bool Exists(Guid Id);

		// Token: 0x0600047F RID: 1151
		bool Add(SMS_Config model);

		// Token: 0x06000480 RID: 1152
		bool Update(SMS_Config model);

		// Token: 0x06000481 RID: 1153
		bool Delete(Guid Id);

		// Token: 0x06000482 RID: 1154
		bool DeleteList(string Idlist);

		// Token: 0x06000483 RID: 1155
		SMS_Config GetModel(Guid Id);

		// Token: 0x06000484 RID: 1156
		SMS_Config DataRowToModel(DataRow row);

		// Token: 0x06000485 RID: 1157
		DataSet GetList(string strWhere);

		// Token: 0x06000486 RID: 1158
		DataSet GetList(int Top, string strWhere, string filedOrder);

		// Token: 0x06000487 RID: 1159
		int GetRecordCount(string strWhere);

		// Token: 0x06000488 RID: 1160
		DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex);

		// Token: 0x06000489 RID: 1161
		SMS_Config GetModel(int columnId, string columnPath);
	}
}
