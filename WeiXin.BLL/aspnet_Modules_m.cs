using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using WeiXin.Model;
using YunEdu.DBUtility;

namespace WeiXin.BLL
{
	// Token: 0x02000002 RID: 2
	public class aspnet_Modules_m
	{
		// Token: 0x06000002 RID: 2 RVA: 0x00002058 File Offset: 0x00000258
		public bool Exists(Guid AppId, string ModuleId)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ModuleId", SqlDbType.NVarChar, 50),
				new SqlParameter("@AppId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ModuleId;
			array[1].Value = AppId;
			int num2;
			int num = DbHelperSQL.RunProcedure("UP_aspnet_Modules_m_Exists", array, out num2, DbHelperSQL.CommonConnection);
			return num == 1;
		}

		// Token: 0x06000003 RID: 3 RVA: 0x000020C4 File Offset: 0x000002C4
		public bool Add(aspnet_Modules_m model)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ModuleId", SqlDbType.NVarChar, 50),
				new SqlParameter("@ModuleName", SqlDbType.NVarChar, 50),
				new SqlParameter("@ModuleUrl", SqlDbType.NVarChar, 255),
				new SqlParameter("@ParentModuleId", SqlDbType.NVarChar, 50),
				new SqlParameter("@ModulePath", SqlDbType.NVarChar, 255),
				new SqlParameter("@ModuleDepth", SqlDbType.Int, 4),
				new SqlParameter("@IsButton", SqlDbType.Bit, 1),
				new SqlParameter("@ButtonID", SqlDbType.NVarChar, 50),
				new SqlParameter("@ModuleImg", SqlDbType.NVarChar, 100),
				new SqlParameter("@LastEditDate", SqlDbType.DateTime),
				new SqlParameter("@LastEditBy", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ModuleType", SqlDbType.Int),
				new SqlParameter("@ModuleColor", SqlDbType.NVarChar, 50),
				new SqlParameter("@ModuleDescripion", SqlDbType.NVarChar, 255),
				new SqlParameter("@AppId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@IsShow", SqlDbType.Bit, 1),
				new SqlParameter("@HelpContent", SqlDbType.NVarChar, -1),
				new SqlParameter("@HelpImg", SqlDbType.NVarChar, 100),
				new SqlParameter("@HelpUrl", SqlDbType.NVarChar, 500)
			};
			array[0].Value = model.ModuleId;
			array[1].Value = model.ModuleName;
			array[2].Value = model.ModuleUrl;
			array[3].Value = model.ParentModuleId;
			array[4].Value = model.ModulePath;
			array[5].Value = model.ModuleDepth;
			array[6].Value = model.IsButton;
			array[7].Value = model.ButtonID;
			array[8].Value = model.ModuleImg;
			array[9].Value = model.LastEditDate;
			array[10].Value = model.LastEditBy;
			array[11].Value = model.ModuleType;
			array[12].Value = model.ModuleColor;
			array[13].Value = model.ModuleDescripion;
			array[14].Value = model.AppId;
			array[15].Value = model.IsShow;
			array[16].Value = model.HelpContent;
			array[17].Value = model.HelpImg;
			array[18].Value = model.HelpUrl;
			int num;
			DbHelperSQL.RunProcedure("UP_aspnet_Modules_m_ADD", array, out num, DbHelperSQL.CommonConnection);
			return num > 0;
		}

