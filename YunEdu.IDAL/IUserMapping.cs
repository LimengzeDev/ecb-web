using System;
using System.Data;
using YunEdu.Model;

namespace YunEdu.IDAL
{
	// Token: 0x0200005F RID: 95
	public interface IUserMapping
	{
		// Token: 0x060004D6 RID: 1238
		bool Add(UserMapping model);

		// Token: 0x060004D7 RID: 1239
		bool Update(UserMapping model);

		// Token: 0x060004D8 RID: 1240
		bool Delete(int WebSiteID, Guid UserId);

		// Token: 0x060004D9 RID: 1241
		UserMapping GetModelByUserId(Guid UserId, int WebSiteID);

		// Token: 0x060004DA RID: 1242
		UserMapping GetModelByMapUserName(string userName);

		// Token: 0x060004DB RID: 1243
		UserMapping DataRowToModel(DataRow row);

		// Token: 0x060004DC RID: 1244
		DataSet GetList(string strWhere);

		// Token: 0x060004DD RID: 1245
		DataSet GetList(int Top, string strWhere, string filedOrder);

		// Token: 0x060004DE RID: 1246
		int GetRecordCount(string strWhere);

		// Token: 0x060004DF RID: 1247
		DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex);

		// Token: 0x060004E0 RID: 1248
		UserMapping GetModelByMapUserName(string userName, int websiteId);
	}
}
