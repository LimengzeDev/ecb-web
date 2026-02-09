using System;
using System.Data;
using YunEdu.Model;

namespace YunEdu.IDAL
{
	// Token: 0x02000003 RID: 3
	public interface Iaspnet_Modules_m
	{
		// Token: 0x06000017 RID: 23
		bool Exists(Guid AppId, string ModuleId);

		// Token: 0x06000018 RID: 24
		bool Add(aspnet_Modules_m model);

		// Token: 0x06000019 RID: 25
		bool Update(aspnet_Modules_m model);

		// Token: 0x0600001A RID: 26
		bool Delete(Guid AppId, string ModuleId);

		// Token: 0x0600001B RID: 27
		bool DeleteList(Guid AppId, string ModuleIdlist);

		// Token: 0x0600001C RID: 28
		aspnet_Modules_m GetModel(Guid AppId, string ModuleId);

		// Token: 0x0600001D RID: 29
		aspnet_Modules_m DataRowToModel(DataRow row);

		// Token: 0x0600001E RID: 30
		DataSet GetList(string strWhere);

		// Token: 0x0600001F RID: 31
		DataSet GetList(int Top, string strWhere, string filedOrder);

		// Token: 0x06000020 RID: 32
		int GetRecordCount(string strWhere);

		// Token: 0x06000021 RID: 33
		DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex);

		// Token: 0x06000022 RID: 34
		DataSet GetModuleTree(string strWhere);

		// Token: 0x06000023 RID: 35
		void MoveUp(Guid AppId, string ModuleId);

		// Token: 0x06000024 RID: 36
		void MoveDown(Guid AppId, string ModuleId);

		// Token: 0x06000025 RID: 37
		string GetMaxModuleId(Guid AppId, string parentModuleId);

		// Token: 0x06000026 RID: 38
		bool IsHasChild(Guid AppId, string parentModuleId);

		// Token: 0x06000027 RID: 39
		DataSet GetModule(string roleName, int columnId, string strWhere);
	}
}
