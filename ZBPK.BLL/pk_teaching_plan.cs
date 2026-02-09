using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YunEdu.DBUtility;
using ZBPK.Model;

namespace ZBPK.BLL
{
	// Token: 0x02000009 RID: 9
	public class pk_teaching_plan
	{
		// Token: 0x06000073 RID: 115 RVA: 0x00007380 File Offset: 0x00005580
		public bool Exists(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from pk_teaching_plan");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000074 RID: 116 RVA: 0x000073E8 File Offset: 0x000055E8
		public bool Add(pk_teaching_plan model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into pk_teaching_plan(");
			stringBuilder.Append("Id,ColumnId,ColumnPath,GradeId,ClassId,SubjectCode,SubjectCategory,TeacherId,SubjectLPNum,NumOfWeek)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@Id,@ColumnId,@ColumnPath,@GradeId,@ClassId,@SubjectCode,@SubjectCategory,@TeacherId,@SubjectLPNum,@NumOfWeek)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 50),
				new SqlParameter("@GradeId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SubjectCode", SqlDbType.NVarChar, 20),
				new SqlParameter("@SubjectCategory", SqlDbType.NVarChar, 20),
				new SqlParameter("@TeacherId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SubjectLPNum", SqlDbType.Int, 4),
				new SqlParameter("@NumOfWeek", SqlDbType.Int, 4)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.ColumnId;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.GradeId;
			array[4].Value = model.ClassId;
			array[5].Value = model.SubjectCode;
			array[6].Value = model.SubjectCategory;
			array[7].Value = model.TeacherId;
			array[8].Value = model.SubjectLPNum;
			array[9].Value = model.NumOfWeek;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000075 RID: 117 RVA: 0x000075C8 File Offset: 0x000057C8
		public bool Update(pk_teaching_plan model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update pk_teaching_plan set ");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("GradeId=@GradeId,");
			stringBuilder.Append("ClassId=@ClassId,");
			stringBuilder.Append("SubjectCode=@SubjectCode,");
			stringBuilder.Append("SubjectCategory=@SubjectCategory,");
			stringBuilder.Append("TeacherId=@TeacherId,");
			stringBuilder.Append("SubjectLPNum=@SubjectLPNum,");
			stringBuilder.Append("NumOfWeek=@NumOfWeek");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 50),
				new SqlParameter("@GradeId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SubjectCode", SqlDbType.NVarChar, 20),
				new SqlParameter("@SubjectCategory", SqlDbType.NVarChar, 20),
				new SqlParameter("@TeacherId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SubjectLPNum", SqlDbType.Int, 4),
				new SqlParameter("@NumOfWeek", SqlDbType.Int, 4),
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.ColumnId;
			array[1].Value = model.ColumnPath;
			array[2].Value = model.GradeId;
			array[3].Value = model.ClassId;
			array[4].Value = model.SubjectCode;
			array[5].Value = model.SubjectCategory;
			array[6].Value = model.TeacherId;
			array[7].Value = model.SubjectLPNum;
			array[8].Value = model.NumOfWeek;
			array[9].Value = model.Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000076 RID: 118 RVA: 0x000077FC File Offset: 0x000059FC
		public bool Delete(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from pk_teaching_plan ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000077 RID: 119 RVA: 0x0000787C File Offset: 0x00005A7C
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from pk_teaching_plan ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000078 RID: 120 RVA: 0x000078D8 File Offset: 0x00005AD8
		public pk_teaching_plan GetModel(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,ColumnId,ColumnPath,GradeId,ClassId,SubjectCode,SubjectCategory,TeacherId,SubjectLPNum,NumOfWeek from pk_teaching_plan ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			pk_teaching_plan pk_teaching_plan = new pk_teaching_plan();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			pk_teaching_plan result;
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

		// Token: 0x06000079 RID: 121 RVA: 0x00007990 File Offset: 0x00005B90
		public pk_teaching_plan DataRowToModel(DataRow row)
		{
			pk_teaching_plan pk_teaching_plan = new pk_teaching_plan();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					pk_teaching_plan.Id = new Guid(row["Id"].ToString());
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					pk_teaching_plan.ColumnId = int.Parse(row["ColumnId"].ToString());
				}
				if (row["ColumnPath"] != null)
				{
					pk_teaching_plan.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["GradeId"] != null && row["GradeId"].ToString() != "")
				{
					pk_teaching_plan.GradeId = new Guid(row["GradeId"].ToString());
				}
				if (row["ClassId"] != null && row["ClassId"].ToString() != "")
				{
					pk_teaching_plan.ClassId = new Guid(row["ClassId"].ToString());
				}
				if (row["SubjectCode"] != null)
				{
					pk_teaching_plan.SubjectCode = row["SubjectCode"].ToString();
				}
				if (row["SubjectCategory"] != null)
				{
					pk_teaching_plan.SubjectCategory = row["SubjectCategory"].ToString();
				}
				if (row["TeacherId"] != null && row["TeacherId"].ToString() != "")
				{
					pk_teaching_plan.TeacherId = new Guid(row["TeacherId"].ToString());
				}
				if (row["SubjectLPNum"] != null && row["SubjectLPNum"].ToString() != "")
				{
					pk_teaching_plan.SubjectLPNum = int.Parse(row["SubjectLPNum"].ToString());
				}
				if (row["NumOfWeek"] != null && row["NumOfWeek"].ToString() != "")
				{
					pk_teaching_plan.NumOfWeek = int.Parse(row["NumOfWeek"].ToString());
				}
			}
			return pk_teaching_plan;
		}

		// Token: 0x0600007A RID: 122 RVA: 0x00007C68 File Offset: 0x00005E68
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,ColumnId,ColumnPath,GradeId,ClassId,SubjectCode,SubjectCategory,TeacherId,SubjectLPNum,NumOfWeek ");
			stringBuilder.Append(" FROM pk_teaching_plan ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600007B RID: 123 RVA: 0x00007CD0 File Offset: 0x00005ED0
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,ColumnId,ColumnPath,GradeId,ClassId,SubjectCode,SubjectCategory,TeacherId,SubjectLPNum,NumOfWeek ");
			stringBuilder.Append(" FROM pk_teaching_plan ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600007C RID: 124 RVA: 0x00007D7C File Offset: 0x00005F7C
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM pk_teaching_plan ");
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

		// Token: 0x0600007D RID: 125 RVA: 0x00007DF0 File Offset: 0x00005FF0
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
			stringBuilder.Append(")AS Row, T.*  from pk_teaching_plan T ");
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
