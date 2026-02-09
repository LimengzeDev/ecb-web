using System;
using System.Data;
using YunEdu.Model;

namespace YunEdu.IDAL
{
	// Token: 0x02000028 RID: 40
	public interface IJC_SocialServices
	{
		// Token: 0x060001FA RID: 506
		bool Exists(Guid ID);

		// Token: 0x060001FB RID: 507
		bool Add(JC_SocialServices model);

		// Token: 0x060001FC RID: 508
		bool Update(JC_SocialServices model);

		// Token: 0x060001FD RID: 509
		bool Delete(Guid ID);

		// Token: 0x060001FE RID: 510
		bool DeleteList(string IDlist);

		// Token: 0x060001FF RID: 511
		JC_SocialServices GetModel(Guid ID);

		// Token: 0x06000200 RID: 512
		JC_SocialServices DataRowToModel(DataRow row);

		// Token: 0x06000201 RID: 513
		DataSet GetList(string strWhere);

		// Token: 0x06000202 RID: 514
		DataSet GetList(int Top, string strWhere, string filedOrder);

		// Token: 0x06000203 RID: 515
		int GetRecordCount(string strWhere);

		// Token: 0x06000204 RID: 516
		DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex);
	}
}
