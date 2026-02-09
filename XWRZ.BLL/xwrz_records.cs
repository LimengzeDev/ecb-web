using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using XWRZ.Model;
using YunEdu.DBUtility;

namespace XWRZ.BLL
{
	// Token: 0x02000009 RID: 9
	public class xwrz_records
	{
		// Token: 0x06000049 RID: 73 RVA: 0x00004CE8 File Offset: 0x00002EE8
		public int GetMaxId()
		{
			return DbHelperSQL.GetMaxID("Id", "xwrz_records");
		}

		// Token: 0x0600004A RID: 74 RVA: 0x00004CFC File Offset: 0x00002EFC
		public bool Exists(int Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from xwrz_records");
			stringBuilder.Append(" where Id=@Id");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.Int, 4)
			};
			array[0].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x0600004B RID: 75 RVA: 0x00004D5C File Offset: 0x00002F5C
		public int Add(xwrz_records model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into xwrz_records(");
			stringBuilder.Append("ColumnId,ColumnPath,GradeId,ClassId,ItemId,Week,Score,Description,Title,UserId,CreateTime)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@ColumnId,@ColumnPath,@GradeId,@ClassId,@ItemId,@Week,@Score,@Description,@Title,@UserId,@CreateTime)");
			stringBuilder.Append(";select @@IDENTITY");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 50),
				new SqlParameter("@GradeId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ItemId", SqlDbType.Int, 4),
				new SqlParameter("@Week", SqlDbType.Int, 4),
				new SqlParameter("@Score", SqlDbType.Int, 4),
				new SqlParameter("@Description", SqlDbType.NVarChar, 250),
				new SqlParameter("@Title", SqlDbType.NVarChar, 20),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateTime", SqlDbType.DateTime)
			};
			array[0].Value = model.ColumnId;
			array[1].Value = model.ColumnPath;
			array[2].Value = model.GradeId;
			array[3].Value = model.ClassId;
			array[4].Value = model.ItemId;
			array[5].Value = model.Week;
			array[6].Value = model.Score;
			array[7].Value = model.Description;
			array[8].Value = model.Title;
			array[9].Value = model.UserId;
			array[10].Value = model.CreateTime;
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), array, null);
			if (single == null)
			{
				return 0;
			}
			return Convert.ToInt32(single);
		}

		// Token: 0x0600004C RID: 76 RVA: 0x00004F48 File Offset: 0x00003148
		public bool Update(xwrz_records model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update xwrz_records set ");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("GradeId=@GradeId,");
			stringBuilder.Append("ClassId=@ClassId,");
			stringBuilder.Append("ItemId=@ItemId,");
			stringBuilder.Append("Week=@Week,");
			stringBuilder.Append("Score=@Score,");
			stringBuilder.Append("Description=@Description,");
			stringBuilder.Append("Title=@Title,");
			stringBuilder.Append("UserId=@UserId,");
			stringBuilder.Append("CreateTime=@CreateTime");
			stringBuilder.Append(" where Id=@Id");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 50),
				new SqlParameter("@GradeId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ItemId", SqlDbType.Int, 4),
				new SqlParameter("@Week", SqlDbType.Int, 4),
				new SqlParameter("@Score", SqlDbType.Int, 4),
				new SqlParameter("@Description", SqlDbType.NVarChar, 250),
				new SqlParameter("@Title", SqlDbType.NVarChar, 20),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@Id", SqlDbType.Int, 4)
			};
			array[0].Value = model.ColumnId;
			array[1].Value = model.ColumnPath;
			array[2].Value = model.GradeId;
			array[3].Value = model.ClassId;
			array[4].Value = model.ItemId;
			array[5].Value = model.Week;
			array[6].Value = model.Score;
			array[7].Value = model.Description;
			array[8].Value = model.Title;
			array[9].Value = model.UserId;
			array[10].Value = model.CreateTime;
			array[11].Value = model.Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600004D RID: 77 RVA: 0x000051B4 File Offset: 0x000033B4
		public bool Delete(int Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from xwrz_records ");
			stringBuilder.Append(" where Id=@Id");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.Int, 4)
			};
			array[0].Value = Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600004E RID: 78 RVA: 0x0000521C File Offset: 0x0000341C
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from xwrz_records ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x0600004F RID: 79 RVA: 0x00005268 File Offset: 0x00003468
		public xwrz_records GetModel(int Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,ColumnId,ColumnPath,GradeId,ClassId,ItemId,Week,Score,Description,Title,UserId,CreateTime from xwrz_records ");
			stringBuilder.Append(" where Id=@Id");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.Int, 4)
			};
			array[0].Value = Id;
			new xwrz_records();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			return null;
		}

		// Token: 0x06000050 RID: 80 RVA: 0x00005308 File Offset: 0x00003508
		public xwrz_records DataRowToModel(DataRow row)
		{
			xwrz_records xwrz_records = new xwrz_records();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					xwrz_records.Id = int.Parse(row["Id"].ToString());
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					xwrz_records.ColumnId = int.Parse(row["ColumnId"].ToString());
				}
				if (row["ColumnPath"] != null)
				{
					xwrz_records.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["GradeId"] != null && row["GradeId"].ToString() != "")
				{
					xwrz_records.GradeId = new Guid(row["GradeId"].ToString());
				}
				if (row["ClassId"] != null && row["ClassId"].ToString() != "")
				{
					xwrz_records.ClassId = new Guid(row["ClassId"].ToString());
				}
				if (row["ItemId"] != null && row["ItemId"].ToString() != "")
				{
					xwrz_records.ItemId = int.Parse(row["ItemId"].ToString());
				}
				if (row["Week"] != null && row["Week"].ToString() != "")
				{
					xwrz_records.Week = int.Parse(row["Week"].ToString());
				}
				if (row["Score"] != null && row["Score"].ToString() != "")
				{
					xwrz_records.Score = int.Parse(row["Score"].ToString());
				}
				if (row["Description"] != null)
				{
					xwrz_records.Description = row["Description"].ToString();
				}
				if (row["Title"] != null)
				{
					xwrz_records.Title = row["Title"].ToString();
				}
				if (row["UserId"] != null && row["UserId"].ToString() != "")
				{
					xwrz_records.UserId = new Guid(row["UserId"].ToString());
				}
				if (row["CreateTime"] != null && row["CreateTime"].ToString() != "")
				{
					xwrz_records.CreateTime = new DateTime?(DateTime.Parse(row["CreateTime"].ToString()));
				}
			}
			return xwrz_records;
		}

		// Token: 0x06000051 RID: 81 RVA: 0x000055F4 File Offset: 0x000037F4
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,ColumnId,ColumnPath,GradeId,ClassId,ItemId,Week,Score,Description,Title,UserId,CreateTime ");
			stringBuilder.Append(" FROM xwrz_records ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000052 RID: 82 RVA: 0x00005650 File Offset: 0x00003850
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,ColumnId,ColumnPath,GradeId,ClassId,ItemId,Week,Score,Description,Title,UserId,CreateTime ");
			stringBuilder.Append(" FROM xwrz_records ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000053 RID: 83 RVA: 0x000056E8 File Offset: 0x000038E8
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM xwrz_records ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), null);
			if (single == null)
			{
				return 0;
			}
			return Convert.ToInt32(single);
		}

		// Token: 0x06000054 RID: 84 RVA: 0x00005744 File Offset: 0x00003944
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
			stringBuilder.Append(")AS Row, T.*  from xwrz_records T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000055 RID: 85 RVA: 0x000057F8 File Offset: 0x000039F8
		public DataSet GetRecords(Guid classId, DateTime date)
		{
			DateTime dateTime = DateTime.Parse(Common.GetWeekFirstDayMon(date).AddDays(-1.0).ToString("yyyy-MM-dd 23:59:59"));
			DateTime dateTime2 = DateTime.Parse(Common.GetWeekLastDaySun(date).AddDays(1.0).ToString("yyyy-MM-dd 00:00:00"));
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,ColumnId,ColumnPath,GradeId,ClassId,ItemId,Week,Score,Description,Title,UserId,CreateTime from xwrz_records ");
			stringBuilder.Append(" where ClassId=@ClassId and CreateTime between @begin and @end");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@begin", SqlDbType.DateTime),
				new SqlParameter("@end", SqlDbType.DateTime)
			};
			array[0].Value = classId;
			array[1].Value = dateTime;
			array[2].Value = dateTime2;
			return DbHelperSQL.Query(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000056 RID: 86 RVA: 0x000058F0 File Offset: 0x00003AF0
		public DataSet GetRecords(Guid classId, DateTime date, int itemId)
		{
			DateTime dateTime = DateTime.Parse(Common.GetWeekFirstDayMon(date).AddDays(-1.0).ToString("yyyy-MM-dd 23:59:59"));
			DateTime dateTime2 = DateTime.Parse(Common.GetWeekLastDaySun(date).AddDays(1.0).ToString("yyyy-MM-dd 00:00:00"));
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,ColumnId,ColumnPath,GradeId,ClassId,ItemId,Week,Score,Description,Title,UserId,CreateTime from xwrz_records ");
			stringBuilder.Append(" where ClassId=@ClassId and CreateTime between @begin and @end and ItemId=@ItemId");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@begin", SqlDbType.DateTime),
				new SqlParameter("@end", SqlDbType.DateTime),
				new SqlParameter("@ItemId", SqlDbType.Int, 4)
			};
			array[0].Value = classId;
			array[1].Value = dateTime;
			array[2].Value = dateTime2;
			array[3].Value = itemId;
			return DbHelperSQL.Query(stringBuilder.ToString(), array, null);
		}
	}
}
