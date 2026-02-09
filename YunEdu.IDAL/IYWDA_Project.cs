using System;
using System.Data;
using YunEdu.Model;

namespace YunEdu.IDAL
{
	// Token: 0x02000063 RID: 99
	public interface IYWDA_Project
	{
		// Token: 0x0600050A RID: 1290
		int GetMaxId();

		// Token: 0x0600050B RID: 1291
		bool Exists(int ID);

		// Token: 0x0600050C RID: 1292
		int Add(YWDA_Project model);

		// Token: 0x0600050D RID: 1293
		bool Update(YWDA_Project model);

		// Token: 0x0600050E RID: 1294
		bool Delete(int ID);

		// Token: 0x0600050F RID: 1295
		bool DeleteList(string IDlist);

		// Token: 0x06000510 RID: 1296
		YWDA_Project GetModel(int ID);

		// Token: 0x06000511 RID: 1297
		YWDA_Project DataRowToModel(DataRow row);

		// Token: 0x06000512 RID: 1298
		DataSet GetList(string strWhere);

		// Token: 0x06000513 RID: 1299
		DataSet GetList(int Top, string strWhere, string filedOrder);

		// Token: 0x06000514 RID: 1300
		int GetRecordCount(string strWhere);

		// Token: 0x06000515 RID: 1301
		DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex);
	}
}
