using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YunEdu.DBUtility;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.SQLServerDAL
{
	// Token: 0x0200002E RID: 46
	public class JC_StudentEvaluate : IJC_StudentEvaluate
	{
		// Token: 0x06000266 RID: 614 RVA: 0x000267F4 File Offset: 0x000249F4
		public bool Exists(Guid ID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			int num2;
			int num = DbHelperSQL.RunProcedure("UP_JC_StudentEvaluate_Exists", array, out num2, null);
			return num == 1;
		}

		// Token: 0x06000267 RID: 615 RVA: 0x00026858 File Offset: 0x00024A58
		public bool Add(JC_StudentEvaluate model)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SchoolColumnID", SqlDbType.Int, 4),
				new SqlParameter("@SchoolColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@TermId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@GradeId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@StudentId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@TeacherId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@EvaluateTime", SqlDbType.DateTime),
				new SqlParameter("@TypeCode", SqlDbType.Int, 4),
				new SqlParameter("@Contents", SqlDbType.NVarChar, -1),
				new SqlParameter("@SchoolYear", SqlDbType.NVarChar, 10)
			};
			array[0].Value = model.ID;
			array[1].Value = model.SchoolColumnID;
			array[2].Value = model.SchoolColumnPath;
			array[3].Value = model.TermId;
			array[4].Value = model.GradeId;
			array[5].Value = model.ClassId;
			array[6].Value = model.StudentId;
			array[7].Value = model.TeacherId;
			array[8].Value = model.EvaluateTime;
			array[9].Value = model.TypeCode;
			array[10].Value = model.Contents;
			array[11].Value = model.SchoolYear;
			int num;
			DbHelperSQL.RunProcedure("UP_JC_StudentEvaluate_ADD", array, out num, null);
			return num > 0;
		}

		// Token: 0x06000268 RID: 616 RVA: 0x00026A44 File Offset: 0x00024C44
		public bool Update(JC_StudentEvaluate model)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SchoolColumnID", SqlDbType.Int, 4),
				new SqlParameter("@SchoolColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@TermId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@GradeId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@StudentId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@TeacherId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@EvaluateTime", SqlDbType.DateTime),
				new SqlParameter("@TypeCode", SqlDbType.Int, 4),
				new SqlParameter("@Contents", SqlDbType.NVarChar, -1),
				new SqlParameter("@SchoolYear", SqlDbType.NVarChar, 10)
			};
			array[0].Value = model.ID;
			array[1].Value = model.SchoolColumnID;
			array[2].Value = model.SchoolColumnPath;
			array[3].Value = model.TermId;
			array[4].Value = model.GradeId;
			array[5].Value = model.ClassId;
			array[6].Value = model.StudentId;
			array[7].Value = model.TeacherId;
			array[8].Value = model.EvaluateTime;
			array[9].Value = model.TypeCode;
			array[10].Value = model.Contents;
			array[11].Value = model.SchoolYear;
			DbHelperSQL.RunProcedure("UP_JC_StudentEvaluate_Update", array, out num, null);
			return num > 0;
		}

		// Token: 0x06000269 RID: 617 RVA: 0x00026C30 File Offset: 0x00024E30
		public bool Delete(Guid ID)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			DbHelperSQL.RunProcedure("UP_JC_StudentEvaluate_Delete", array, out num, null);
			return num > 0;
		}

		// Token: 0x0600026A RID: 618 RVA: 0x00026C90 File Offset: 0x00024E90
		public bool DeleteList(string IDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from JC_StudentEvaluate ");
			stringBuilder.Append(" where ID in (" + IDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x0600026B RID: 619 RVA: 0x00026CEC File Offset: 0x00024EEC
		public JC_StudentEvaluate GetModel(Guid ID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			JC_StudentEvaluate jc_StudentEvaluate = new JC_StudentEvaluate();
			DataSet dataSet = DbHelperSQL.RunProcedure("UP_JC_StudentEvaluate_GetModel", array, "ds", null);
			JC_StudentEvaluate result;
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

		// Token: 0x0600026C RID: 620 RVA: 0x00026D88 File Offset: 0x00024F88
		public JC_StudentEvaluate DataRowToModel(DataRow row)
		{
			JC_StudentEvaluate jc_StudentEvaluate = new JC_StudentEvaluate();
			if (row != null)
			{
				if (row["ID"] != null && row["ID"].ToString() != "")
				{
					jc_StudentEvaluate.ID = new Guid(row["ID"].ToString());
				}
				if (row["SchoolColumnID"] != null && row["SchoolColumnID"].ToString() != "")
				{
					jc_StudentEvaluate.SchoolColumnID = new int?(int.Parse(row["SchoolColumnID"].ToString()));
				}
				if (row["SchoolColumnPath"] != null)
				{
					jc_StudentEvaluate.SchoolColumnPath = row["SchoolColumnPath"].ToString();
				}
				if (row["TermId"] != null && row["TermId"].ToString() != "")
				{
					jc_StudentEvaluate.TermId = new Guid(row["TermId"].ToString());
				}
				if (row["GradeId"] != null && row["GradeId"].ToString() != "")
				{
					jc_StudentEvaluate.GradeId = new Guid(row["GradeId"].ToString());
				}
				if (row["ClassId"] != null && row["ClassId"].ToString() != "")
				{
					jc_StudentEvaluate.ClassId = new Guid(row["ClassId"].ToString());
				}
				if (row["StudentId"] != null && row["StudentId"].ToString() != "")
				{
					jc_StudentEvaluate.StudentId = new Guid(row["StudentId"].ToString());
				}
				if (row["TeacherId"] != null && row["TeacherId"].ToString() != "")
				{
					jc_StudentEvaluate.TeacherId = new Guid(row["TeacherId"].ToString());
				}
				if (row["EvaluateTime"] != null && row["EvaluateTime"].ToString() != "")
				{
					jc_StudentEvaluate.EvaluateTime = new DateTime?(DateTime.Parse(row["EvaluateTime"].ToString()));
				}
				if (row["TypeCode"] != null && row["TypeCode"].ToString() != "")
				{
					jc_StudentEvaluate.TypeCode = new int?(int.Parse(row["TypeCode"].ToString()));
				}
				if (row["Contents"] != null)
				{
					jc_StudentEvaluate.Contents = row["Contents"].ToString();
				}
				if (row["SchoolYear"] != null)
				{
					jc_StudentEvaluate.SchoolYear = row["SchoolYear"].ToString();
				}
			}
			return jc_StudentEvaluate;
		}

		// Token: 0x0600026D RID: 621 RVA: 0x00027110 File Offset: 0x00025310
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ID,SchoolColumnID,SchoolColumnPath,TermId,GradeId,ClassId,StudentId,TeacherId,EvaluateTime,TypeCode,Contents,SchoolYear ");
			stringBuilder.Append(" FROM JC_StudentEvaluate ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600026E RID: 622 RVA: 0x00027178 File Offset: 0x00025378
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" ID,SchoolColumnID,SchoolColumnPath,TermId,GradeId,ClassId,StudentId,TeacherId,EvaluateTime,TypeCode,Contents,SchoolYear ");
			stringBuilder.Append(" FROM JC_StudentEvaluate ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600026F RID: 623 RVA: 0x00027224 File Offset: 0x00025424
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM JC_StudentEvaluate ");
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

		// Token: 0x06000270 RID: 624 RVA: 0x00027298 File Offset: 0x00025498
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
			stringBuilder.Append(")AS Row, T.*  from JC_StudentEvaluate T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000271 RID: 625 RVA: 0x0002735C File Offset: 0x0002555C
		public bool DeleteByStudentId(Guid studentId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from JC_StudentEvaluate ");
			stringBuilder.Append(" where StudentId ='" + studentId + "'");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}
	}
}
