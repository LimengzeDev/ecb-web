using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YunEdu.DBUtility;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.SQLServerDAL
{
	// Token: 0x02000051 RID: 81
	public class PKC_Subjects : IPKC_Subjects
	{
		// Token: 0x0600047B RID: 1147 RVA: 0x0004EB10 File Offset: 0x0004CD10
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

		// Token: 0x0600047C RID: 1148 RVA: 0x0004EB78 File Offset: 0x0004CD78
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

		// Token: 0x0600047D RID: 1149 RVA: 0x0004ED4C File Offset: 0x0004CF4C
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

		// Token: 0x0600047E RID: 1150 RVA: 0x0004EF78 File Offset: 0x0004D178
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

		// Token: 0x0600047F RID: 1151 RVA: 0x0004EFF8 File Offset: 0x0004D1F8
		public bool DeleteList(string IDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from PKC_Subjects ");
			stringBuilder.Append(" where ID in (" + IDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000480 RID: 1152 RVA: 0x0004F054 File Offset: 0x0004D254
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

		// Token: 0x06000481 RID: 1153 RVA: 0x0004F10C File Offset: 0x0004D30C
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

		// Token: 0x06000482 RID: 1154 RVA: 0x0004F3D4 File Offset: 0x0004D5D4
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

		// Token: 0x06000483 RID: 1155 RVA: 0x0004F43C File Offset: 0x0004D63C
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

		// Token: 0x06000484 RID: 1156 RVA: 0x0004F4E8 File Offset: 0x0004D6E8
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

		// Token: 0x06000485 RID: 1157 RVA: 0x0004F55C File Offset: 0x0004D75C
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
