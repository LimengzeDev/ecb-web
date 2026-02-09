using System;
using System.Data;
using YunEdu.Model;

namespace YunEdu.IDAL
{
	// Token: 0x02000002 RID: 2
	public interface Iaspnet_Modules
	{
		// Token: 0x06000001 RID: 1
		bool Exists(Guid AppId, string ModuleId, int ColumnId, int ModuleType);

		// Token: 0x06000002 RID: 2
		bool Add(aspnet_Modules model);

		// Token: 0x06000003 RID: 3
		bool Update(aspnet_Modules model);

		// Token: 0x06000004 RID: 4
		bool Delete(Guid AppId, string ModuleId, int ColumnId, int ModuleType);

		// Token: 0x06000005 RID: 5
		bool DeleteList(Guid AppId, string ModuleIdlist, int ColumnId, int ModuleType);

		// Token: 0x06000006 RID: 6
		aspnet_Modules GetModel(Guid AppId, string ModuleId, int ColumnId, int ModuleType);

		// Token: 0x06000007 RID: 7
		aspnet_Modules GetModel(Guid AppId, string ModuleId);

		// Token: 0x06000008 RID: 8
		aspnet_Modules DataRowToModel(DataRow row);

		// Token: 0x06000009 RID: 9
		DataSet GetList(string strWhere);

		// Token: 0x0600000A RID: 10
		DataSet GetList(int Top, string strWhere, string filedOrder);

		// Token: 0x0600000B RID: 11
		DataSet GetListNew(int Top, string strWhere, string filedOrder);

		// Token: 0x0600000C RID: 12
		int GetRecordCount(string strWhere);

		// Token: 0x0600000D RID: 13
		DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex);

		// Token: 0x0600000E RID: 14
		DataSet GetModuleTree(string strWhere, int Top = 0);

		// Token: 0x0600000F RID: 15
		DataSet GetModuleTreeNew(string strWhere, int Top = 0);

		// Token: 0x06000010 RID: 16
		void MoveUp(Guid AppId, string ModuleId, int ColumnId, int ModuleType);

		// Token: 0x06000011 RID: 17
		void MoveDown(Guid AppId, string ModuleId, int ColumnId, int ModuleType);

		// Token: 0x06000012 RID: 18
		string GetMaxModuleId(Guid AppId, string parentModuleId, int ColumnId, int ModuleType);

		// Token: 0x06000013 RID: 19
		bool IsHasChild(Guid AppId, string parentModuleId, int ColumnId, int ModuleType);

		// Token: 0x06000014 RID: 20
		bool IsHasChild(string parentModuleId, int ColumnId, int ModuleType);

		// Token: 0x06000015 RID: 21
		bool ExistsWelcome(Guid AppId, int ModuleType, int ColumnId);

		// Token: 0x06000016 RID: 22
		bool ExistsWelcome(int ModuleType, int ColumnId);
	}
}