		// Token: 0x06000004 RID: 4 RVA: 0x00002378 File Offset: 0x00000578
		public bool Update(aspnet_Modules_m model)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@AppId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ModuleId", SqlDbType.NVarChar, 50),
				new SqlParameter("@ModuleName", SqlDbType.NVarChar, 50),
				new SqlParameter("@ModuleUrl", SqlDbType.NVarChar, 255),
				new SqlParameter("@ParentModuleId", SqlDbType.NVarChar, 50),
				new SqlParameter("@ModulePath", SqlDbType.NVarChar, 255),
				new SqlParameter("@ModuleDepth", SqlDbType.Int, 4),
				new SqlParameter("@IsButton", SqlDbType.Bit, 1),
				new SqlParameter("@ButtonID", SqlDbType.NVarChar, 50),
				new SqlParameter("@SortId", SqlDbType.Int, 4),
				new SqlParameter("@ModuleImg", SqlDbType.NVarChar, 100),
				new SqlParameter("@LastEditDate", SqlDbType.DateTime),
				new SqlParameter("@LastEditBy", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ModuleType", SqlDbType.Int),
				new SqlParameter("@ModuleColor", SqlDbType.NVarChar, 50),
				new SqlParameter("@ModuleDescripion", SqlDbType.NVarChar, 255),
				new SqlParameter("@IsShow", SqlDbType.Bit, 1),
				new SqlParameter("@HelpContent", SqlDbType.NVarChar, -1),
				new SqlParameter("@HelpImg", SqlDbType.NVarChar, 100),
				new SqlParameter("@HelpUrl", SqlDbType.NVarChar, 500)
			};
			array[0].Value = model.AppId;
			array[1].Value = model.ModuleId;
			array[2].Value = model.ModuleName;
			array[3].Value = model.ModuleUrl;
			array[4].Value = model.ParentModuleId;
			array[5].Value = model.ModulePath;
			array[6].Value = model.ModuleDepth;
			array[7].Value = model.IsButton;
			array[8].Value = model.ButtonID;
			array[9].Value = model.SortId;
			array[10].Value = model.ModuleImg;
			array[11].Value = model.LastEditDate;
			array[12].Value = model.LastEditBy;
			array[13].Value = model.ModuleType;
			array[14].Value = model.ModuleColor;
			array[15].Value = model.ModuleDescripion;
			array[16].Value = model.IsShow;
			array[17].Value = model.HelpContent;
			array[18].Value = model.HelpImg;
			array[19].Value = model.HelpUrl;
			DbHelperSQL.RunProcedure("UP_aspnet_Modules_m_Update", array, out num, DbHelperSQL.CommonConnection);
			return num > 0;
		}

		// Token: 0x06000005 RID: 5 RVA: 0x00002654 File Offset: 0x00000854
		public bool Delete(Guid AppId, string ModuleId)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ModuleId", SqlDbType.NVarChar, 50),
				new SqlParameter("@AppId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ModuleId;
			array[1].Value = AppId;
			DbHelperSQL.RunProcedure("UP_aspnet_Modules_m_Delete", array, out num, DbHelperSQL.CommonConnection);
			return num > 0;
		}

		// Token: 0x06000006 RID: 6 RVA: 0x000026C0 File Offset: 0x000008C0
		public bool DeleteList(Guid AppId, string ModuleIdlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat("delete from aspnet_Modules_m where AppId='{0}' and ModuleId in ({1})", AppId, ModuleIdlist);
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), DbHelperSQL.CommonConnection);
			return num > 0;
		}

		// Token: 0x06000007 RID: 7 RVA: 0x00002700 File Offset: 0x00000900
		public aspnet_Modules_m GetModel(string ModuleId)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ModuleId", SqlDbType.NVarChar, 50)
			};
			array[0].Value = ModuleId;
			new aspnet_Modules_m();
			DataSet dataSet = DbHelperSQL.RunProcedure("UP_aspnet_Modules_m_GetModel", array, "ds", DbHelperSQL.CommonConnection);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			return null;
		}

		// Token: 0x06000008 RID: 8 RVA: 0x00002784 File Offset: 0x00000984
		public aspnet_Modules_m DataRowToModel(DataRow row)
		{
			aspnet_Modules_m aspnet_Modules_m = new aspnet_Modules_m();
			if (row != null)
			{
				if (row["AppId"] != null && row["AppId"].ToString() != "")
				{
					aspnet_Modules_m.AppId = new Guid(row["AppId"].ToString());
				}
				if (row["ModuleId"] != null)
				{
					aspnet_Modules_m.ModuleId = row["ModuleId"].ToString();
				}
				if (row["ModuleName"] != null)
				{
					aspnet_Modules_m.ModuleName = row["ModuleName"].ToString();
				}
				if (row["ModuleUrl"] != null)
				{
					aspnet_Modules_m.ModuleUrl = row["ModuleUrl"].ToString();
				}
				if (row["ParentModuleId"] != null)
				{
					aspnet_Modules_m.ParentModuleId = row["ParentModuleId"].ToString();
				}
				if (row["ModulePath"] != null)
				{
					aspnet_Modules_m.ModulePath = row["ModulePath"].ToString();
				}
				if (row["ModuleDepth"] != null && row["ModuleDepth"].ToString() != "")
				{
					aspnet_Modules_m.ModuleDepth = new int?(int.Parse(row["ModuleDepth"].ToString()));
				}
				if (row["IsButton"] != null && row["IsButton"].ToString() != "")
				{
					if (row["IsButton"].ToString() == "1" || row["IsButton"].ToString().ToLower() == "true")
					{
						aspnet_Modules_m.IsButton = true;
					}
					else
					{
						aspnet_Modules_m.IsButton = false;
					}
				}
				if (row["ButtonID"] != null)
				{
					aspnet_Modules_m.ButtonID = row["ButtonID"].ToString();
				}
				if (row["SortId"] != null && row["SortId"].ToString() != "")
				{
					aspnet_Modules_m.SortId = new int?(int.Parse(row["SortId"].ToString()));
				}
				if (row["ModuleImg"] != null)
				{
					aspnet_Modules_m.ModuleImg = row["ModuleImg"].ToString();
				}
				if (row["LastEditDate"] != null && row["LastEditDate"].ToString() != "")
				{
					aspnet_Modules_m.LastEditDate = new DateTime?(DateTime.Parse(row["LastEditDate"].ToString()));
				}
				if (row["LastEditBy"] != null && row["LastEditBy"].ToString() != "")
				{
					aspnet_Modules_m.LastEditBy = new Guid(row["LastEditBy"].ToString());
				}
				if (row["ModuleType"] != null && row["ModuleType"].ToString() != "")
				{
					aspnet_Modules_m.ModuleType = int.Parse(row["ModuleType"].ToString());
				}
				if (row["ModuleColor"] != null)
				{
					aspnet_Modules_m.ModuleColor = row["ModuleColor"].ToString();
				}
				if (row["ModuleDescripion"] != null)
				{
					aspnet_Modules_m.ModuleDescripion = row["ModuleDescripion"].ToString();
				}
				if (row["IsShow"] != null && row["IsShow"].ToString() != "")
				{
					if (row["IsShow"].ToString() == "1" || row["IsShow"].ToString().ToLower() == "true")
					{
						aspnet_Modules_m.IsShow = true;
					}
					else
					{
						aspnet_Modules_m.IsShow = false;
					}
				}
				if (row["HelpImg"] != null)
				{
					aspnet_Modules_m.HelpImg = row["HelpImg"].ToString();
				}
				if (row["HelpUrl"] != null)
				{
					aspnet_Modules_m.HelpUrl = row["HelpUrl"].ToString();
				}
				if (row["HelpContent"] != null)
				{
					aspnet_Modules_m.HelpContent = row["HelpContent"].ToString();
				}
			}
			return aspnet_Modules_m;
		}

		// Token: 0x06000009 RID: 9 RVA: 0x00002BD8 File Offset: 0x00000DD8
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select IsShow,ModuleDescripion,ModuleColor, ModuleType,AppId,ModuleId,ModuleName,ModuleUrl,ParentModuleId,ModulePath,ModuleDepth,IsButton,ButtonID,SortId,ModuleImg,LastEditDate,LastEditBy,HelpUrl,HelpImg,HelpContent ");
			stringBuilder.Append(" FROM aspnet_Modules_m ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), DbHelperSQL.CommonConnection);
		}

		// Token: 0x0600000A RID: 10 RVA: 0x00002C38 File Offset: 0x00000E38
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" IsShow,ModuleDescripion,ModuleColor, ModuleType,AppId,ModuleId,ModuleName,ModuleUrl,ParentModuleId,ModulePath,ModuleDepth,IsButton,ButtonID,SortId,ModuleImg,LastEditDate,LastEditBy,HelpUrl,HelpContent ");
			stringBuilder.Append(" ,case when isnull(HelpImg,'')='' then '/Admin/images/icons/Helps/default.png' else HelpImg end HelpImg ");
			stringBuilder.Append(" ,case when charindex('?',ModuleUrl)>0 then ModuleUrl+'&MenuId='+ModuleId else ModuleUrl+'?MenuId=' end murl ");
			stringBuilder.Append(" FROM aspnet_Modules_m ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), DbHelperSQL.CommonConnection);
		}

		// Token: 0x0600000B RID: 11 RVA: 0x00002CEC File Offset: 0x00000EEC
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM aspnet_Modules_m ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), DbHelperSQL.CommonConnection);
			if (single == null)
			{
				return 0;
			}
			return Convert.ToInt32(single);
		}

		// Token: 0x0600000C RID: 12 RVA: 0x00002D4C File Offset: 0x00000F4C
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
				stringBuilder.Append("order by T.ModuleId desc");
			}
			stringBuilder.Append(")AS Row, T.*  from aspnet_Modules_m T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), DbHelperSQL.CommonConnection);
		}

		// Token: 0x0600000D RID: 13 RVA: 0x00002E04 File Offset: 0x00001004
		public DataSet GetModuleTree(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ModuleId as id,ParentModuleId as pId,ModuleUrl,ModuleImg,case when isnull(ModuleColor,'')='' then '#00a9ec' else ModuleColor end ModuleColor,ModuleName,ModuleName+(case when isnull(ModuleDescripion,'')<>'' then '【'+ModuleDescripion+'】' else '' end) as name,'false' as 'open' ");
			stringBuilder.Append(" FROM aspnet_Modules_m ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by  sortId ");
			return DbHelperSQL.Query(stringBuilder.ToString(), DbHelperSQL.CommonConnection);
		}

		// Token: 0x0600000E RID: 14 RVA: 0x00002E70 File Offset: 0x00001070
		public void MoveUp(Guid AppId, string ModuleId)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ModuleId", SqlDbType.NVarChar, 50),
				new SqlParameter("@AppId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ModuleId;
			array[1].Value = AppId;
			int num;
			DbHelperSQL.RunProcedure("UP_aspnet_Modules_m_moveup", array, out num, DbHelperSQL.CommonConnection);
		}

		// Token: 0x0600000F RID: 15 RVA: 0x00002ED4 File Offset: 0x000010D4
		public void MoveDown(Guid AppId, string ModuleId)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ModuleId", SqlDbType.NVarChar, 50),
				new SqlParameter("@AppId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ModuleId;
			array[1].Value = AppId;
			int num;
			DbHelperSQL.RunProcedure("UP_aspnet_Modules_m_movedown", array, out num, DbHelperSQL.CommonConnection);
		}

		// Token: 0x06000010 RID: 16 RVA: 0x00002F38 File Offset: 0x00001138
		public string GetMaxModuleId(string parentModuleId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ParentModuleId", SqlDbType.NVarChar, 50)
			};
			array[0].Value = parentModuleId;
			stringBuilder.Append("select MAX(ModuleId) FROM aspnet_Modules_m where ParentModuleId=@ParentModuleId");
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), array, DbHelperSQL.CommonConnection);
			if (single == null)
			{
				return "";
			}
			return single.ToString();
		}

		// Token: 0x06000011 RID: 17 RVA: 0x00002F9C File Offset: 0x0000119C
		public bool IsHasChild(Guid AppId, string parentModuleId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ParentModuleId", SqlDbType.NVarChar, 50),
				new SqlParameter("@AppId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = parentModuleId;
			array[1].Value = AppId;
			stringBuilder.Append("select count(0) FROM aspnet_Modules_m where AppId=@AppId and ParentModuleId=@ParentModuleId");
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, DbHelperSQL.CommonConnection);
		}

		// Token: 0x06000012 RID: 18 RVA: 0x00003010 File Offset: 0x00001210
		public DataSet GetModule(string roleName, int columnId, string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("SELECT aspnet_Modules_m.* FROM aspnet_Modules_m");
			stringBuilder.AppendLine("INNER JOIN aspnet_RolesAuthority_m ON CHARINDEX(aspnet_Modules_m.ModuleId,aspnet_RolesAuthority_m.ModuleStr) > 0");
			stringBuilder.AppendLine("INNER JOIN aspnet_Roles ON aspnet_RolesAuthority_m.AppId = aspnet_Roles.ApplicationId AND aspnet_RolesAuthority_m.RoleId = aspnet_Roles.RoleId");
			if (!string.IsNullOrEmpty(roleName) && columnId != 0)
			{
				stringBuilder.AppendLine(string.Concat(new object[]
				{
					"WHERE aspnet_Roles.ColumnID=",
					columnId,
					" AND aspnet_Roles.RoleName = '",
					roleName,
					"'"
				}));
				if (!string.IsNullOrEmpty(strWhere))
				{
					stringBuilder.AppendFormat("AND {0}", strWhere);
				}
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), DbHelperSQL.CommonConnection);
		}
	}
}
