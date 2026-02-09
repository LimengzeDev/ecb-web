using System;
using System.Data;
using YunEdu.Model;

namespace YunEdu.IDAL
{
	// Token: 0x0200005D RID: 93
	public interface IUserGroup
	{
		// Token: 0x060004BC RID: 1212
		bool Exists(Guid Id);

		// Token: 0x060004BD RID: 1213
		bool Add(UserGroup model);

		// Token: 0x060004BE RID: 1214
		bool Update(UserGroup model);

		// Token: 0x060004BF RID: 1215
		bool Delete(Guid Id);

		// Token: 0x060004C0 RID: 1216
		bool DeleteList(string Idlist);

		// Token: 0x060004C1 RID: 1217
		UserGroup GetModel(Guid Id);

		// Token: 0x060004C2 RID: 1218
		UserGroup DataRowToModel(DataRow row);

		// Token: 0x060004C3 RID: 1219
		DataSet GetList(string strWhere);

		// Token: 0x060004C4 RID: 1220
		DataSet GetList(int Top, string strWhere, string filedOrder);

		// Token: 0x060004C5 RID: 1221
		int GetRecordCount(string strWhere);

		// Token: 0x060004C6 RID: 1222
		DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex);

		// Token: 0x060004C7 RID: 1223
		DataSet GetList(string strWhere, string fields);
	}
}
