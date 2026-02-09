using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using XSDA.Model;
using YunEdu.DBUtility;

namespace XSDA.BLL
{
	// Token: 0x02000007 RID: 7
	public class DA_XS_Comment
	{
		// Token: 0x06000046 RID: 70 RVA: 0x00005214 File Offset: 0x00003414
		public bool Exists(Guid ID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			int num2;
			int num = DbHelperSQL.RunProcedure("UP_DA_XS_Comment_Exists", array, out num2, null);
			return num == 1;
		}

		// Token: 0x06000047 RID: 71 RVA: 0x00005260 File Offset: 0x00003460
		public bool Add(DA_XS_Comment model)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SchoolColumnId", SqlDbType.Int, 4),
				new SqlParameter("@SchoolColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@SchoolYear", SqlDbType.NVarChar, 10),
				new SqlParameter("@TermId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@GradeId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@StudentId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreatorUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CommentTime", SqlDbType.DateTime),
				new SqlParameter("@Contents", SqlDbType.NVarChar, -1),
				new SqlParameter("@Target", SqlDbType.NVarChar, 255),
				new SqlParameter("@Type", SqlDbType.NVarChar, 1),
				new SqlParameter("@CreatorType", SqlDbType.NVarChar, 1),
				new SqlParameter("@IsComment", SqlDbType.Bit, 1)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.SchoolColumnId;
			array[2].Value = model.SchoolColumnPath;
			array[3].Value = model.SchoolYear;
			array[4].Value = model.TermId;
			array[5].Value = model.GradeId;
			array[6].Value = model.ClassId;
			array[7].Value = model.StudentId;
			array[8].Value = model.CreatorUserId;
			array[9].Value = model.CommentTime;
			array[10].Value = model.Contents;
			array[11].Value = model.Target;
			array[12].Value = model.Type;
			array[13].Value = model.CreatorType;
			array[14].Value = model.IsComment;
			int num;
			DbHelperSQL.RunProcedure("UP_DA_XS_Comment_ADD", array, out num, null);
			return num > 0;
		}

