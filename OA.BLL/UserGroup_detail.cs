using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using OA.Model;
using YunEdu.DBUtility;

namespace OA.BLL
{
	// Token: 0x0200005B RID: 91
	public class UserGroup_detail
	{
		// Token: 0x060004DE RID: 1246 RVA: 0x0004F0DC File Offset: 0x0004D2DC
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

		// Token: 0x060004DF RID: 1247 RVA: 0x0004F12C File Offset: 0x0004D32C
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

		// Token: 0x060004E0 RID: 1248 RVA: 0x0004F228 File Offset: 0x0004D428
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

		// Token: 0x060004E1 RID: 1249 RVA: 0x0004F328 File Offset: 0x0004D528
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

		// Token: 0x060004E2 RID: 1250 RVA: 0x0004F37C File Offset: 0x0004D57C
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from UserGroup_detail ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x060004E3 RID: 1251 RVA: 0x0004F3C8 File Offset: 0x0004D5C8
		public UserGroup_detail GetModel(Guid Id)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			new UserGroup_detail();
			DataSet dataSet = DbHelperSQL.RunProcedure("UP_UserGroup_detail_GetModel", array, "ds", DbHelperSQL.CommonConnection);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			return null;
		}

		// Token: 0x060004E4 RID: 1252 RVA: 0x0004F454 File Offset: 0x0004D654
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

		// Token: 0x060004E5 RID: 1253 RVA: 0x0004F5CC File Offset: 0x0004D7CC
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

		// Token: 0x060004E6 RID: 1254 RVA: 0x0004F62C File Offset: 0x0004D82C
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

		// Token: 0x060004E7 RID: 1255 RVA: 0x0004F6C8 File Offset: 0x0004D8C8
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM UserGroup_detail ");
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

		// Token: 0x060004E8 RID: 1256 RVA: 0x0004F728 File Offset: 0x0004D928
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

		// Token: 0x060004E9 RID: 1257 RVA: 0x0004F7E0 File Offset: 0x0004D9E0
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

		// Token: 0x060004EA RID: 1258 RVA: 0x0004F834 File Offset: 0x0004DA34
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

		// Token: 0x060004EB RID: 1259 RVA: 0x0004F87C File Offset: 0x0004DA7C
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

		// Token: 0x060004EC RID: 1260 RVA: 0x0004F8C4 File Offset: 0x0004DAC4
		public UserGroup_detail GetModel(Guid groupId, Guid userId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select * FROM UserGroup_detail where GroupId=@GroupId and UserId=@UserId");
			stringBuilder.Append("  ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@GroupId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = groupId;
			array[1].Value = userId;
			new UserGroup_detail();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			return null;
		}

		// Token: 0x060004ED RID: 1261 RVA: 0x0004F984 File Offset: 0x0004DB84
		public bool Delete(Guid groupId, Guid userId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete FROM UserGroup_detail where GroupId=@GroupId and UserId=@UserId");
			stringBuilder.Append("  ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@GroupId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = groupId;
			array[1].Value = userId;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060004EE RID: 1262 RVA: 0x0004FA0C File Offset: 0x0004DC0C
		public bool DeleteFromSystem(Guid userId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete b from UserGroup a,UserGroup_detail b where a.Id=b.GroupId and a.IsDefault=1 and a.IsSystem=1 and b.UserId=@UserId");
			stringBuilder.Append("  ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = userId;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}
	}
}
