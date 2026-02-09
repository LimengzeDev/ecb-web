using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YunEdu.DBUtility;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.SQLServerDAL
{
	// Token: 0x0200002D RID: 45
	public class JC_StudentComment : IJC_StudentComment
	{
		// Token: 0x06000259 RID: 601 RVA: 0x00025CBC File Offset: 0x00023EBC
		public bool Exists(Guid ID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			int num2;
			int num = DbHelperSQL.RunProcedure("UP_JC_StudentComment_Exists", array, out num2, null);
			return num == 1;
		}

		// Token: 0x0600025A RID: 602 RVA: 0x00025D20 File Offset: 0x00023F20
		public bool Add(JC_StudentComment model)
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
				new SqlParameter("@CommentTime", SqlDbType.DateTime),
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
			array[8].Value = model.CommentTime;
			array[9].Value = model.Contents;
			array[10].Value = model.SchoolYear;
			int num;
			DbHelperSQL.RunProcedure("UP_JC_StudentComment_ADD", array, out num, null);
			return num > 0;
		}

		// Token: 0x0600025B RID: 603 RVA: 0x00025EE8 File Offset: 0x000240E8
		public bool Update(JC_StudentComment model)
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
				new SqlParameter("@CommentTime", SqlDbType.DateTime),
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
			array[8].Value = model.CommentTime;
			array[9].Value = model.Contents;
			array[10].Value = model.SchoolYear;
			DbHelperSQL.RunProcedure("UP_JC_StudentComment_Update", array, out num, null);
			return num > 0;
		}

		// Token: 0x0600025C RID: 604 RVA: 0x000260B0 File Offset: 0x000242B0
		public bool Delete(Guid ID)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			DbHelperSQL.RunProcedure("UP_JC_StudentComment_Delete", array, out num, null);
			return num > 0;
		}

		// Token: 0x0600025D RID: 605 RVA: 0x00026110 File Offset: 0x00024310
		public bool DeleteList(string IDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from JC_StudentComment ");
			stringBuilder.Append(" where ID in (" + IDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x0600025E RID: 606 RVA: 0x0002616C File Offset: 0x0002436C
		public JC_StudentComment GetModel(Guid ID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			JC_StudentComment jc_StudentComment = new JC_StudentComment();
			DataSet dataSet = DbHelperSQL.RunProcedure("UP_JC_StudentComment_GetModel", array, "ds", null);
			JC_StudentComment result;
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

		// Token: 0x0600025F RID: 607 RVA: 0x00026208 File Offset: 0x00024408
		public JC_StudentComment DataRowToModel(DataRow row)
		{
			JC_StudentComment jc_StudentComment = new JC_StudentComment();
			if (row != null)
			{
				if (row["ID"] != null && row["ID"].ToString() != "")
				{
					jc_StudentComment.ID = new Guid(row["ID"].ToString());
				}
				if (row["SchoolColumnID"] != null && row["SchoolColumnID"].ToString() != "")
				{
					jc_StudentComment.SchoolColumnID = new int?(int.Parse(row["SchoolColumnID"].ToString()));
				}
				if (row["SchoolColumnPath"] != null)
				{
					jc_StudentComment.SchoolColumnPath = row["SchoolColumnPath"].ToString();
				}
				if (row["TermId"] != null && row["TermId"].ToString() != "")
				{
					jc_StudentComment.TermId = new Guid(row["TermId"].ToString());
				}
				if (row["GradeId"] != null && row["GradeId"].ToString() != "")
				{
					jc_StudentComment.GradeId = new Guid(row["GradeId"].ToString());
				}
				if (row["ClassId"] != null && row["ClassId"].ToString() != "")
				{
					jc_StudentComment.ClassId = new Guid(row["ClassId"].ToString());
				}
				if (row["StudentId"] != null && row["StudentId"].ToString() != "")
				{
					jc_StudentComment.StudentId = new Guid(row["StudentId"].ToString());
				}
				if (row["TeacherId"] != null && row["TeacherId"].ToString() != "")
				{
					jc_StudentComment.TeacherId = new Guid(row["TeacherId"].ToString());
				}
				if (row["CommentTime"] != null && row["CommentTime"].ToString() != "")
				{
					jc_StudentComment.CommentTime = new DateTime?(DateTime.Parse(row["CommentTime"].ToString()));
				}
				if (row["Contents"] != null)
				{
					jc_StudentComment.Contents = row["Contents"].ToString();
				}
				if (row["SchoolYear"] != null)
				{
					jc_StudentComment.SchoolYear = row["SchoolYear"].ToString();
				}
			}
			return jc_StudentComment;
		}

		// Token: 0x06000260 RID: 608 RVA: 0x0002653C File Offset: 0x0002473C
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ID,SchoolColumnID,SchoolColumnPath,TermId,GradeId,ClassId,StudentId,TeacherId,CommentTime,Contents,SchoolYear ");
			stringBuilder.Append(" FROM JC_StudentComment ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000261 RID: 609 RVA: 0x000265A4 File Offset: 0x000247A4
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" ID,SchoolColumnID,SchoolColumnPath,TermId,GradeId,ClassId,StudentId,TeacherId,CommentTime,Contents,SchoolYear ");
			stringBuilder.Append(" FROM JC_StudentComment ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000262 RID: 610 RVA: 0x00026650 File Offset: 0x00024850
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM JC_StudentComment ");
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

		// Token: 0x06000263 RID: 611 RVA: 0x000266C4 File Offset: 0x000248C4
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
			stringBuilder.Append(")AS Row, T.*  from JC_StudentComment T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000264 RID: 612 RVA: 0x00026788 File Offset: 0x00024988
		public bool DeleteByStudentId(Guid studentId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from JC_StudentComment ");
			stringBuilder.Append(" where StudentId ='" + studentId + "'");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}
	}
}
