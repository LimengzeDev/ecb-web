using System;
using System.Data;
using YunEdu.Model;

namespace YunEdu.IDAL
{
	// Token: 0x0200005B RID: 91
	public interface ISMS_TryModule
	{
		// Token: 0x060004A4 RID: 1188
		bool Exists(Guid Id);

		// Token: 0x060004A5 RID: 1189
		bool Add(SMS_TryModule model);

		// Token: 0x060004A6 RID: 1190
		bool Update(SMS_TryModule model);

		// Token: 0x060004A7 RID: 1191
		bool Delete(Guid Id);

		// Token: 0x060004A8 RID: 1192
		bool DeleteList(string Idlist);

		// Token: 0x060004A9 RID: 1193
		SMS_TryModule GetModel(Guid Id);

		// Token: 0x060004AA RID: 1194
		SMS_TryModule DataRowToModel(DataRow row);

		// Token: 0x060004AB RID: 1195
		DataSet GetList(string strWhere);

		// Token: 0x060004AC RID: 1196
		DataSet GetList(int Top, string strWhere, string filedOrder);

		// Token: 0x060004AD RID: 1197
		int GetRecordCount(string strWhere);

		// Token: 0x060004AE RID: 1198
		DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex);

		// Token: 0x060004AF RID: 1199
		SMS_TryModule GetModel(Guid moduleId, Guid userId);
	}
}
