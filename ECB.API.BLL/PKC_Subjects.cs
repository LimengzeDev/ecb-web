using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ECB.API.Common;
using ECB.API.Model;

namespace ECB.API.BLL
{
	// Token: 0x0200006E RID: 110
	public class PKC_Subjects
	{
		// Token: 0x0600075A RID: 1882 RVA: 0x00070BC4 File Offset: 0x0006EDC4
		public bool Exists(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from PKC_Subjects");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x0600075B RID: 1883 RVA: 0x00070C2C File Offset: 0x0006EE2C
		public bool Add(PKC_Subjects model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into PKC_Subjects(");
			stringBuilder.Append("ID,SubjectName,TestId,SubjectCode,StartTime,EndTime,PropertyCode,CreateTime,OrderNum,SchoolYear)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@ID,@SubjectName,@TestId,@SubjectCode,@StartTime,@EndTime,@PropertyCode,@CreateTime,@OrderNum,@SchoolYear)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SubjectName", SqlDbType.NVarChar, 50),
				new SqlParameter("@TestId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SubjectCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@StartTime", SqlDbType.DateTime),
				new SqlParameter("@EndTime", SqlDbType.DateTime),
				new SqlParameter("@PropertyCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@OrderNum", SqlDbType.Int, 4),
				new SqlParameter("@SchoolYear", SqlDbType.NVarChar, 10)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.SubjectName;
			array[2].Value = model.TestId;
			array[3].Value = model.SubjectCode;
			array[4].Value = model.StartTime;
			array[5].Value = model.EndTime;
			array[6].Value = model.PropertyCode;
			array[7].Value = model.CreateTime;
			array[8].Value = model.OrderNum;
			array[9].Value = model.SchoolYear;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600075C RID: 1884 RVA: 0x00070E00 File Offset: 0x0006F000
		public bool Update(PKC_Subjects model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update PKC_Subjects set ");
			stringBuilder.Append("SubjectName=@SubjectName,");
			stringBuilder.Append("TestId=@TestId,");
			stringBuilder.Append("SubjectCode=@SubjectCode,");
			stringBuilder.Append("StartTime=@StartTime,");
			stringBuilder.Append("EndTime=@EndTime,");
			stringBuilder.Append("PropertyCode=@PropertyCode,");
			stringBuilder.Append("CreateTime=@CreateTime,");
			stringBuilder.Append("OrderNum=@OrderNum,");
			stringBuilder.Append("SchoolYear=@SchoolYear");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@SubjectName", SqlDbType.NVarChar, 50),
				new SqlParameter("@TestId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SubjectCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@StartTime", SqlDbType.DateTime),
				new SqlParameter("@EndTime", SqlDbType.DateTime),
				new SqlParameter("@PropertyCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@OrderNum", SqlDbType.Int, 4),
				new SqlParameter("@SchoolYear", SqlDbType.NVarChar, 10),
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.SubjectName;
			array[1].Value = model.TestId;
			array[2].Value = model.SubjectCode;
			array[3].Value = model.StartTime;
			array[4].Value = model.EndTime;
			array[5].Value = model.PropertyCode;
			array[6].Value = model.CreateTime;
			array[7].Value = model.OrderNum;
			array[8].Value = model.SchoolYear;
			array[9].Value = model.ID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600075D RID: 1885 RVA: 0x0007102C File Offset: 0x0006F22C
		public bool Delete(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from PKC_Subjects ");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600075E RID: 1886 RVA: 0x000710AC File Offset: 0x0006F2AC
		public bool DeleteList(string IDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from PKC_Subjects ");
			stringBuilder.Append(" where ID in (" + IDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x0600075F RID: 1887 RVA: 0x00071108 File Offset: 0x0006F308
		public PKC_Subjects GetModel(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 ID,SubjectName,TestId,SubjectCode,StartTime,EndTime,PropertyCode,CreateTime,OrderNum,SchoolYear from PKC_Subjects ");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			PKC_Subjects pkc_Subjects = new PKC_Subjects();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			PKC_Subjects result;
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

		// Token: 0x06000760 RID: 1888 RVA: 0x000711C0 File Offset: 0x0006F3C0
		public PKC_Subjects DataRowToModel(DataRow row)
		{
			PKC_Subjects pkc_Subjects = new PKC_Subjects();
			if (row != null)
			{
				if (row["ID"] != null && row["ID"].ToString() != "")
				{
					pkc_Subjects.ID = new Guid(row["ID"].ToString());
				}
				if (row["SubjectName"] != null)
				{
					pkc_Subjects.SubjectName = row["SubjectName"].ToString();
				}
				if (row["TestId"] != null && row["TestId"].ToString() != "")
				{
					pkc_Subjects.TestId = new Guid(row["TestId"].ToString());
				}
				if (row["SubjectCode"] != null)
				{
					pkc_Subjects.SubjectCode = row["SubjectCode"].ToString();
				}
				if (row["StartTime"] != null && row["StartTime"].ToString() != "")
				{
					pkc_Subjects.StartTime = new DateTime?(DateTime.Parse(row["StartTime"].ToString()));
				}
				if (row["EndTime"] != null && row["EndTime"].ToString() != "")
				{
					pkc_Subjects.EndTime = new DateTime?(DateTime.Parse(row["EndTime"].ToString()));
				}
				if (row["PropertyCode"] != null)
				{
					pkc_Subjects.PropertyCode = row["PropertyCode"].ToString();
				}
				if (row["CreateTime"] != null && row["CreateTime"].ToString() != "")
				{
					pkc_Subjects.CreateTime = new DateTime?(DateTime.Parse(row["CreateTime"].ToString()));
				}
				if (row["OrderNum"] != null && row["OrderNum"].ToString() != "")
				{
					pkc_Subjects.OrderNum = new int?(int.Parse(row["OrderNum"].ToString()));
				}
				if (row["SchoolYear"] != null)
				{
					pkc_Subjects.SchoolYear = row["SchoolYear"].ToString();
				}
			}
			return pkc_Subjects;
		}

		// Token: 0x06000761 RID: 1889 RVA: 0x00071488 File Offset: 0x0006F688
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ID,SubjectName,TestId,SubjectCode,StartTime,EndTime,PropertyCode,CreateTime,OrderNum,SchoolYear ");
			stringBuilder.Append(" FROM PKC_Subjects ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000762 RID: 1890 RVA: 0x000714F0 File Offset: 0x0006F6F0
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" ID,SubjectName,TestId,SubjectCode,StartTime,EndTime,PropertyCode,CreateTime,OrderNum,SchoolYear ");
			stringBuilder.Append(" FROM PKC_Subjects ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000763 RID: 1891 RVA: 0x0007159C File Offset: 0x0006F79C
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM PKC_Subjects ");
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

		// Token: 0x06000764 RID: 1892 RVA: 0x00071610 File Offset: 0x0006F810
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
			stringBuilder.Append(")AS Row, T.*  from PKC_Subjects T ");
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
