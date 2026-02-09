using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YunEdu.DBUtility;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.SQLServerDAL
{
	// Token: 0x02000061 RID: 97
	public class UserGroup : IUserGroup
	{
		// Token: 0x06000542 RID: 1346 RVA: 0x0005BBCC File Offset: 0x00059DCC
		public bool Exists(Guid Id)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			int num2;
			int num = DbHelperSQL.RunProcedure("UP_UserGroup_Exists", array, out num2, DbHelperSQL.CommonConnection);
			return num == 1;
		}

		// Token: 0x06000543 RID: 1347 RVA: 0x0005BC34 File Offset: 0x00059E34
		public bool Add(UserGroup model)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnID", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@GroupName", SqlDbType.NVarChar, 100),
				new SqlParameter("@RoleLevel", SqlDbType.Int, 4),
				new SqlParameter("@Creator", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.ColumnID;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.GroupName;
			array[4].Value = model.RoleLevel;
			array[5].Value = model.Creator;
			int num;
			DbHelperSQL.RunProcedure("UP_UserGroup_ADD", array, out num, DbHelperSQL.CommonConnection);
			return num > 0;
		}

		// Token: 0x06000544 RID: 1348 RVA: 0x0005BD48 File Offset: 0x00059F48
		public bool Update(UserGroup model)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnID", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@GroupName", SqlDbType.NVarChar, 100),
				new SqlParameter("@RoleLevel", SqlDbType.Int, 4),
				new SqlParameter("@Creator", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.Id;
			array[1].Value = model.ColumnID;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.GroupName;
			array[4].Value = model.RoleLevel;
			array[5].Value = model.Creator;
			DbHelperSQL.RunProcedure("UP_UserGroup_Update", array, out num, DbHelperSQL.CommonConnection);
			return num > 0;
		}

		// Token: 0x06000545 RID: 1349 RVA: 0x0005BE5C File Offset: 0x0005A05C
		public bool Delete(Guid Id)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			DbHelperSQL.RunProcedure("UP_UserGroup_Delete", array, out num, DbHelperSQL.CommonConnection);
			return num > 0;
		}

		// Token: 0x06000546 RID: 1350 RVA: 0x0005BEC0 File Offset: 0x0005A0C0
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from UserGroup ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), DbHelperSQL.CommonConnection);
			return num > 0;
		}

		// Token: 0x06000547 RID: 1351 RVA: 0x0005BF20 File Offset: 0x0005A120
		public UserGroup GetModel(Guid Id)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			UserGroup userGroup = new UserGroup();
			DataSet dataSet = DbHelperSQL.RunProcedure("UP_UserGroup_GetModel", array, "ds", DbHelperSQL.CommonConnection);
			UserGroup result;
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

		// Token: 0x06000548 RID: 1352 RVA: 0x0005BFC0 File Offset: 0x0005A1C0
		public UserGroup DataRowToModel(DataRow row)
		{
			UserGroup userGroup = new UserGroup();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					userGroup.Id = new Guid(row["Id"].ToString());
				}
				if (row["ColumnID"] != null && row["ColumnID"].ToString() != "")
				{
					userGroup.ColumnID = new int?(int.Parse(row["ColumnID"].ToString()));
				}
				if (row["ColumnPath"] != null)
				{
					userGroup.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["GroupName"] != null)
				{
					userGroup.GroupName = row["GroupName"].ToString();
				}
				if (row["RoleLevel"] != null && row["RoleLevel"].ToString() != "")
				{
					userGroup.RoleLevel = new int?(int.Parse(row["RoleLevel"].ToString()));
				}
				if (row["Creator"] != null && row["Creator"].ToString() != "")
				{
					userGroup.Creator = new Guid(row["Creator"].ToString());
				}
			}
			return userGroup;
		}

		// Token: 0x06000549 RID: 1353 RVA: 0x0005C188 File Offset: 0x0005A388
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,ColumnID,ColumnPath,GroupName,RoleLevel,Creator ");
			stringBuilder.Append(" FROM UserGroup ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), DbHelperSQL.CommonConnection);
		}

		// Token: 0x0600054A RID: 1354 RVA: 0x0005C1F4 File Offset: 0x0005A3F4
		public DataSet GetList(string strWhere, string fields)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select " + fields + " ");
			stringBuilder.Append(" FROM UserGroup ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), DbHelperSQL.CommonConnection);
		}

		// Token: 0x0600054B RID: 1355 RVA: 0x0005C26C File Offset: 0x0005A46C
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,ColumnID,ColumnPath,GroupName,RoleLevel,Creator ");
			stringBuilder.Append(" FROM UserGroup ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), DbHelperSQL.CommonConnection);
		}

		// Token: 0x0600054C RID: 1356 RVA: 0x0005C31C File Offset: 0x0005A51C
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM UserGroup ");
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

		// Token: 0x0600054D RID: 1357 RVA: 0x0005C394 File Offset: 0x0005A594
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
			stringBuilder.Append(")AS Row, T.*  from UserGroup T ");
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
