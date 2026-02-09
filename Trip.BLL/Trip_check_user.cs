using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using Trip.Model;
using YunEdu.DBUtility;

namespace Trip.BLL
{
	// Token: 0x02000004 RID: 4
	public class Trip_check_user
	{
		// Token: 0x0600001F RID: 31 RVA: 0x0000380C File Offset: 0x00001A0C
		public bool Exists(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from Trip_check_user");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000020 RID: 32 RVA: 0x00003874 File Offset: 0x00001A74
		public bool Add(Trip_check_user model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into Trip_check_user(");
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

		// Token: 0x06000021 RID: 33 RVA: 0x00003A08 File Offset: 0x00001C08
		public bool Update(Trip_check_user model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update Trip_check_user set ");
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

		// Token: 0x06000022 RID: 34 RVA: 0x00003BDC File Offset: 0x00001DDC
		public bool Delete(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from Trip_check_user ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000023 RID: 35 RVA: 0x00003C5C File Offset: 0x00001E5C
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from Trip_check_user ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000024 RID: 36 RVA: 0x00003CB8 File Offset: 0x00001EB8
		public Trip_check_user GetModel(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 * from Trip_check_user ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			Trip_check_user trip_check_user = new Trip_check_user();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			Trip_check_user result;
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

		// Token: 0x06000025 RID: 37 RVA: 0x00003D70 File Offset: 0x00001F70
		public Trip_check_user DataRowToModel(DataRow row)
		{
			Trip_check_user trip_check_user = new Trip_check_user();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					trip_check_user.Id = new Guid(row["Id"].ToString());
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					trip_check_user.ColumnId = new int?(int.Parse(row["ColumnId"].ToString()));
				}
				if (row["ColumnPath"] != null)
				{
					trip_check_user.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["CheckUserId"] != null && row["CheckUserId"].ToString() != "")
				{
					trip_check_user.CheckUserId = new Guid(row["CheckUserId"].ToString());
				}
				if (row["FlowGroupId"] != null && row["FlowGroupId"].ToString() != "")
				{
					trip_check_user.FlowGroupId = new Guid(row["FlowGroupId"].ToString());
				}
				if (row["FlowCode"] != null)
				{
					trip_check_user.FlowCode = row["FlowCode"].ToString();
				}
				if (row["LastEditor"] != null && row["LastEditor"].ToString() != "")
				{
					trip_check_user.LastEditor = new Guid(row["LastEditor"].ToString());
				}
				if (row["LastEditTime"] != null && row["LastEditTime"].ToString() != "")
				{
					trip_check_user.LastEditTime = new DateTime?(DateTime.Parse(row["LastEditTime"].ToString()));
				}
			}
			return trip_check_user;
		}

		// Token: 0x06000026 RID: 38 RVA: 0x00003FD8 File Offset: 0x000021D8
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select * ");
			stringBuilder.Append(" FROM Trip_check_user ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000027 RID: 39 RVA: 0x00004040 File Offset: 0x00002240
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" * ");
			stringBuilder.Append(" FROM Trip_check_user ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000028 RID: 40 RVA: 0x000040EC File Offset: 0x000022EC
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM Trip_check_user ");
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

		// Token: 0x06000029 RID: 41 RVA: 0x00004160 File Offset: 0x00002360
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
			stringBuilder.Append(")AS Row, T.*  from Trip_check_user T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600002A RID: 42 RVA: 0x00004224 File Offset: 0x00002424
		public bool Delete(Guid FlowGroupId, string FlowCode)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from Trip_check_user ");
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

		// Token: 0x0600002B RID: 43 RVA: 0x000042C0 File Offset: 0x000024C0
		public Trip_check_user GetModelBYFlowGroupId(Guid FlowGroupId, string FlowCode)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 * from Trip_check_user ");
			stringBuilder.Append(" where FlowGroupId=@FlowGroupId  AND FlowCode=@FlowCode");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@FlowGroupId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@FlowCode", SqlDbType.NVarChar, 3)
			};
			array[0].Value = FlowGroupId;
			array[1].Value = FlowCode;
			Trip_check_user trip_check_user = new Trip_check_user();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			Trip_check_user result;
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

		// Token: 0x0600002C RID: 44 RVA: 0x00004394 File Offset: 0x00002594
		public DataSet GetList(Guid FlowGroupId, string FlowCode)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select b.CName,c.UserName,a.* from Trip_check_user a LEFT JOIN dbo.aspnet_Membership b ON a.CheckUserId=b.UserId LEFT JOIN dbo.aspnet_Users c ON a.CheckUserId=c.UserId");
			stringBuilder.Append(" where a.FlowGroupId=@FlowGroupId  AND a.FlowCode=@FlowCode");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@FlowGroupId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@FlowCode", SqlDbType.NVarChar, 3)
			};
			array[0].Value = FlowGroupId;
			array[1].Value = FlowCode;
			Trip_check_user trip_check_user = new Trip_check_user();
			return DbHelperSQL.Query(stringBuilder.ToString(), array, null);
		}

		// Token: 0x0600002D RID: 45 RVA: 0x00004420 File Offset: 0x00002620
		public bool Exists(Guid FlowGroupId, string FlowCode, Guid CheckUserId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from Trip_check_user");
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
