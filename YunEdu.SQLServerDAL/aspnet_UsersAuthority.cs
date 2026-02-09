using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YunEdu.DBUtility;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.SQLServerDAL
{
	// Token: 0x02000006 RID: 6
	public class aspnet_UsersAuthority : Iaspnet_UsersAuthority
	{
		// Token: 0x0600004A RID: 74 RVA: 0x00006CCC File Offset: 0x00004ECC
		public bool Exists(Guid UserId)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = UserId;
			string strSql = "SELECT count(1)    FROM [aspnet_UsersAuthority] WHERE UserId=@UserId  ";
			return DbHelperSQL.Exists(strSql, array, DbHelperSQL.CommonConnection);
		}

		// Token: 0x0600004B RID: 75 RVA: 0x00006D1C File Offset: 0x00004F1C
		public bool Add(aspnet_UsersAuthority model)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@AppId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ModuleStr", SqlDbType.NVarChar, -1),
				new SqlParameter("@LastEditDate", SqlDbType.DateTime),
				new SqlParameter("@LastEditBy", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@WelcomeSchoolMenu", SqlDbType.NChar, -1),
				new SqlParameter("@WelcomeMenu", SqlDbType.NVarChar, -1),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
				new SqlParameter("@AppStr", SqlDbType.NVarChar, -1)
			};
			array[0].Value = model.AppId;
			array[1].Value = model.UserId;
			array[2].Value = model.ModuleStr;
			array[3].Value = model.LastEditDate;
			array[4].Value = model.LastEditBy;
			array[5].Value = model.WelcomeSchoolMenu;
			array[6].Value = model.WelcomeMenu;
			array[7].Value = model.ColumnId;
			array[8].Value = model.ColumnPath;
			array[9].Value = model.AppStr;
			int num;
			DbHelperSQL.RunProcedure("UP_aspnet_UsersAuthority_ADD", array, out num, DbHelperSQL.CommonConnection);
			return num > 0;
		}

		// Token: 0x0600004C RID: 76 RVA: 0x00006EB4 File Offset: 0x000050B4
		public bool Update(aspnet_UsersAuthority model)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@AppId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ModuleStr", SqlDbType.NVarChar, -1),
				new SqlParameter("@LastEditDate", SqlDbType.DateTime),
				new SqlParameter("@LastEditBy", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@WelcomeSchoolMenu", SqlDbType.NChar, -1),
				new SqlParameter("@WelcomeMenu", SqlDbType.NVarChar, -1),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
				new SqlParameter("@AppStr", SqlDbType.NVarChar, -1)
			};
			array[0].Value = model.AppId;
			array[1].Value = model.UserId;
			array[2].Value = model.ModuleStr;
			array[3].Value = model.LastEditDate;
			array[4].Value = model.LastEditBy;
			array[5].Value = model.WelcomeSchoolMenu;
			array[6].Value = model.WelcomeMenu;
			array[7].Value = model.ColumnId;
			array[8].Value = model.ColumnPath;
			array[9].Value = model.AppStr;
			DbHelperSQL.RunProcedure("UP_aspnet_UsersAuthority_Update", array, out num, DbHelperSQL.CommonConnection);
			return num > 0;
		}

		// Token: 0x0600004D RID: 77 RVA: 0x00007050 File Offset: 0x00005250
		public bool Delete(Guid UserId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from aspnet_UsersAuthority where  UserId = @UserId  ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = UserId;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600004E RID: 78 RVA: 0x000070C4 File Offset: 0x000052C4
		public bool DeleteList(string UserIdlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat("delete from aspnet_UsersAuthority where  UserId in ({0}) ", UserIdlist);
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), DbHelperSQL.CommonConnection);
			return num > 0;
		}

		// Token: 0x0600004F RID: 79 RVA: 0x0000710C File Offset: 0x0000530C
		public aspnet_UsersAuthority GetModel(Guid UserId)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = UserId;
			string sqlstring = "SELECT \r\n\tWelcomeSchoolMenu,WelcomeMenu,ColumnId,ColumnPath,AppId,UserId,ModuleStr,LastEditDate,LastEditBy,AppStr\r\n\t FROM [aspnet_UsersAuthority] WHERE UserId=@UserId ";
			DataSet dataSet = DbHelperSQL.Query(sqlstring, array, DbHelperSQL.CommonConnection);
			aspnet_UsersAuthority result;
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

		// Token: 0x06000050 RID: 80 RVA: 0x000071A4 File Offset: 0x000053A4
		public aspnet_UsersAuthority DataRowToModel(DataRow row)
		{
			aspnet_UsersAuthority aspnet_UsersAuthority = new aspnet_UsersAuthority();
			if (row != null)
			{
				if (row["AppId"] != null && row["AppId"].ToString() != "")
				{
					aspnet_UsersAuthority.AppId = new Guid(row["AppId"].ToString());
				}
				if (row["UserId"] != null && row["UserId"].ToString() != "")
				{
					aspnet_UsersAuthority.UserId = new Guid(row["UserId"].ToString());
				}
				if (row["ModuleStr"] != null)
				{
					aspnet_UsersAuthority.ModuleStr = row["ModuleStr"].ToString();
				}
				if (row["LastEditDate"] != null && row["LastEditDate"].ToString() != "")
				{
					aspnet_UsersAuthority.LastEditDate = new DateTime?(DateTime.Parse(row["LastEditDate"].ToString()));
				}
				if (row["LastEditBy"] != null && row["LastEditBy"].ToString() != "")
				{
					aspnet_UsersAuthority.LastEditBy = new Guid(row["LastEditBy"].ToString());
				}
				if (row["WelcomeSchoolMenu"] != null)
				{
					aspnet_UsersAuthority.WelcomeSchoolMenu = row["WelcomeSchoolMenu"].ToString();
				}
				if (row["WelcomeMenu"] != null)
				{
					aspnet_UsersAuthority.WelcomeMenu = row["WelcomeMenu"].ToString();
				}
				if (row["ColumnPath"] != null)
				{
					aspnet_UsersAuthority.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					aspnet_UsersAuthority.ColumnId = int.Parse(row["ColumnId"].ToString());
				}
				if (row["AppStr"] != null)
				{
					aspnet_UsersAuthority.AppStr = row["AppStr"].ToString();
				}
			}
			return aspnet_UsersAuthority;
		}

		// Token: 0x06000051 RID: 81 RVA: 0x00007438 File Offset: 0x00005638
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select AppStr,WelcomeSchoolMenu,WelcomeMenu,ColumnId,ColumnPath,AppId,UserId,ModuleStr,LastEditDate,LastEditBy ");
			stringBuilder.Append(" FROM aspnet_UsersAuthority ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), DbHelperSQL.CommonConnection);
		}

		// Token: 0x06000052 RID: 82 RVA: 0x000074A4 File Offset: 0x000056A4
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" AppStr,WelcomeSchoolMenu,WelcomeMenu,ColumnId,ColumnPath,AppId,UserId,ModuleStr,LastEditDate,LastEditBy ");
			stringBuilder.Append(" FROM aspnet_UsersAuthority ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), DbHelperSQL.CommonConnection);
		}

		// Token: 0x06000053 RID: 83 RVA: 0x00007554 File Offset: 0x00005754
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM aspnet_UsersAuthority ");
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

		// Token: 0x06000054 RID: 84 RVA: 0x000075CC File Offset: 0x000057CC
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
				stringBuilder.Append("order by T.UserId desc");
			}
			stringBuilder.Append(")AS Row, T.*  from aspnet_UsersAuthority T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), DbHelperSQL.CommonConnection);
		}
	}
}
