using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YunEdu.DBUtility;
using YunEdu.Model;

namespace YunEdu.DAL
{
	// Token: 0x02000016 RID: 22
	public class SysManage
	{
		// Token: 0x06000112 RID: 274 RVA: 0x00017688 File Offset: 0x00016688
		public int GetMaxId()
		{
			return DbHelperSQL.GetMaxID("NodeID", "S_Tree");
		}

		// Token: 0x06000113 RID: 275 RVA: 0x000176AC File Offset: 0x000166AC
		public bool Exists(int NodeID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from S_Tree where NodeID=@NodeID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@NodeID", SqlDbType.Int, 4)
			};
			array[0].Value = NodeID;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000114 RID: 276 RVA: 0x00017704 File Offset: 0x00016704
		public int AddTreeNode(SysNode model)
		{
			model.NodeID = this.GetMaxId();
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into S_Tree(");
			stringBuilder.Append("NodeID,Text,ParentID,Location,OrderID,comment,Url,PermissionID,ImageUrl)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@NodeID,@Text,@ParentID,@Location,@OrderID,@comment,@Url,@PermissionID,@ImageUrl)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@NodeID", SqlDbType.Int, 4),
				new SqlParameter("@Text", SqlDbType.VarChar, 100),
				new SqlParameter("@ParentID", SqlDbType.Int, 4),
				new SqlParameter("@Location", SqlDbType.VarChar, 50),
				new SqlParameter("@OrderID", SqlDbType.Int, 4),
				new SqlParameter("@comment", SqlDbType.VarChar, 50),
				new SqlParameter("@Url", SqlDbType.VarChar, 100),
				new SqlParameter("@PermissionID", SqlDbType.Int, 4),
				new SqlParameter("@ImageUrl", SqlDbType.VarChar, 100)
			};
			array[0].Value = model.NodeID;
			array[1].Value = model.Text;
			array[2].Value = model.ParentID;
			array[3].Value = model.Location;
			array[4].Value = model.OrderID;
			array[5].Value = model.Comment;
			array[6].Value = model.Url;
			array[7].Value = model.PermissionID;
			array[8].Value = model.ImageUrl;
			DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return model.NodeID;
		}

