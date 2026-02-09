using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YunEdu.DBUtility;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.SQLServerDAL
{
	// Token: 0x0200003E RID: 62
	public class JC_Tests : IJC_Tests
	{
		// Token: 0x06000361 RID: 865 RVA: 0x0003B370 File Offset: 0x00039570
		public bool Exists(Guid ID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			int num2;
			int num = DbHelperSQL.RunProcedure("UP_JC_Tests_Exists", array, out num2, null);
			return num == 1;
		}

		// Token: 0x06000362 RID: 866 RVA: 0x0003B3D4 File Offset: 0x000395D4
		public bool Add(JC_Tests model)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SchoolColumnId", SqlDbType.Int, 4),
				new SqlParameter("@SchoolColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@GradeID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ClassID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@TermID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@PropertyCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@TestName", SqlDbType.NVarChar, 100),
				new SqlParameter("@BeginDate", SqlDbType.DateTime),
				new SqlParameter("@EndDate", SqlDbType.DateTime),
				new SqlParameter("@Remark", SqlDbType.NVarChar, -1),
				new SqlParameter("@CreateDate", SqlDbType.DateTime),
				new SqlParameter("@TestSubjectCode", SqlDbType.NVarChar, 255),
				new SqlParameter("@IsJoinEnrollment", SqlDbType.Bit),
				new SqlParameter("@TypeCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@PkcTestId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SchoolYear", SqlDbType.NVarChar, 10)
			};
			array[0].Value = model.ID;
			array[1].Value = model.SchoolColumnId;
			array[2].Value = model.SchoolColumnPath;
			array[3].Value = model.GradeID;
			array[4].Value = model.ClassID;
			array[5].Value = model.TermID;
			array[6].Value = model.PropertyCode;
			array[7].Value = model.TestName;
			array[8].Value = model.BeginDate;
			array[9].Value = model.EndDate;
			array[10].Value = model.Remark;
			array[11].Value = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
			array[12].Value = model.TestSubjectCode;
			array[13].Value = model.IsJoinEnrollment;
			array[14].Value = model.TypeCode;
			array[15].Value = model.PkcTestId;
			array[16].Value = model.SchoolYear;
			int num;
			DbHelperSQL.RunProcedure("UP_JC_Tests_ADD", array, out num, null);
			return num > 0;
		}

		// Token: 0x06000363 RID: 867 RVA: 0x0003B674 File Offset: 0x00039874
		public bool Update(JC_Tests model)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SchoolColumnId", SqlDbType.Int, 4),
				new SqlParameter("@SchoolColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@GradeID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ClassID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@TermID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@PropertyCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@TestName", SqlDbType.NVarChar, 100),
				new SqlParameter("@BeginDate", SqlDbType.DateTime),
				new SqlParameter("@EndDate", SqlDbType.DateTime),
				new SqlParameter("@Remark", SqlDbType.NVarChar, -1),
				new SqlParameter("@TestSubjectCode", SqlDbType.NVarChar, 255),
				new SqlParameter("@IsJoinEnrollment", SqlDbType.Bit),
				new SqlParameter("@TypeCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@PkcTestId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SchoolYear", SqlDbType.NVarChar, 10)
			};
			array[0].Value = model.ID;
			array[1].Value = model.SchoolColumnId;
			array[2].Value = model.SchoolColumnPath;
			array[3].Value = model.GradeID;
			array[4].Value = model.ClassID;
			array[5].Value = model.TermID;
			array[6].Value = model.PropertyCode;
			array[7].Value = model.TestName;
			array[8].Value = model.BeginDate;
			array[9].Value = model.EndDate;
			array[10].Value = model.Remark;
			array[11].Value = model.TestSubjectCode;
			array[12].Value = model.IsJoinEnrollment;
			array[13].Value = model.TypeCode;
			array[14].Value = model.PkcTestId;
			array[15].Value = model.SchoolYear;
			DbHelperSQL.RunProcedure("UP_JC_Tests_Update", array, out num, null);
			return num > 0;
		}

		// Token: 0x06000364 RID: 868 RVA: 0x0003B8E8 File Offset: 0x00039AE8
		public bool Delete(Guid ID)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			DbHelperSQL.RunProcedure("UP_JC_Tests_Delete", array, out num, null);
			return num > 0;
		}

		// Token: 0x06000365 RID: 869 RVA: 0x0003B948 File Offset: 0x00039B48
		public bool DeleteList(string IDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from JC_Tests ");
			stringBuilder.Append(" where ID in (" + IDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000366 RID: 870 RVA: 0x0003B9A4 File Offset: 0x00039BA4
		public JC_Tests GetModel(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select * from jc_tests ");
			stringBuilder.AppendFormat("where id='{0}'", ID);
			JC_Tests jc_Tests = new JC_Tests();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), null);
			JC_Tests result;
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

		// Token: 0x06000367 RID: 871 RVA: 0x0003BA34 File Offset: 0x00039C34
		public JC_Tests GetModel(Guid ID, Guid ClassID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ClassID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			array[1].Value = ClassID;
			JC_Tests jc_Tests = new JC_Tests();
			DataSet dataSet = DbHelperSQL.RunProcedure("UP_JC_Tests_GetModel", array, "ds", null);
			JC_Tests result;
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

		// Token: 0x06000368 RID: 872 RVA: 0x0003BAF0 File Offset: 0x00039CF0
		public JC_Tests DataRowToModel(DataRow row)
		{
			JC_Tests jc_Tests = new JC_Tests();
			if (row != null)
			{
				if (row["ID"] != null && row["ID"].ToString() != "")
				{
					jc_Tests.ID = new Guid(row["ID"].ToString());
				}
				if (row["SchoolColumnId"] != null && row["SchoolColumnId"].ToString() != "")
				{
					jc_Tests.SchoolColumnId = new int?(int.Parse(row["SchoolColumnId"].ToString()));
				}
				if (row["SchoolColumnPath"] != null)
				{
					jc_Tests.SchoolColumnPath = row["SchoolColumnPath"].ToString();
				}
				if (row["GradeID"] != null && row["GradeID"].ToString() != "")
				{
					jc_Tests.GradeID = new Guid(row["GradeID"].ToString());
				}
				if (row["ClassID"] != null && row["ClassID"].ToString() != "")
				{
					jc_Tests.ClassID = new Guid(row["ClassID"].ToString());
				}
				if (row["TermID"] != null && row["TermID"].ToString() != "")
				{
					jc_Tests.TermID = new Guid(row["TermID"].ToString());
				}
				if (row["PropertyCode"] != null)
				{
					jc_Tests.PropertyCode = row["PropertyCode"].ToString();
				}
				if (row["TestName"] != null)
				{
					jc_Tests.TestName = row["TestName"].ToString();
				}
				if (row["BeginDate"] != null && row["BeginDate"].ToString() != "")
				{
					jc_Tests.BeginDate = new DateTime?(DateTime.Parse(row["BeginDate"].ToString()));
				}
				if (row["EndDate"] != null && row["EndDate"].ToString() != "")
				{
					jc_Tests.EndDate = new DateTime?(DateTime.Parse(row["EndDate"].ToString()));
				}
				if (row["Remark"] != null)
				{
					jc_Tests.Remark = row["Remark"].ToString();
				}
				if (row["CreateDate"] != null && row["CreateDate"].ToString() != "")
				{
					jc_Tests.CreateDate = new DateTime?(DateTime.Parse(row["CreateDate"].ToString()));
				}
				if (row["TestSubjectCode"] != null)
				{
					jc_Tests.TestSubjectCode = row["TestSubjectCode"].ToString();
				}
				if (row["IsJoinEnrollment"] != null && row["IsJoinEnrollment"].ToString() != "")
				{
					if (row["IsJoinEnrollment"].ToString() == "1" || row["IsJoinEnrollment"].ToString().ToLower() == "true")
					{
						jc_Tests.IsJoinEnrollment = true;
					}
					else
					{
						jc_Tests.IsJoinEnrollment = false;
					}
				}
				if (row["TypeCode"] != null)
				{
					jc_Tests.TypeCode = row["TypeCode"].ToString();
				}
				if (row["PkcTestId"] != null && row["PkcTestId"].ToString() != "")
				{
					jc_Tests.PkcTestId = new Guid(row["PkcTestId"].ToString());
				}
				if (row["SchoolYear"] != null)
				{
					jc_Tests.SchoolYear = row["SchoolYear"].ToString();
				}
			}
			return jc_Tests;
		}

		// Token: 0x06000369 RID: 873 RVA: 0x0003BFB8 File Offset: 0x0003A1B8
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select * ");
			stringBuilder.Append(" FROM JC_Tests ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600036A RID: 874 RVA: 0x0003C020 File Offset: 0x0003A220
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" * ");
			stringBuilder.Append(" FROM JC_Tests ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600036B RID: 875 RVA: 0x0003C0CC File Offset: 0x0003A2CC
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM JC_Tests ");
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

		// Token: 0x0600036C RID: 876 RVA: 0x0003C140 File Offset: 0x0003A340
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
			stringBuilder.Append(")AS Row, T.*  from JC_Tests T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600036D RID: 877 RVA: 0x0003C204 File Offset: 0x0003A404
		public bool DeleteByTestIdOrClassId(Guid testId, Guid classId)
		{
			string sqlstring = string.Format("delete JC_Tests where ID='{0}' and ClassID='{1}'", testId.ToString(), classId.ToString());
			int num = DbHelperSQL.ExecuteSql(sqlstring, null);
			return true;
		}

		// Token: 0x0600036E RID: 878 RVA: 0x0003C248 File Offset: 0x0003A448
		public DataSet GetDistinctTestInfos(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select distinct ID,TestName from JC_Tests ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600036F RID: 879 RVA: 0x0003C2A4 File Offset: 0x0003A4A4
		public DataSet GetExistTestScore(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("SELECT DISTINCT JC_Tests.* FROM JC_Tests");
			stringBuilder.AppendLine("INNER JOIN JC_TestScores ON JC_Tests.ID = JC_TestScores.TestID AND JC_Tests.ClassID=JC_TestScores.ClassID");
			if (!string.IsNullOrEmpty(strWhere))
			{
				stringBuilder.AppendFormat("where {0}", strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}
	}
}
