using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using WeiXin.Model;
using YunEdu.DBUtility;

namespace WeiXin.BLL
{
	// Token: 0x02000004 RID: 4
	public class WeiXin_MenuConfig
	{
		// Token: 0x06000023 RID: 35 RVA: 0x00003C10 File Offset: 0x00001E10
		public bool Exists(int Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from WeiXin_MenuConfig");
			stringBuilder.Append(" where Id=@Id");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.Int, 4)
			};
			array[0].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000024 RID: 36 RVA: 0x00003C70 File Offset: 0x00001E70
		public int Add(WeiXin_MenuConfig model)
		{
			new StringBuilder();
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@MenuName", SqlDbType.NVarChar, 50),
				new SqlParameter("@ParentId", SqlDbType.Int, 4),
				new SqlParameter("@ConfigId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@AgentId", SqlDbType.Int, 4),
				new SqlParameter("@MenuType", SqlDbType.NVarChar, 2),
				new SqlParameter("@IsRelateModule", SqlDbType.Bit, 1),
				new SqlParameter("@RelateModuleId", SqlDbType.NVarChar, 50),
				new SqlParameter("@AppId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CustomUrl", SqlDbType.NVarChar, 256),
				new SqlParameter("@EventKey", SqlDbType.NVarChar, 256)
			};
			array[0].Value = model.MenuName;
			array[1].Value = model.ParentId;
			array[2].Value = model.ConfigId;
			array[3].Value = model.AgentId;
			array[4].Value = model.MenuType;
			array[5].Value = model.IsRelateModule;
			array[6].Value = model.RelateModuleId;
			if (model.AppId == Guid.Empty)
			{
				array[7].Value = DBNull.Value;
			}
			else
			{
				array[7].Value = model.AppId;
			}
			array[8].Value = model.CustomUrl;
			array[9].Value = model.EventKey;
			int result = 0;
			DbHelperSQL.RunProcedure("UP_WeiXin_MenuConfig_Add", array, out result, null);
			return result;
		}

		// Token: 0x06000025 RID: 37 RVA: 0x00003E10 File Offset: 0x00002010
		public bool Update(WeiXin_MenuConfig model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update WeiXin_MenuConfig set ");
			stringBuilder.Append("MenuName=@MenuName,");
			stringBuilder.Append("ParentId=@ParentId,");
			stringBuilder.Append("Depth=@Depth,");
			stringBuilder.Append("Path=@Path,");
			stringBuilder.Append("ConfigId=@ConfigId,");
			stringBuilder.Append("AgentId=@AgentId,");
			stringBuilder.Append("MenuType=@MenuType,");
			stringBuilder.Append("IsRelateModule=@IsRelateModule,");
			stringBuilder.Append("RelateModuleId=@RelateModuleId,");
			stringBuilder.Append("AppId=@AppId,");
			stringBuilder.Append("SortId=@SortId,");
			stringBuilder.Append("ChildNum=@ChildNum,");
			stringBuilder.Append("CustomUrl=@CustomUrl,");
			stringBuilder.Append("EventKey=@EventKey");
			stringBuilder.Append(" where Id=@Id");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@MenuName", SqlDbType.NVarChar, 50),
				new SqlParameter("@ParentId", SqlDbType.Int, 4),
				new SqlParameter("@Depth", SqlDbType.Int, 4),
				new SqlParameter("@Path", SqlDbType.NVarChar, 50),
				new SqlParameter("@ConfigId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@AgentId", SqlDbType.Int, 4),
				new SqlParameter("@MenuType", SqlDbType.NVarChar, 2),
				new SqlParameter("@IsRelateModule", SqlDbType.Bit, 1),
				new SqlParameter("@RelateModuleId", SqlDbType.NVarChar, 50),
				new SqlParameter("@AppId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SortId", SqlDbType.Int, 4),
				new SqlParameter("@ChildNum", SqlDbType.Int, 4),
				new SqlParameter("@CustomUrl", SqlDbType.NVarChar, 256),
				new SqlParameter("@EventKey", SqlDbType.NVarChar, 256),
				new SqlParameter("@Id", SqlDbType.Int, 4)
			};
			array[0].Value = model.MenuName;
			array[1].Value = model.ParentId;
			array[2].Value = model.Depth;
			array[3].Value = model.Path;
			array[4].Value = model.ConfigId;
			array[5].Value = model.AgentId;
			array[6].Value = model.MenuType;
			array[7].Value = model.IsRelateModule;
			array[8].Value = model.RelateModuleId;
			if (model.AppId == Guid.Empty)
			{
				array[9].Value = DBNull.Value;
			}
			else
			{
				array[9].Value = model.AppId;
			}
			array[10].Value = model.SortId;
			array[11].Value = model.ChildNum;
			array[12].Value = model.CustomUrl;
			array[13].Value = model.EventKey;
			array[14].Value = model.Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000026 RID: 38 RVA: 0x00004128 File Offset: 0x00002328
		public bool Delete(int Id)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.Int, 4)
			};
			array[0].Value = Id;
			DbHelperSQL.RunProcedure("UP_WeiXin_MenuConfig_Delete", array, out num, null);
			return num > 0;
		}

		// Token: 0x06000027 RID: 39 RVA: 0x00004174 File Offset: 0x00002374
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from WeiXin_MenuConfig ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000028 RID: 40 RVA: 0x000041C0 File Offset: 0x000023C0
		public WeiXin_MenuConfig GetModel(int Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 * from WeiXin_MenuConfig ");
			stringBuilder.Append(" where Id=@Id");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.Int, 4)
			};
			array[0].Value = Id;
			new WeiXin_MenuConfig();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			return null;
		}

		// Token: 0x06000029 RID: 41 RVA: 0x00004260 File Offset: 0x00002460
		public WeiXin_MenuConfig DataRowToModel(DataRow row)
		{
			WeiXin_MenuConfig weiXin_MenuConfig = new WeiXin_MenuConfig();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					weiXin_MenuConfig.Id = int.Parse(row["Id"].ToString());
				}
				if (row["MenuName"] != null)
				{
					weiXin_MenuConfig.MenuName = row["MenuName"].ToString();
				}
				if (row["ParentId"] != null && row["ParentId"].ToString() != "")
				{
					weiXin_MenuConfig.ParentId = int.Parse(row["ParentId"].ToString());
				}
				if (row["Depth"] != null && row["Depth"].ToString() != "")
				{
					weiXin_MenuConfig.Depth = new int?(int.Parse(row["Depth"].ToString()));
				}
				if (row["Path"] != null)
				{
					weiXin_MenuConfig.Path = row["Path"].ToString();
				}
				if (row["ConfigId"] != null && row["ConfigId"].ToString() != "")
				{
					weiXin_MenuConfig.ConfigId = new Guid(row["ConfigId"].ToString());
				}
				if (row["AgentId"] != null && row["AgentId"].ToString() != "")
				{
					weiXin_MenuConfig.AgentId = new int?(int.Parse(row["AgentId"].ToString()));
				}
				if (row["MenuType"] != null)
				{
					weiXin_MenuConfig.MenuType = row["MenuType"].ToString();
				}
				if (row["IsRelateModule"] != null && row["IsRelateModule"].ToString() != "")
				{
					if (row["IsRelateModule"].ToString() == "1" || row["IsRelateModule"].ToString().ToLower() == "true")
					{
						weiXin_MenuConfig.IsRelateModule = true;
					}
					else
					{
						weiXin_MenuConfig.IsRelateModule = false;
					}
				}
				if (row["RelateModuleId"] != null)
				{
					weiXin_MenuConfig.RelateModuleId = row["RelateModuleId"].ToString();
				}
				if (row["AppId"] != null && row["AppId"].ToString() != "")
				{
					weiXin_MenuConfig.AppId = new Guid(row["AppId"].ToString());
				}
				if (row["SortId"] != null && row["SortId"].ToString() != "")
				{
					weiXin_MenuConfig.SortId = int.Parse(row["SortId"].ToString());
				}
				if (row["ChildNum"] != null && row["ChildNum"].ToString() != "")
				{
					weiXin_MenuConfig.ChildNum = int.Parse(row["ChildNum"].ToString());
				}
				if (row["CustomUrl"] != null)
				{
					weiXin_MenuConfig.CustomUrl = row["CustomUrl"].ToString();
				}
				if (row["EventKey"] != null)
				{
					weiXin_MenuConfig.EventKey = row["EventKey"].ToString();
				}
			}
			return weiXin_MenuConfig;
		}

		// Token: 0x0600002A RID: 42 RVA: 0x000045EC File Offset: 0x000027EC
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select * ");
			stringBuilder.Append(" FROM WeiXin_MenuConfig ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600002B RID: 43 RVA: 0x00004648 File Offset: 0x00002848
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" * ");
			stringBuilder.Append(" FROM WeiXin_MenuConfig ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600002C RID: 44 RVA: 0x000046E0 File Offset: 0x000028E0
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM WeiXin_MenuConfig ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), null);
			if (single == null)
			{
				return 0;
			}
			return Convert.ToInt32(single);
		}

		// Token: 0x0600002D RID: 45 RVA: 0x0000473C File Offset: 0x0000293C
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SELECT * FROM ( ");
			stringBuilder.Append(" SELECT ROW_NUMBER() OVER (");
			if (!string.IsNullOrEmpty(orderby.Trim()))
			{
				stringBuilder.Append("order by T." + orderby);
			}
			else
			{
				stringBuilder.Append("order by T.Id desc");
			}
			stringBuilder.Append(")AS Row, T.*  from WeiXin_MenuConfig T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600002E RID: 46 RVA: 0x000047F0 File Offset: 0x000029F0
		public DataSet GetList(Guid configId, string agentId = "")
		{
			List<SqlParameter> list = new List<SqlParameter>();
			StringBuilder stringBuilder = new StringBuilder("select * from WeiXin_MenuConfig where ConfigId=@ConfigId");
			list.Add(new SqlParameter("@ConfigId", SqlDbType.UniqueIdentifier, 16)
			{
				Value = configId
			});
			if (!string.IsNullOrEmpty(agentId))
			{
				stringBuilder.Append(" and AgentId=@AgentId");
				list.Add(new SqlParameter("@AgentId", SqlDbType.Int, 4)
				{
					Value = int.Parse(agentId)
				});
			}
			stringBuilder.Append(" Order By SortId");
			SqlParameter[] cmdParms = list.ToArray();
			return DbHelperSQL.Query(stringBuilder.ToString(), cmdParms, null);
		}

		// Token: 0x0600002F RID: 47 RVA: 0x0000488C File Offset: 0x00002A8C
		public int GetRecordCount(Guid configId, int agentId, int parentId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM WeiXin_MenuConfig  where ConfigId=@ConfigId and AgentId=@AgentId and ParentId=@ParentId");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ConfigId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@AgentId", SqlDbType.Int, 4),
				new SqlParameter("@ParentId", SqlDbType.Int, 4)
			};
			array[0].Value = configId;
			array[1].Value = agentId;
			array[2].Value = parentId;
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), array, null);
			if (single == null)
			{
				return 0;
			}
			return Convert.ToInt32(single);
		}

		// Token: 0x06000030 RID: 48 RVA: 0x00004928 File Offset: 0x00002B28
		public bool MoveUp(int id)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.Int, 4)
			};
			array[0].Value = id;
			DbHelperSQL.RunProcedure("UP_WeiXin_MenuConfig_moveup", array, null);
			return true;
		}

		// Token: 0x06000031 RID: 49 RVA: 0x0000496C File Offset: 0x00002B6C
		public bool MoveDown(int id)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.Int, 4)
			};
			array[0].Value = id;
			DbHelperSQL.RunProcedure("UP_WeiXin_MenuConfig_movedown", array, null);
			return true;
		}
	}
}
