using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using NXWRZ.Model;
using YunEdu.DBUtility;

namespace NXWRZ.BLL
{
	// Token: 0x02000003 RID: 3
	public class nxwrz_awards_records
	{
		// Token: 0x06000013 RID: 19 RVA: 0x00002D4C File Offset: 0x00000F4C
		public int GetMaxId()
		{
			return DbHelperSQL.GetMaxID("Id", "nxwrz_awards_records");
		}

		// Token: 0x06000014 RID: 20 RVA: 0x00002D70 File Offset: 0x00000F70
		public bool Exists(int Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from nxwrz_awards_records");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.Int, 4)
			};
			array[0].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000015 RID: 21 RVA: 0x00002DD4 File Offset: 0x00000FD4
		public bool Add(nxwrz_awards_records model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into nxwrz_awards_records(");
			stringBuilder.Append("Id,ColumnId,ColumnPath,GradeId,ClassId,PrizeId,ReportId,AwardTime,UserId)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@Id,@ColumnId,@ColumnPath,@GradeId,@ClassId,@PrizeId,@ReportId,@AwardTime,@UserId)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.Int, 4),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 50),
				new SqlParameter("@GradeId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@PrizeId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ReportId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@AwardTime", SqlDbType.DateTime),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.Id;
			array[1].Value = model.ColumnId;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.GradeId;
			array[4].Value = model.ClassId;
			array[5].Value = model.PrizeId;
			array[6].Value = model.ReportId;
			array[7].Value = model.AwardTime;
			array[8].Value = model.UserId;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000016 RID: 22 RVA: 0x00002F94 File Offset: 0x00001194
		public bool Update(nxwrz_awards_records model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update nxwrz_awards_records set ");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("GradeId=@GradeId,");
			stringBuilder.Append("ClassId=@ClassId,");
			stringBuilder.Append("PrizeId=@PrizeId,");
			stringBuilder.Append("ReportId=@ReportId,");
			stringBuilder.Append("AwardTime=@AwardTime,");
			stringBuilder.Append("UserId=@UserId");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 50),
				new SqlParameter("@GradeId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@PrizeId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ReportId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@AwardTime", SqlDbType.DateTime),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Id", SqlDbType.Int, 4)
			};
			array[0].Value = model.ColumnId;
			array[1].Value = model.ColumnPath;
			array[2].Value = model.GradeId;
			array[3].Value = model.ClassId;
			array[4].Value = model.PrizeId;
			array[5].Value = model.ReportId;
			array[6].Value = model.AwardTime;
			array[7].Value = model.UserId;
			array[8].Value = model.Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000017 RID: 23 RVA: 0x0000319C File Offset: 0x0000139C
		public bool Delete(int Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from nxwrz_awards_records ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.Int, 4)
			};
			array[0].Value = Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000018 RID: 24 RVA: 0x00003218 File Offset: 0x00001418
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from nxwrz_awards_records ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000019 RID: 25 RVA: 0x00003274 File Offset: 0x00001474
		public nxwrz_awards_records GetModel(int Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,ColumnId,ColumnPath,GradeId,ClassId,PrizeId,ReportId,AwardTime,UserId from nxwrz_awards_records ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.Int, 4)
			};
			array[0].Value = Id;
			nxwrz_awards_records nxwrz_awards_records = new nxwrz_awards_records();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			nxwrz_awards_records result;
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

		// Token: 0x0600001A RID: 26 RVA: 0x0000332C File Offset: 0x0000152C
		public nxwrz_awards_records DataRowToModel(DataRow row)
		{
			nxwrz_awards_records nxwrz_awards_records = new nxwrz_awards_records();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					nxwrz_awards_records.Id = int.Parse(row["Id"].ToString());
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					nxwrz_awards_records.ColumnId = new int?(int.Parse(row["ColumnId"].ToString()));
				}
				if (row["ColumnPath"] != null)
				{
					nxwrz_awards_records.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["GradeId"] != null && row["GradeId"].ToString() != "")
				{
					nxwrz_awards_records.GradeId = new Guid(row["GradeId"].ToString());
				}
				if (row["ClassId"] != null && row["ClassId"].ToString() != "")
				{
					nxwrz_awards_records.ClassId = new Guid(row["ClassId"].ToString());
				}
				if (row["PrizeId"] != null && row["PrizeId"].ToString() != "")
				{
					nxwrz_awards_records.PrizeId = new Guid(row["PrizeId"].ToString());
				}
				if (row["ReportId"] != null && row["ReportId"].ToString() != "")
				{
					nxwrz_awards_records.ReportId = new Guid(row["ReportId"].ToString());
				}
				if (row["AwardTime"] != null && row["AwardTime"].ToString() != "")
				{
					nxwrz_awards_records.AwardTime = new DateTime?(DateTime.Parse(row["AwardTime"].ToString()));
				}
				if (row["UserId"] != null && row["UserId"].ToString() != "")
				{
					nxwrz_awards_records.UserId = new Guid(row["UserId"].ToString());
				}
			}
			return nxwrz_awards_records;
		}

		// Token: 0x0600001B RID: 27 RVA: 0x00003608 File Offset: 0x00001808
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,ColumnId,ColumnPath,GradeId,ClassId,PrizeId,ReportId,AwardTime,UserId ");
			stringBuilder.Append(" FROM nxwrz_awards_records ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600001C RID: 28 RVA: 0x00003670 File Offset: 0x00001870
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,ColumnId,ColumnPath,GradeId,ClassId,PrizeId,ReportId,AwardTime,UserId ");
			stringBuilder.Append(" FROM nxwrz_awards_records ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600001D RID: 29 RVA: 0x0000371C File Offset: 0x0000191C
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM nxwrz_awards_records ");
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

		// Token: 0x0600001E RID: 30 RVA: 0x00003790 File Offset: 0x00001990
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
			stringBuilder.Append(")AS Row, T.*  from nxwrz_awards_records T ");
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
