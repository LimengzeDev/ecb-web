using System;
using System.Data;
using YunEdu.Model;

namespace YunEdu.IDAL
{
	// Token: 0x02000061 RID: 97
	public interface IWX_Users
	{
		// Token: 0x060004ED RID: 1261
		bool Exists(Guid Id);

		// Token: 0x060004EE RID: 1262
		bool Add(WX_Users model);

		// Token: 0x060004EF RID: 1263
		bool Update(WX_Users model);

		// Token: 0x060004F0 RID: 1264
		bool Delete(Guid Id);

		// Token: 0x060004F1 RID: 1265
		bool DeleteList(string Idlist);

		// Token: 0x060004F2 RID: 1266
		WX_Users GetModel(Guid Id);

		// Token: 0x060004F3 RID: 1267
		WX_Users DataRowToModel(DataRow row);

		// Token: 0x060004F4 RID: 1268
		DataSet GetList(string strWhere);

		// Token: 0x060004F5 RID: 1269
		DataSet GetList(int Top, string strWhere, string filedOrder);

		// Token: 0x060004F6 RID: 1270
		int GetRecordCount(string strWhere);

		// Token: 0x060004F7 RID: 1271
		DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex);

		// Token: 0x060004F8 RID: 1272
		bool SynchroData(WX_Users user);

		// Token: 0x060004F9 RID: 1273
		bool IsUserConcern(Guid userId);

		// Token: 0x060004FA RID: 1274
		DataSet GetUserConcernStat(int columnId);

		// Token: 0x060004FB RID: 1275
		DataSet GetSchoolsStat(int columnId);
	}
}
