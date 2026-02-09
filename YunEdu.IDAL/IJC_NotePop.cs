using System;
using System.Data;
using YunEdu.Model;

namespace YunEdu.IDAL
{
	// Token: 0x0200001F RID: 31
	public interface IJC_NotePop
	{
		// Token: 0x06000191 RID: 401
		bool Exists(Guid Id);

		// Token: 0x06000192 RID: 402
		bool Add(JC_NotePop model);

		// Token: 0x06000193 RID: 403
		bool Update(JC_NotePop model);

		// Token: 0x06000194 RID: 404
		bool Delete(Guid Id);

		// Token: 0x06000195 RID: 405
		bool DeleteList(string Idlist);

		// Token: 0x06000196 RID: 406
		JC_NotePop GetModel(Guid Id);

		// Token: 0x06000197 RID: 407
		JC_NotePop DataRowToModel(DataRow row);

		// Token: 0x06000198 RID: 408
		DataSet GetList(string strWhere);

		// Token: 0x06000199 RID: 409
		DataSet GetList(int Top, string strWhere, string filedOrder);

		// Token: 0x0600019A RID: 410
		int GetRecordCount(string strWhere);

		// Token: 0x0600019B RID: 411
		DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex);

		// Token: 0x0600019C RID: 412
		JC_NotePop GetEnabled(int columnId);

		// Token: 0x0600019D RID: 413
		bool SetEnabled(Guid id);
	}
}
