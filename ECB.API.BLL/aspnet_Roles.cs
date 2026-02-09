using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ECB.API.Common;
using ECB.API.Model;

namespace ECB.API.BLL
{
	// Token: 0x02000005 RID: 5
	public class aspnet_Roles
	{
		// Token: 0x06000060 RID: 96 RVA: 0x00008FA4 File Offset: 0x000071A4
		public bool Exists(Guid RoleId)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@RoleId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = RoleId;
			int num2;
			int num = DbHelperSQL.RunProcedure("aspnet_Roles_Exists", array, out num2, null);
			return num == 1;
		}

		// Token: 0x06000061 RID: 97 RVA: 0x00009008 File Offset: 0x00007208
		public bool Exists(Guid AppId, string RoleName)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@AppId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@RoleName", SqlDbType.NVarChar, 256)
			};
			array[0].Value = AppId;
			array[1].Value = RoleName;
			int num2;
			int num = DbHelperSQL.RunProcedure("UP_aspnet_Roles_Exists", array, out num2, null);
			return num == 1;
		}

		// Token: 0x06000062 RID: 98 RVA: 0x00009088 File Offset: 0x00007288
		public bool Exists(Guid AppId, string RoleName, int ColumnId)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@AppId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@RoleName", SqlDbType.NVarChar, 256),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4)
			};
			array[0].Value = AppId;
			array[1].Value = RoleName;
			array[2].Value = ColumnId;
			int num2;
			int num = DbHelperSQL.RunProcedure("UP_aspnet_Roles_Exists_ColumnId", array, out num2, null);
			return num == 1;
		}

		// Token: 0x06000063 RID: 99 RVA: 0x00009128 File Offset: 0x00007328
		public bool Exists(string RoleName, int ColumnId)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@RoleName", SqlDbType.NVarChar, 256),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4)
			};
			array[0].Value = RoleName;
			array[1].Value = ColumnId;
			string strSql = "SELECT count(1)    FROM [aspnet_Roles] WHERE RoleName=@RoleName and ColumnId=@ColumnId  ";
			return DbHelperSQL.Exists(strSql, array, null);
		}

		// Token: 0x06000064 RID: 100 RVA: 0x00009190 File Offset: 0x00007390
		public bool Add(aspnet_Roles model)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ApplicationId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@RoleId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@RoleName", SqlDbType.NVarChar, 256),
				new SqlParameter("@LoweredRoleName", SqlDbType.NVarChar, 256),
				new SqlParameter("@Description", SqlDbType.NVarChar, 256),
				new SqlParameter("@ColumnID", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
				new SqlParameter("@ColumnDepth", SqlDbType.Int, 4),
				new SqlParameter("@IsSub", SqlDbType.Bit, 1)
			};
			array[0].Value = model.ApplicationId;
			array[1].Value = model.RoleId;
			array[2].Value = model.RoleName;
			array[3].Value = model.LoweredRoleName;
			array[4].Value = model.Description;
			array[5].Value = model.ColumnID;
			array[6].Value = model.ColumnPath;
			array[7].Value = model.ColumnDepth;
			array[8].Value = model.IsSub;
			int num;
			DbHelperSQL.RunProcedure("UP_aspnet_Roles_ADD", array, out num, null);
			return num > 0;
		}

		// Token: 0x06000065 RID: 101 RVA: 0x00009310 File Offset: 0x00007510
		public bool Update(aspnet_Roles model)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ApplicationId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@RoleId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@RoleName", SqlDbType.NVarChar, 256),
				new SqlParameter("@LoweredRoleName", SqlDbType.NVarChar, 256),
				new SqlParameter("@Description", SqlDbType.NVarChar, 256),
				new SqlParameter("@ColumnID", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
				new SqlParameter("@ColumnDepth", SqlDbType.Int, 4),
				new SqlParameter("@IsSub", SqlDbType.Bit, 1)
			};
			array[0].Value = model.ApplicationId;
			array[1].Value = model.RoleId;
			array[2].Value = model.RoleName;
			array[3].Value = model.LoweredRoleName;
			array[4].Value = model.Description;
			array[5].Value = model.ColumnID;
			array[6].Value = model.ColumnPath;
			array[7].Value = model.ColumnDepth;
			array[8].Value = model.IsSub;
			DbHelperSQL.RunProcedure("UP_aspnet_Roles_Update", array, out num, null);
			return num > 0;
		}

		// Token: 0x06000066 RID: 102 RVA: 0x00009490 File Offset: 0x00007690
		public bool Delete(Guid AppId, Guid RoleId, int ColumnId)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@RoleId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ApplicationId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4)
			};
			array[0].Value = RoleId;
			array[1].Value = AppId;
			array[2].Value = ColumnId;
			DbHelperSQL.RunProcedure("UP_aspnet_Roles_Delete", array, out num, null);
			return num > 0;
		}

		// Token: 0x06000067 RID: 103 RVA: 0x00009530 File Offset: 0x00007730
		public bool Delete(Guid RoleId, int ColumnId)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@RoleId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4)
			};
			array[0].Value = RoleId;
			array[1].Value = ColumnId;
			string sqlstring = "  DELETE [aspnet_Roles] WHERE RoleId=@RoleId and ColumnID=@ColumnID ";
			int num = DbHelperSQL.ExecuteSql(sqlstring, array, null);
			return num > 0;
		}

		// Token: 0x06000068 RID: 104 RVA: 0x000095B4 File Offset: 0x000077B4
		public bool DeleteList(string RoleIdlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from aspnet_Roles ");
			stringBuilder.Append(" where RoleId in (" + RoleIdlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000069 RID: 105 RVA: 0x00009610 File Offset: 0x00007810
		public aspnet_Roles GetModel(Guid RoleId, int ColumnId)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@RoleId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4)
			};
			array[0].Value = RoleId;
			array[1].Value = ColumnId;
			aspnet_Roles aspnet_Roles = new aspnet_Roles();
			DataSet dataSet = DbHelperSQL.RunProcedure("UP_aspnet_Roles_GetModel", array, "ds", null);
			aspnet_Roles result;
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

		// Token: 0x0600006A RID: 106 RVA: 0x000096CC File Offset: 0x000078CC
		public aspnet_Roles GetModel(string RoleName, int ColumnId)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@RoleName", SqlDbType.NVarChar, 256),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4)
			};
			array[0].Value = RoleName;
			array[1].Value = ColumnId;
			string sqlstring = "select * from aspnet_Roles where LoweredRoleName=lower(@RoleName) and ColumnID=@ColumnId";
			aspnet_Roles aspnet_Roles = new aspnet_Roles();
			DataSet dataSet = DbHelperSQL.Query(sqlstring, array, null);
			aspnet_Roles result;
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

		// Token: 0x0600006B RID: 107 RVA: 0x00009784 File Offset: 0x00007984
		public aspnet_Roles DataRowToModel(DataRow row)
		{
			aspnet_Roles aspnet_Roles = new aspnet_Roles();
			if (row != null)
			{
				if (row["ApplicationId"] != null && row["ApplicationId"].ToString() != "")
				{
					aspnet_Roles.ApplicationId = new Guid(row["ApplicationId"].ToString());
				}
				if (row["RoleId"] != null && row["RoleId"].ToString() != "")
				{
					aspnet_Roles.RoleId = new Guid(row["RoleId"].ToString());
				}
				if (row["RoleName"] != null)
				{
					aspnet_Roles.RoleName = row["RoleName"].ToString();
				}
				if (row["LoweredRoleName"] != null)
				{
					aspnet_Roles.LoweredRoleName = row["LoweredRoleName"].ToString();
				}
				if (row["Description"] != null)
				{
					aspnet_Roles.Description = row["Description"].ToString();
				}
				if (row["ColumnID"] != null && row["ColumnID"].ToString() != "")
				{
					aspnet_Roles.ColumnID = int.Parse(row["ColumnID"].ToString());
				}
				if (row["ColumnPath"] != null)
				{
					aspnet_Roles.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["ColumnDepth"] != null && row["ColumnDepth"].ToString() != "")
				{
					aspnet_Roles.ColumnDepth = int.Parse(row["ColumnDepth"].ToString());
				}
				if (row["IsSub"] != null && row["IsSub"].ToString() != "")
				{
					if (row["IsSub"].ToString() == "1" || row["IsSub"].ToString().ToLower() == "true")
					{
						aspnet_Roles.IsSub = true;
					}
					else
					{
						aspnet_Roles.IsSub = false;
					}
				}
			}
			return aspnet_Roles;
		}

		// Token: 0x0600006C RID: 108 RVA: 0x00009A28 File Offset: 0x00007C28
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ApplicationId,RoleId,RoleName,LoweredRoleName,Description,ColumnID,ColumnPath,ColumnDepth,IsSub,RoleName+'$'+ convert(nvarchar,ColumnID)+'$'+ ColumnPath+'$'+ convert(nvarchar,ColumnDepth) RoleNameColumnIdPathDelpth ");
			stringBuilder.Append(" FROM aspnet_Roles ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600006D RID: 109 RVA: 0x00009A90 File Offset: 0x00007C90
		public DataSet GetRoleList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" '['+b.AreaName+']'+a.RoleName+'-'+a.Description as DescriptionAreaName,a.ApplicationId,a.RoleId,a.RoleName,a.LoweredRoleName,a.Description,a.ColumnID,a.ColumnPath,a.ColumnDepth,a.IsSub,a.RoleName+'$'+ convert(nvarchar,a.ColumnID)+'$'+ a.ColumnPath+'$'+ convert(nvarchar,a.ColumnDepth) RoleNameColumnIdPathDelpth");
			stringBuilder.Append(" FROM  aspnet_Roles a left join BM_Areas b on a.ColumnID=b.ColumnID ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600006E RID: 110 RVA: 0x00009B3C File Offset: 0x00007D3C
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" ApplicationId,RoleId,RoleName,LoweredRoleName,Description,ColumnID,ColumnPath,ColumnDepth,IsSub,RoleName+'$'+ convert(nvarchar,ColumnID)+'$'+ ColumnPath+'$'+ convert(nvarchar,ColumnDepth) RoleNameColumnIdPathDelpth");
			stringBuilder.Append(" FROM aspnet_Roles ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600006F RID: 111 RVA: 0x00009BE8 File Offset: 0x00007DE8
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM aspnet_Roles ");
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

		// Token: 0x06000070 RID: 112 RVA: 0x00009C5C File Offset: 0x00007E5C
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
			stringBuilder.Append(")AS Row, T.*  from aspnet_Roles T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000071 RID: 113 RVA: 0x00009D20 File Offset: 0x00007F20
		public DataSet GetAllRoles(string ApplicationName)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ApplicationName", SqlDbType.NVarChar, 256)
			};
			array[0].Value = ApplicationName;
			return DbHelperSQL.RunProcedure("UP_Roles_GetAllRoles", array, "ds", null);
		}

		// Token: 0x06000072 RID: 114 RVA: 0x00009D6C File Offset: 0x00007F6C
		public bool CreateRole(string ApplicationName, string RoleName, string Description)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ApplicationName", SqlDbType.NVarChar, 256),
				new SqlParameter("@RoleName", SqlDbType.NVarChar, 256),
				new SqlParameter("@Description", SqlDbType.NVarChar, 256)
			};
			array[0].Value = ApplicationName;
			array[1].Value = RoleName;
			array[2].Value = Description;
			DbHelperSQL.RunProcedure("UP_Roles_CreateRole", array, out num, null);
			return num > 0;
		}

		// Token: 0x06000073 RID: 115 RVA: 0x00009E08 File Offset: 0x00008008
		public string GetRoleLevel(string[] RoleNames)
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (string text in RoleNames)
			{
				if (!string.IsNullOrEmpty(text))
				{
					stringBuilder.AppendFormat("'{0}',", text);
				}
			}
			stringBuilder.Append("''");
			string sqlstring = string.Format(" select stuff((select ',' + convert(varchar(10),ColumnDepth)  from aspnet_Roles where RoleName in  ({0}) for xml path('')),1,1,'') AS StuList", stringBuilder.ToString());
			return (string)DbHelperSQL.GetSingle(sqlstring, null);
		}

		// Token: 0x06000074 RID: 116 RVA: 0x00009E88 File Offset: 0x00008088
		public string GetRoleLevel(Guid AppId, Guid UserId)
		{
			string text = "";
			string sqlstring = " select a.* from aspnet_Roles a  where  a.RoleId in\r\n                    (select  b.RoleId from aspnet_UsersInRoles b where b.UserId=@UserId and a.ColumnID=b.ColumnID \r\n                    and a.ColumnPath=b.ColumnPath and a.ColumnDepth=b.ColumnDepth)";
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = UserId;
			DataSet dataSet = DbHelperSQL.Query(sqlstring, array, null);
			if (dataSet != null && dataSet.Tables[0].Rows.Count > 0)
			{
				foreach (object obj in dataSet.Tables[0].Rows)
				{
					DataRow dataRow = (DataRow)obj;
					if (dataRow["ColumnDepth"].ToString() != "")
					{
						text = text + dataRow["ColumnDepth"].ToString() + ",";
					}
				}
			}
			text = text.TrimEnd(new char[]
			{
				','
			});
			return text;
		}

		// Token: 0x06000075 RID: 117 RVA: 0x00009FD0 File Offset: 0x000081D0
		public string GetRoleLevel(Guid UserId)
		{
			string text = "";
			string sqlstring = " select a.* from aspnet_Roles a  where  a.RoleId in\r\n                    (select  b.RoleId from aspnet_UsersInRoles b where b.UserId=@UserId and a.ColumnID=b.ColumnID \r\n                    and a.ColumnPath=b.ColumnPath and a.ColumnDepth=b.ColumnDepth)";
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = UserId;
			DataSet dataSet = DbHelperSQL.Query(sqlstring, array, null);
			if (dataSet != null && dataSet.Tables[0].Rows.Count > 0)
			{
				foreach (object obj in dataSet.Tables[0].Rows)
				{
					DataRow dataRow = (DataRow)obj;
					if (dataRow["ColumnDepth"].ToString() != "")
					{
						text = text + dataRow["ColumnDepth"].ToString() + ",";
					}
				}
			}
			text = text.TrimEnd(new char[]
			{
				','
			});
			return text;
		}

		// Token: 0x06000076 RID: 118 RVA: 0x0000A118 File Offset: 0x00008318
		public bool GetUserIsUnder(Guid u_UserId, string o_ColumnPath, Guid o_UserId)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@u_UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@o_ColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@o_UserId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = u_UserId;
			array[1].Value = o_ColumnPath;
			array[2].Value = o_UserId;
			DataSet dataSet = DbHelperSQL.RunProcedure("UP_GetUserIsUnder", array, "ds", null);
			bool result;
			if (dataSet != null && dataSet.Tables[0].Rows.Count > 0)
			{
				object obj = dataSet.Tables[0].Rows[0][0];
				result = (obj != null && (bool)obj);
			}
			else
			{
				result = false;
			}
			return result;
		}

		// Token: 0x06000077 RID: 119 RVA: 0x0000A20C File Offset: 0x0000840C
		public string GetRoleDesciption(Guid AppId, Guid UserId)
		{
			string text = "";
			string sqlstring = " select a.* from aspnet_Roles a  where a.ApplicationId=@AppId and  a.RoleId in\r\n                    (select  b.RoleId from aspnet_UsersInRoles b where b.UserId=@UserId and a.ColumnID=b.ColumnID \r\n                    and a.ColumnPath=b.ColumnPath and a.ColumnDepth=b.ColumnDepth)";
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@AppId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = AppId;
			array[1].Value = UserId;
			DataSet dataSet = DbHelperSQL.Query(sqlstring, array, null);
			if (dataSet != null && dataSet.Tables[0].Rows.Count > 0)
			{
				foreach (object obj in dataSet.Tables[0].Rows)
				{
					DataRow dataRow = (DataRow)obj;
					if (dataRow["Description"].ToString() != "")
					{
						text = text + dataRow["Description"].ToString() + ",";
					}
				}
			}
			text = text.TrimEnd(new char[]
			{
				','
			});
			return text;
		}

		// Token: 0x06000078 RID: 120 RVA: 0x0000A374 File Offset: 0x00008574
		public string GetRoleDesciption(Guid UserId)
		{
			string text = "";
			string sqlstring = " select a.* from aspnet_Roles a  where a.RoleId in\r\n                    (select  b.RoleId from aspnet_UsersInRoles b where b.UserId=@UserId and a.ColumnID=b.ColumnID \r\n                    and a.ColumnPath=b.ColumnPath and a.ColumnDepth=b.ColumnDepth)";
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = UserId;
			DataSet dataSet = DbHelperSQL.Query(sqlstring, array, null);
			if (dataSet != null && dataSet.Tables[0].Rows.Count > 0)
			{
				foreach (object obj in dataSet.Tables[0].Rows)
				{
					DataRow dataRow = (DataRow)obj;
					if (dataRow["Description"].ToString() != "")
					{
						text = text + dataRow["Description"].ToString() + ",";
					}
				}
			}
			text = text.TrimEnd(new char[]
			{
				','
			});
			return text;
		}

		// Token: 0x06000079 RID: 121 RVA: 0x0000A4BC File Offset: 0x000086BC
		public string GetRoleDesciptionByUserId(string UserId)
		{
			string sqlstring = string.Format(" select stuff((select ',' + [Description] from aspnet_Roles a ,aspnet_UsersInRoles b  where a.RoleId=b.RoleId and b.UserId='{0}'   for xml path('')),1,1,'') AS StuList ", UserId.ToString());
			return (string)DbHelperSQL.GetSingle(sqlstring, null);
		}

		// Token: 0x0600007A RID: 122 RVA: 0x0000A4EC File Offset: 0x000086EC
		public bool IsAreaRange(string RoleName, string RoleColumnId, string UserColumnPath)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@RoleName", SqlDbType.NVarChar, 256),
				new SqlParameter("@RoleColumnId", SqlDbType.Int, 4),
				new SqlParameter("@UserColumnPath", SqlDbType.NVarChar, 500)
			};
			array[0].Value = RoleName;
			array[1].Value = RoleColumnId;
			array[2].Value = UserColumnPath;
			string strSql = "select count(0) from aspnet_Roles where   LoweredRoleName=lower(@RoleName) and ColumnId=@RoleColumnId and (ColumnId=0 or @UserColumnPath+'|' like columnpath+'|%')";
			return DbHelperSQL.Exists(strSql, array, null);
		}

		// Token: 0x0600007B RID: 123 RVA: 0x0000A56C File Offset: 0x0000876C
		public bool CreateRoleBatch(aspnet_RolesAuthority model, string RoleName, string RoleDescription, bool IsSub)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ReturnValue", SqlDbType.Int, 4),
				new SqlParameter("@AppId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@RoleName", SqlDbType.NVarChar, 256),
				new SqlParameter("@Description", SqlDbType.NVarChar, 256),
				new SqlParameter("@ColumnID", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
				new SqlParameter("@ColumnDepth", SqlDbType.Int, 4),
				new SqlParameter("@ModuleStr", SqlDbType.NVarChar, -1),
				new SqlParameter("@ModuleStrWelcome", SqlDbType.NVarChar, -1),
				new SqlParameter("@ModuleStrWelcomeSchool", SqlDbType.NVarChar, -1),
				new SqlParameter("@AppStr", SqlDbType.NVarChar, -1),
				new SqlParameter("@IsSub", SqlDbType.Bit, 1),
				new SqlParameter("@LastEditBy", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Direction = ParameterDirection.ReturnValue;
			array[1].Value = model.AppId;
			array[2].Value = RoleName;
			array[3].Value = RoleDescription;
			array[4].Value = model.ColumnID;
			array[5].Value = model.ColumnPath;
			array[6].Value = model.ColumnDepth;
			array[7].Value = model.ModuleStr;
			array[8].Value = model.ModuleStrWelcome;
			array[9].Value = model.ModuleStrWelcomeSchool;
			array[10].Value = model.AppStr;
			array[11].Value = IsSub;
			array[12].Value = model.LastEditBy;
			DbHelperSQL.RunProcedure("UP_aspnet_role_create_batch", array, null);
			return array[0].Value.ToString() == "1";
		}

		// Token: 0x0600007C RID: 124 RVA: 0x0000A768 File Offset: 0x00008968
		public DataSet GetRoleList(string RoleName, int ColumnID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select a.UserId ");
			stringBuilder.Append(" FROM aspnet_Membership a left join aspnet_UsersInRoles b on a.UserId=b.UserId and a.ColumnID=b.ColumnID ");
			stringBuilder.Append(string.Concat(new object[]
			{
				" where a.ColumnID=",
				ColumnID,
				" and b.RoleId=(select RoleId from aspnet_Roles where RoleName='",
				RoleName,
				"' and ColumnID=",
				ColumnID,
				") "
			}));
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}
	}
}
