using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YunEdu.Common;
using YunEdu.DBUtility;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.SQLServerDAL
{
	// Token: 0x02000004 RID: 4
	public class aspnet_RolesAuthority : Iaspnet_RolesAuthority
	{
		// Token: 0x0600002B RID: 43 RVA: 0x00004E20 File Offset: 0x00003020
		public bool Exists(Guid AppId, Guid RoleId)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@RoleId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@AppId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = RoleId;
			array[1].Value = AppId;
			int num2;
			int num = DbHelperSQL.RunProcedure("UP_aspnet_RolesAuthority_Exists", array, out num2, DbHelperSQL.CommonConnection);
			return num == 1;
		}

		// Token: 0x0600002C RID: 44 RVA: 0x00004EA8 File Offset: 0x000030A8
		public bool Add(aspnet_RolesAuthority model)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@AppId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@RoleId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ModuleStr", SqlDbType.NVarChar, -1),
				new SqlParameter("@LastEditDate", SqlDbType.DateTime),
				new SqlParameter("@LastEditBy", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ModuleStrWelcome", SqlDbType.NVarChar, -1),
				new SqlParameter("@ModuleStrWelcomeSchool", SqlDbType.NVarChar, -1),
				new SqlParameter("@AppStr", SqlDbType.NVarChar, -1),
				new SqlParameter("@MobileStr", SqlDbType.NVarChar, -1)
			};
			array[0].Value = model.AppId;
			array[1].Value = model.RoleId;
			array[2].Value = model.ModuleStr;
			array[3].Value = model.LastEditDate;
			array[4].Value = model.LastEditBy;
			array[5].Value = model.ModuleStrWelcome;
			array[6].Value = model.ModuleStrWelcomeSchool;
			array[7].Value = model.AppStr;
			array[8].Value = model.MobileStr;
			int num;
			DbHelperSQL.RunProcedure("UP_aspnet_RolesAuthority_ADD", array, out num, DbHelperSQL.CommonConnection);
			return num > 0;
		}

		// Token: 0x0600002D RID: 45 RVA: 0x00005018 File Offset: 0x00003218
		public bool Update(aspnet_RolesAuthority model)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@AppId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@RoleId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ModuleStr", SqlDbType.NVarChar, -1),
				new SqlParameter("@LastEditDate", SqlDbType.DateTime),
				new SqlParameter("@LastEditBy", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnID", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
				new SqlParameter("@ColumnDepth", SqlDbType.Int, 4),
				new SqlParameter("@ModuleStrWelcome", SqlDbType.NVarChar, -1),
				new SqlParameter("@ModuleStrWelcomeSchool", SqlDbType.NVarChar, -1),
				new SqlParameter("@AppStr", SqlDbType.NVarChar, -1),
				new SqlParameter("@MobileStr", SqlDbType.NVarChar, -1)
			};
			array[0].Value = model.AppId;
			array[1].Value = model.RoleId;
			array[2].Value = model.ModuleStr;
			array[3].Value = model.LastEditDate;
			array[4].Value = model.LastEditBy;
			array[5].Value = model.ColumnID;
			array[6].Value = model.ColumnPath;
			array[7].Value = model.ColumnDepth;
			array[8].Value = model.ModuleStrWelcome;
			array[9].Value = model.ModuleStrWelcomeSchool;
			array[10].Value = model.AppStr;
			array[11].Value = model.MobileStr;
			DbHelperSQL.RunProcedure("UP_aspnet_RolesAuthority_Update", array, out num, DbHelperSQL.CommonConnection);
			return num > 0;
		}

		// Token: 0x0600002E RID: 46 RVA: 0x000051F8 File Offset: 0x000033F8
		public bool Delete(Guid AppId, Guid RoleId, int ColumnId)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@RoleId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@AppId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4)
			};
			array[0].Value = RoleId;
			array[1].Value = AppId;
			array[2].Value = ColumnId;
			DbHelperSQL.RunProcedure("UP_aspnet_RolesAuthority_Delete", array, out num, DbHelperSQL.CommonConnection);
			return num > 0;
		}

		// Token: 0x0600002F RID: 47 RVA: 0x0000529C File Offset: 0x0000349C
		public bool Delete(Guid RoleId, int ColumnId)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@RoleId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4)
			};
			array[0].Value = RoleId;
			array[1].Value = ColumnId;
			string sqlstring = "DELETE [aspnet_RolesAuthority] WHERE  RoleId=@RoleId and ColumnId=@ColumnId";
			int num = DbHelperSQL.ExecuteSql(sqlstring, array, DbHelperSQL.CommonConnection);
			return num > 0;
		}

		// Token: 0x06000030 RID: 48 RVA: 0x00005324 File Offset: 0x00003524
		public bool DeleteList(Guid AppId, string RoleIdlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat("delete from aspnet_RolesAuthority  where AppId='{0}' and RoleId in ({1}) ", AppId, RoleIdlist);
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000031 RID: 49 RVA: 0x00005370 File Offset: 0x00003570
		public aspnet_RolesAuthority GetModel(Guid AppId, Guid RoleId, int ColumnId)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@RoleId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@AppId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4)
			};
			array[0].Value = RoleId;
			array[1].Value = AppId;
			array[2].Value = ColumnId;
			aspnet_RolesAuthority aspnet_RolesAuthority = new aspnet_RolesAuthority();
			DataSet dataSet = DbHelperSQL.RunProcedure("UP_aspnet_RolesAuthority_GetModel", array, "ds", DbHelperSQL.CommonConnection);
			aspnet_RolesAuthority result;
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				result = this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06000032 RID: 50 RVA: 0x00005450 File Offset: 0x00003650
		public aspnet_RolesAuthority GetModel(Guid RoleId, int ColumnId)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@RoleId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4)
			};
			array[0].Value = RoleId;
			array[1].Value = ColumnId;
			string sqlstring = "SELECT \r\n\t        AppId,RoleId,ModuleStr,LastEditDate,LastEditBy,ColumnID,ColumnPath,ColumnDepth,ModuleStrWelcome,ModuleStrWelcomeSchool,AppStr,MobileStr\r\n\t         FROM [aspnet_RolesAuthority]\r\n\t         WHERE RoleId=@RoleId and  ColumnId=@ColumnId";
			DataSet dataSet = DbHelperSQL.Query(sqlstring, array, DbHelperSQL.CommonConnection);
			aspnet_RolesAuthority result;
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				result = this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06000033 RID: 51 RVA: 0x00005508 File Offset: 0x00003708
		public aspnet_RolesAuthority DataRowToModel(DataRow row)
		{
			aspnet_RolesAuthority aspnet_RolesAuthority = new aspnet_RolesAuthority();
			if (row != null)
			{
				if (row["AppId"] != null && row["AppId"].ToString() != "")
				{
					aspnet_RolesAuthority.AppId = new Guid(row["AppId"].ToString());
				}
				if (row["RoleId"] != null && row["RoleId"].ToString() != "")
				{
					aspnet_RolesAuthority.RoleId = new Guid(row["RoleId"].ToString());
				}
				if (row["ModuleStr"] != null)
				{
					aspnet_RolesAuthority.ModuleStr = row["ModuleStr"].ToString();
				}
				if (row["LastEditDate"] != null && row["LastEditDate"].ToString() != "")
				{
					aspnet_RolesAuthority.LastEditDate = new DateTime?(DateTime.Parse(row["LastEditDate"].ToString()));
				}
				if (row["LastEditBy"] != null && row["LastEditBy"].ToString() != "")
				{
					aspnet_RolesAuthority.LastEditBy = new Guid(row["LastEditBy"].ToString());
				}
				if (row["ColumnID"] != null && row["ColumnID"].ToString() != "")
				{
					aspnet_RolesAuthority.ColumnID = int.Parse(row["ColumnID"].ToString());
				}
				if (row["ColumnPath"] != null)
				{
					aspnet_RolesAuthority.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["ColumnDepth"] != null && row["ColumnDepth"].ToString() != "")
				{
					aspnet_RolesAuthority.ColumnDepth = int.Parse(row["ColumnDepth"].ToString());
				}
				if (row["ModuleStrWelcome"] != null)
				{
					aspnet_RolesAuthority.ModuleStrWelcome = row["ModuleStrWelcome"].ToString();
				}
				if (row["ModuleStrWelcomeSchool"] != null)
				{
					aspnet_RolesAuthority.ModuleStrWelcomeSchool = row["ModuleStrWelcomeSchool"].ToString();
				}
				if (row["AppStr"] != null)
				{
					aspnet_RolesAuthority.AppStr = row["AppStr"].ToString();
				}
				if (row["MobileStr"] != null)
				{
					aspnet_RolesAuthority.MobileStr = row["MobileStr"].ToString();
				}
			}
			return aspnet_RolesAuthority;
		}

		// Token: 0x06000034 RID: 52 RVA: 0x00005818 File Offset: 0x00003A18
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select AppStr,ModuleStrWelcome,ModuleStrWelcomeSchool,MobileStr,AppId,RoleId,ModuleStr,LastEditDate,LastEditBy,ColumnID,ColumnPath,ColumnDepth ");
			stringBuilder.Append(" FROM aspnet_RolesAuthority ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), DbHelperSQL.CommonConnection);
		}

		// Token: 0x06000035 RID: 53 RVA: 0x00005884 File Offset: 0x00003A84
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" AppStr,ModuleStrWelcome,ModuleStrWelcomeSchool,MobileStr,AppId,RoleId,ModuleStr,LastEditDate,LastEditBy,ColumnID,ColumnPath,ColumnDepth ");
			stringBuilder.Append(" FROM aspnet_RolesAuthority ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), DbHelperSQL.CommonConnection);
		}

		// Token: 0x06000036 RID: 54 RVA: 0x00005934 File Offset: 0x00003B34
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM aspnet_RolesAuthority ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), DbHelperSQL.CommonConnection);
			int result;
			if (single == null)
			{
				result = 0;
			}
			else
			{
				result = Convert.ToInt32(single);
			}
			return result;
		}

		// Token: 0x06000037 RID: 55 RVA: 0x000059AC File Offset: 0x00003BAC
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
				stringBuilder.Append("order by T.RoleId desc");
			}
			stringBuilder.Append(")AS Row, T.*  from aspnet_RolesAuthority T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), DbHelperSQL.CommonConnection);
		}

		// Token: 0x06000038 RID: 56 RVA: 0x00005A74 File Offset: 0x00003C74
		public string GetRoleAuthorityByUser(Guid AppId, Guid userId, string ColumnPath)
		{
			string result = "";
			string text = "";
			string sqlstring = "select a.* from aspnet_RolesAuthority a \r\ninner join ( select * from aspnet_UsersInRoles where UserId=@UserId and (@ColumnPath+'|'  like ColumnPath+'|%' or columnid=0) ) b on a.RoleId=b.RoleId and a.ColumnID=b.ColumnID \r\ninner join aspnet_Roles c on a.AppId=c.ApplicationId and c.ApplicationId=@AppId and b.RoleId=c.RoleId and c.ColumnID=b.ColumnID ";
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@AppId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@userId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100)
			};
			array[0].Value = AppId;
			array[1].Value = userId;
			array[2].Value = ColumnPath;
			DataSet dataSet = DbHelperSQL.Query(sqlstring, array, DbHelperSQL.CommonConnection);
			if (dataSet != null && dataSet.Tables.Count > 0)
			{
				DataTable dataTable = dataSet.Tables[0];
				foreach (object obj in dataTable.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					if (!string.IsNullOrEmpty(dataRow["ModuleStr"].ToString()))
					{
						text += dataRow["ModuleStr"].ToString();
					}
				}
				if (!string.IsNullOrEmpty(text.Trim()))
				{
					result = text;
				}
			}
			return result;
		}

		// Token: 0x06000039 RID: 57 RVA: 0x00005BEC File Offset: 0x00003DEC
		public string GetRoleAuthorityByUser(Guid userId, string ColumnPath, int type)
		{
			string result = "";
			string text = "";
			string sqlstring = "select a.* from aspnet_RolesAuthority a \r\ninner join ( select * from aspnet_UsersInRoles where UserId=@UserId and (@ColumnPath+'|'  like ColumnPath+'|%' or columnid=0) ) b on a.RoleId=b.RoleId and a.ColumnID=b.ColumnID \r\ninner join aspnet_Roles c on  b.RoleId=c.RoleId and c.ColumnID=b.ColumnID ";
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@userId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100)
			};
			array[0].Value = userId;
			array[1].Value = ColumnPath;
			DataSet dataSet = DbHelperSQL.Query(sqlstring, array, DbHelperSQL.CommonConnection);
			if (dataSet != null && dataSet.Tables.Count > 0)
			{
				DataTable dataTable = dataSet.Tables[0];
				foreach (object obj in dataTable.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					if (type == 1)
					{
						if (!string.IsNullOrEmpty(dataRow["AppStr"].ToString()))
						{
							text += dataRow["AppStr"].ToString();
						}
					}
					else if (type == 2)
					{
						if (!string.IsNullOrEmpty(dataRow["ModuleStr"].ToString()))
						{
							text += dataRow["ModuleStr"].ToString();
						}
					}
					else if (type == 3)
					{
						if (!string.IsNullOrEmpty(dataRow["AppStr"].ToString()))
						{
							text += dataRow["AppStr"].ToString();
						}
						if (!string.IsNullOrEmpty(dataRow["ModuleStr"].ToString()))
						{
							text += dataRow["ModuleStr"].ToString();
						}
					}
				}
				if (!string.IsNullOrEmpty(text.Trim()))
				{
					result = text;
				}
			}
			return result;
		}

		// Token: 0x0600003A RID: 58 RVA: 0x00005E24 File Offset: 0x00004024
		public string GetRoleWellcomeByUser(Guid AppId, Guid userId, string ColumnPath, CodeTable.ModuleType ModuleType)
		{
			string result = "";
			string text = "";
			string sqlstring = "select a.* from aspnet_RolesAuthority a \r\ninner join ( select * from aspnet_UsersInRoles where UserId=@UserId and @ColumnPath+'|'  like ColumnPath+'|%') b on a.RoleId=b.RoleId and a.ColumnID=b.ColumnID \r\ninner join aspnet_Roles c on a.AppId=c.ApplicationId and c.ApplicationId=@AppId and b.RoleId=c.RoleId and c.ColumnID=b.ColumnID ";
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@AppId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@userId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100)
			};
			array[0].Value = AppId;
			array[1].Value = userId;
			array[2].Value = ColumnPath;
			DataSet dataSet = DbHelperSQL.Query(sqlstring, array, DbHelperSQL.CommonConnection);
			if (dataSet != null && dataSet.Tables.Count > 0)
			{
				DataTable dataTable = dataSet.Tables[0];
				foreach (object obj in dataTable.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					if (ModuleType == CodeTable.ModuleType.WelcomeMenu)
					{
						if (!string.IsNullOrEmpty(dataRow["ModuleStrWelcome"].ToString()))
						{
							text += dataRow["ModuleStrWelcome"].ToString();
						}
					}
					else if (ModuleType == CodeTable.ModuleType.WelcomeSchoolMenu)
					{
						if (!string.IsNullOrEmpty(dataRow["ModuleStrWelcomeSchool"].ToString()))
						{
							text += dataRow["ModuleStrWelcomeSchool"].ToString();
						}
					}
				}
				if (!string.IsNullOrEmpty(text.Trim()))
				{
					result = text;
				}
			}
			return result;
		}

		// Token: 0x0600003B RID: 59 RVA: 0x00005FF8 File Offset: 0x000041F8
		public string GetRoleWellcomeByUser(Guid userId, string ColumnPath, CodeTable.ModuleType ModuleType)
		{
			string result = "";
			string text = "";
			string sqlstring = "select a.* from aspnet_RolesAuthority a \r\ninner join ( select * from aspnet_UsersInRoles where UserId=@UserId and @ColumnPath+'|'  like ColumnPath+'|%') b on a.RoleId=b.RoleId and a.ColumnID=b.ColumnID \r\ninner join aspnet_Roles c on  b.RoleId=c.RoleId and c.ColumnID=b.ColumnID ";
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@userId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100)
			};
			array[0].Value = userId;
			array[1].Value = ColumnPath;
			DataSet dataSet = DbHelperSQL.Query(sqlstring, array, DbHelperSQL.CommonConnection);
			if (dataSet != null && dataSet.Tables.Count > 0)
			{
				DataTable dataTable = dataSet.Tables[0];
				foreach (object obj in dataTable.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					if (ModuleType == CodeTable.ModuleType.WelcomeMenu)
					{
						if (!string.IsNullOrEmpty(dataRow["ModuleStrWelcome"].ToString()))
						{
							text += dataRow["ModuleStrWelcome"].ToString();
						}
					}
					else if (ModuleType == CodeTable.ModuleType.WelcomeSchoolMenu)
					{
						if (!string.IsNullOrEmpty(dataRow["ModuleStrWelcomeSchool"].ToString()))
						{
							text += dataRow["ModuleStrWelcomeSchool"].ToString();
						}
					}
					else if (ModuleType == CodeTable.ModuleType.AppMenu)
					{
						if (!string.IsNullOrEmpty(dataRow["AppStr"].ToString()))
						{
							text += dataRow["AppStr"].ToString();
						}
					}
				}
				if (!string.IsNullOrEmpty(text.Trim()))
				{
					result = text;
				}
			}
			return result;
		}
	}
}
