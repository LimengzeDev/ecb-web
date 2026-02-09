using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YunEdu.DBUtility;
using ZBPK.Model;

namespace ZBPK.BLL
{
	// Token: 0x02000008 RID: 8
	public class pk_subject_config
	{
		// Token: 0x06000066 RID: 102 RVA: 0x000068C0 File Offset: 0x00004AC0
		public bool Exists(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from pk_subject_config");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000067 RID: 103 RVA: 0x00006928 File Offset: 0x00004B28
		public bool Add(pk_subject_config model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into pk_subject_config(");
			stringBuilder.Append("Id,ColumnId,ColumnPath,ConfigId,Num,Category,StartTime,EndTime)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@Id,@ColumnId,@ColumnPath,@ConfigId,@Num,@Category,@StartTime,@EndTime)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 50),
				new SqlParameter("@ConfigId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Num", SqlDbType.Int, 4),
				new SqlParameter("@Category", SqlDbType.NVarChar, 1),
				new SqlParameter("@StartTime", SqlDbType.Time, 3),
				new SqlParameter("@EndTime", SqlDbType.Time, 3)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.ColumnId;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.ConfigId;
			array[4].Value = model.Num;
			array[5].Value = model.Category;
			array[6].Value = model.StartTime;
			array[7].Value = model.EndTime;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000068 RID: 104 RVA: 0x00006ABC File Offset: 0x00004CBC
		public bool Update(pk_subject_config model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update pk_subject_config set ");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("ConfigId=@ConfigId,");
			stringBuilder.Append("Num=@Num,");
			stringBuilder.Append("Category=@Category,");
			stringBuilder.Append("StartTime=@StartTime,");
			stringBuilder.Append("EndTime=@EndTime");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 50),
				new SqlParameter("@ConfigId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Num", SqlDbType.Int, 4),
				new SqlParameter("@Category", SqlDbType.NVarChar, 1),
				new SqlParameter("@StartTime", SqlDbType.Time, 3),
				new SqlParameter("@EndTime", SqlDbType.Time, 3),
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.ColumnId;
			array[1].Value = model.ColumnPath;
			array[2].Value = model.ConfigId;
			array[3].Value = model.Num;
			array[4].Value = model.Category;
			array[5].Value = model.StartTime;
			array[6].Value = model.EndTime;
			array[7].Value = model.Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000069 RID: 105 RVA: 0x00006C8C File Offset: 0x00004E8C
		public bool Delete(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from pk_subject_config ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600006A RID: 106 RVA: 0x00006D0C File Offset: 0x00004F0C
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from pk_subject_config ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x0600006B RID: 107 RVA: 0x00006D68 File Offset: 0x00004F68
		public pk_subject_config GetModel(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,ColumnId,ColumnPath,ConfigId,Num,Category,StartTime,EndTime from pk_subject_config ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			pk_subject_config pk_subject_config = new pk_subject_config();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			pk_subject_config result;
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

		// Token: 0x0600006C RID: 108 RVA: 0x00006E20 File Offset: 0x00005020
		public pk_subject_config DataRowToModel(DataRow row)
		{
			pk_subject_config pk_subject_config = new pk_subject_config();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					pk_subject_config.Id = new Guid(row["Id"].ToString());
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					pk_subject_config.ColumnId = new int?(int.Parse(row["ColumnId"].ToString()));
				}
				if (row["ColumnPath"] != null)
				{
					pk_subject_config.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["ConfigId"] != null && row["ConfigId"].ToString() != "")
				{
					pk_subject_config.ConfigId = new Guid(row["ConfigId"].ToString());
				}
				if (row["Num"] != null && row["Num"].ToString() != "")
				{
					pk_subject_config.Num = new int?(int.Parse(row["Num"].ToString()));
				}
				if (row["Category"] != null)
				{
					pk_subject_config.Category = row["Category"].ToString();
				}
				if (row["StartTime"] != null && row["StartTime"].ToString() != "")
				{
					pk_subject_config.StartTime = new TimeSpan?(TimeSpan.Parse(row["StartTime"].ToString()));
				}
				if (row["EndTime"] != null && row["EndTime"].ToString() != "")
				{
					pk_subject_config.EndTime = new TimeSpan?(TimeSpan.Parse(row["EndTime"].ToString()));
				}
			}
			return pk_subject_config;
		}

		// Token: 0x0600006D RID: 109 RVA: 0x00007090 File Offset: 0x00005290
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,ColumnId,ColumnPath,ConfigId,Num,Category,StartTime,EndTime ");
			stringBuilder.Append(" FROM pk_subject_config ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600006E RID: 110 RVA: 0x000070F8 File Offset: 0x000052F8
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,ColumnId,ColumnPath,ConfigId,Num,Category,StartTime,EndTime ");
			stringBuilder.Append(" FROM pk_subject_config ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600006F RID: 111 RVA: 0x000071A4 File Offset: 0x000053A4
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM pk_subject_config ");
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

		// Token: 0x06000070 RID: 112 RVA: 0x00007218 File Offset: 0x00005418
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
			stringBuilder.Append(")AS Row, T.*  from pk_subject_config T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000071 RID: 113 RVA: 0x000072DC File Offset: 0x000054DC
		public DataSet GetXingkeSubject_config(Guid TermId, string GradeCode)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@TermId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@GradeCode", SqlDbType.NVarChar, 10)
			};
			array[0].Value = TermId;
			array[1].Value = GradeCode;
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SELECT pk_subject_config.*,Days FROM pk_subject_config ");
			stringBuilder.Append("INNER JOIN pk_xingke_config ON pk_xingke_config.Id=pk_subject_config.ConfigId ");
			stringBuilder.Append("WHERE TermId=@TermId AND GradeCode=@GradeCode ");
			stringBuilder.Append("ORDER BY Num");
			return DbHelperSQL.Query(stringBuilder.ToString(), array, null);
		}
	}
}
