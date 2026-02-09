using System;
using System.Data;
using YunEdu.Common;
using YunEdu.Model;

namespace YunEdu.IDAL
{
	// Token: 0x02000004 RID: 4
	public interface Iaspnet_RolesAuthority
	{
		// Token: 0x06000028 RID: 40
		bool Exists(Guid AppId, Guid RoleId);

		// Token: 0x06000029 RID: 41
		bool Add(aspnet_RolesAuthority model);

		// Token: 0x0600002A RID: 42
		bool Update(aspnet_RolesAuthority model);

		// Token: 0x0600002B RID: 43
		bool Delete(Guid AppId, Guid RoleId, int ColumnId);

		// Token: 0x0600002C RID: 44
		bool Delete(Guid RoleId, int ColumnId);

		// Token: 0x0600002D RID: 45
		bool DeleteList(Guid AppId, string RoleIdlist);

		// Token: 0x0600002E RID: 46
		aspnet_RolesAuthority GetModel(Guid AppId, Guid RoleId, int ColumnId);

		// Token: 0x0600002F RID: 47
		aspnet_RolesAuthority GetModel(Guid RoleId, int ColumnId);

		// Token: 0x06000030 RID: 48
		aspnet_RolesAuthority DataRowToModel(DataRow row);

		// Token: 0x06000031 RID: 49
		DataSet GetList(string strWhere);

		// Token: 0x06000032 RID: 50
		DataSet GetList(int Top, string strWhere, string filedOrder);

		// Token: 0x06000033 RID: 51
		int GetRecordCount(string strWhere);

		// Token: 0x06000034 RID: 52
		DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex);

		// Token: 0x06000035 RID: 53
		string GetRoleAuthorityByUser(Guid AppId, Guid userId, string ColumnPath);

		// Token: 0x06000036 RID: 54
		string GetRoleAuthorityByUser(Guid userId, string ColumnPath, int type);

		// Token: 0x06000037 RID: 55
		string GetRoleWellcomeByUser(Guid AppId, Guid userId, string ColumnPath, CodeTable.ModuleType ModuleType);

		// Token: 0x06000038 RID: 56
		string GetRoleWellcomeByUser(Guid userId, string ColumnPath, CodeTable.ModuleType ModuleType);
	}
}
