using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YunEdu.DBUtility;
using ZBPK.Model;

namespace ZBPK.BLL
{
	// Token: 0x02000003 RID: 3
	public class fb_students
	{
		// Token: 0x06000012 RID: 18 RVA: 0x00002FBC File Offset: 0x000011BC
		public bool Exists(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from fb_students");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000013 RID: 19 RVA: 0x00003024 File Offset: 0x00001224
		public bool Add(fb_students model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into fb_students(");
			stringBuilder.Append("Id,ColumnId,ColumnPath,TermId,GradeId,ClassId,StudentName,IdCardNo,Sex)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@Id,@ColumnId,@ColumnPath,@TermId,@GradeId,@ClassId,@StudentName,@IdCardNo,@Sex)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 50),
				new SqlParameter("@TermId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@GradeId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@StudentName", SqlDbType.NVarChar, 50),
				new SqlParameter("@IdCardNo", SqlDbType.NVarChar, 18),
				new SqlParameter("@Sex", SqlDbType.NVarChar, 1)
			};
			array[0].Value = model.Id;
			array[1].Value = model.ColumnId;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.TermId;
			array[4].Value = model.GradeId;
			array[5].Value = model.ClassId;
			array[6].Value = model.StudentName;
			array[7].Value = model.IdCardNo;
			array[8].Value = model.Sex;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000014 RID: 20 RVA: 0x000031DC File Offset: 0x000013DC
		public bool Update(fb_students model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update fb_students set ");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("TermId=@TermId,");
			stringBuilder.Append("GradeId=@GradeId,");
			stringBuilder.Append("ClassId=@ClassId,");
			stringBuilder.Append("StudentName=@StudentName,");
			stringBuilder.Append("IdCardNo=@IdCardNo,");
			stringBuilder.Append("Sex=@Sex");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 50),
				new SqlParameter("@TermId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@GradeId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@StudentName", SqlDbType.NVarChar, 50),
				new SqlParameter("@IdCardNo", SqlDbType.NVarChar, 18),
				new SqlParameter("@Sex", SqlDbType.NVarChar, 1),
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.ColumnId;
			array[1].Value = model.ColumnPath;
			array[2].Value = model.TermId;
			array[3].Value = model.GradeId;
			array[4].Value = model.ClassId;
			array[5].Value = model.StudentName;
			array[6].Value = model.IdCardNo;
			array[7].Value = model.Sex;
			array[8].Value = model.Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000015 RID: 21 RVA: 0x000033DC File Offset: 0x000015DC
		public bool Delete(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from fb_students ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000016 RID: 22 RVA: 0x0000345C File Offset: 0x0000165C
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from fb_students ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000017 RID: 23 RVA: 0x000034B8 File Offset: 0x000016B8
		public fb_students GetModel(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,ColumnId,ColumnPath,TermId,GradeId,ClassId,StudentName,IdCardNo,Sex from fb_students ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			fb_students fb_students = new fb_students();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			fb_students result;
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

		// Token: 0x06000018 RID: 24 RVA: 0x00003570 File Offset: 0x00001770
		public fb_students DataRowToModel(DataRow row)
		{
			fb_students fb_students = new fb_students();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					fb_students.Id = new Guid(row["Id"].ToString());
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					fb_students.ColumnId = int.Parse(row["ColumnId"].ToString());
				}
				if (row["ColumnPath"] != null)
				{
					fb_students.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["TermId"] != null && row["TermId"].ToString() != "")
				{
					fb_students.TermId = new Guid(row["TermId"].ToString());
				}
				if (row["GradeId"] != null && row["GradeId"].ToString() != "")
				{
					fb_students.GradeId = new Guid(row["GradeId"].ToString());
				}
				if (row["ClassId"] != null && row["ClassId"].ToString() != "")
				{
					fb_students.ClassId = new Guid(row["ClassId"].ToString());
				}
				if (row["StudentName"] != null)
				{
					fb_students.StudentName = row["StudentName"].ToString();
				}
				if (row["IdCardNo"] != null)
				{
					fb_students.IdCardNo = row["IdCardNo"].ToString();
				}
				if (row["Sex"] != null)
				{
					fb_students.Sex = row["Sex"].ToString();
				}
			}
			return fb_students;
		}

		// Token: 0x06000019 RID: 25 RVA: 0x000037D4 File Offset: 0x000019D4
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,ColumnId,ColumnPath,TermId,GradeId,ClassId,StudentName,IdCardNo,Sex ");
			stringBuilder.Append(" FROM fb_students ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600001A RID: 26 RVA: 0x0000383C File Offset: 0x00001A3C
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,ColumnId,ColumnPath,TermId,GradeId,ClassId,StudentName,IdCardNo,Sex ");
			stringBuilder.Append(" FROM fb_students ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600001B RID: 27 RVA: 0x000038E8 File Offset: 0x00001AE8
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM fb_students ");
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

		// Token: 0x0600001C RID: 28 RVA: 0x0000395C File Offset: 0x00001B5C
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
			stringBuilder.Append(")AS Row, T.*  from fb_students T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600001D RID: 29 RVA: 0x00003A20 File Offset: 0x00001C20
		public bool Exists(string IdCardNo)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from fb_students");
			stringBuilder.Append(" where IdCardNo=@IdCardNo ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@IdCardNo", SqlDbType.NVarChar, 18)
			};
			array[0].Value = IdCardNo;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x0600001E RID: 30 RVA: 0x00003A84 File Offset: 0x00001C84
		public bool ExistsByIdCardNo(string IdCardNo, Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from fb_students");
			stringBuilder.Append(" where IdCardNo=@IdCardNo and Id !=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@IdCardNo", SqlDbType.NVarChar, 18),
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = IdCardNo;
			array[1].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x0600001F RID: 31 RVA: 0x00003B08 File Offset: 0x00001D08
		public fb_students GetModel(string IdCardNo)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 * from fb_students ");
			stringBuilder.Append(" where IdCardNo=@IdCardNo ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@IdCardNo", SqlDbType.NVarChar, 18)
			};
			array[0].Value = IdCardNo;
			fb_students fb_students = new fb_students();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			fb_students result;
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

		// Token: 0x06000020 RID: 32 RVA: 0x00003BBC File Offset: 0x00001DBC
		public DataSet GetList_GradeCount(string FileName, string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select " + FileName);
			stringBuilder.Append(" FROM fb_students ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000021 RID: 33 RVA: 0x00003C2C File Offset: 0x00001E2C
		public DataSet GetList(string FileName, string TabName, string strWhere, string OrderId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select " + FileName);
			stringBuilder.Append(" FROM  " + TabName);
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			if (OrderId.Trim() != "")
			{
				stringBuilder.Append(" Order By " + OrderId);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000022 RID: 34 RVA: 0x00003CCC File Offset: 0x00001ECC
		public DataSet GetListByJF(string FileName, string TabName, string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select " + FileName);
			stringBuilder.Append(" FROM  " + TabName);
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000023 RID: 35 RVA: 0x00003D40 File Offset: 0x00001F40
		public bool Update(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("UPDATE dbo.fb_students SET ClassId='" + Guid.Empty + "' ");
			stringBuilder.Append(" where " + strWhere);
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000024 RID: 36 RVA: 0x00003DAC File Offset: 0x00001FAC
		public DataSet GetListByRecord(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(" select StudentID,StudentName,Sex,ClassId,dbo.getCode(StudentID) AS _Subjects,R.ColumnId,GradeId,IdCardNo INTO #Subject from xk_record R  LEFT JOIN dbo.fb_students S ON S.Id=R.StudentId GROUP BY StudentId,StudentName,Sex,ClassId,R.ColumnId,GradeId,IdCardNo");
			stringBuilder.Append(" SELECT  * from #Subject ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" ORDER BY [_Subjects] DROP TABLE #Subject");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000025 RID: 37 RVA: 0x00003E20 File Offset: 0x00002020
		public DataSet GetListByRecordPage(string strWhere, int startIndex, int endIndex)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(" select StudentID,StudentName,Sex,ClassId,dbo.getCode(StudentID) AS _Subjects,R.ColumnId,GradeId,IdCardNo INTO #Subject from xk_record R  LEFT JOIN dbo.fb_students S ON S.Id=R.StudentId GROUP BY StudentId,StudentName,Sex,ClassId,R.ColumnId,GradeId,IdCardNo");
			stringBuilder.Append(" SELECT * FROM ( ");
			stringBuilder.Append(" SELECT ROW_NUMBER() OVER (");
			stringBuilder.Append("order by T.[_Subjects]");
			stringBuilder.Append(")AS Row, T.*  from #Subject T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			stringBuilder.Append(" DROP TABLE #Subject");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000026 RID: 38 RVA: 0x00003ED4 File Offset: 0x000020D4
		public DataSet GetListwidthwhere(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(" select StudentID,StudentName,Sex,ClassId,dbo.getCode(StudentID) AS _Subjects,R.ColumnId,GradeId,IdCardNo INTO #Subject from xk_record R  LEFT JOIN dbo.fb_students S ON S.Id=R.StudentId GROUP BY StudentId,StudentName,Sex,ClassId,R.ColumnId,GradeId,IdCardNo");
			stringBuilder.Append(" SELECT  * from #Subject ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" DROP TABLE #Subject");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000027 RID: 39 RVA: 0x00003F48 File Offset: 0x00002148
		public DataSet GetListByClass(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(" select ClassId, ClassName,count(s.Id) as '总人数' ,sum(case when Sex='1' then 1 else 0 end) as '男', sum(case when Sex='2' then 1 else 0 end) as '女' from fb_students s LEFT JOIN dbo.fb_class c ON s.ClassId = c.Id ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append("   group by ClassId,  ClassName,OrderId");
			stringBuilder.Append("   ORDER BY OrderId");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000028 RID: 40 RVA: 0x00003FBC File Offset: 0x000021BC
		public DataSet GetListByNotClass(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("  select s.Id,StudentName,Sex,IdCardNo,ClassId,dbo.getCode(s.Id) AS _Subjects,R.ColumnId,GradeId INTO #Subject from  dbo.fb_students S LEFT JOIN xk_record R ON S.Id=R.StudentId GROUP BY s.Id,StudentName,Sex,IdCardNo,ClassId,R.ColumnId,GradeId");
			stringBuilder.Append(" SELECT  * from #Subject ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" DROP TABLE #Subject");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000029 RID: 41 RVA: 0x00004030 File Offset: 0x00002230
		public DataSet GetListByNotxk(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("   select * from  fb_students  ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where Id not in (select studentId from xk_record) and " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600002A RID: 42 RVA: 0x0000408C File Offset: 0x0000228C
		public bool Existsinrecord(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from xk_record where StudentId in(select Id from fb_students )");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}
	}
}
