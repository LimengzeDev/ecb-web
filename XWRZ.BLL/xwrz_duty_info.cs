using System;
using System.Collections;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using XWRZ.Model;
using YunEdu.DBUtility;

namespace XWRZ.BLL
{
	// Token: 0x02000005 RID: 5
	public class xwrz_duty_info
	{
		// Token: 0x06000014 RID: 20 RVA: 0x00002A80 File Offset: 0x00000C80
		public int GetMaxId()
		{
			return DbHelperSQL.GetMaxID("Id", "xwrz_duty_info");
		}

		// Token: 0x06000015 RID: 21 RVA: 0x00002A94 File Offset: 0x00000C94
		public bool Exists(int Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from xwrz_duty_info");
			stringBuilder.Append(" where Id=@Id");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.Int, 4)
			};
			array[0].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000016 RID: 22 RVA: 0x00002AF4 File Offset: 0x00000CF4
		public int Add(xwrz_duty_info model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into xwrz_duty_info(");
			stringBuilder.Append("ColumnId,ColumnPath,GradeId,StartTime,EndTime,WeekNum,TermId)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@ColumnId,@ColumnPath,@GradeId,@StartTime,@EndTime,@WeekNum,@TermId)");
			stringBuilder.Append(";select @@IDENTITY");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 50),
				new SqlParameter("@GradeId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@StartTime", SqlDbType.DateTime),
				new SqlParameter("@EndTime", SqlDbType.DateTime),
				new SqlParameter("@WeekNum", SqlDbType.Int, 4),
				new SqlParameter("@TermId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.ColumnId;
			array[1].Value = model.ColumnPath;
			array[2].Value = model.GradeId;
			array[3].Value = model.StartTime;
			array[4].Value = model.EndTime;
			array[5].Value = model.WeekNum;
			array[6].Value = model.TermId;
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), array, null);
			if (single == null)
			{
				return 0;
			}
			return Convert.ToInt32(single);
		}

		// Token: 0x06000017 RID: 23 RVA: 0x00002C54 File Offset: 0x00000E54
		public bool Update(xwrz_duty_info model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update xwrz_duty_info set ");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("GradeId=@GradeId,");
			stringBuilder.Append("StartTime=@StartTime,");
			stringBuilder.Append("EndTime=@EndTime,");
			stringBuilder.Append("WeekNum=@WeekNum,");
			stringBuilder.Append("TermId=@TermId");
			stringBuilder.Append(" where Id=@Id");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 50),
				new SqlParameter("@GradeId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@StartTime", SqlDbType.DateTime),
				new SqlParameter("@EndTime", SqlDbType.DateTime),
				new SqlParameter("@WeekNum", SqlDbType.Int, 4),
				new SqlParameter("@TermId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Id", SqlDbType.Int, 4)
			};
			array[0].Value = model.ColumnId;
			array[1].Value = model.ColumnPath;
			array[2].Value = model.GradeId;
			array[3].Value = model.StartTime;
			array[4].Value = model.EndTime;
			array[5].Value = model.WeekNum;
			array[6].Value = model.TermId;
			array[7].Value = model.Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000018 RID: 24 RVA: 0x00002E00 File Offset: 0x00001000
		public bool Delete(int Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from xwrz_duty_info ");
			stringBuilder.Append(" where Id=@Id");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.Int, 4)
			};
			array[0].Value = Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000019 RID: 25 RVA: 0x00002E68 File Offset: 0x00001068
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from xwrz_duty_info ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x0600001A RID: 26 RVA: 0x00002EB4 File Offset: 0x000010B4
		public xwrz_duty_info GetModel(int Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,ColumnId,ColumnPath,GradeId,StartTime,EndTime,WeekNum,TermId from xwrz_duty_info ");
			stringBuilder.Append(" where Id=@Id");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.Int, 4)
			};
			array[0].Value = Id;
			new xwrz_duty_info();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			return null;
		}

		// Token: 0x0600001B RID: 27 RVA: 0x00002F54 File Offset: 0x00001154
		public xwrz_duty_info DataRowToModel(DataRow row)
		{
			xwrz_duty_info xwrz_duty_info = new xwrz_duty_info();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					xwrz_duty_info.Id = int.Parse(row["Id"].ToString());
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					xwrz_duty_info.ColumnId = int.Parse(row["ColumnId"].ToString());
				}
				if (row["ColumnPath"] != null)
				{
					xwrz_duty_info.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["GradeId"] != null && row["GradeId"].ToString() != "")
				{
					xwrz_duty_info.GradeId = new Guid(row["GradeId"].ToString());
				}
				if (row["StartTime"] != null && row["StartTime"].ToString() != "")
				{
					xwrz_duty_info.StartTime = new DateTime?(DateTime.Parse(row["StartTime"].ToString()));
				}
				if (row["EndTime"] != null && row["EndTime"].ToString() != "")
				{
					xwrz_duty_info.EndTime = new DateTime?(DateTime.Parse(row["EndTime"].ToString()));
				}
				if (row["WeekNum"] != null && row["WeekNum"].ToString() != "")
				{
					xwrz_duty_info.WeekNum = new int?(int.Parse(row["WeekNum"].ToString()));
				}
				if (row["TermId"] != null && row["TermId"].ToString() != "")
				{
					xwrz_duty_info.TermId = new Guid(row["TermId"].ToString());
				}
			}
			return xwrz_duty_info;
		}

		// Token: 0x0600001C RID: 28 RVA: 0x0000317C File Offset: 0x0000137C
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,ColumnId,ColumnPath,GradeId,StartTime,EndTime,WeekNum,TermId ");
			stringBuilder.Append(" FROM xwrz_duty_info ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600001D RID: 29 RVA: 0x000031D8 File Offset: 0x000013D8
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,ColumnId,ColumnPath,GradeId,StartTime,EndTime,WeekNum,TermId ");
			stringBuilder.Append(" FROM xwrz_duty_info ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600001E RID: 30 RVA: 0x00003270 File Offset: 0x00001470
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM xwrz_duty_info ");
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

		// Token: 0x0600001F RID: 31 RVA: 0x000032CC File Offset: 0x000014CC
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
			stringBuilder.Append(")AS Row, T.*  from xwrz_duty_info T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000020 RID: 32 RVA: 0x00003380 File Offset: 0x00001580
		public bool DeleteAll(Guid TermId, Guid GradeId)
		{
			int num = DbHelperSQL.ExecuteSqlTran(new ArrayList
			{
				string.Format("delete from xwrz_duty_member where dutyId in (select id from xwrz_duty_info where TermId='{0}' AND GradeId='{1}')", TermId, GradeId),
				string.Format("delete from xwrz_duty_info where TermId='{0}' AND GradeId='{1}'", TermId, GradeId)
			}, null);
			return num > 0;
		}
	}
}
