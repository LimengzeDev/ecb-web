using System;
using System.Data;
using YunEdu.Model;

namespace YunEdu.IDAL
{
	// Token: 0x02000062 RID: 98
	public interface IYWDA_Info
	{
		// Token: 0x060004FC RID: 1276
		bool Exists(Guid ID);

		// Token: 0x060004FD RID: 1277
		bool Add(YWDA_Info model);

		// Token: 0x060004FE RID: 1278
		bool Update(YWDA_Info model);

		// Token: 0x060004FF RID: 1279
		bool Delete(Guid ID);

		// Token: 0x06000500 RID: 1280
		bool DeleteList(string IDlist);

		// Token: 0x06000501 RID: 1281
		YWDA_Info GetModel(Guid ID);

		// Token: 0x06000502 RID: 1282
		YWDA_Info DataRowToModel(DataRow row);

		// Token: 0x06000503 RID: 1283
		DataSet GetList(string strWhere);

		// Token: 0x06000504 RID: 1284
		DataSet GetList(int Top, string strWhere, string filedOrder);

		// Token: 0x06000505 RID: 1285
		int GetRecordCount(string ShowField, string strWhere);

		// Token: 0x06000506 RID: 1286
		DataSet GetListByPage(string tblName, int PageSize, int PageIndex, string ShowField, string strWhere, string OrderField);

		// Token: 0x06000507 RID: 1287
		bool Delete(Guid UserId, Guid TermId, int Project);

		// Token: 0x06000508 RID: 1288
		bool Delete(Guid UserId, Guid TermId, int Project, DateTime dt);

		// Token: 0x06000509 RID: 1289
		DataSet GetListByGroup(Guid Group);
	}
}
