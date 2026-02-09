using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YunEdu.DBUtility;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.SQLServerDAL
{
	// Token: 0x02000054 RID: 84
	public class PKC_TestTeachers : IPKC_TestTeachers
	{
		// Token: 0x060004A2 RID: 1186 RVA: 0x00051BD0 File Offset: 0x0004FDD0
		public bool Exists(Guid TestTeacherId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from PKC_TestTeachers");
			stringBuilder.Append(" where TestTeacherId=@TestTeacherId ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@TestTeacherId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = TestTeacherId;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x060004A3 RID: 1187 RVA: 0x00051C38 File Offset: 0x0004FE38
		public bool Add(PKC_TestTeachers model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into PKC_TestTeachers(");
			stringBuilder.Append("TestTeacherId,TestId,UserId,JianKaoCount,BaoMingId,IsEnabled,Position,CreateTime,ColumnId,ColumnPath,SchoolYear)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@TestTeacherId,@TestId,@UserId,@JianKaoCount,@BaoMingId,@IsEnabled,@Position,@CreateTime,@ColumnId,@ColumnPath,@SchoolYear)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@TestTeacherId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@TestId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@JianKaoCount", SqlDbType.Int, 4),
				new SqlParameter("@BaoMingId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@IsEnabled", SqlDbType.Bit, 1),
				new SqlParameter("@Position", SqlDbType.Int, 4),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.VarChar, 50),
				new SqlParameter("@SchoolYear", SqlDbType.NVarChar, 10)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.TestId;
			array[2].Value = model.UserId;
			array[3].Value = model.JianKaoCount;
			array[4].Value = model.BaoMingId;
			array[5].Value = model.IsEnabled;
			array[6].Value = model.Position;
			array[7].Value = model.CreateTime;
			array[8].Value = model.ColumnId;
			array[9].Value = model.ColumnPath;
			array[10].Value = model.SchoolYear;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060004A4 RID: 1188 RVA: 0x00051E40 File Offset: 0x00050040
		public bool Update(PKC_TestTeachers model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update PKC_TestTeachers set ");
			stringBuilder.Append("TestId=@TestId,");
			stringBuilder.Append("UserId=@UserId,");
			stringBuilder.Append("JianKaoCount=@JianKaoCount,");
			stringBuilder.Append("BaoMingId=@BaoMingId,");
			stringBuilder.Append("IsEnabled=@IsEnabled,");
			stringBuilder.Append("Position=@Position,");
			stringBuilder.Append("CreateTime=@CreateTime,");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("SchoolYear=@SchoolYear");
			stringBuilder.Append(" where TestTeacherId=@TestTeacherId ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@TestId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@JianKaoCount", SqlDbType.Int, 4),
				new SqlParameter("@BaoMingId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@IsEnabled", SqlDbType.Bit, 1),
				new SqlParameter("@Position", SqlDbType.Int, 4),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.VarChar, 50),
				new SqlParameter("@SchoolYear", SqlDbType.NVarChar, 10),
				new SqlParameter("@TestTeacherId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.TestId;
			array[1].Value = model.UserId;
			array[2].Value = model.JianKaoCount;
			array[3].Value = model.BaoMingId;
			array[4].Value = model.IsEnabled;
			array[5].Value = model.Position;
			array[6].Value = model.CreateTime;
			array[7].Value = model.ColumnId;
			array[8].Value = model.ColumnPath;
			array[9].Value = model.SchoolYear;
			array[10].Value = model.TestTeacherId;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060004A5 RID: 1189 RVA: 0x000520A8 File Offset: 0x000502A8
		public bool Delete(Guid TestTeacherId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from PKC_TestTeachers ");
			stringBuilder.Append(" where TestTeacherId=@TestTeacherId ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@TestTeacherId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = TestTeacherId;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060004A6 RID: 1190 RVA: 0x00052128 File Offset: 0x00050328
		public bool DeleteList(string TestTeacherIdlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from PKC_TestTeachers ");
			stringBuilder.Append(" where TestTeacherId in (" + TestTeacherIdlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x060004A7 RID: 1191 RVA: 0x00052184 File Offset: 0x00050384
		public PKC_TestTeachers GetModel(Guid TestTeacherId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 TestTeacherId,TestId,UserId,JianKaoCount,BaoMingId,IsEnabled,Position,CreateTime,ColumnId,ColumnPath,SchoolYear from PKC_TestTeachers ");
			stringBuilder.Append(" where TestTeacherId=@TestTeacherId ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@TestTeacherId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = TestTeacherId;
			PKC_TestTeachers pkc_TestTeachers = new PKC_TestTeachers();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			PKC_TestTeachers result;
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

		// Token: 0x060004A8 RID: 1192 RVA: 0x0005223C File Offset: 0x0005043C
		public PKC_TestTeachers DataRowToModel(DataRow row)
		{
			PKC_TestTeachers pkc_TestTeachers = new PKC_TestTeachers();
			if (row != null)
			{
				if (row["TestTeacherId"] != null && row["TestTeacherId"].ToString() != "")
				{
					pkc_TestTeachers.TestTeacherId = new Guid(row["TestTeacherId"].ToString());
				}
				if (row["TestId"] != null && row["TestId"].ToString() != "")
				{
					pkc_TestTeachers.TestId = new Guid(row["TestId"].ToString());
				}
				if (row["UserId"] != null && row["UserId"].ToString() != "")
				{
					pkc_TestTeachers.UserId = new Guid(row["UserId"].ToString());
				}
				if (row["JianKaoCount"] != null && row["JianKaoCount"].ToString() != "")
				{
					pkc_TestTeachers.JianKaoCount = new int?(int.Parse(row["JianKaoCount"].ToString()));
				}
				if (row["BaoMingId"] != null && row["BaoMingId"].ToString() != "")
				{
					pkc_TestTeachers.BaoMingId = new Guid(row["BaoMingId"].ToString());
				}
				if (row["IsEnabled"] != null && row["IsEnabled"].ToString() != "")
				{
					if (row["IsEnabled"].ToString() == "1" || row["IsEnabled"].ToString().ToLower() == "true")
					{
						pkc_TestTeachers.IsEnabled = true;
					}
					else
					{
						pkc_TestTeachers.IsEnabled = false;
					}
				}
				if (row["Position"] != null && row["Position"].ToString() != "")
				{
					pkc_TestTeachers.Position = new int?(int.Parse(row["Position"].ToString()));
				}
				if (row["CreateTime"] != null && row["CreateTime"].ToString() != "")
				{
					pkc_TestTeachers.CreateTime = new DateTime?(DateTime.Parse(row["CreateTime"].ToString()));
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					pkc_TestTeachers.ColumnId = new int?(int.Parse(row["ColumnId"].ToString()));
				}
				if (row["ColumnPath"] != null)
				{
					pkc_TestTeachers.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["SchoolYear"] != null)
				{
					pkc_TestTeachers.SchoolYear = row["SchoolYear"].ToString();
				}
			}
			return pkc_TestTeachers;
		}

		// Token: 0x060004A9 RID: 1193 RVA: 0x000525DC File Offset: 0x000507DC
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select TestTeacherId,TestId,UserId,JianKaoCount,BaoMingId,IsEnabled,Position,CreateTime,ColumnId,ColumnPath,SchoolYear ");
			stringBuilder.Append(" FROM PKC_TestTeachers ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060004AA RID: 1194 RVA: 0x00052644 File Offset: 0x00050844
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" TestTeacherId,TestId,UserId,JianKaoCount,BaoMingId,IsEnabled,Position,CreateTime,ColumnId,ColumnPath,SchoolYear ");
			stringBuilder.Append(" FROM PKC_TestTeachers ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060004AB RID: 1195 RVA: 0x000526F0 File Offset: 0x000508F0
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM PKC_TestTeachers ");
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

		// Token: 0x060004AC RID: 1196 RVA: 0x00052764 File Offset: 0x00050964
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
				stringBuilder.Append("order by T.TestTeacherId desc");
			}
			stringBuilder.Append(")AS Row, T.*  from PKC_TestTeachers T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060004AD RID: 1197 RVA: 0x00052828 File Offset: 0x00050A28
		public bool DeleteAll(Guid TestId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from PKC_TestTeachers ");
			stringBuilder.Append(" where TestId=@TestId ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@TestId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = TestId;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}
	}
}