		// Token: 0x06000115 RID: 277 RVA: 0x000178A4 File Offset: 0x000168A4
		public void UpdateNode(SysNode model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update S_Tree set ");
			stringBuilder.Append("Text=@Text,");
			stringBuilder.Append("ParentID=@ParentID,");
			stringBuilder.Append("Location=@Location,");
			stringBuilder.Append("OrderID=@OrderID,");
			stringBuilder.Append("comment=@comment,");
			stringBuilder.Append("Url=@Url,");
			stringBuilder.Append("PermissionID=@PermissionID,");
			stringBuilder.Append("ImageUrl=@ImageUrl");
			stringBuilder.Append(" where NodeID=@NodeID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@NodeID", SqlDbType.Int, 4),
				new SqlParameter("@Text", SqlDbType.VarChar, 100),
				new SqlParameter("@ParentID", SqlDbType.Int, 4),
				new SqlParameter("@Location", SqlDbType.VarChar, 50),
				new SqlParameter("@OrderID", SqlDbType.Int, 4),
				new SqlParameter("@comment", SqlDbType.VarChar, 50),
				new SqlParameter("@Url", SqlDbType.VarChar, 100),
				new SqlParameter("@PermissionID", SqlDbType.Int, 4),
				new SqlParameter("@ImageUrl", SqlDbType.VarChar, 100)
			};
			array[0].Value = model.NodeID;
			array[1].Value = model.Text;
			array[2].Value = model.ParentID;
			array[3].Value = model.Location;
			array[4].Value = model.OrderID;
			array[5].Value = model.Comment;
			array[6].Value = model.Url;
			array[7].Value = model.PermissionID;
			array[8].Value = model.ImageUrl;
			DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000116 RID: 278 RVA: 0x00017A74 File Offset: 0x00016A74
		public void DelTreeNode(int NodeID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete S_Tree ");
			stringBuilder.Append(" where NodeID=@NodeID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@NodeID", SqlDbType.Int, 4)
			};
			array[0].Value = NodeID;
			DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000117 RID: 279 RVA: 0x00017AD8 File Offset: 0x00016AD8
		public DataSet GetTreeList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select * from S_Tree ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by parentid,orderid ");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000118 RID: 280 RVA: 0x00017B40 File Offset: 0x00016B40
		public SysNode GetNode(int NodeID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select * from S_Tree ");
			stringBuilder.Append(" where NodeID=@NodeID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@NodeID", SqlDbType.Int, 4)
			};
			array[0].Value = NodeID;
			SysNode sysNode = new SysNode();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			SysNode result;
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				sysNode.NodeID = int.Parse(dataSet.Tables[0].Rows[0]["NodeID"].ToString());
				sysNode.Text = dataSet.Tables[0].Rows[0]["text"].ToString();
				if (dataSet.Tables[0].Rows[0]["ParentID"].ToString() != "")
				{
					sysNode.ParentID = int.Parse(dataSet.Tables[0].Rows[0]["ParentID"].ToString());
				}
				sysNode.Location = dataSet.Tables[0].Rows[0]["Location"].ToString();
				if (dataSet.Tables[0].Rows[0]["OrderID"].ToString() != "")
				{
					sysNode.OrderID = int.Parse(dataSet.Tables[0].Rows[0]["OrderID"].ToString());
				}
				sysNode.Comment = dataSet.Tables[0].Rows[0]["comment"].ToString();
				sysNode.Url = dataSet.Tables[0].Rows[0]["url"].ToString();
				if (dataSet.Tables[0].Rows[0]["PermissionID"].ToString() != "")
				{
					sysNode.PermissionID = int.Parse(dataSet.Tables[0].Rows[0]["PermissionID"].ToString());
				}
				sysNode.ImageUrl = dataSet.Tables[0].Rows[0]["ImageUrl"].ToString();
				result = sysNode;
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06000119 RID: 281 RVA: 0x00017E38 File Offset: 0x00016E38
		public int GetPermissionCatalogID(int permissionID)
		{
			string sqlstring = "select CategoryID from Accounts_Permissions where PermissionID=" + permissionID;
			object single = DbHelperSQL.GetSingle(sqlstring, null);
			int result;
			if (single == null)
			{
				result = 0;
			}
			else
			{
				result = (int)single;
			}
			return result;
		}

		// Token: 0x0600011A RID: 282 RVA: 0x00017E7C File Offset: 0x00016E7C
		public void AddLog(string time, string loginfo, string Particular)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into S_Log(");
			stringBuilder.Append("datetime,loginfo,Particular)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("'" + time + "',");
			stringBuilder.Append("'" + loginfo + "',");
			stringBuilder.Append("'" + Particular + "'");
			stringBuilder.Append(")");
			DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
		}

		// Token: 0x0600011B RID: 283 RVA: 0x00017F14 File Offset: 0x00016F14
		public void DeleteLog(int ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete S_Log ");
			stringBuilder.Append(" where ID= " + ID);
			DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
		}

		// Token: 0x0600011C RID: 284 RVA: 0x00017F58 File Offset: 0x00016F58
		public void DelOverdueLog(int days)
		{
			string strWhere = " DATEDIFF(day,[datetime],getdate())>" + days;
			this.DeleteLog(strWhere);
		}

		// Token: 0x0600011D RID: 285 RVA: 0x00017F80 File Offset: 0x00016F80
		public void DeleteLog(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete S_Log ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
		}

		// Token: 0x0600011E RID: 286 RVA: 0x00017FD8 File Offset: 0x00016FD8
		public DataSet GetLogs(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select * from S_Log ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by ID DESC");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600011F RID: 287 RVA: 0x00018040 File Offset: 0x00017040
		public DataRow GetLog(string ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select * from S_Log ");
			stringBuilder.Append(" where ID= " + ID);
			return DbHelperSQL.Query(stringBuilder.ToString(), null).Tables[0].Rows[0];
		}
	}
}
