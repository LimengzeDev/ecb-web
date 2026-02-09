using System;
using System.Data;
using YunEdu.DAL;
using YunEdu.Model;

namespace TaoZhi.BLL
{
	// Token: 0x02000074 RID: 116
	public class SysManage
	{
		// Token: 0x060007A8 RID: 1960 RVA: 0x0001C2CC File Offset: 0x0001B2CC
		public int AddTreeNode(SysNode node)
		{
			return this.dal.AddTreeNode(node);
		}

		// Token: 0x060007A9 RID: 1961 RVA: 0x0001C2EA File Offset: 0x0001B2EA
		public void UpdateNode(SysNode node)
		{
			this.dal.UpdateNode(node);
		}

		// Token: 0x060007AA RID: 1962 RVA: 0x0001C2FA File Offset: 0x0001B2FA
		public void DelTreeNode(int nodeid)
		{
			this.dal.DelTreeNode(nodeid);
		}

		// Token: 0x060007AB RID: 1963 RVA: 0x0001C30C File Offset: 0x0001B30C
		public DataSet GetTreeList(string strWhere)
		{
			return this.dal.GetTreeList(strWhere);
		}

		// Token: 0x060007AC RID: 1964 RVA: 0x0001C32C File Offset: 0x0001B32C
		public SysNode GetNode(int NodeID)
		{
			return this.dal.GetNode(NodeID);
		}

		// Token: 0x060007AD RID: 1965 RVA: 0x0001C34C File Offset: 0x0001B34C
		public int GetPermissionCatalogID(int permissionID)
		{
			return this.dal.GetPermissionCatalogID(permissionID);
		}

		// Token: 0x060007AE RID: 1966 RVA: 0x0001C36A File Offset: 0x0001B36A
		public void AddLog(string time, string loginfo, string Particular)
		{
			this.dal.AddLog(time, loginfo, Particular);
		}

		// Token: 0x060007AF RID: 1967 RVA: 0x0001C37C File Offset: 0x0001B37C
		public void DelOverdueLog(int days)
		{
			this.dal.DelOverdueLog(days);
		}

		// Token: 0x060007B0 RID: 1968 RVA: 0x0001C38C File Offset: 0x0001B38C
		public void DeleteLog(string Idlist)
		{
			string strWhere = "";
			if (Idlist.Trim() != "")
			{
				strWhere = " ID in (" + Idlist + ")";
			}
			this.dal.DeleteLog(strWhere);
		}

		// Token: 0x060007B1 RID: 1969 RVA: 0x0001C3D8 File Offset: 0x0001B3D8
		public void DeleteLog(string timestart, string timeend)
		{
			string strWhere = string.Concat(new string[]
			{
				" datetime>'",
				timestart,
				"' and datetime<'",
				timeend,
				"'"
			});
			this.dal.DeleteLog(strWhere);
		}

		// Token: 0x060007B2 RID: 1970 RVA: 0x0001C424 File Offset: 0x0001B424
		public DataSet GetLogs(string strWhere)
		{
			return this.dal.GetLogs(strWhere);
		}

		// Token: 0x060007B3 RID: 1971 RVA: 0x0001C444 File Offset: 0x0001B444
		public DataRow GetLog(string ID)
		{
			return this.dal.GetLog(ID);
		}

		// Token: 0x04000073 RID: 115
		private SysManage dal = new SysManage();
	}
}
