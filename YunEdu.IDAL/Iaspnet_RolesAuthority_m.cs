using System;
using System.Data;
using YunEdu.Model;

namespace YunEdu.IDAL
{
	// Token: 0x02000005 RID: 5
	public interface Iaspnet_RolesAuthority_m
	{
		// Token: 0x06000039 RID: 57
		bool Exists(Guid AppId, Guid RoleId);

		// Token: 0x0600003A RID: 58
		bool Add(aspnet_RolesAuthority_m model);

		// Token: 0x0600003B RID: 59
		bool Update(aspnet_RolesAuthority_m model);

		// Token: 0x0600003C RID: 60
		bool Delete(Guid AppId, Guid RoleId, int ColumnId);

		// Token: 0x0600003D RID: 61
		bool DeleteList(Guid AppId, string RoleIdlist);

		// Token: 0x0600003E RID: 62
		aspnet_RolesAuthority_m GetModel(Guid AppId, Guid RoleId, int ColumnId);

		// Token: 0x0600003F RID: 63
		aspnet_RolesAuthority_m DataRowToModel(DataRow row);

		// Token: 0x06000040 RID: 64
		DataSet GetList(string strWhere);

		// Token: 0x06000041 RID: 65
		DataSet GetList(int Top, string strWhere, string filedOrder);

		// Token: 0x06000042 RID: 66
		int GetRecordCount(string strWhere);

		// Token: 0x06000043 RID: 67
		DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex);

		// Token: 0x06000044 RID: 68
		string GetRoleAuthorityByUser(Guid AppId, Guid userId, string ColumnPath);
	}
}
