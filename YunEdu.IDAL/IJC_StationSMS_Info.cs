using System;
using System.Data;
using YunEdu.Model;

namespace YunEdu.IDAL
{
	// Token: 0x02000029 RID: 41
	public interface IJC_StationSMS_Info
	{
		// Token: 0x06000205 RID: 517
		bool Exists(Guid ID);

		// Token: 0x06000206 RID: 518
		bool Add(JC_StationSMS_Info model);

		// Token: 0x06000207 RID: 519
		bool Update(JC_StationSMS_Info model);

		// Token: 0x06000208 RID: 520
		bool Delete(Guid ID);

		// Token: 0x06000209 RID: 521
		bool DeleteList(string IDlist);

		// Token: 0x0600020A RID: 522
		JC_StationSMS_Info GetModel(Guid ID);

		// Token: 0x0600020B RID: 523
		JC_StationSMS_Info DataRowToModel(DataRow row);

		// Token: 0x0600020C RID: 524
		DataSet GetList(string strWhere);

		// Token: 0x0600020D RID: 525
		DataSet GetList(int Top, string strWhere, string filedOrder);

		// Token: 0x0600020E RID: 526
		int GetRecordCount(string strWhere);

		// Token: 0x0600020F RID: 527
		DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex);
	}
}
