using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YunEdu.DBUtility;
using YunEdu.Model;

namespace YunEdu.DAL
{
	// Token: 0x02000006 RID: 6
	public class aspnet_RolesAuthorityDefault
	{
		// Token: 0x06000034 RID: 52 RVA: 0x000056FC File Offset: 0x000046FC
		public bool Exists(Guid RoleId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from aspnet_RolesAuthorityDefault");
			stringBuilder.Append(" where RoleId=@RoleId ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@RoleId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = RoleId;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000035 RID: 53 RVA: 0x00005764 File Offset: 0x00004764
		public bool Exists(string RoleName, int RoleDepth)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from aspnet_RolesAuthorityDefault");
			stringBuilder.Append(" where  RoleName=@RoleName and RoleDepth=@RoleDepth ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@RoleName", SqlDbType.NVarChar, 256),
				new SqlParameter("@RoleDepth", SqlDbType.Int, 4)
			};
			array[0].Value = RoleName;
			array[1].Value = RoleDepth;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000036 RID: 54 RVA: 0x000057E8 File Offset: 0x000047E8
		public bool Add(aspnet_RolesAuthorityDefault model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into aspnet_RolesAuthorityDefault(");
			stringBuilder.Append("ApplicationId,RoleId,RoleName,LoweredRoleName,Description,RoleDepth,ModuleStr,ModuleStrWelcome,ModuleStrWelcomeSchool,AppStr,IsSys)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@ApplicationId,@RoleId,@RoleName,@LoweredRoleName,@Description,@RoleDepth,@ModuleStr,@ModuleStrWelcome,@ModuleStrWelcomeSchool,@AppStr,@IsSys)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ApplicationId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@RoleId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@RoleName", SqlDbType.NVarChar, 256),
				new SqlParameter("@LoweredRoleName", SqlDbType.NVarChar, 256),
				new SqlParameter("@Description", SqlDbType.NVarChar, 256),
				new SqlParameter("@RoleDepth", SqlDbType.Int, 4),
				new SqlParameter("@ModuleStr", SqlDbType.NVarChar, -1),
				new SqlParameter("@ModuleStrWelcome", SqlDbType.NVarChar, -1),
				new SqlParameter("@ModuleStrWelcomeSchool", SqlDbType.NVarChar, -1),
				new SqlParameter("@AppStr", SqlDbType.NVarChar, -1),
				new SqlParameter("@IsSys", SqlDbType.Int, 4)
			};
			array[0].Value = model.ApplicationId;
			array[1].Value = model.RoleId;
			array[2].Value = model.RoleName;
			array[3].Value = model.LoweredRoleName;
			array[4].Value = model.Description;
			array[5].Value = model.RoleDepth;
			array[6].Value = model.ModuleStr;
			array[7].Value = model.ModuleStrWelcome;
			array[8].Value = model.ModuleStrWelcomeSchool;
			array[9].Value = model.AppStr;
			array[10].Value = model.IsSys;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000037 RID: 55 RVA: 0x000059E4 File Offset: 0x000049E4
		public bool Update(aspnet_RolesAuthorityDefault model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update aspnet_RolesAuthorityDefault set ");
			stringBuilder.Append("ApplicationId=@ApplicationId,");
			stringBuilder.Append("RoleName=@RoleName,");
			stringBuilder.Append("LoweredRoleName=@LoweredRoleName,");
			stringBuilder.Append("Description=@Description,");
			stringBuilder.Append("RoleDepth=@RoleDepth,");
			stringBuilder.Append("ModuleStr=@ModuleStr,");
			stringBuilder.Append("ModuleStrWelcome=@ModuleStrWelcome,");
			stringBuilder.Append("ModuleStrWelcomeSchool=@ModuleStrWelcomeSchool,");
			stringBuilder.Append("AppStr=@AppStr,");
			stringBuilder.Append("IsSys=@IsSys");
			stringBuilder.Append(" where RoleId=@RoleId ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ApplicationId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@RoleName", SqlDbType.NVarChar, 256),
				new SqlParameter("@LoweredRoleName", SqlDbType.NVarChar, 256),
				new SqlParameter("@Description", SqlDbType.NVarChar, 256),
				new SqlParameter("@RoleDepth", SqlDbType.Int, 4),
				new SqlParameter("@ModuleStr", SqlDbType.NVarChar, -1),
				new SqlParameter("@ModuleStrWelcome", SqlDbType.NVarChar, -1),
				new SqlParameter("@ModuleStrWelcomeSchool", SqlDbType.NVarChar, -1),
				new SqlParameter("@AppStr", SqlDbType.NVarChar, -1),
				new SqlParameter("@RoleId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@IsSys", SqlDbType.Int, 4)
			};
			array[0].Value = model.ApplicationId;
			array[1].Value = model.RoleName;
			array[2].Value = model.LoweredRoleName;
			array[3].Value = model.Description;
			array[4].Value = model.RoleDepth;
			array[5].Value = model.ModuleStr;
			array[6].Value = model.ModuleStrWelcome;
			array[7].Value = model.ModuleStrWelcomeSchool;
			array[8].Value = model.AppStr;
			array[9].Value = model.RoleId;
			array[10].Value = model.IsSys;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000038 RID: 56 RVA: 0x00005C40 File Offset: 0x00004C40
		public bool Delete(Guid RoleId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from aspnet_RolesAuthorityDefault ");
			stringBuilder.Append(" where RoleId=@RoleId ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@RoleId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = RoleId;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000039 RID: 57 RVA: 0x00005CC0 File Offset: 0x00004CC0
		public bool DeleteList(string RoleIdlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from aspnet_RolesAuthorityDefault ");
			stringBuilder.Append(" where RoleId in (" + RoleIdlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x0600003A RID: 58 RVA: 0x00005D1C File Offset: 0x00004D1C
		public aspnet_RolesAuthorityDefault GetModel(Guid RoleId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 ApplicationId,RoleId,RoleName,LoweredRoleName,Description,RoleDepth,ModuleStr,ModuleStrWelcome,ModuleStrWelcomeSchool,AppStr,IsSys from aspnet_RolesAuthorityDefault ");
			stringBuilder.Append(" where RoleId=@RoleId ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@RoleId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = RoleId;
			aspnet_RolesAuthorityDefault aspnet_RolesAuthorityDefault = new aspnet_RolesAuthorityDefault();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			aspnet_RolesAuthorityDefault result;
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

		// Token: 0x0600003B RID: 59 RVA: 0x00005DD4 File Offset: 0x00004DD4
		public aspnet_RolesAuthorityDefault DataRowToModel(DataRow row)
		{
			aspnet_RolesAuthorityDefault aspnet_RolesAuthorityDefault = new aspnet_RolesAuthorityDefault();
			if (row != null)
			{
				if (row["ApplicationId"] != null && row["ApplicationId"].ToString() != "")
				{
					aspnet_RolesAuthorityDefault.ApplicationId = new Guid(row["ApplicationId"].ToString());
				}
				if (row["RoleId"] != null && row["RoleId"].ToString() != "")
				{
					aspnet_RolesAuthorityDefault.RoleId = new Guid(row["RoleId"].ToString());
				}
				if (row["RoleName"] != null)
				{
					aspnet_RolesAuthorityDefault.RoleName = row["RoleName"].ToString();
				}
				if (row["LoweredRoleName"] != null)
				{
					aspnet_RolesAuthorityDefault.LoweredRoleName = row["LoweredRoleName"].ToString();
				}
				if (row["Description"] != null)
				{
					aspnet_RolesAuthorityDefault.Description = row["Description"].ToString();
				}
				if (row["RoleDepth"] != null && row["RoleDepth"].ToString() != "")
				{
					aspnet_RolesAuthorityDefault.RoleDepth = int.Parse(row["RoleDepth"].ToString());
				}
				if (row["ModuleStr"] != null)
				{
					aspnet_RolesAuthorityDefault.ModuleStr = row["ModuleStr"].ToString();
				}
				if (row["ModuleStrWelcome"] != null)
				{
					aspnet_RolesAuthorityDefault.ModuleStrWelcome = row["ModuleStrWelcome"].ToString();
				}
				if (row["ModuleStrWelcomeSchool"] != null)
				{
					aspnet_RolesAuthorityDefault.ModuleStrWelcomeSchool = row["ModuleStrWelcomeSchool"].ToString();
				}
				if (row["AppStr"] != null)
				{
					aspnet_RolesAuthorityDefault.AppStr = row["AppStr"].ToString();
				}
				if (row["IsSys"] != null && row["IsSys"].ToString() != "")
				{
					aspnet_RolesAuthorityDefault.IsSys = int.Parse(row["IsSys"].ToString());
				}
			}
			return aspnet_RolesAuthorityDefault;
		}

		// Token: 0x0600003C RID: 60 RVA: 0x00006068 File Offset: 0x00005068
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ApplicationId,RoleId,RoleName,LoweredRoleName,Description,RoleDepth,ModuleStr,ModuleStrWelcome,ModuleStrWelcomeSchool,AppStr,IsSys ");
			stringBuilder.Append(" FROM aspnet_RolesAuthorityDefault ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600003D RID: 61 RVA: 0x000060D0 File Offset: 0x000050D0
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" ApplicationId,RoleId,RoleName,LoweredRoleName,Description,RoleDepth,ModuleStr,ModuleStrWelcome,ModuleStrWelcomeSchool,AppStr,IsSys ");
			stringBuilder.Append(" FROM aspnet_RolesAuthorityDefault ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			if (filedOrder.Trim() != "")
			{
				stringBuilder.Append(" order by " + filedOrder);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600003E RID: 62 RVA: 0x00006194 File Offset: 0x00005194
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM aspnet_RolesAuthorityDefault ");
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

		// Token: 0x0600003F RID: 63 RVA: 0x00006208 File Offset: 0x00005208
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
			stringBuilder.Append(")AS Row, T.*  from aspnet_RolesAuthorityDefault T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000040 RID: 64 RVA: 0x000062CC File Offset: 0x000052CC
		public bool CreateSysDefaultRole(Guid AppId)
		{
			string sqlstring = "begin transaction\r\n                                                --declare @AppId uniqueidentifier\r\n                                                --select @AppId=cast(cast(0 as binary) as uniqueidentifier)\r\n\r\n\r\n                                                if not exists(select 1 from aspnet_RolesAuthorityDefault where RoleName='ProvinceAdmin')\r\n                                                begin\r\n\t                                                INSERT INTO aspnet_RolesAuthorityDefault VALUES\r\n\t                                                (@AppId,newid(),'ProvinceAdmin','provinceadmin','省级管理员',1,'','','','',1) \r\n                                                end\r\n\r\n                                                if not exists(select 1 from aspnet_RolesAuthorityDefault where RoleName='CityAdmin')\r\n                                                begin\r\n\t                                                INSERT INTO aspnet_RolesAuthorityDefault VALUES\r\n\t                                                (@AppId,newid(),'CityAdmin','cityadmin','市级管理员',2,'','','','',1) \r\n                                                end\r\n\r\n                                                if not exists(select 1 from aspnet_RolesAuthorityDefault where RoleName='CountyAdmin')\r\n                                                begin\r\n\t                                                INSERT INTO aspnet_RolesAuthorityDefault VALUES\r\n\t                                                (@AppId,newid(),'CountyAdmin','countyadmin','县级管理员',3,'','','','',1) \r\n                                                end\r\n\r\n                                                if not exists(select 1 from aspnet_RolesAuthorityDefault where RoleName='SchoolAdmin')\r\n                                                begin\r\n\t                                                INSERT INTO aspnet_RolesAuthorityDefault VALUES\r\n\t                                                (@AppId,newid(),'SchoolAdmin','schooladmin','校级管理员',4,'','','','',1) \r\n                                                end\r\n\r\n                                                if not exists(select 1 from aspnet_RolesAuthorityDefault where RoleName='Teacher')\r\n                                                begin\r\n\t                                                INSERT INTO aspnet_RolesAuthorityDefault VALUES\r\n\t                                                (@AppId,newid(),'Teacher','teacher','教师',6,'','','','',1) \r\n                                                end\r\n\r\n                                                if not exists(select 1 from aspnet_RolesAuthorityDefault where RoleName='Students')\r\n                                                begin\r\n\t                                                INSERT INTO aspnet_RolesAuthorityDefault VALUES\r\n\t                                                (@AppId,newid(),'Students','students','学生',7,'','','','',1) \r\n                                                end\r\n\r\n\r\n                                                if not exists(select 1 from aspnet_RolesAuthorityDefault where RoleName='Parents')\r\n                                                begin\r\n\t                                                INSERT INTO aspnet_RolesAuthorityDefault VALUES\r\n\t                                                (@AppId,newid(),'Parents','parents','家长',8,'','','','',1) \r\n                                                end\r\n\r\n                                                if @@ERROR<>0\r\n\t                                                rollback transaction\r\n                                                else\r\n\t                                                commit transaction\r\n                                                ";
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@AppId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = AppId;
			int num = DbHelperSQL.ExecuteSql(sqlstring, array, null);
			return num > 0;
		}
	}
}
