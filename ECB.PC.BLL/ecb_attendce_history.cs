using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ECB.PC.Model;
using YunEdu.DBUtility;

namespace ECB.PC.BLL
{
	// Token: 0x02000008 RID: 8
	public class ecb_attendce_history
	{
		// Token: 0x0600004D RID: 77 RVA: 0x00007320 File Offset: 0x00005520
		public bool Exists(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from ecb_attendce_history");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x0600004E RID: 78 RVA: 0x00007384 File Offset: 0x00005584
		public bool Add(ecb_attendce_history model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into ecb_attendce_history(");
			stringBuilder.Append("Id,ColumnId,ColumnPath,GradeId,ClassId,Normal,Lack,Leave,Late,ALL,RecordDate)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@Id,@ColumnId,@ColumnPath,@GradeId,@ClassId,@Normal,@Lack,@Leave,@Late,@ALL,@RecordDate)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 255),
				new SqlParameter("@GradeId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Normal", SqlDbType.Int, 4),
				new SqlParameter("@Lack", SqlDbType.Int, 4),
				new SqlParameter("@Leave", SqlDbType.Int, 4),
				new SqlParameter("@Late", SqlDbType.Int, 4),
				new SqlParameter("@ALL", SqlDbType.Int, 4),
				new SqlParameter("@RecordDate", SqlDbType.Date, 3)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.ColumnId;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.GradeId;
			array[4].Value = model.ClassId;
			array[5].Value = model.Normal;
			array[6].Value = model.Lack;
			array[7].Value = model.Leave;
			array[8].Value = model.Late;
			array[9].Value = model.ALL;
			array[10].Value = model.RecordDate;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600004F RID: 79 RVA: 0x00007580 File Offset: 0x00005780
		public bool Update(ecb_attendce_history model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update ecb_attendce_history set ");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("GradeId=@GradeId,");
			stringBuilder.Append("ClassId=@ClassId,");
			stringBuilder.Append("Normal=@Normal,");
			stringBuilder.Append("Lack=@Lack,");
			stringBuilder.Append("Leave=@Leave,");
			stringBuilder.Append("Late=@Late,");
			stringBuilder.Append("ALL=@ALL,");
			stringBuilder.Append("RecordDate=@RecordDate");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 255),
				new SqlParameter("@GradeId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Normal", SqlDbType.Int, 4),
				new SqlParameter("@Lack", SqlDbType.Int, 4),
				new SqlParameter("@Leave", SqlDbType.Int, 4),
				new SqlParameter("@Late", SqlDbType.Int, 4),
				new SqlParameter("@ALL", SqlDbType.Int, 4),
				new SqlParameter("@RecordDate", SqlDbType.Date, 3),
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.ColumnId;
			array[1].Value = model.ColumnPath;
			array[2].Value = model.GradeId;
			array[3].Value = model.ClassId;
			array[4].Value = model.Normal;
			array[5].Value = model.Lack;
			array[6].Value = model.Leave;
			array[7].Value = model.Late;
			array[8].Value = model.ALL;
			array[9].Value = model.RecordDate;
			array[10].Value = model.Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000050 RID: 80 RVA: 0x000077DC File Offset: 0x000059DC
		public bool Delete(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_attendce_history ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000051 RID: 81 RVA: 0x00007854 File Offset: 0x00005A54
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_attendce_history ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000052 RID: 82 RVA: 0x000078AC File Offset: 0x00005AAC
		public ecb_attendce_history GetModel(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,ColumnId,ColumnPath,GradeId,ClassId,Normal,Lack,Leave,Late,ALL,RecordDate from ecb_attendce_history ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			ecb_attendce_history ecb_attendce_history = new ecb_attendce_history();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			bool flag = dataSet.Tables[0].Rows.Count > 0;
			ecb_attendce_history result;
			if (flag)
			{
				result = this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06000053 RID: 83 RVA: 0x0000795C File Offset: 0x00005B5C
		public ecb_attendce_history DataRowToModel(DataRow row)
		{
			ecb_attendce_history ecb_attendce_history = new ecb_attendce_history();
			bool flag = row != null;
			if (flag)
			{
				bool flag2 = row["Id"] != null && row["Id"].ToString() != "";
				if (flag2)
				{
					ecb_attendce_history.Id = new Guid(row["Id"].ToString());
				}
				bool flag3 = row["ColumnId"] != null && row["ColumnId"].ToString() != "";
				if (flag3)
				{
					ecb_attendce_history.ColumnId = new int?(int.Parse(row["ColumnId"].ToString()));
				}
				bool flag4 = row["ColumnPath"] != null;
				if (flag4)
				{
					ecb_attendce_history.ColumnPath = row["ColumnPath"].ToString();
				}
				bool flag5 = row["GradeId"] != null && row["GradeId"].ToString() != "";
				if (flag5)
				{
					ecb_attendce_history.GradeId = new Guid(row["GradeId"].ToString());
				}
				bool flag6 = row["ClassId"] != null && row["ClassId"].ToString() != "";
				if (flag6)
				{
					ecb_attendce_history.ClassId = new Guid(row["ClassId"].ToString());
				}
				bool flag7 = row["Normal"] != null && row["Normal"].ToString() != "";
				if (flag7)
				{
					ecb_attendce_history.Normal = new int?(int.Parse(row["Normal"].ToString()));
				}
				bool flag8 = row["Lack"] != null && row["Lack"].ToString() != "";
				if (flag8)
				{
					ecb_attendce_history.Lack = new int?(int.Parse(row["Lack"].ToString()));
				}
				bool flag9 = row["Leave"] != null && row["Leave"].ToString() != "";
				if (flag9)
				{
					ecb_attendce_history.Leave = new int?(int.Parse(row["Leave"].ToString()));
				}
				bool flag10 = row["Late"] != null && row["Late"].ToString() != "";
				if (flag10)
				{
					ecb_attendce_history.Late = new int?(int.Parse(row["Late"].ToString()));
				}
				bool flag11 = row["ALL"] != null && row["ALL"].ToString() != "";
				if (flag11)
				{
					ecb_attendce_history.ALL = new int?(int.Parse(row["ALL"].ToString()));
				}
				bool flag12 = row["RecordDate"] != null && row["RecordDate"].ToString() != "";
				if (flag12)
				{
					ecb_attendce_history.RecordDate = new DateTime?(DateTime.Parse(row["RecordDate"].ToString()));
				}
			}
			return ecb_attendce_history;
		}

		// Token: 0x06000054 RID: 84 RVA: 0x00007CDC File Offset: 0x00005EDC
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,ColumnId,ColumnPath,GradeId,ClassId,Normal,Lack,Leave,Late,ALL,RecordDate ");
			stringBuilder.Append(" FROM ecb_attendce_history ");
			bool flag = strWhere.Trim() != "";
			if (flag)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000055 RID: 85 RVA: 0x00007D40 File Offset: 0x00005F40
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			bool flag = Top > 0;
			if (flag)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,ColumnId,ColumnPath,GradeId,ClassId,Normal,Lack,Leave,Late,ALL,RecordDate ");
			stringBuilder.Append(" FROM ecb_attendce_history ");
			bool flag2 = strWhere.Trim() != "";
			if (flag2)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000056 RID: 86 RVA: 0x00007DE4 File Offset: 0x00005FE4
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM ecb_attendce_history ");
			bool flag = strWhere.Trim() != "";
			if (flag)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), null);
			bool flag2 = single == null;
			int result;
			if (flag2)
			{
				result = 0;
			}
			else
			{
				result = Convert.ToInt32(single);
			}
			return result;
		}

		// Token: 0x06000057 RID: 87 RVA: 0x00007E54 File Offset: 0x00006054
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SELECT * FROM ( ");
			stringBuilder.Append(" SELECT ROW_NUMBER() OVER (");
			bool flag = !string.IsNullOrEmpty(orderby.Trim());
			if (flag)
			{
				stringBuilder.Append("order by T." + orderby);
			}
			else
			{
				stringBuilder.Append("order by T.Id desc");
			}
			stringBuilder.Append(")AS Row, T.*  from ecb_attendce_history T ");
			bool flag2 = !string.IsNullOrEmpty(strWhere.Trim());
			if (flag2)
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}
	}
}
