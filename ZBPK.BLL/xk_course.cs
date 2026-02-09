using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YunEdu.DBUtility;
using ZBPK.Model;

namespace ZBPK.BLL
{
	// Token: 0x0200000C RID: 12
	public class xk_course
	{
		// Token: 0x0600009A RID: 154 RVA: 0x000091E0 File Offset: 0x000073E0
		public bool Exists(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from xk_course");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x0600009B RID: 155 RVA: 0x00009248 File Offset: 0x00007448
		public bool Add(xk_course model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into xk_course(");
			stringBuilder.Append("Id,ColumnId,ColumnPath,TermId,Name,Subjects,MaxNum,MinNum,GradeId)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@Id,@ColumnId,@ColumnPath,@TermId,@Name,@Subjects,@MaxNum,@MinNum,@GradeId)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NChar, 50),
				new SqlParameter("@TermId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Name", SqlDbType.NVarChar, 50),
				new SqlParameter("@Subjects", SqlDbType.NVarChar, 50),
				new SqlParameter("@MaxNum", SqlDbType.Int, 4),
				new SqlParameter("@MinNum", SqlDbType.Int, 4),
				new SqlParameter("@GradeId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.ColumnId;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.TermId;
			array[4].Value = model.Name;
			array[5].Value = model.Subjects;
			array[6].Value = model.MaxNum;
			array[7].Value = model.MinNum;
			array[8].Value = model.GradeId;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600009C RID: 156 RVA: 0x00009400 File Offset: 0x00007600
		public bool Update(xk_course model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update xk_course set ");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("TermId=@TermId,");
			stringBuilder.Append("Name=@Name,");
			stringBuilder.Append("Subjects=@Subjects,");
			stringBuilder.Append("MaxNum=@MaxNum,");
			stringBuilder.Append("MinNum=@MinNum,");
			stringBuilder.Append("GradeId=@GradeId");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NChar, 50),
				new SqlParameter("@TermId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Name", SqlDbType.NVarChar, 50),
				new SqlParameter("@Subjects", SqlDbType.NVarChar, 50),
				new SqlParameter("@MaxNum", SqlDbType.Int, 4),
				new SqlParameter("@MinNum", SqlDbType.Int, 4),
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@GradeId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.ColumnId;
			array[1].Value = model.ColumnPath;
			array[2].Value = model.TermId;
			array[3].Value = model.Name;
			array[4].Value = model.Subjects;
			array[5].Value = model.MaxNum;
			array[6].Value = model.MinNum;
			array[7].Value = model.Id;
			array[8].Value = model.GradeId;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600009D RID: 157 RVA: 0x00009600 File Offset: 0x00007800
		public bool Delete(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from xk_course ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600009E RID: 158 RVA: 0x00009680 File Offset: 0x00007880
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from xk_course ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x0600009F RID: 159 RVA: 0x000096DC File Offset: 0x000078DC
		public xk_course GetModel(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,ColumnId,ColumnPath,TermId,Name,Subjects,MaxNum,MinNum,GradeId from xk_course ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			xk_course xk_course = new xk_course();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			xk_course result;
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

		// Token: 0x060000A0 RID: 160 RVA: 0x00009794 File Offset: 0x00007994
		public xk_course DataRowToModel(DataRow row)
		{
			xk_course xk_course = new xk_course();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					xk_course.Id = new Guid(row["Id"].ToString());
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					xk_course.ColumnId = new int?(int.Parse(row["ColumnId"].ToString()));
				}
				if (row["ColumnPath"] != null)
				{
					xk_course.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["TermId"] != null && row["TermId"].ToString() != "")
				{
					xk_course.TermId = new Guid(row["TermId"].ToString());
				}
				if (row["Name"] != null)
				{
					xk_course.Name = row["Name"].ToString();
				}
				if (row["Subjects"] != null)
				{
					xk_course.Subjects = row["Subjects"].ToString();
				}
				if (row["MaxNum"] != null && row["MaxNum"].ToString() != "")
				{
					xk_course.MaxNum = new int?(int.Parse(row["MaxNum"].ToString()));
				}
				if (row["MinNum"] != null && row["MinNum"].ToString() != "")
				{
					xk_course.MinNum = new int?(int.Parse(row["MinNum"].ToString()));
				}
				if (row["GradeId"] != null && row["GradeId"].ToString() != "")
				{
					xk_course.GradeId = new Guid(row["GradeId"].ToString());
				}
			}
			return xk_course;
		}

		// Token: 0x060000A1 RID: 161 RVA: 0x00009A2C File Offset: 0x00007C2C
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ROW_NUMBER() OVER (ORDER BY ID ASC) AS Indexs, * ");
			stringBuilder.Append(" FROM xk_course ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060000A2 RID: 162 RVA: 0x00009A94 File Offset: 0x00007C94
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,ColumnId,ColumnPath,TermId,Name,Subjects,MaxNum,MinNum,GradeId ");
			stringBuilder.Append(" FROM xk_course ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060000A3 RID: 163 RVA: 0x00009B40 File Offset: 0x00007D40
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM xk_course ");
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

		// Token: 0x060000A4 RID: 164 RVA: 0x00009BB4 File Offset: 0x00007DB4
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
			stringBuilder.Append(")AS Row, T.*  from xk_course T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060000A5 RID: 165 RVA: 0x00009C78 File Offset: 0x00007E78
		public bool ExistsbyName(Guid Id, string Name, Guid TermId, int ColumnId, Guid GradeId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from xk_course");
			stringBuilder.Append(" where Id !=@Id and Name=@Name and TermId=@TermId and ColumnId=@ColumnId and GradeId=@GradeId");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Name", SqlDbType.NVarChar, 50),
				new SqlParameter("@TermId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@GradeId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			array[1].Value = Name;
			array[2].Value = TermId;
			array[3].Value = ColumnId;
			array[4].Value = GradeId;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x060000A6 RID: 166 RVA: 0x00009D5C File Offset: 0x00007F5C
		public DataSet GetSubjectList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SELECT LEN(Subjects) AS _Len,Subjects,Name  INTO #Coure FROM dbo.xk_course");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" ORDER BY  _len DESC,Subjects ");
			stringBuilder.Append(" SELECT * FROM #Coure WHERE [_Len]>1 DROP TABLE #Coure");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060000A7 RID: 167 RVA: 0x00009DD0 File Offset: 0x00007FD0
		public xk_course GetModel(string Subjects, Guid GradeId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,ColumnId,ColumnPath,TermId,Name,Subjects,MaxNum,MinNum,GradeId from xk_course ");
			stringBuilder.Append(" where Subjects=@Subjects and GradeId=@GradeId ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Subjects", SqlDbType.NVarChar, 50),
				new SqlParameter("@GradeId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Subjects;
			array[1].Value = GradeId;
			xk_course xk_course = new xk_course();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			xk_course result;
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

		// Token: 0x060000A8 RID: 168 RVA: 0x00009EA4 File Offset: 0x000080A4
		public bool DeleteByGradeId(Guid GradeId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from xk_course ");
			stringBuilder.Append(" where GradeId=@GradeId ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@GradeId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = GradeId;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}
	}
}
