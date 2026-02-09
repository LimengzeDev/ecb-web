using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using NXWRZ.Model;
using YunEdu.DBUtility;

namespace NXWRZ.BLL
{
	// Token: 0x02000002 RID: 2
	public class nxwrz_attendance_config
	{
		// Token: 0x06000002 RID: 2 RVA: 0x0000205C File Offset: 0x0000025C
		public bool Exists(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from nxwrz_attendance_config");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000003 RID: 3 RVA: 0x000020C4 File Offset: 0x000002C4
		public bool Add(nxwrz_attendance_config model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into nxwrz_attendance_config(");
			stringBuilder.Append("Id,DutyId,GradeId,ClassId,Counts,CreateTime,CreateUserId)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@Id,@DutyId,@GradeId,@ClassId,@Counts,@CreateTime,@CreateUserId)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@DutyId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@GradeId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Counts", SqlDbType.Int, 4),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@CreateUserId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.DutyId;
			array[2].Value = model.GradeId;
			array[3].Value = model.ClassId;
			array[4].Value = model.Counts;
			array[5].Value = model.CreateTime;
			array[6].Value = model.CreateUserId;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000004 RID: 4 RVA: 0x00002240 File Offset: 0x00000440
		public bool Update(nxwrz_attendance_config model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update nxwrz_attendance_config set ");
			stringBuilder.Append("DutyId=@DutyId,");
			stringBuilder.Append("GradeId=@GradeId,");
			stringBuilder.Append("ClassId=@ClassId,");
			stringBuilder.Append("Counts=@Counts,");
			stringBuilder.Append("CreateTime=@CreateTime,");
			stringBuilder.Append("CreateUserId=@CreateUserId");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@DutyId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@GradeId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Counts", SqlDbType.Int, 4),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@CreateUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.DutyId;
			array[1].Value = model.GradeId;
			array[2].Value = model.ClassId;
			array[3].Value = model.Counts;
			array[4].Value = model.CreateTime;
			array[5].Value = model.CreateUserId;
			array[6].Value = model.Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000005 RID: 5 RVA: 0x000023EC File Offset: 0x000005EC
		public bool Delete(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from nxwrz_attendance_config ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000006 RID: 6 RVA: 0x0000246C File Offset: 0x0000066C
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from nxwrz_attendance_config ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000007 RID: 7 RVA: 0x000024C8 File Offset: 0x000006C8
		public nxwrz_attendance_config GetModel(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,DutyId,GradeId,ClassId,Counts,CreateTime,CreateUserId from nxwrz_attendance_config ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			nxwrz_attendance_config nxwrz_attendance_config = new nxwrz_attendance_config();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			nxwrz_attendance_config result;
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

		// Token: 0x06000008 RID: 8 RVA: 0x00002580 File Offset: 0x00000780
		public nxwrz_attendance_config DataRowToModel(DataRow row)
		{
			nxwrz_attendance_config nxwrz_attendance_config = new nxwrz_attendance_config();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					nxwrz_attendance_config.Id = new Guid(row["Id"].ToString());
				}
				if (row["DutyId"] != null && row["DutyId"].ToString() != "")
				{
					nxwrz_attendance_config.DutyId = new Guid(row["DutyId"].ToString());
				}
				if (row["GradeId"] != null && row["GradeId"].ToString() != "")
				{
					nxwrz_attendance_config.GradeId = new Guid(row["GradeId"].ToString());
				}
				if (row["ClassId"] != null && row["ClassId"].ToString() != "")
				{
					nxwrz_attendance_config.ClassId = new Guid(row["ClassId"].ToString());
				}
				if (row["Counts"] != null && row["Counts"].ToString() != "")
				{
					nxwrz_attendance_config.Counts = new int?(int.Parse(row["Counts"].ToString()));
				}
				if (row["CreateTime"] != null && row["CreateTime"].ToString() != "")
				{
					nxwrz_attendance_config.CreateTime = new DateTime?(DateTime.Parse(row["CreateTime"].ToString()));
				}
				if (row["CreateUserId"] != null && row["CreateUserId"].ToString() != "")
				{
					nxwrz_attendance_config.CreateUserId = new Guid(row["CreateUserId"].ToString());
				}
			}
			return nxwrz_attendance_config;
		}

		// Token: 0x06000009 RID: 9 RVA: 0x000027E0 File Offset: 0x000009E0
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,DutyId,GradeId,ClassId,Counts,CreateTime,CreateUserId ");
			stringBuilder.Append(" FROM nxwrz_attendance_config ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600000A RID: 10 RVA: 0x00002848 File Offset: 0x00000A48
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,DutyId,GradeId,ClassId,Counts,CreateTime,CreateUserId ");
			stringBuilder.Append(" FROM nxwrz_attendance_config ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600000B RID: 11 RVA: 0x000028F4 File Offset: 0x00000AF4
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM nxwrz_attendance_config ");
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

		// Token: 0x0600000C RID: 12 RVA: 0x00002968 File Offset: 0x00000B68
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
			stringBuilder.Append(")AS Row, T.*  from nxwrz_attendance_config T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600000D RID: 13 RVA: 0x00002A2C File Offset: 0x00000C2C
		public bool Exists(Guid DutyId, Guid ClassId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from nxwrz_attendance_config");
			stringBuilder.Append(" where DutyId=@DutyId and ClassId=@ClassId");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@DutyId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = DutyId;
			array[1].Value = ClassId;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x0600000E RID: 14 RVA: 0x00002AB4 File Offset: 0x00000CB4
		public nxwrz_attendance_config GetModel(Guid DutyId, Guid ClassId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,DutyId,GradeId,ClassId,Counts,CreateTime,CreateUserId from nxwrz_attendance_config ");
			stringBuilder.Append(" where DutyId=@DutyId and ClassId=@ClassId");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@DutyId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = DutyId;
			array[1].Value = ClassId;
			nxwrz_attendance_config nxwrz_attendance_config = new nxwrz_attendance_config();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			nxwrz_attendance_config result;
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

		// Token: 0x0600000F RID: 15 RVA: 0x00002B90 File Offset: 0x00000D90
		public bool Delete(Guid DutyId, Guid ClassId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from nxwrz_attendance_config ");
			stringBuilder.Append(" where DutyId=@DutyId and ClassId=@ClassId");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@DutyId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = DutyId;
			array[1].Value = ClassId;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000010 RID: 16 RVA: 0x00002C30 File Offset: 0x00000E30
		public bool ExistsByGrade(Guid GradeId, Guid DutyId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from nxwrz_attendance_config");
			stringBuilder.Append(" where GradeId= @GradeId  AND DutyId= @DutyId ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@GradeId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@DutyId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = GradeId;
			array[1].Value = DutyId;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000011 RID: 17 RVA: 0x00002CB8 File Offset: 0x00000EB8
		public int GetCounts(Guid DutyId, Guid ClassId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Counts FROM nxwrz_attendance_config ");
			stringBuilder.Append(string.Concat(new object[]
			{
				"Where  DutyId='",
				DutyId,
				"' AND ClassId='",
				ClassId,
				"' "
			}));
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), null);
			int result;
			if (single == null)
			{
				result = -1;
			}
			else
			{
				result = Convert.ToInt32(single);
			}
			return result;
		}
	}
}
