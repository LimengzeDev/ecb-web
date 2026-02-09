using System;
using System.Data;
using YunEdu.Model;

namespace YunEdu.IDAL
{
	// Token: 0x0200005E RID: 94
	public interface IUserGroup_detail
	{
		// Token: 0x060004C8 RID: 1224
		bool Exists(Guid Id);

		// Token: 0x060004C9 RID: 1225
		bool Add(UserGroup_detail model);

		// Token: 0x060004CA RID: 1226
		bool Update(UserGroup_detail model);

		// Token: 0x060004CB RID: 1227
		bool Delete(Guid Id);

		// Token: 0x060004CC RID: 1228
		bool DeleteList(string Idlist);

		// Token: 0x060004CD RID: 1229
		UserGroup_detail GetModel(Guid Id);

		// Token: 0x060004CE RID: 1230
		UserGroup_detail DataRowToModel(DataRow row);

		// Token: 0x060004CF RID: 1231
		DataSet GetList(string strWhere);

		// Token: 0x060004D0 RID: 1232
		DataSet GetList(int Top, string strWhere, string filedOrder);

		// Token: 0x060004D1 RID: 1233
		int GetRecordCount(string strWhere);

		// Token: 0x060004D2 RID: 1234
		DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex);

		// Token: 0x060004D3 RID: 1235
		bool DeleteByGroupId(Guid groupId);

		// Token: 0x060004D4 RID: 1236
		DataSet GetListByGroupId(Guid groupId);

		// Token: 0x060004D5 RID: 1237
		DataSet GetNodeList(Guid groupId);
	}
}
