using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using SH.Model;
using YunEdu.DBUtility;

namespace SH.BLL
{
	// Token: 0x02000005 RID: 5
	public class shrz_stu_out
	{
		// Token: 0x0600001F RID: 31 RVA: 0x00003AD0 File Offset: 0x00001CD0
		public bool Exists(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from shrz_stu_out");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000020 RID: 32 RVA: 0x00003B38 File Offset: 0x00001D38
		public bool Add(shrz_stu_out model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into shrz_stu_out(");
			stringBuilder.Append("ID,UserId,ClassId,RoomId,OutDate,Reason,CreateTime,CreateUserId)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@ID,@UserId,@ClassId,@RoomId,@OutDate,@Reason,@CreateTime,@CreateUserId)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@RoomId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@OutDate", SqlDbType.Date, 3),
				new SqlParameter("@Reason", SqlDbType.NVarChar, 255),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@CreateUserId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.UserId;
			array[2].Value = model.ClassId;
			array[3].Value = model.RoomId;
			array[4].Value = model.OutDate;
			array[5].Value = model.Reason;
			array[6].Value = model.CreateTime;
			array[7].Value = model.CreateUserId;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000021 RID: 33 RVA: 0x00003CD8 File Offset: 0x00001ED8
		public bool Update(shrz_stu_out model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update shrz_stu_out set ");
			stringBuilder.Append("UserId=@UserId,");
			stringBuilder.Append("ClassId=@ClassId,");
			stringBuilder.Append("RoomId=@RoomId,");
			stringBuilder.Append("OutDate=@OutDate,");
			stringBuilder.Append("Reason=@Reason,");
			stringBuilder.Append("CreateTime=@CreateTime,");
			stringBuilder.Append("CreateUserId=@CreateUserId");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@RoomId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@OutDate", SqlDbType.Date, 3),
				new SqlParameter("@Reason", SqlDbType.NVarChar, 255),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@CreateUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.UserId;
			array[1].Value = model.ClassId;
			array[2].Value = model.RoomId;
			array[3].Value = model.OutDate;
			array[4].Value = model.Reason;
			array[5].Value = model.CreateTime;
			array[6].Value = model.CreateUserId;
			array[7].Value = model.ID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000022 RID: 34 RVA: 0x00003EB4 File Offset: 0x000020B4
		public bool Delete(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from shrz_stu_out ");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000023 RID: 35 RVA: 0x00003F34 File Offset: 0x00002134
		public bool DeleteList(string IDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from shrz_stu_out ");
			stringBuilder.Append(" where ID in (" + IDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000024 RID: 36 RVA: 0x00003F90 File Offset: 0x00002190
		public shrz_stu_out GetModel(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 ID,UserId,ClassId,RoomId,OutDate,Reason,CreateTime,CreateUserId from shrz_stu_out ");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			shrz_stu_out shrz_stu_out = new shrz_stu_out();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			shrz_stu_out result;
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

		// Token: 0x06000025 RID: 37 RVA: 0x00004048 File Offset: 0x00002248
		public shrz_stu_out DataRowToModel(DataRow row)
		{
			shrz_stu_out shrz_stu_out = new shrz_stu_out();
			if (row != null)
			{
				if (row["ID"] != null && row["ID"].ToString() != "")
				{
					shrz_stu_out.ID = new Guid(row["ID"].ToString());
				}
				if (row["UserId"] != null && row["UserId"].ToString() != "")
				{
					shrz_stu_out.UserId = new Guid(row["UserId"].ToString());
				}
				if (row["ClassId"] != null && row["ClassId"].ToString() != "")
				{
					shrz_stu_out.ClassId = new Guid(row["ClassId"].ToString());
				}
				if (row["RoomId"] != null && row["RoomId"].ToString() != "")
				{
					shrz_stu_out.RoomId = new Guid(row["RoomId"].ToString());
				}
				if (row["OutDate"] != null && row["OutDate"].ToString() != "")
				{
					shrz_stu_out.OutDate = new DateTime?(DateTime.Parse(row["OutDate"].ToString()));
				}
				if (row["Reason"] != null)
				{
					shrz_stu_out.Reason = row["Reason"].ToString();
				}
				if (row["CreateTime"] != null && row["CreateTime"].ToString() != "")
				{
					shrz_stu_out.CreateTime = new DateTime?(DateTime.Parse(row["CreateTime"].ToString()));
				}
				if (row["CreateUserId"] != null && row["CreateUserId"].ToString() != "")
				{
					shrz_stu_out.CreateUserId = new Guid(row["CreateUserId"].ToString());
				}
			}
			return shrz_stu_out;
		}

		// Token: 0x06000026 RID: 38 RVA: 0x000042D4 File Offset: 0x000024D4
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ID,UserId,ClassId,RoomId,OutDate,Reason,CreateTime,CreateUserId ");
			stringBuilder.Append(" FROM shrz_stu_out ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000027 RID: 39 RVA: 0x0000433C File Offset: 0x0000253C
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" ID,UserId,ClassId,RoomId,OutDate,Reason,CreateTime,CreateUserId ");
			stringBuilder.Append(" FROM shrz_stu_out ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000028 RID: 40 RVA: 0x000043E8 File Offset: 0x000025E8
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM shrz_stu_out ");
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

		// Token: 0x06000029 RID: 41 RVA: 0x0000445C File Offset: 0x0000265C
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
				stringBuilder.Append("order by T.ID desc");
			}
			stringBuilder.Append(")AS Row, T.*  from shrz_stu_out T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}
	}
}
