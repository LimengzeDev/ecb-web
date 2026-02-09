using System;
using System.Data;
using YunEdu.Model;

namespace YunEdu.IDAL
{
	// Token: 0x0200005A RID: 90
	public interface ISMS_Records_Detail
	{
		// Token: 0x06000499 RID: 1177
		bool Exists(Guid Id);

		// Token: 0x0600049A RID: 1178
		bool Add(SMS_Records_Detail model);

		// Token: 0x0600049B RID: 1179
		bool Update(SMS_Records_Detail model);

		// Token: 0x0600049C RID: 1180
		bool Delete(Guid Id);

		// Token: 0x0600049D RID: 1181
		bool DeleteList(string Idlist);

		// Token: 0x0600049E RID: 1182
		SMS_Records_Detail GetModel(Guid Id);

		// Token: 0x0600049F RID: 1183
		SMS_Records_Detail DataRowToModel(DataRow row);

		// Token: 0x060004A0 RID: 1184
		DataSet GetList(string strWhere);

		// Token: 0x060004A1 RID: 1185
		DataSet GetList(int Top, string strWhere, string filedOrder);

		// Token: 0x060004A2 RID: 1186
		int GetRecordCount(string strWhere);

		// Token: 0x060004A3 RID: 1187
		DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex);
	}
}
