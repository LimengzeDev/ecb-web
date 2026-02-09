using System;
using System.Collections;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ECB.API.Common;
using ECB.API.Model;

namespace ECB.API.BLL
{
	// Token: 0x0200004E RID: 78
	public class JC_HoliDay
	{
		// Token: 0x0600052C RID: 1324 RVA: 0x0004C64C File Offset: 0x0004A84C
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

		// Token: 0x0600052D RID: 1325 RVA: 0x0004C6B4 File Offset: 0x0004A8B4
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

		// Token: 0x0600052E RID: 1326 RVA: 0x0004C7E0 File Offset: 0x0004A9E0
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

		// Token: 0x0600052F RID: 1327 RVA: 0x0004C924 File Offset: 0x0004AB24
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

		// Token: 0x06000530 RID: 1328 RVA: 0x0004C9A4 File Offset: 0x0004ABA4
		public bool DeleteList(string IDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from JC_HoliDay ");
			stringBuilder.Append(" where ID in (" + IDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000531 RID: 1329 RVA: 0x0004CA00 File Offset: 0x0004AC00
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

		// Token: 0x06000532 RID: 1330 RVA: 0x0004CAB8 File Offset: 0x0004ACB8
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

		// Token: 0x06000533 RID: 1331 RVA: 0x0004CC4C File Offset: 0x0004AE4C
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

		// Token: 0x06000534 RID: 1332 RVA: 0x0004CCB4 File Offset: 0x0004AEB4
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

		// Token: 0x06000535 RID: 1333 RVA: 0x0004CD60 File Offset: 0x0004AF60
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

		// Token: 0x06000536 RID: 1334 RVA: 0x0004CDD4 File Offset: 0x0004AFD4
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

		// Token: 0x06000537 RID: 1335 RVA: 0x0004CE98 File Offset: 0x0004B098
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

		// Token: 0x06000538 RID: 1336 RVA: 0x0004CF54 File Offset: 0x0004B154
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
