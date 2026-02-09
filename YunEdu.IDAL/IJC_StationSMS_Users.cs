using System;
using System.Data;
using YunEdu.Model;

namespace YunEdu.IDAL
{
	// Token: 0x0200002A RID: 42
	public interface IJC_StationSMS_Users
	{
		// Token: 0x06000210 RID: 528
		bool Exists(Guid ID);

		// Token: 0x06000211 RID: 529
		bool Add(JC_StationSMS_Users model);

		// Token: 0x06000212 RID: 530
		bool Update(JC_StationSMS_Users model);

		// Token: 0x06000213 RID: 531
		bool Delete(Guid ID);

		// Token: 0x06000214 RID: 532
		bool DeleteList(string IDlist);

		// Token: 0x06000215 RID: 533
		JC_StationSMS_Users GetModel(Guid ID);

		// Token: 0x06000216 RID: 534
		JC_StationSMS_Users DataRowToModel(DataRow row);

		// Token: 0x06000217 RID: 535
		DataSet GetList(string strWhere);

		// Token: 0x06000218 RID: 536
		DataSet GetList(int Top, string strWhere, string filedOrder);

		// Token: 0x06000219 RID: 537
		int GetRecordCount(string strWhere);

		// Token: 0x0600021A RID: 538
		DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex);

		// Token: 0x0600021B RID: 539
		bool BatAdd(Guid StationSmsId, DataTable Users);

		// Token: 0x0600021C RID: 540
		JC_StationSMS_Users GetModel(Guid ID, string UserName);

		// Token: 0x0600021D RID: 541
		bool DeleteByStation(Guid StationSmsId);
	}
}
