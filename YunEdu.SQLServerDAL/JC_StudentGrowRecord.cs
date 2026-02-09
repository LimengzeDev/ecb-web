using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YunEdu.DBUtility;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.SQLServerDAL
{
	// Token: 0x0200002F RID: 47
	public class JC_StudentGrowRecord : IJC_StudentGrowRecord
	{
		// Token: 0x06000273 RID: 627 RVA: 0x000273C8 File Offset: 0x000255C8
		public bool Exists(Guid ID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			int num2;
			int num = DbHelperSQL.RunProcedure("UP_JC_StudentGrowRecord_Exists", array, out num2, null);
			return num == 1;
		}

		// Token: 0x06000274 RID: 628 RVA: 0x0002742C File Offset: 0x0002562C
		public bool Add(JC_StudentGrowRecord model)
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
				new SqlParameter("@RecordTime", SqlDbType.DateTime),
				new SqlParameter("@TypeCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@ContentCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@Attachment", SqlDbType.NVarChar, 256),
				new SqlParameter("@Comments", SqlDbType.NVarChar, -1),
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
			array[8].Value = model.RecordTime;
			array[9].Value = model.TypeCode;
			array[10].Value = model.ContentCode;
			array[11].Value = model.Attachment;
			array[12].Value = model.Comments;
			array[13].Value = model.SchoolYear;
			int num;
			DbHelperSQL.RunProcedure("UP_JC_StudentGrowRecord_ADD", array, out num, null);
			return num > 0;
		}

		// Token: 0x06000275 RID: 629 RVA: 0x0002765C File Offset: 0x0002585C
		public bool Update(JC_StudentGrowRecord model)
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
				new SqlParameter("@RecordTime", SqlDbType.DateTime),
				new SqlParameter("@TypeCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@ContentCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@Attachment", SqlDbType.NVarChar, 256),
				new SqlParameter("@Comments", SqlDbType.NVarChar, -1),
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
			array[8].Value = model.RecordTime;
			array[9].Value = model.TypeCode;
			array[10].Value = model.ContentCode;
			array[11].Value = model.Attachment;
			array[12].Value = model.Comments;
			array[13].Value = model.SchoolYear;
			DbHelperSQL.RunProcedure("UP_JC_StudentGrowRecord_Update", array, out num, null);
			return num > 0;
		}

		// Token: 0x06000276 RID: 630 RVA: 0x0002788C File Offset: 0x00025A8C
		public bool Delete(Guid ID)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			DbHelperSQL.RunProcedure("UP_JC_StudentGrowRecord_Delete", array, out num, null);
			return num > 0;
		}

		// Token: 0x06000277 RID: 631 RVA: 0x000278EC File Offset: 0x00025AEC
		public bool DeleteList(string IDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from JC_StudentGrowRecord ");
			stringBuilder.Append(" where ID in (" + IDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000278 RID: 632 RVA: 0x00027948 File Offset: 0x00025B48
		public JC_StudentGrowRecord GetModel(Guid ID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			JC_StudentGrowRecord jc_StudentGrowRecord = new JC_StudentGrowRecord();
			DataSet dataSet = DbHelperSQL.RunProcedure("UP_JC_StudentGrowRecord_GetModel", array, "ds", null);
			JC_StudentGrowRecord result;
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

		// Token: 0x06000279 RID: 633 RVA: 0x000279E4 File Offset: 0x00025BE4
		public JC_StudentGrowRecord DataRowToModel(DataRow row)
		{
			JC_StudentGrowRecord jc_StudentGrowRecord = new JC_StudentGrowRecord();
			if (row != null)
			{
				if (row["ID"] != null && row["ID"].ToString() != "")
				{
					jc_StudentGrowRecord.ID = new Guid(row["ID"].ToString());
				}
				if (row["SchoolColumnID"] != null && row["SchoolColumnID"].ToString() != "")
				{
					jc_StudentGrowRecord.SchoolColumnID = new int?(int.Parse(row["SchoolColumnID"].ToString()));
				}
				if (row["SchoolColumnPath"] != null)
				{
					jc_StudentGrowRecord.SchoolColumnPath = row["SchoolColumnPath"].ToString();
				}
				if (row["TermId"] != null && row["TermId"].ToString() != "")
				{
					jc_StudentGrowRecord.TermId = new Guid(row["TermId"].ToString());
				}
				if (row["GradeId"] != null && row["GradeId"].ToString() != "")
				{
					jc_StudentGrowRecord.GradeId = new Guid(row["GradeId"].ToString());
				}
				if (row["ClassId"] != null && row["ClassId"].ToString() != "")
				{
					jc_StudentGrowRecord.ClassId = new Guid(row["ClassId"].ToString());
				}
				if (row["StudentId"] != null && row["StudentId"].ToString() != "")
				{
					jc_StudentGrowRecord.StudentId = new Guid(row["StudentId"].ToString());
				}
				if (row["TeacherId"] != null && row["TeacherId"].ToString() != "")
				{
					jc_StudentGrowRecord.TeacherId = new Guid(row["TeacherId"].ToString());
				}
				if (row["RecordTime"] != null && row["RecordTime"].ToString() != "")
				{
					jc_StudentGrowRecord.RecordTime = new DateTime?(DateTime.Parse(row["RecordTime"].ToString()));
				}
				if (row["TypeCode"] != null)
				{
					jc_StudentGrowRecord.TypeCode = row["TypeCode"].ToString();
				}
				if (row["ContentCode"] != null)
				{
					jc_StudentGrowRecord.ContentCode = row["ContentCode"].ToString();
				}
				if (row["Attachment"] != null)
				{
					jc_StudentGrowRecord.Attachment = row["Attachment"].ToString();
				}
				if (row["Comments"] != null)
				{
					jc_StudentGrowRecord.Comments = row["Comments"].ToString();
				}
				if (row["SchoolYear"] != null)
				{
					jc_StudentGrowRecord.SchoolYear = row["SchoolYear"].ToString();
				}
			}
			return jc_StudentGrowRecord;
		}

		// Token: 0x0600027A RID: 634 RVA: 0x00027D98 File Offset: 0x00025F98
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ID,SchoolColumnID,SchoolColumnPath,TermId,GradeId,ClassId,StudentId,TeacherId,RecordTime,TypeCode,ContentCode,Attachment,Comments,SchoolYear ");
			stringBuilder.Append(" FROM JC_StudentGrowRecord ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600027B RID: 635 RVA: 0x00027E00 File Offset: 0x00026000
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" ID,SchoolColumnID,SchoolColumnPath,TermId,GradeId,ClassId,StudentId,TeacherId,RecordTime,TypeCode,ContentCode,Attachment,Comments,SchoolYear ");
			stringBuilder.Append(" FROM JC_StudentGrowRecord ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600027C RID: 636 RVA: 0x00027EAC File Offset: 0x000260AC
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM JC_StudentGrowRecord ");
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

		// Token: 0x0600027D RID: 637 RVA: 0x00027F20 File Offset: 0x00026120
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
			stringBuilder.Append(")AS Row, T.*  from JC_StudentGrowRecord T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600027E RID: 638 RVA: 0x00027FE4 File Offset: 0x000261E4
		public bool DeleteByStudentId(Guid studentId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from JC_StudentGrowRecord ");
			stringBuilder.Append(" where StudentId ='" + studentId + "'");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}
	}
}
