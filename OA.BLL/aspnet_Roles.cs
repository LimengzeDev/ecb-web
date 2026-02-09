using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using OA.Model;
using YunEdu.DBUtility;

namespace OA.BLL
{
	// Token: 0x02000005 RID: 5
	public class aspnet_Roles
	{
		// Token: 0x06000030 RID: 48 RVA: 0x00004F80 File Offset: 0x00003180
		public bool Exists(Guid RoleId)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@RoleId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = RoleId;
			int num2;
			int num = DbHelperSQL.RunProcedure("aspnet_Roles_Exists", array, out num2, DbHelperSQL.CommonConnection);
			return num == 1;
		}

		// Token: 0x06000031 RID: 49 RVA: 0x00004FD0 File Offset: 0x000031D0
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
			int num = DbHelperSQL.RunProcedure("UP_aspnet_Roles_Exists", array, out num2, DbHelperSQL.CommonConnection);
			return num == 1;
		}

		// Token: 0x06000032 RID: 50 RVA: 0x0000503C File Offset: 0x0000323C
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
			int num = DbHelperSQL.RunProcedure("UP_aspnet_Roles_Exists_ColumnId", array, out num2, DbHelperSQL.CommonConnection);
			return num == 1;
		}

		// Token: 0x06000033 RID: 51 RVA: 0x000050C8 File Offset: 0x000032C8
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
			DbHelperSQL.RunProcedure("UP_aspnet_Roles_ADD", array, out num, DbHelperSQL.CommonConnection);
			return num > 0;
		}

		// Token: 0x06000034 RID: 52 RVA: 0x00005230 File Offset: 0x00003430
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
			DbHelperSQL.RunProcedure("UP_aspnet_Roles_Update", array, out num, DbHelperSQL.CommonConnection);
			return num > 0;
		}

		// Token: 0x06000035 RID: 53 RVA: 0x0000539C File Offset: 0x0000359C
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
			DbHelperSQL.RunProcedure("UP_aspnet_Roles_Delete", array, out num, DbHelperSQL.CommonConnection);
			return num > 0;
		}

		// Token: 0x06000036 RID: 54 RVA: 0x0000542C File Offset: 0x0000362C
		public bool DeleteList(string RoleIdlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from aspnet_Roles ");
			stringBuilder.Append(" where RoleId in (" + RoleIdlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), DbHelperSQL.CommonConnection);
			return num > 0;
		}

		// Token: 0x06000037 RID: 55 RVA: 0x0000547C File Offset: 0x0000367C
		public aspnet_Roles GetModel(Guid RoleId, int ColumnId)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@RoleId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4)
			};
			array[0].Value = RoleId;
			array[1].Value = ColumnId;
			new aspnet_Roles();
			DataSet dataSet = DbHelperSQL.RunProcedure("UP_aspnet_Roles_GetModel", array, "ds", DbHelperSQL.CommonConnection);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			return null;
		}

		// Token: 0x06000038 RID: 56 RVA: 0x00005524 File Offset: 0x00003724
		public aspnet_Roles GetModel(Guid ApplicationId, string RoleName, int ColumnId)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ApplicationId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@RoleName", SqlDbType.NVarChar, 256),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4)
			};
			array[0].Value = ApplicationId;
			array[1].Value = RoleName;
			array[2].Value = ColumnId;
			string sqlstring = "select * from aspnet_Roles where ApplicationId=@ApplicationId and LoweredRoleName=lower(@RoleName) and ColumnID=@ColumnId";
			new aspnet_Roles();
			DataSet dataSet = DbHelperSQL.Query(sqlstring, array, DbHelperSQL.CommonConnection);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			return null;
		}

		// Token: 0x06000039 RID: 57 RVA: 0x000055E4 File Offset: 0x000037E4
		public List<aspnet_Roles> GetModelList(string strWhere)
		{
			DataSet list = this.GetList(strWhere);
			return this.DataTableToList(list.Tables[0]);
		}

		// Token: 0x0600003A RID: 58 RVA: 0x0000560C File Offset: 0x0000380C
		public List<aspnet_Roles> DataTableToList(DataTable dt)
		{
			List<aspnet_Roles> list = new List<aspnet_Roles>();
			int count = dt.Rows.Count;
			if (count > 0)
			{
				for (int i = 0; i < count; i++)
				{
					aspnet_Roles aspnet_Roles = new aspnet_Roles();
					if (dt.Rows[i]["ApplicationId"].ToString() != "")
					{
						aspnet_Roles.ApplicationId = new Guid(dt.Rows[i]["ApplicationId"].ToString());
					}
					if (dt.Rows[i]["RoleId"].ToString() != "")
					{
						aspnet_Roles.RoleId = new Guid(dt.Rows[i]["RoleId"].ToString());
					}
					aspnet_Roles.RoleName = dt.Rows[i]["RoleName"].ToString();
					aspnet_Roles.LoweredRoleName = dt.Rows[i]["LoweredRoleName"].ToString();
					aspnet_Roles.Description = dt.Rows[i]["Description"].ToString();
					list.Add(aspnet_Roles);
				}
			}
			return list;
		}

		// Token: 0x0600003B RID: 59 RVA: 0x00005750 File Offset: 0x00003950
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

		// Token: 0x0600003C RID: 60 RVA: 0x0000597C File Offset: 0x00003B7C
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ApplicationId,RoleId,RoleName,LoweredRoleName,Description,ColumnID,ColumnPath,ColumnDepth,IsSub,RoleName+'$'+ convert(nvarchar,ColumnID)+'$'+ ColumnPath+'$'+ convert(nvarchar,ColumnDepth) RoleNameColumnIdPathDelpth ");
			stringBuilder.Append(" FROM aspnet_Roles ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), DbHelperSQL.CommonConnection);
		}

		// Token: 0x0600003D RID: 61 RVA: 0x000059DC File Offset: 0x00003BDC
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
			return DbHelperSQL.Query(stringBuilder.ToString(), DbHelperSQL.CommonConnection);
		}

		// Token: 0x0600003E RID: 62 RVA: 0x00005A78 File Offset: 0x00003C78
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM aspnet_Roles ");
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

		// Token: 0x0600003F RID: 63 RVA: 0x00005AD8 File Offset: 0x00003CD8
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
			return DbHelperSQL.Query(stringBuilder.ToString(), DbHelperSQL.CommonConnection);
		}

		// Token: 0x06000040 RID: 64 RVA: 0x00005B90 File Offset: 0x00003D90
		public DataSet GetRoleList(string applicationId, string userId, string columnId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(string.Concat(new string[]
			{
				"SELECT * FROM aspnet_UsersInRoles a INNER JOIN aspnet_roles b ON a.RoleId=b.RoleId WHERE b.ApplicationId='",
				applicationId,
				"' AND a.UserId='",
				userId,
				"'"
			}));
			if (!columnId.Equals("0"))
			{
				stringBuilder.Append(" AND b.ColumnID=" + columnId);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), DbHelperSQL.CommonConnection);
		}

		// Token: 0x06000041 RID: 65 RVA: 0x00005C08 File Offset: 0x00003E08
		public DataSet GetAllRoles(string ApplicationName)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ApplicationName", SqlDbType.NVarChar, 256)
			};
			array[0].Value = ApplicationName;
			return DbHelperSQL.RunProcedure("UP_Roles_GetAllRoles", array, "ds", DbHelperSQL.CommonConnection);
		}

		// Token: 0x06000042 RID: 66 RVA: 0x00005C50 File Offset: 0x00003E50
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
			DbHelperSQL.RunProcedure("UP_Roles_CreateRole", array, out num, DbHelperSQL.CommonConnection);
			return num > 0;
		}

		// Token: 0x06000043 RID: 67 RVA: 0x00005CDC File Offset: 0x00003EDC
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
			return (string)DbHelperSQL.GetSingle(sqlstring, DbHelperSQL.CommonConnection);
		}

		// Token: 0x06000044 RID: 68 RVA: 0x00005D4C File Offset: 0x00003F4C
		public string GetRoleLevel(Guid AppId, Guid UserId)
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
			DataSet dataSet = DbHelperSQL.Query(sqlstring, array, DbHelperSQL.CommonConnection);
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

		// Token: 0x06000045 RID: 69 RVA: 0x00005E8C File Offset: 0x0000408C
		public string GetRoleLevel(Guid UserId)
		{
			string text = "";
			string sqlstring = " select a.* from aspnet_Roles a  where  a.RoleId in\r\n                    (select  b.RoleId from aspnet_UsersInRoles b where b.UserId=@UserId and a.ColumnID=b.ColumnID \r\n                    and a.ColumnPath=b.ColumnPath and a.ColumnDepth=b.ColumnDepth)";
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = UserId;
			DataSet dataSet = DbHelperSQL.Query(sqlstring, array, DbHelperSQL.CommonConnection);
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

		// Token: 0x06000046 RID: 70 RVA: 0x00005FAC File Offset: 0x000041AC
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
			DataSet dataSet = DbHelperSQL.Query(sqlstring, array, DbHelperSQL.CommonConnection);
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

		// Token: 0x06000047 RID: 71 RVA: 0x000060EC File Offset: 0x000042EC
		public string GetRoleDesciption(Guid UserId)
		{
			string text = "";
			string sqlstring = " select a.* from aspnet_Roles a  where a.RoleId in\r\n                    (select  b.RoleId from aspnet_UsersInRoles b where b.UserId=@UserId and a.ColumnID=b.ColumnID \r\n                    and a.ColumnPath=b.ColumnPath and a.ColumnDepth=b.ColumnDepth)";
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = UserId;
			DataSet dataSet = DbHelperSQL.Query(sqlstring, array, DbHelperSQL.CommonConnection);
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

		// Token: 0x06000048 RID: 72 RVA: 0x0000620C File Offset: 0x0000440C
		public string GetRoleDesciptionByUserId(string UserId)
		{
			string sqlstring = string.Format(" select stuff((select ',' + [Description] from aspnet_Roles a ,aspnet_UsersInRoles b  where a.RoleId=b.RoleId and b.UserId='{0}'   for xml path('')),1,1,'') AS StuList ", UserId.ToString());
			return (string)DbHelperSQL.GetSingle(sqlstring, DbHelperSQL.CommonConnection);
		}

		// Token: 0x06000049 RID: 73 RVA: 0x0000623C File Offset: 0x0000443C
		public bool IsAreaRange(Guid AppId, string RoleName, string RoleColumnId, string UserColumnPath)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@AppId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@RoleName", SqlDbType.NVarChar, 256),
				new SqlParameter("@RoleColumnId", SqlDbType.Int, 4),
				new SqlParameter("@UserColumnPath", SqlDbType.NVarChar, 500)
			};
			array[0].Value = AppId;
			array[1].Value = RoleName;
			array[2].Value = RoleColumnId;
			array[3].Value = UserColumnPath;
			string strSql = "select count(0) from aspnet_Roles where ApplicationId=@AppId and LoweredRoleName=lower(@RoleName) and ColumnId=@RoleColumnId and @UserColumnPath+'|' like columnpath+'|%'";
			return DbHelperSQL.Exists(strSql, array, DbHelperSQL.CommonConnection);
		}
	}
}
