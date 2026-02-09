using System;
using System.Data;
using YunEdu.Model;

namespace YunEdu.IDAL
{
	// Token: 0x02000044 RID: 68
	public interface IJK_UserAuthority
	{
		// Token: 0x06000390 RID: 912
		bool Exists(Guid UserId, Guid JK_ID);

		// Token: 0x06000391 RID: 913
		bool Add(JK_UserAuthority model);

		// Token: 0x06000392 RID: 914
		bool Update(JK_UserAuthority model);

		// Token: 0x06000393 RID: 915
		bool Delete(Guid UserId, Guid JK_ID);

		// Token: 0x06000394 RID: 916
		JK_UserAuthority GetModel(Guid UserId, Guid JK_ID);

		// Token: 0x06000395 RID: 917
		JK_UserAuthority DataRowToModel(DataRow row);

		// Token: 0x06000396 RID: 918
		DataSet GetList(string strWhere);

		// Token: 0x06000397 RID: 919
		DataSet GetList(int Top, string strWhere, string filedOrder);

		// Token: 0x06000398 RID: 920
		int GetRecordCount(string strWhere);

		// Token: 0x06000399 RID: 921
		DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex);
	}
}
