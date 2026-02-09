using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using Leave.Model;
using YunEdu.DBUtility;

namespace Leave.BLL
{
	// Token: 0x02000004 RID: 4
	public class Leave_check_user
	{
		// Token: 0x06000020 RID: 32 RVA: 0x0000388C File Offset: 0x00001A8C
		public bool Exists(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from Leave_check_user");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000021 RID: 33 RVA: 0x000038F4 File Offset: 0x00001AF4
		public bool Add(Leave_check_user model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into Leave_check_user(");
			stringBuilder.Append("Id,ColumnId,ColumnPath,CheckUserId,FlowGroupId,FlowCode,LastEditor,LastEditTime)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@Id,@ColumnId,@ColumnPath,@CheckUserId,@FlowGroupId,@FlowCode,@LastEditor,@LastEditTime)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 50),
				new SqlParameter("@CheckUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@FlowGroupId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@FlowCode", SqlDbType.NVarChar, 3),
				new SqlParameter("@LastEditor", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@LastEditTime", SqlDbType.DateTime)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.ColumnId;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.CheckUserId;
			array[4].Value = model.FlowGroupId;
			array[5].Value = model.FlowCode;
			array[6].Value = model.LastEditor;
			array[7].Value = model.LastEditTime;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000022 RID: 34 RVA: 0x00003A88 File Offset: 0x00001C88
		public bool Update(Leave_check_user model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update Leave_check_user set ");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("CheckUserId=@CheckUserId,");
			stringBuilder.Append("FlowGroupId=@FlowGroupId,");
			stringBuilder.Append("FlowCode=@FlowCode,");
			stringBuilder.Append("LastEditor=@LastEditor,");
			stringBuilder.Append("LastEditTime=@LastEditTime");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 50),
				new SqlParameter("@CheckUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@FlowGroupId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@FlowCode", SqlDbType.NVarChar, 3),
				new SqlParameter("@LastEditor", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@LastEditTime", SqlDbType.DateTime),
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.ColumnId;
			array[1].Value = model.ColumnPath;
			array[2].Value = model.CheckUserId;
			array[3].Value = model.FlowGroupId;
			array[4].Value = model.FlowCode;
			array[5].Value = model.LastEditor;
			array[6].Value = model.LastEditTime;
			array[7].Value = model.Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000023 RID: 35 RVA: 0x00003C5C File Offset: 0x00001E5C
		public bool Delete(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from Leave_check_user ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000024 RID: 36 RVA: 0x00003CDC File Offset: 0x00001EDC
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from Leave_check_user ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000025 RID: 37 RVA: 0x00003D38 File Offset: 0x00001F38
		public Leave_check_user GetModel(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 * from Leave_check_user ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			Leave_check_user leave_check_user = new Leave_check_user();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			Leave_check_user result;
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

		// Token: 0x06000026 RID: 38 RVA: 0x00003DF0 File Offset: 0x00001FF0
		public Leave_check_user DataRowToModel(DataRow row)
		{
			Leave_check_user leave_check_user = new Leave_check_user();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					leave_check_user.Id = new Guid(row["Id"].ToString());
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					leave_check_user.ColumnId = new int?(int.Parse(row["ColumnId"].ToString()));
				}
				if (row["ColumnPath"] != null)
				{
					leave_check_user.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["CheckUserId"] != null && row["CheckUserId"].ToString() != "")
				{
					leave_check_user.CheckUserId = new Guid(row["CheckUserId"].ToString());
				}
				if (row["FlowGroupId"] != null && row["FlowGroupId"].ToString() != "")
				{
					leave_check_user.FlowGroupId = new Guid(row["FlowGroupId"].ToString());
				}
				if (row["FlowCode"] != null)
				{
					leave_check_user.FlowCode = row["FlowCode"].ToString();
				}
				if (row["LastEditor"] != null && row["LastEditor"].ToString() != "")
				{
					leave_check_user.LastEditor = new Guid(row["LastEditor"].ToString());
				}
				if (row["LastEditTime"] != null && row["LastEditTime"].ToString() != "")
				{
					leave_check_user.LastEditTime = new DateTime?(DateTime.Parse(row["LastEditTime"].ToString()));
				}
			}
			return leave_check_user;
		}

		// Token: 0x06000027 RID: 39 RVA: 0x00004058 File Offset: 0x00002258
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select * ");
			stringBuilder.Append(" FROM Leave_check_user ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000028 RID: 40 RVA: 0x000040C0 File Offset: 0x000022C0
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" * ");
			stringBuilder.Append(" FROM Leave_check_user ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000029 RID: 41 RVA: 0x0000416C File Offset: 0x0000236C
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM Leave_check_user ");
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

		// Token: 0x0600002A RID: 42 RVA: 0x000041E0 File Offset: 0x000023E0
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
			stringBuilder.Append(")AS Row, T.*  from Leave_check_user T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600002B RID: 43 RVA: 0x000042A4 File Offset: 0x000024A4
		public bool Delete(Guid FlowGroupId, string FlowCode)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from Leave_check_user ");
			stringBuilder.Append(" where FlowGroupId=@FlowGroupId AND FlowCode=@FlowCode");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@FlowGroupId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@FlowCode", SqlDbType.NVarChar, 3)
			};
			array[0].Value = FlowGroupId;
			array[1].Value = FlowCode;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600002C RID: 44 RVA: 0x00004340 File Offset: 0x00002540
		public Leave_check_user GetModelBYFlowGroupId(Guid FlowGroupId, string FlowCode)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 * from Leave_check_user ");
			stringBuilder.Append(" where FlowGroupId=@FlowGroupId  AND FlowCode=@FlowCode");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@FlowGroupId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@FlowCode", SqlDbType.NVarChar, 3)
			};
			array[0].Value = FlowGroupId;
			array[1].Value = FlowCode;
			Leave_check_user leave_check_user = new Leave_check_user();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			Leave_check_user result;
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

		// Token: 0x0600002D RID: 45 RVA: 0x00004414 File Offset: 0x00002614
		public DataSet GetList(Guid FlowGroupId, string FlowCode)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select b.CName,c.UserName,a.* from Leave_check_user a LEFT JOIN dbo.aspnet_Membership b ON a.CheckUserId=b.UserId LEFT JOIN dbo.aspnet_Users c ON a.CheckUserId=c.UserId");
			stringBuilder.Append(" where a.FlowGroupId=@FlowGroupId  AND a.FlowCode=@FlowCode");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@FlowGroupId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@FlowCode", SqlDbType.NVarChar, 3)
			};
			array[0].Value = FlowGroupId;
			array[1].Value = FlowCode;
			Leave_check_user leave_check_user = new Leave_check_user();
			return DbHelperSQL.Query(stringBuilder.ToString(), array, null);
		}

		// Token: 0x0600002E RID: 46 RVA: 0x000044A0 File Offset: 0x000026A0
		public bool Exists(Guid FlowGroupId, string FlowCode, Guid CheckUserId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from Leave_check_user");
			stringBuilder.Append(" where  FlowGroupId=@FlowGroupId AND FlowCode=@FlowCode AND CheckUserId=@CheckUserId ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@FlowGroupId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@FlowCode", SqlDbType.NVarChar, 6),
				new SqlParameter("@CheckUserId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = FlowGroupId;
			array[1].Value = FlowCode;
			array[2].Value = CheckUserId;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}
	}
}
