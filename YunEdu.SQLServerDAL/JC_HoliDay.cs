using System;
using System.Collections;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YunEdu.DBUtility;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.SQLServerDAL
{
	// Token: 0x02000019 RID: 25
	public class JC_HoliDay : IJC_HoliDay
	{
		// Token: 0x0600015A RID: 346 RVA: 0x000155EC File Offset: 0x000137EC
		public bool Exists(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from JC_HoliDay");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x0600015B RID: 347 RVA: 0x00015654 File Offset: 0x00013854
		public bool Add(JC_HoliDay model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into JC_HoliDay(");
			stringBuilder.Append("ID,ColumnId,ColumnPath,Holiday,GradeId)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@ID,@ColumnId,@ColumnPath,@Holiday,@GradeId)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@Holiday", SqlDbType.DateTime),
				new SqlParameter("@GradeId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.ID;
			array[1].Value = model.ColumnId;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.Holiday;
			array[4].Value = model.GradeId;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600015C RID: 348 RVA: 0x00015780 File Offset: 0x00013980
		public bool Update(JC_HoliDay model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update JC_HoliDay set ");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("Holiday=@Holiday,");
			stringBuilder.Append("GradeId=@GradeId");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@Holiday", SqlDbType.DateTime),
				new SqlParameter("@GradeId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.ColumnId;
			array[1].Value = model.ColumnPath;
			array[2].Value = model.Holiday;
			array[3].Value = model.GradeId;
			array[4].Value = model.ID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600015D RID: 349 RVA: 0x000158C4 File Offset: 0x00013AC4
		public bool Delete(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from JC_HoliDay ");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600015E RID: 350 RVA: 0x00015944 File Offset: 0x00013B44
		public bool DeleteList(string IDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from JC_HoliDay ");
			stringBuilder.Append(" where ID in (" + IDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x0600015F RID: 351 RVA: 0x000159A0 File Offset: 0x00013BA0
		public JC_HoliDay GetModel(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 ID,ColumnId,ColumnPath,Holiday,GradeId from JC_HoliDay ");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			JC_HoliDay jc_HoliDay = new JC_HoliDay();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			JC_HoliDay result;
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

		// Token: 0x06000160 RID: 352 RVA: 0x00015A58 File Offset: 0x00013C58
		public JC_HoliDay DataRowToModel(DataRow row)
		{
			JC_HoliDay jc_HoliDay = new JC_HoliDay();
			if (row != null)
			{
				if (row["ID"] != null && row["ID"].ToString() != "")
				{
					jc_HoliDay.ID = new Guid(row["ID"].ToString());
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					jc_HoliDay.ColumnId = int.Parse(row["ColumnId"].ToString());
				}
				if (row["ColumnPath"] != null)
				{
					jc_HoliDay.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["Holiday"] != null && row["Holiday"].ToString() != "")
				{
					jc_HoliDay.Holiday = DateTime.Parse(row["Holiday"].ToString());
				}
				if (row["GradeId"] != null && row["GradeId"].ToString() != "")
				{
					jc_HoliDay.GradeId = new Guid(row["GradeId"].ToString());
				}
			}
			return jc_HoliDay;
		}

		// Token: 0x06000161 RID: 353 RVA: 0x00015BEC File Offset: 0x00013DEC
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ID,ColumnId,ColumnPath,Holiday,GradeId ");
			stringBuilder.Append(" FROM JC_HoliDay ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000162 RID: 354 RVA: 0x00015C54 File Offset: 0x00013E54
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" ID,ColumnId,ColumnPath,Holiday,GradeId ");
			stringBuilder.Append(" FROM JC_HoliDay ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000163 RID: 355 RVA: 0x00015D00 File Offset: 0x00013F00
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM JC_HoliDay ");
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

		// Token: 0x06000164 RID: 356 RVA: 0x00015D74 File Offset: 0x00013F74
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
			stringBuilder.Append(")AS Row, T.*  from JC_HoliDay T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000165 RID: 357 RVA: 0x00015E38 File Offset: 0x00014038
		public DataSet GetDaysByMonth(Guid gradeId, int month)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  ID,ColumnId,ColumnPath,Holiday,GradeId from JC_HoliDay ");
			stringBuilder.Append(" where GradeId=@GradeId and ");
			stringBuilder.Append(" MONTH(holiday)=@Month and Year(holiday)=@Year");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@GradeId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Month", SqlDbType.Int),
				new SqlParameter("@Year", SqlDbType.Int)
			};
			array[0].Value = gradeId;
			array[1].Value = month;
			array[2].Value = DateTime.Now.Year;
			return DbHelperSQL.Query(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000166 RID: 358 RVA: 0x00015EF4 File Offset: 0x000140F4
		public int SetHoliday(int columnid, string columnpath, Guid gradeid, int month, string daylist)
		{
			ArrayList arrayList = new ArrayList();
			arrayList.Add(string.Format("delete from JC_HoliDay where columnid={0} and GradeId='{1}' and month(holiday)={2}", columnid, gradeid, month));
			if (daylist.Length > 0)
			{
				foreach (string s in daylist.Split(new char[]
				{
					','
				}, StringSplitOptions.RemoveEmptyEntries))
				{
					DateTime minValue = DateTime.MinValue;
					if (DateTime.TryParse(s, out minValue))
					{
						arrayList.Add(string.Format("insert into JC_HoliDay (ID,ColumnId,ColumnPath,Holiday,GradeId) values ('{0}',{1},'{2}','{3}','{4}')", new object[]
						{
							Guid.NewGuid(),
							columnid,
							columnpath,
							minValue.ToString("yyyy-MM-dd"),
							gradeid
						}));
					}
				}
			}
			return DbHelperSQL.ExecuteSqlTran(arrayList, null);
		}
	}
}
