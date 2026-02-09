using System;
using System.Data;
using YunEdu.Common;
using YunEdu.Model;

namespace YunEdu.IDAL
{
	// Token: 0x02000059 RID: 89
	public interface ISMS_Records
	{
		// Token: 0x0600048A RID: 1162
		bool Exists(Guid Id);

		// Token: 0x0600048B RID: 1163
		bool Add(SMS_Records model);

		// Token: 0x0600048C RID: 1164
		bool Update(SMS_Records model);

		// Token: 0x0600048D RID: 1165
		bool Delete(Guid Id);

		// Token: 0x0600048E RID: 1166
		bool DeleteList(string Idlist);

		// Token: 0x0600048F RID: 1167
		SMS_Records GetModel(Guid Id);

		// Token: 0x06000490 RID: 1168
		SMS_Records DataRowToModel(DataRow row);

		// Token: 0x06000491 RID: 1169
		DataSet GetList(string strWhere);

		// Token: 0x06000492 RID: 1170
		DataSet GetList(int Top, string strWhere, string filedOrder);

		// Token: 0x06000493 RID: 1171
		int GetRecordCount(string strWhere);

		// Token: 0x06000494 RID: 1172
		DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex);

		// Token: 0x06000495 RID: 1173
		DataSet GetRecords(string columnId, string userId = "");

		// Token: 0x06000496 RID: 1174
		int GetSendCount(int columnId, Guid userId);

		// Token: 0x06000497 RID: 1175
		DataSet GetRecordsStat(string columnPath, CodeTable.PaymentModule module, DateTime? begin, DateTime? end);

		// Token: 0x06000498 RID: 1176
		DataSet GetStatBySchool(string columnPath, DateTime? begin, DateTime? end);
	}
}
