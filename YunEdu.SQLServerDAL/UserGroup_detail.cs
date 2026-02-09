using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YunEdu.DBUtility;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.SQLServerDAL
{
	// Token: 0x02000062 RID: 98
	public class UserGroup_detail : IUserGroup_detail
	{
		// Token: 0x0600054F RID: 1359 RVA: 0x0005C468 File Offset: 0x0005A668
		public bool Exists(Guid Id)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			int num2;
			int num = DbHelperSQL.RunProcedure("UP_UserGroup_detail_Exists", array, out num2, DbHelperSQL.CommonConnection);
			return num == 1;
		}

		// Token: 0x06000550 RID: 1360 RVA: 0x0005C4D0 File Offset: 0x0005A6D0
		public bool Add(UserGroup_detail model)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnID", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@GroupId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserCName", SqlDbType.NVarChar, 50)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.ColumnID;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.GroupId;
			array[4].Value = model.UserId;
			array[5].Value = model.UserCName;
			int num;
			DbHelperSQL.RunProcedure("UP_UserGroup_detail_ADD", array, out num, DbHelperSQL.CommonConnection);
			return num > 0;
		}

		// Token: 0x06000551 RID: 1361 RVA: 0x0005C5E4 File Offset: 0x0005A7E4
		public bool Update(UserGroup_detail model)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnID", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@GroupId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserCName", SqlDbType.NVarChar, 50)
			};
			array[0].Value = model.Id;
			array[1].Value = model.ColumnID;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.GroupId;
			array[4].Value = model.UserId;
			array[5].Value = model.UserCName;
			DbHelperSQL.RunProcedure("UP_UserGroup_detail_Update", array, out num, DbHelperSQL.CommonConnection);
			return num > 0;
		}

		// Token: 0x06000552 RID: 1362 RVA: 0x0005C6FC File Offset: 0x0005A8FC
		public bool Delete(Guid Id)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			DbHelperSQL.RunProcedure("UP_UserGroup_detail_Delete", array, out num, DbHelperSQL.CommonConnection);
			return num > 0;
		}

		// Token: 0x06000553 RID: 1363 RVA: 0x0005C760 File Offset: 0x0005A960
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from UserGroup_detail ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000554 RID: 1364 RVA: 0x0005C7BC File Offset: 0x0005A9BC
		public UserGroup_detail GetModel(Guid Id)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			UserGroup_detail userGroup_detail = new UserGroup_detail();
			DataSet dataSet = DbHelperSQL.RunProcedure("UP_UserGroup_detail_GetModel", array, "ds", DbHelperSQL.CommonConnection);
			UserGroup_detail result;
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

		// Token: 0x06000555 RID: 1365 RVA: 0x0005C85C File Offset: 0x0005AA5C
		public UserGroup_detail DataRowToModel(DataRow row)
		{
			UserGroup_detail userGroup_detail = new UserGroup_detail();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					userGroup_detail.Id = new Guid(row["Id"].ToString());
				}
				if (row["ColumnID"] != null && row["ColumnID"].ToString() != "")
				{
					userGroup_detail.ColumnID = new int?(int.Parse(row["ColumnID"].ToString()));
				}
				if (row["ColumnPath"] != null)
				{
					userGroup_detail.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["GroupId"] != null && row["GroupId"].ToString() != "")
				{
					userGroup_detail.GroupId = new Guid(row["GroupId"].ToString());
				}
				if (row["UserId"] != null && row["UserId"].ToString() != "")
				{
					userGroup_detail.UserId = new Guid(row["UserId"].ToString());
				}
				if (row["UserCName"] != null)
				{
					userGroup_detail.UserCName = row["UserCName"].ToString();
				}
			}
			return userGroup_detail;
		}

		// Token: 0x06000556 RID: 1366 RVA: 0x0005CA20 File Offset: 0x0005AC20
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,ColumnID,ColumnPath,GroupId,UserId,UserCName ");
			stringBuilder.Append(" FROM UserGroup_detail ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), DbHelperSQL.CommonConnection);
		}

		// Token: 0x06000557 RID: 1367 RVA: 0x0005CA8C File Offset: 0x0005AC8C
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,ColumnID,ColumnPath,GroupId,UserId,UserCName ");
			stringBuilder.Append(" FROM UserGroup_detail ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), DbHelperSQL.CommonConnection);
		}

		// Token: 0x06000558 RID: 1368 RVA: 0x0005CB3C File Offset: 0x0005AD3C
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM UserGroup_detail ");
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

		// Token: 0x06000559 RID: 1369 RVA: 0x0005CBB4 File Offset: 0x0005ADB4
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
			stringBuilder.Append(")AS Row, T.*  from UserGroup_detail T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), DbHelperSQL.CommonConnection);
		}

		// Token: 0x0600055A RID: 1370 RVA: 0x0005CC7C File Offset: 0x0005AE7C
		public bool DeleteByGroupId(Guid groupId)
		{
			string sqlstring = "delete from UserGroup_detail where GroupId=@GroupId";
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@GroupId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = groupId;
			int num = DbHelperSQL.ExecuteSql(sqlstring, array, DbHelperSQL.CommonConnection);
			return num > 0;
		}

		// Token: 0x0600055B RID: 1371 RVA: 0x0005CCE4 File Offset: 0x0005AEE4
		public DataSet GetListByGroupId(Guid groupId)
		{
			string sqlstring = "select a.*,b.UserName,c.MobilePhone from UserGroup_detail a left join aspnet_users b on a.UserId=b.UserId left join aspnet_Membership c on a.UserId=c.UserId where GroupId=@GroupId";
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@GroupId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = groupId;
			return DbHelperSQL.Query(sqlstring, array, DbHelperSQL.CommonConnection);
		}

		// Token: 0x0600055C RID: 1372 RVA: 0x0005CD34 File Offset: 0x0005AF34
		public DataSet GetNodeList(Guid groupId)
		{
			string sqlstring = "select a.UserId id,UserCName name,GroupId pId,columnId,columnPath,b.UserName from UserGroup_detail a left join aspnet_Users b on a.UserId=b.UserId where GroupId=@GroupId";
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@GroupId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = groupId;
			return DbHelperSQL.Query(sqlstring, array, DbHelperSQL.Connection);
		}
	}
}
