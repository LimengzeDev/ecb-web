using System;
using System.Data;
using YunEdu.Model;

namespace YunEdu.IDAL
{
	// Token: 0x02000006 RID: 6
	public interface Iaspnet_UsersAuthority
	{
		// Token: 0x06000045 RID: 69
		bool Exists(Guid UserId);

		// Token: 0x06000046 RID: 70
		bool Add(aspnet_UsersAuthority model);

		// Token: 0x06000047 RID: 71
		bool Update(aspnet_UsersAuthority model);

		// Token: 0x06000048 RID: 72
		bool Delete(Guid UserId);

		// Token: 0x06000049 RID: 73
		bool DeleteList(string UserIdlist);

		// Token: 0x0600004A RID: 74
		aspnet_UsersAuthority GetModel(Guid UserId);

		// Token: 0x0600004B RID: 75
		aspnet_UsersAuthority DataRowToModel(DataRow row);

		// Token: 0x0600004C RID: 76
		DataSet GetList(string strWhere);

		// Token: 0x0600004D RID: 77
		DataSet GetList(int Top, string strWhere, string filedOrder);

		// Token: 0x0600004E RID: 78
		int GetRecordCount(string strWhere);

		// Token: 0x0600004F RID: 79
		DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex);
	}
}