		// Token: 0x06000048 RID: 72 RVA: 0x00005490 File Offset: 0x00003690
		public bool Update(DA_XS_Comment model)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SchoolColumnId", SqlDbType.Int, 4),
				new SqlParameter("@SchoolColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@SchoolYear", SqlDbType.NVarChar, 10),
				new SqlParameter("@TermId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@GradeId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@StudentId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreatorUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CommentTime", SqlDbType.DateTime),
				new SqlParameter("@Contents", SqlDbType.NVarChar, -1),
				new SqlParameter("@Target", SqlDbType.NVarChar, 255),
				new SqlParameter("@Type", SqlDbType.NVarChar, 1),
				new SqlParameter("@CreatorType", SqlDbType.NVarChar, 1),
				new SqlParameter("@IsComment", SqlDbType.Bit, 1)
			};
			array[0].Value = model.ID;
			array[1].Value = model.SchoolColumnId;
			array[2].Value = model.SchoolColumnPath;
			array[3].Value = model.SchoolYear;
			array[4].Value = model.TermId;
			array[5].Value = model.GradeId;
			array[6].Value = model.ClassId;
			array[7].Value = model.StudentId;
			array[8].Value = model.CreatorUserId;
			array[9].Value = model.CommentTime;
			array[10].Value = model.Contents;
			array[11].Value = model.Target;
			array[12].Value = model.Type;
			array[13].Value = model.CreatorType;
			array[14].Value = model.IsComment;
			DbHelperSQL.RunProcedure("UP_DA_XS_Comment_Update", array, out num, null);
			return num > 0;
		}

		// Token: 0x06000049 RID: 73 RVA: 0x000056C4 File Offset: 0x000038C4
		public bool Delete(Guid ID)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			DbHelperSQL.RunProcedure("UP_DA_XS_Comment_Delete", array, out num, null);
			return num > 0;
		}

		// Token: 0x0600004A RID: 74 RVA: 0x00005714 File Offset: 0x00003914
		public bool DeleteList(string IDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from DA_XS_Comment ");
			stringBuilder.Append(" where ID in (" + IDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x0600004B RID: 75 RVA: 0x00005760 File Offset: 0x00003960
		public DA_XS_Comment GetModel(Guid ID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			new DA_XS_Comment();
			DataSet dataSet = DbHelperSQL.RunProcedure("UP_DA_XS_Comment_GetModel", array, "ds", null);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			return null;
		}

		// Token: 0x0600004C RID: 76 RVA: 0x000057E8 File Offset: 0x000039E8
		public DA_XS_Comment DataRowToModel(DataRow row)
		{
			DA_XS_Comment da_XS_Comment = new DA_XS_Comment();
			if (row != null)
			{
				if (row["ID"] != null && row["ID"].ToString() != "")
				{
					da_XS_Comment.ID = new Guid(row["ID"].ToString());
				}
				if (row["SchoolColumnId"] != null && row["SchoolColumnId"].ToString() != "")
				{
					da_XS_Comment.SchoolColumnId = new int?(int.Parse(row["SchoolColumnId"].ToString()));
				}
				if (row["SchoolColumnPath"] != null)
				{
					da_XS_Comment.SchoolColumnPath = row["SchoolColumnPath"].ToString();
				}
				if (row["SchoolYear"] != null)
				{
					da_XS_Comment.SchoolYear = row["SchoolYear"].ToString();
				}
				if (row["TermId"] != null && row["TermId"].ToString() != "")
				{
					da_XS_Comment.TermId = new Guid(row["TermId"].ToString());
				}
				if (row["GradeId"] != null && row["GradeId"].ToString() != "")
				{
					da_XS_Comment.GradeId = new Guid(row["GradeId"].ToString());
				}
				if (row["ClassId"] != null && row["ClassId"].ToString() != "")
				{
					da_XS_Comment.ClassId = new Guid(row["ClassId"].ToString());
				}
				if (row["StudentId"] != null && row["StudentId"].ToString() != "")
				{
					da_XS_Comment.StudentId = new Guid(row["StudentId"].ToString());
				}
				if (row["CreatorUserId"] != null && row["CreatorUserId"].ToString() != "")
				{
					da_XS_Comment.CreatorUserId = new Guid(row["CreatorUserId"].ToString());
				}
				if (row["CommentTime"] != null && row["CommentTime"].ToString() != "")
				{
					da_XS_Comment.CommentTime = new DateTime?(DateTime.Parse(row["CommentTime"].ToString()));
				}
				if (row["Contents"] != null)
				{
					da_XS_Comment.Contents = row["Contents"].ToString();
				}
				if (row["Target"] != null)
				{
					da_XS_Comment.Target = row["Target"].ToString();
				}
				if (row["Type"] != null)
				{
					da_XS_Comment.Type = row["Type"].ToString();
				}
				if (row["CreatorType"] != null)
				{
					da_XS_Comment.CreatorType = row["CreatorType"].ToString();
				}
				if (row["IsComment"] != null && row["IsComment"].ToString() != "")
				{
					if (row["IsComment"].ToString() == "1" || row["IsComment"].ToString().ToLower() == "true")
					{
						da_XS_Comment.IsComment = true;
					}
					else
					{
						da_XS_Comment.IsComment = false;
					}
				}
			}
			return da_XS_Comment;
		}

		// Token: 0x0600004D RID: 77 RVA: 0x00005B74 File Offset: 0x00003D74
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select * ");
			stringBuilder.Append(" FROM DA_XS_Comment ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600004E RID: 78 RVA: 0x00005BD0 File Offset: 0x00003DD0
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" * ");
			stringBuilder.Append(" FROM DA_XS_Comment ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600004F RID: 79 RVA: 0x00005C68 File Offset: 0x00003E68
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM DA_XS_Comment ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), null);
			if (single == null)
			{
				return 0;
			}
			return Convert.ToInt32(single);
		}

		// Token: 0x06000050 RID: 80 RVA: 0x00005CC4 File Offset: 0x00003EC4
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
			stringBuilder.Append(")AS Row, T.*  from DA_XS_Comment T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000051 RID: 81 RVA: 0x00005D78 File Offset: 0x00003F78
		public DA_XS_Comment GetModel(Guid TermId, Guid StudentId, string Type, Guid CreatorUserId)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@TermId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@StudentId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Type", SqlDbType.NVarChar, 1),
				new SqlParameter("@CreatorUserId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = TermId;
			array[1].Value = StudentId;
			array[2].Value = Type;
			array[3].Value = CreatorUserId;
			new DA_XS_Comment();
			DataSet dataSet = DbHelperSQL.RunProcedure("UP_DA_XS_Comment_GetModelByCurrentstudent", array, "ds", null);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			return null;
		}

		// Token: 0x06000052 RID: 82 RVA: 0x00005E58 File Offset: 0x00004058
		public DataSet GetList(string strWhere, string field)
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (!string.IsNullOrEmpty(field))
			{
				field = "*";
			}
			stringBuilder.Append("select " + field);
			stringBuilder.Append(" FROM DA_XS_Comment ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000053 RID: 83 RVA: 0x00005EC8 File Offset: 0x000040C8
		public DataSet GetCreatorStudentList(Guid TermId, Guid ClassId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ID,StudentName FROM JC_StudentInfos ");
			stringBuilder.AppendFormat(" WHERE JC_StudentInfos.ClassID='{0}'", ClassId);
			stringBuilder.AppendFormat(string.Concat(new object[]
			{
				" AND ID NOT IN(SELECT DA_XS_Comment.CreatorUserId FROM DA_XS_Comment WHERE [Type]='",
				2,
				"' AND CreatorType='",
				1,
				"' AND StudentId != CreatorUserId AND DA_XS_Comment.ClassId = JC_StudentInfos.ClassID AND DA_XS_Comment.TermId='{0}')"
			}), TermId);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000054 RID: 84 RVA: 0x00005F4C File Offset: 0x0000414C
		public DataSet GetStudentList(Guid TermId, Guid ClassId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ID FROM JC_StudentInfos ");
			stringBuilder.AppendFormat(" WHERE JC_StudentInfos.ClassID='{0}'", ClassId);
			stringBuilder.AppendFormat(string.Concat(new object[]
			{
				" AND ID NOT IN(SELECT StudentId FROM DA_XS_Comment WHERE DA_XS_Comment.[Type]='",
				2,
				"' AND CreatorType='",
				1,
				"' AND StudentId != CreatorUserId AND DA_XS_Comment.ClassId = JC_StudentInfos.ClassID AND DA_XS_Comment.TermId='{0}')"
			}), TermId);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000055 RID: 85 RVA: 0x00005FD0 File Offset: 0x000041D0
		public DA_XS_Comment GetModel(Guid TermId, Guid StudentId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine(" SELECT * FROM DA_XS_Comment ");
			stringBuilder.Append(string.Concat(new object[]
			{
				" WHERE [Type]='",
				2,
				"' AND CreatorType='",
				1,
				"'"
			}));
			stringBuilder.AppendFormat(" AND StudentId!=CreatorUserId AND TermId='{0}' AND StudentId='{1}'", TermId, StudentId);
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), null);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			return null;
		}

		// Token: 0x06000056 RID: 86 RVA: 0x0000608C File Offset: 0x0000428C
		public DA_XS_Comment GetCommentPassBy(Guid TermId, Guid StudentId)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@TermId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@StudentId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Type", SqlDbType.NVarChar, 1),
				new SqlParameter("@CreatorType", SqlDbType.NVarChar, 1)
			};
			array[0].Value = TermId;
			array[1].Value = StudentId;
			array[2].Value = 2;
			array[3].Value = 1;
			new DA_XS_Comment();
			DataSet dataSet = DbHelperSQL.Query("select * from DA_XS_Comment where TermId=@TermId and StudentId=@StudentId and CreatorUserId!=StudentId and Type=@Type and CreatorType=@CreatorType", array, null);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			return null;
		}
	}
}
