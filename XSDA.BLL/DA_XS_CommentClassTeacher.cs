using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using XSDA.Model;
using YunEdu.DBUtility;

namespace XSDA.BLL
{
	// Token: 0x02000012 RID: 18
	public class DA_XS_CommentClassTeacher
	{
		// Token: 0x060000DE RID: 222 RVA: 0x0000CE30 File Offset: 0x0000B030
		public bool Exists(Guid ID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			int num2;
			int num = DbHelperSQL.RunProcedure("UP_DA_XS_CommentClassTeacher_Exists", array, out num2, null);
			return num == 1;
		}

		// Token: 0x060000DF RID: 223 RVA: 0x0000CE7C File Offset: 0x0000B07C
		public bool Add(DA_XS_CommentClassTeacher model)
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
				new SqlParameter("@CommentItemsId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CommentValue", SqlDbType.NVarChar, 2)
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
			array[10].Value = model.CommentItemsId;
			array[11].Value = model.CommentValue;
			int num;
			DbHelperSQL.RunProcedure("UP_DA_XS_CommentClassTeacher_ADD", array, out num, null);
			return num > 0;
		}

		// Token: 0x060000E0 RID: 224 RVA: 0x0000D04C File Offset: 0x0000B24C
		public bool Update(DA_XS_CommentClassTeacher model)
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
				new SqlParameter("@CommentItemsId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CommentValue", SqlDbType.NVarChar, 2)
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
			array[10].Value = model.CommentItemsId;
			array[11].Value = model.CommentValue;
			DbHelperSQL.RunProcedure("UP_DA_XS_CommentClassTeacher_Update", array, out num, null);
			return num > 0;
		}

		// Token: 0x060000E1 RID: 225 RVA: 0x0000D21C File Offset: 0x0000B41C
		public bool Delete(Guid ID)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			DbHelperSQL.RunProcedure("UP_DA_XS_CommentClassTeacher_Delete", array, out num, null);
			return num > 0;
		}

		// Token: 0x060000E2 RID: 226 RVA: 0x0000D26C File Offset: 0x0000B46C
		public bool DeleteList(string IDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from DA_XS_CommentClassTeacher ");
			stringBuilder.Append(" where ID in (" + IDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x060000E3 RID: 227 RVA: 0x0000D2B8 File Offset: 0x0000B4B8
		public DA_XS_CommentClassTeacher GetModel(Guid ID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			new DA_XS_CommentClassTeacher();
			DataSet dataSet = DbHelperSQL.RunProcedure("UP_DA_XS_CommentClassTeacher_GetModel", array, "ds", null);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			return null;
		}

		// Token: 0x060000E4 RID: 228 RVA: 0x0000D340 File Offset: 0x0000B540
		public DA_XS_CommentClassTeacher DataRowToModel(DataRow row)
		{
			DA_XS_CommentClassTeacher da_XS_CommentClassTeacher = new DA_XS_CommentClassTeacher();
			if (row != null)
			{
				if (row["ID"] != null && row["ID"].ToString() != "")
				{
					da_XS_CommentClassTeacher.ID = new Guid(row["ID"].ToString());
				}
				if (row["SchoolColumnId"] != null && row["SchoolColumnId"].ToString() != "")
				{
					da_XS_CommentClassTeacher.SchoolColumnId = new int?(int.Parse(row["SchoolColumnId"].ToString()));
				}
				if (row["SchoolColumnPath"] != null)
				{
					da_XS_CommentClassTeacher.SchoolColumnPath = row["SchoolColumnPath"].ToString();
				}
				if (row["SchoolYear"] != null)
				{
					da_XS_CommentClassTeacher.SchoolYear = row["SchoolYear"].ToString();
				}
				if (row["TermId"] != null && row["TermId"].ToString() != "")
				{
					da_XS_CommentClassTeacher.TermId = new Guid(row["TermId"].ToString());
				}
				if (row["GradeId"] != null && row["GradeId"].ToString() != "")
				{
					da_XS_CommentClassTeacher.GradeId = new Guid(row["GradeId"].ToString());
				}
				if (row["ClassId"] != null && row["ClassId"].ToString() != "")
				{
					da_XS_CommentClassTeacher.ClassId = new Guid(row["ClassId"].ToString());
				}
				if (row["StudentId"] != null && row["StudentId"].ToString() != "")
				{
					da_XS_CommentClassTeacher.StudentId = new Guid(row["StudentId"].ToString());
				}
				if (row["CreatorUserId"] != null && row["CreatorUserId"].ToString() != "")
				{
					da_XS_CommentClassTeacher.CreatorUserId = new Guid(row["CreatorUserId"].ToString());
				}
				if (row["CommentTime"] != null && row["CommentTime"].ToString() != "")
				{
					da_XS_CommentClassTeacher.CommentTime = new DateTime?(DateTime.Parse(row["CommentTime"].ToString()));
				}
				if (row["CommentItemsId"] != null && row["CommentItemsId"].ToString() != "")
				{
					da_XS_CommentClassTeacher.CommentItemsId = new Guid(row["CommentItemsId"].ToString());
				}
				if (row["CommentValue"] != null)
				{
					da_XS_CommentClassTeacher.CommentValue = row["CommentValue"].ToString();
				}
			}
			return da_XS_CommentClassTeacher;
		}

		// Token: 0x060000E5 RID: 229 RVA: 0x0000D634 File Offset: 0x0000B834
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select * ");
			stringBuilder.Append(" FROM DA_XS_CommentClassTeacher ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060000E6 RID: 230 RVA: 0x0000D690 File Offset: 0x0000B890
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" * ");
			stringBuilder.Append(" FROM DA_XS_CommentClassTeacher ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060000E7 RID: 231 RVA: 0x0000D728 File Offset: 0x0000B928
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM DA_XS_CommentClassTeacher ");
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

		// Token: 0x060000E8 RID: 232 RVA: 0x0000D784 File Offset: 0x0000B984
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
			stringBuilder.Append(")AS Row, T.*  from DA_XS_CommentClassTeacher T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060000E9 RID: 233 RVA: 0x0000D838 File Offset: 0x0000BA38
		public DA_XS_CommentClassTeacher GetModel(Guid TermId, Guid StudentId, Guid CommentItemsId, Guid CreatorUserId)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@TermId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@StudentId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CommentItemsId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreatorUserId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = TermId;
			array[1].Value = StudentId;
			array[2].Value = CommentItemsId;
			array[3].Value = CreatorUserId;
			new DA_XS_Comment();
			DataSet dataSet = DbHelperSQL.RunProcedure("UP_DA_XS_CommentClassTeacher_GetModelByCurrentstudent", array, "ds", null);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			return null;
		}

		// Token: 0x060000EA RID: 234 RVA: 0x0000D91C File Offset: 0x0000BB1C
		public DataSet GetList(string strWhere, string field)
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (!string.IsNullOrEmpty(field))
			{
				field = "*";
			}
			stringBuilder.Append("select " + field);
			stringBuilder.Append(" FROM DA_XS_CommentClassTeacher ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060000EB RID: 235 RVA: 0x0000D98C File Offset: 0x0000BB8C
		public bool Delete(Guid TermId, Guid StudentId, Guid CreatorUserId)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@TermId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@StudentId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreatorUserId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = TermId;
			array[1].Value = StudentId;
			array[2].Value = CreatorUserId;
			int num = DbHelperSQL.ExecuteSql("delete from DA_XS_CommentClassTeacher where TermId=@TermId and StudentId=@StudentId and CreatorUserId=@CreatorUserId", array, null);
			return num > 0;
		}
	}
}
