using System;
using System.Data;
using YunEdu.Model;

namespace YunEdu.IDAL
{
	// Token: 0x0200005C RID: 92
	public interface ISMS_User_Config
	{
		// Token: 0x060004B0 RID: 1200
		bool Exists(Guid Id);

		// Token: 0x060004B1 RID: 1201
		bool Add(SMS_User_Config model);

		// Token: 0x060004B2 RID: 1202
		bool Update(SMS_User_Config model);

		// Token: 0x060004B3 RID: 1203
		bool Delete(Guid Id);

		// Token: 0x060004B4 RID: 1204
		bool DeleteList(string Idlist);

		// Token: 0x060004B5 RID: 1205
		SMS_User_Config GetModel(Guid Id);

		// Token: 0x060004B6 RID: 1206
		SMS_User_Config DataRowToModel(DataRow row);

		// Token: 0x060004B7 RID: 1207
		DataSet GetList(string strWhere);

		// Token: 0x060004B8 RID: 1208
		DataSet GetList(int Top, string strWhere, string filedOrder);

		// Token: 0x060004B9 RID: 1209
		int GetRecordCount(string strWhere);

		// Token: 0x060004BA RID: 1210
		DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex);

		// Token: 0x060004BB RID: 1211
		SMS_User_Config GetModel(int columnId, Guid userId);
	}
}
