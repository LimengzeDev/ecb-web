using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ECB.API.Common;
using ECB.API.Model;

namespace ECB.API.BLL
{
	// Token: 0x02000006 RID: 6
	public class aspnet_RolesAuthority
	{
		// Token: 0x0600007E RID: 126 RVA: 0x0000A7FC File Offset: 0x000089FC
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
			int num = DbHelperSQL.RunProcedure("UP_aspnet_RolesAuthority_Exists", array, out num2, null);
			return num == 1;
		}

		// Token: 0x0600007F RID: 127 RVA: 0x0000A880 File Offset: 0x00008A80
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
				new SqlParameter("@AppStr", SqlDbType.NVarChar, -1)
			};
			array[0].Value = model.AppId;
			array[1].Value = model.RoleId;
			array[2].Value = model.ModuleStr;
			array[3].Value = model.LastEditDate;
			array[4].Value = model.LastEditBy;
			array[5].Value = model.ModuleStrWelcome;
			array[6].Value = model.ModuleStrWelcomeSchool;
			array[7].Value = model.AppStr;
			int num;
			DbHelperSQL.RunProcedure("UP_aspnet_RolesAuthority_ADD", array, out num, null);
			return num > 0;
		}

		// Token: 0x06000080 RID: 128 RVA: 0x0000A9CC File Offset: 0x00008BCC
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
				new SqlParameter("@AppStr", SqlDbType.NVarChar, -1)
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
			DbHelperSQL.RunProcedure("UP_aspnet_RolesAuthority_Update", array, out num, null);
			return num > 0;
		}

		// Token: 0x06000081 RID: 129 RVA: 0x0000AB88 File Offset: 0x00008D88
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
			DbHelperSQL.RunProcedure("UP_aspnet_RolesAuthority_Delete", array, out num, null);
			return num > 0;
		}

		// Token: 0x06000082 RID: 130 RVA: 0x0000AC28 File Offset: 0x00008E28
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
			int num = DbHelperSQL.ExecuteSql(sqlstring, array, null);
			return num > 0;
		}

		// Token: 0x06000083 RID: 131 RVA: 0x0000ACAC File Offset: 0x00008EAC
		public bool DeleteList(Guid AppId, string RoleIdlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat("delete from aspnet_RolesAuthority  where AppId='{0}' and RoleId in ({1}) ", AppId, RoleIdlist);
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000084 RID: 132 RVA: 0x0000ACF8 File Offset: 0x00008EF8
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
			DataSet dataSet = DbHelperSQL.RunProcedure("UP_aspnet_RolesAuthority_GetModel", array, "ds", null);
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

		// Token: 0x06000085 RID: 133 RVA: 0x0000ADD4 File Offset: 0x00008FD4
		public aspnet_RolesAuthority GetModel(Guid RoleId, int ColumnId)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@RoleId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4)
			};
			array[0].Value = RoleId;
			array[1].Value = ColumnId;
			string sqlstring = "SELECT \r\n\t        AppId,RoleId,ModuleStr,LastEditDate,LastEditBy,ColumnID,ColumnPath,ColumnDepth,ModuleStrWelcome,ModuleStrWelcomeSchool,AppStr\r\n\t         FROM [aspnet_RolesAuthority]\r\n\t         WHERE RoleId=@RoleId and  ColumnId=@ColumnId";
			DataSet dataSet = DbHelperSQL.Query(sqlstring, array, null);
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

		// Token: 0x06000086 RID: 134 RVA: 0x0000AE88 File Offset: 0x00009088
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
			}
			return aspnet_RolesAuthority;
		}

		// Token: 0x06000087 RID: 135 RVA: 0x0000B16C File Offset: 0x0000936C
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select AppStr,ModuleStrWelcome,ModuleStrWelcomeSchool,AppId,RoleId,ModuleStr,LastEditDate,LastEditBy,ColumnID,ColumnPath,ColumnDepth ");
			stringBuilder.Append(" FROM aspnet_RolesAuthority ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000088 RID: 136 RVA: 0x0000B1D4 File Offset: 0x000093D4
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" AppStr,ModuleStrWelcome,ModuleStrWelcomeSchool,AppId,RoleId,ModuleStr,LastEditDate,LastEditBy,ColumnID,ColumnPath,ColumnDepth ");
			stringBuilder.Append(" FROM aspnet_RolesAuthority ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000089 RID: 137 RVA: 0x0000B280 File Offset: 0x00009480
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM aspnet_RolesAuthority ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), null);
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

		// Token: 0x0600008A RID: 138 RVA: 0x0000B2F4 File Offset: 0x000094F4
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
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600008B RID: 139 RVA: 0x0000B3B8 File Offset: 0x000095B8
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
			DataSet dataSet = DbHelperSQL.Query(sqlstring, array, null);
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

		// Token: 0x0600008C RID: 140 RVA: 0x0000B52C File Offset: 0x0000972C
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
			DataSet dataSet = DbHelperSQL.Query(sqlstring, array, null);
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

		// Token: 0x0600008D RID: 141 RVA: 0x0000B760 File Offset: 0x00009960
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
			DataSet dataSet = DbHelperSQL.Query(sqlstring, array, null);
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

		// Token: 0x0600008E RID: 142 RVA: 0x0000B930 File Offset: 0x00009B30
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
			DataSet dataSet = DbHelperSQL.Query(sqlstring, array, null);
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
					else if (ModuleType == CodeTable.ModuleType.MobileAppMenu)
					{
						if (!string.IsNullOrEmpty(dataRow["MobileStr"].ToString()))
						{
							text += dataRow["MobileStr"].ToString();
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
