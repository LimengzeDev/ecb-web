using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YunEdu.DBUtility;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.SQLServerDAL
{
	// Token: 0x0200003C RID: 60
	public class JC_TestSubject : IJC_TestSubject
	{
		// Token: 0x06000343 RID: 835 RVA: 0x000390B0 File Offset: 0x000372B0
		public bool Exists(Guid TestID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@TestID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = TestID;
			int num2;
			int num = DbHelperSQL.RunProcedure("UP_JC_TestSubject_Exists", array, out num2, null);
			return num == 1;
		}

		// Token: 0x06000344 RID: 836 RVA: 0x00039114 File Offset: 0x00037314
		public bool Add(JC_TestSubject model)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@TestID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnID", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
				new SqlParameter("@ClassID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SubjectCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@MaxScore", SqlDbType.Int, 4),
				new SqlParameter("@ExcellentRate", SqlDbType.Decimal, 5),
				new SqlParameter("@QualifiedRate", SqlDbType.Decimal, 5),
				new SqlParameter("@SchoolYear", SqlDbType.NVarChar, 10)
			};
			array[0].Value = model.TestID;
			array[1].Value = model.ColumnID;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.ClassID;
			array[4].Value = model.SubjectCode;
			array[5].Value = model.MaxScore;
			array[6].Value = model.ExcellentRate;
			array[7].Value = model.QualifiedRate;
			array[8].Value = model.SchoolYear;
			int num;
			DbHelperSQL.RunProcedure("UP_JC_TestSubject_ADD", array, out num, null);
			return num > 0;
		}

		// Token: 0x06000345 RID: 837 RVA: 0x0003928C File Offset: 0x0003748C
		public bool Update(JC_TestSubject model)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@TestID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnID", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
				new SqlParameter("@ClassID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SubjectCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@MaxScore", SqlDbType.Int, 4),
				new SqlParameter("@ExcellentRate", SqlDbType.Decimal, 5),
				new SqlParameter("@QualifiedRate", SqlDbType.Decimal, 5),
				new SqlParameter("@SchoolYear", SqlDbType.NVarChar, 10)
			};
			array[0].Value = model.TestID;
			array[1].Value = model.ColumnID;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.ClassID;
			array[4].Value = model.SubjectCode;
			array[5].Value = model.MaxScore;
			array[6].Value = model.ExcellentRate;
			array[7].Value = model.QualifiedRate;
			array[8].Value = model.SchoolYear;
			DbHelperSQL.RunProcedure("UP_JC_TestSubject_Update", array, out num, null);
			return num > 0;
		}

		// Token: 0x06000346 RID: 838 RVA: 0x00039408 File Offset: 0x00037608
		public bool Delete(Guid TestID)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@TestID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = TestID;
			DbHelperSQL.RunProcedure("UP_JC_TestSubject_Delete", array, out num, null);
			return num > 0;
		}

		// Token: 0x06000347 RID: 839 RVA: 0x00039468 File Offset: 0x00037668
		public bool Delete(Guid TestID, Guid ClassID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from JC_TestSubject ");
			stringBuilder.Append(string.Concat(new object[]
			{
				" where TestID='",
				TestID,
				"' and ClassID='",
				ClassID,
				"'"
			}));
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000348 RID: 840 RVA: 0x000394EC File Offset: 0x000376EC
		public bool DeleteList(string TestIDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from JC_TestSubject ");
			stringBuilder.Append(" where TestID in (" + TestIDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000349 RID: 841 RVA: 0x00039548 File Offset: 0x00037748
		public JC_TestSubject GetModel(Guid TestID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@TestID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = TestID;
			JC_TestSubject jc_TestSubject = new JC_TestSubject();
			DataSet dataSet = DbHelperSQL.RunProcedure("UP_JC_TestSubject_GetModel", array, "ds", null);
			JC_TestSubject result;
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

		// Token: 0x0600034A RID: 842 RVA: 0x000395E4 File Offset: 0x000377E4
		public JC_TestSubject DataRowToModel(DataRow row)
		{
			JC_TestSubject jc_TestSubject = new JC_TestSubject();
			if (row != null)
			{
				if (row["TestID"] != null && row["TestID"].ToString() != "")
				{
					jc_TestSubject.TestID = new Guid(row["TestID"].ToString());
				}
				if (row["ColumnID"] != null && row["ColumnID"].ToString() != "")
				{
					jc_TestSubject.ColumnID = new int?(int.Parse(row["ColumnID"].ToString()));
				}
				if (row["ColumnPath"] != null)
				{
					jc_TestSubject.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["ClassID"] != null && row["ClassID"].ToString() != "")
				{
					jc_TestSubject.ClassID = new Guid(row["ClassID"].ToString());
				}
				if (row["SubjectCode"] != null)
				{
					jc_TestSubject.SubjectCode = row["SubjectCode"].ToString();
				}
				if (row["MaxScore"] != null && row["MaxScore"].ToString() != "")
				{
					jc_TestSubject.MaxScore = new int?(int.Parse(row["MaxScore"].ToString()));
				}
				if (row["ExcellentRate"] != null && row["ExcellentRate"].ToString() != "")
				{
					jc_TestSubject.ExcellentRate = new decimal?(decimal.Parse(row["ExcellentRate"].ToString()));
				}
				if (row["QualifiedRate"] != null && row["QualifiedRate"].ToString() != "")
				{
					jc_TestSubject.QualifiedRate = new decimal?(decimal.Parse(row["QualifiedRate"].ToString()));
				}
				if (row["SchoolYear"] != null)
				{
					jc_TestSubject.SchoolYear = row["SchoolYear"].ToString();
				}
			}
			return jc_TestSubject;
		}

		// Token: 0x0600034B RID: 843 RVA: 0x00039880 File Offset: 0x00037A80
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select * ");
			stringBuilder.Append(" FROM JC_TestSubject ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600034C RID: 844 RVA: 0x000398E8 File Offset: 0x00037AE8
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" * ");
			stringBuilder.Append(" FROM JC_TestSubject ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600034D RID: 845 RVA: 0x00039994 File Offset: 0x00037B94
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM JC_TestSubject ");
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

		// Token: 0x0600034E RID: 846 RVA: 0x00039A08 File Offset: 0x00037C08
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
				stringBuilder.Append("order by T.TestID desc");
			}
			stringBuilder.Append(")AS Row, T.*  from JC_TestSubject T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600034F RID: 847 RVA: 0x00039ACC File Offset: 0x00037CCC
		public DataTable GetTestSubject(Guid TestId)
		{
			string sqlstring = string.Format("\r\n            SELECT DISTINCT a.*,b.PropertyCode,e.DictText SubjectName\r\n            FROM   (\r\n                       SELECT DISTINCT ColumnID,SubjectCode,testid\r\n                       FROM   JC_TestSubject\r\n                       WHERE  TestID = '{0}'\r\n                   )a\r\n                   LEFT JOIN JC_GradeSubjectConfig b\r\n                        ON  a.ColumnID = b.ColumnId\r\n                        AND a.SubjectCode = b.SubjectCode \r\n                        LEFT JOIN JC_Tests c ON c.ID=a.testid \r\n                        LEFT JOIN JC_GradeInfos d ON c.GradeID=d.ID \r\n                        LEFT JOIN Site_Dictionary e ON a.SubjectCode=e.DictValue AND e.DictTypeId=28 where d.GradeCode=b.GradeCode\r\n             ORDER BY b.PropertyCode,a.SubjectCode", TestId);
			return DbHelperSQL.Query(sqlstring, null).Tables[0];
		}
	}
}
