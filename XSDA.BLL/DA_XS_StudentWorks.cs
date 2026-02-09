using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using XSDA.Model;
using YunEdu.DBUtility;

namespace XSDA.BLL
{
	// Token: 0x02000013 RID: 19
	public class DA_XS_StudentWorks
	{
		// Token: 0x060000ED RID: 237 RVA: 0x0000DA20 File Offset: 0x0000BC20
		public bool Exists(Guid ID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			int num2;
			int num = DbHelperSQL.RunProcedure("UP_DA_XS_StudentWorks_Exists", array, out num2, null);
			return num == 1;
		}

		// Token: 0x060000EE RID: 238 RVA: 0x0000DA6C File Offset: 0x0000BC6C
		public bool Add(DA_XS_StudentWorks model)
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
				new SqlParameter("@StudentName", SqlDbType.NVarChar, 50),
				new SqlParameter("@WorkName", SqlDbType.NVarChar, 100),
				new SqlParameter("@Description", SqlDbType.NVarChar, -1),
				new SqlParameter("@TeacherComment", SqlDbType.NVarChar, -1),
				new SqlParameter("@IsShowInClass", SqlDbType.Bit, 1),
				new SqlParameter("@IsShowInSchool", SqlDbType.Bit, 1),
				new SqlParameter("@TeacherCheck", SqlDbType.Bit, 1),
				new SqlParameter("@TeacherCheckUser", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@TeacherCheckDate", SqlDbType.DateTime),
				new SqlParameter("@SchoolCheck", SqlDbType.Bit, 1),
				new SqlParameter("@SchoolCheckUser", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SchoolCheckDate", SqlDbType.DateTime),
				new SqlParameter("@AgreeCount", SqlDbType.Int, 4),
				new SqlParameter("@DisagreeCount", SqlDbType.Int, 4),
				new SqlParameter("@CreateTime", SqlDbType.DateTime)
			};
			array[0].Value = model.ID;
			array[1].Value = model.SchoolColumnId;
			array[2].Value = model.SchoolColumnPath;
			array[3].Value = model.SchoolYear;
			array[4].Value = model.TermId;
			array[5].Value = model.GradeId;
			array[6].Value = model.ClassId;
			array[7].Value = model.StudentId;
			array[8].Value = model.StudentName;
			array[9].Value = model.WorkName;
			array[10].Value = model.Description;
			array[11].Value = model.TeacherComment;
			array[12].Value = model.IsShowInClass;
			array[13].Value = model.IsShowInSchool;
			array[14].Value = model.TeacherCheck;
			array[15].Value = model.TeacherCheckUser;
			array[16].Value = model.TeacherCheckDate;
			array[17].Value = model.SchoolCheck;
			array[18].Value = model.SchoolCheckUser;
			array[19].Value = model.SchoolCheckDate;
			array[20].Value = model.AgreeCount;
			array[21].Value = model.DisagreeCount;
			array[22].Value = model.CreateTime;
			int num;
			DbHelperSQL.RunProcedure("UP_DA_XS_StudentWorks_ADD", array, out num, null);
			return num > 0;
		}

		// Token: 0x060000EF RID: 239 RVA: 0x0000DDBC File Offset: 0x0000BFBC
		public bool Update(DA_XS_StudentWorks model)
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
				new SqlParameter("@StudentName", SqlDbType.NVarChar, 50),
				new SqlParameter("@WorkName", SqlDbType.NVarChar, 100),
				new SqlParameter("@Description", SqlDbType.NVarChar, -1),
				new SqlParameter("@TeacherComment", SqlDbType.NVarChar, -1),
				new SqlParameter("@IsShowInClass", SqlDbType.Bit, 1),
				new SqlParameter("@IsShowInSchool", SqlDbType.Bit, 1),
				new SqlParameter("@TeacherCheck", SqlDbType.Bit, 1),
				new SqlParameter("@TeacherCheckUser", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@TeacherCheckDate", SqlDbType.DateTime),
				new SqlParameter("@SchoolCheck", SqlDbType.Bit, 1),
				new SqlParameter("@SchoolCheckUser", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SchoolCheckDate", SqlDbType.DateTime),
				new SqlParameter("@AgreeCount", SqlDbType.Int, 4),
				new SqlParameter("@DisagreeCount", SqlDbType.Int, 4),
				new SqlParameter("@CreateTime", SqlDbType.DateTime)
			};
			array[0].Value = model.ID;
			array[1].Value = model.SchoolColumnId;
			array[2].Value = model.SchoolColumnPath;
			array[3].Value = model.SchoolYear;
			array[4].Value = model.TermId;
			array[5].Value = model.GradeId;
			array[6].Value = model.ClassId;
			array[7].Value = model.StudentId;
			array[8].Value = model.StudentName;
			array[9].Value = model.WorkName;
			array[10].Value = model.Description;
			array[11].Value = model.TeacherComment;
			array[12].Value = model.IsShowInClass;
			array[13].Value = model.IsShowInSchool;
			array[14].Value = model.TeacherCheck;
			array[15].Value = model.TeacherCheckUser;
			array[16].Value = model.TeacherCheckDate;
			array[17].Value = model.SchoolCheck;
			array[18].Value = model.SchoolCheckUser;
			array[19].Value = model.SchoolCheckDate;
			array[20].Value = model.AgreeCount;
			array[21].Value = model.DisagreeCount;
			array[22].Value = model.CreateTime;
			DbHelperSQL.RunProcedure("UP_DA_XS_StudentWorks_Update", array, out num, null);
			return num > 0;
		}

		// Token: 0x060000F0 RID: 240 RVA: 0x0000E10C File Offset: 0x0000C30C
		public bool Delete(Guid ID)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			DbHelperSQL.RunProcedure("UP_DA_XS_StudentWorks_Delete", array, out num, null);
			return num > 0;
		}

		// Token: 0x060000F1 RID: 241 RVA: 0x0000E15C File Offset: 0x0000C35C
		public bool DeleteList(string IDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from DA_XS_StudentWorks ");
			stringBuilder.Append(" where ID in (" + IDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x060000F2 RID: 242 RVA: 0x0000E1A8 File Offset: 0x0000C3A8
		public DA_XS_StudentWorks GetModel(Guid ID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			new DA_XS_StudentWorks();
			DataSet dataSet = DbHelperSQL.RunProcedure("UP_DA_XS_StudentWorks_GetModel", array, "ds", null);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			return null;
		}

		// Token: 0x060000F3 RID: 243 RVA: 0x0000E230 File Offset: 0x0000C430
		public DA_XS_StudentWorks DataRowToModel(DataRow row)
		{
			DA_XS_StudentWorks da_XS_StudentWorks = new DA_XS_StudentWorks();
			if (row != null)
			{
				if (row["ID"] != null && row["ID"].ToString() != "")
				{
					da_XS_StudentWorks.ID = new Guid(row["ID"].ToString());
				}
				if (row["SchoolColumnId"] != null && row["SchoolColumnId"].ToString() != "")
				{
					da_XS_StudentWorks.SchoolColumnId = new int?(int.Parse(row["SchoolColumnId"].ToString()));
				}
				if (row["SchoolColumnPath"] != null)
				{
					da_XS_StudentWorks.SchoolColumnPath = row["SchoolColumnPath"].ToString();
				}
				if (row["SchoolYear"] != null)
				{
					da_XS_StudentWorks.SchoolYear = row["SchoolYear"].ToString();
				}
				if (row["TermId"] != null && row["TermId"].ToString() != "")
				{
					da_XS_StudentWorks.TermId = new Guid(row["TermId"].ToString());
				}
				if (row["GradeId"] != null && row["GradeId"].ToString() != "")
				{
					da_XS_StudentWorks.GradeId = new Guid(row["GradeId"].ToString());
				}
				if (row["ClassId"] != null && row["ClassId"].ToString() != "")
				{
					da_XS_StudentWorks.ClassId = new Guid(row["ClassId"].ToString());
				}
				if (row["StudentId"] != null && row["StudentId"].ToString() != "")
				{
					da_XS_StudentWorks.StudentId = new Guid(row["StudentId"].ToString());
				}
				if (row["StudentName"] != null)
				{
					da_XS_StudentWorks.StudentName = row["StudentName"].ToString();
				}
				if (row["WorkName"] != null)
				{
					da_XS_StudentWorks.WorkName = row["WorkName"].ToString();
				}
				if (row["Description"] != null)
				{
					da_XS_StudentWorks.Description = row["Description"].ToString();
				}
				if (row["TeacherComment"] != null)
				{
					da_XS_StudentWorks.TeacherComment = row["TeacherComment"].ToString();
				}
				if (row["IsShowInClass"] != null && row["IsShowInClass"].ToString() != "")
				{
					if (row["IsShowInClass"].ToString() == "1" || row["IsShowInClass"].ToString().ToLower() == "true")
					{
						da_XS_StudentWorks.IsShowInClass = true;
					}
					else
					{
						da_XS_StudentWorks.IsShowInClass = false;
					}
				}
				if (row["IsShowInSchool"] != null && row["IsShowInSchool"].ToString() != "")
				{
					if (row["IsShowInSchool"].ToString() == "1" || row["IsShowInSchool"].ToString().ToLower() == "true")
					{
						da_XS_StudentWorks.IsShowInSchool = true;
					}
					else
					{
						da_XS_StudentWorks.IsShowInSchool = false;
					}
				}
				if (row["TeacherCheck"] != null && row["TeacherCheck"].ToString() != "")
				{
					if (row["TeacherCheck"].ToString() == "1" || row["TeacherCheck"].ToString().ToLower() == "true")
					{
						da_XS_StudentWorks.TeacherCheck = true;
					}
					else
					{
						da_XS_StudentWorks.TeacherCheck = false;
					}
				}
				if (row["TeacherCheckUser"] != null && row["TeacherCheckUser"].ToString() != "")
				{
					da_XS_StudentWorks.TeacherCheckUser = new Guid(row["TeacherCheckUser"].ToString());
				}
				if (row["TeacherCheckDate"] != null && row["TeacherCheckDate"].ToString() != "")
				{
					da_XS_StudentWorks.TeacherCheckDate = new DateTime?(DateTime.Parse(row["TeacherCheckDate"].ToString()));
				}
				if (row["SchoolCheck"] != null && row["SchoolCheck"].ToString() != "")
				{
					if (row["SchoolCheck"].ToString() == "1" || row["SchoolCheck"].ToString().ToLower() == "true")
					{
						da_XS_StudentWorks.SchoolCheck = true;
					}
					else
					{
						da_XS_StudentWorks.SchoolCheck = false;
					}
				}
				if (row["SchoolCheckUser"] != null && row["SchoolCheckUser"].ToString() != "")
				{
					da_XS_StudentWorks.SchoolCheckUser = new Guid(row["SchoolCheckUser"].ToString());
				}
				if (row["SchoolCheckDate"] != null && row["SchoolCheckDate"].ToString() != "")
				{
					da_XS_StudentWorks.SchoolCheckDate = new DateTime?(DateTime.Parse(row["SchoolCheckDate"].ToString()));
				}
				if (row["AgreeCount"] != null && row["AgreeCount"].ToString() != "")
				{
					da_XS_StudentWorks.AgreeCount = new int?(int.Parse(row["AgreeCount"].ToString()));
				}
				if (row["DisagreeCount"] != null && row["DisagreeCount"].ToString() != "")
				{
					da_XS_StudentWorks.DisagreeCount = new int?(int.Parse(row["DisagreeCount"].ToString()));
				}
				if (row["CreateTime"] != null && row["CreateTime"].ToString() != "")
				{
					da_XS_StudentWorks.CreateTime = new DateTime?(DateTime.Parse(row["CreateTime"].ToString()));
				}
			}
			return da_XS_StudentWorks;
		}

		// Token: 0x060000F4 RID: 244 RVA: 0x0000E888 File Offset: 0x0000CA88
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ID,SchoolColumnId,SchoolColumnPath,SchoolYear,TermId,GradeId,ClassId,StudentId,StudentName,WorkName,Description,TeacherComment,IsShowInClass,IsShowInSchool,TeacherCheck,TeacherCheckUser,TeacherCheckDate,SchoolCheck,SchoolCheckUser,SchoolCheckDate,AgreeCount,DisagreeCount,CreateTime ");
			stringBuilder.Append(" FROM DA_XS_StudentWorks ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060000F5 RID: 245 RVA: 0x0000E8E4 File Offset: 0x0000CAE4
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" ID,SchoolColumnId,SchoolColumnPath,SchoolYear,TermId,GradeId,ClassId,StudentId,StudentName,WorkName,Description,TeacherComment,IsShowInClass,IsShowInSchool,TeacherCheck,TeacherCheckUser,TeacherCheckDate,SchoolCheck,SchoolCheckUser,SchoolCheckDate,AgreeCount,DisagreeCount,CreateTime ");
			stringBuilder.Append(" FROM DA_XS_StudentWorks ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060000F6 RID: 246 RVA: 0x0000E97C File Offset: 0x0000CB7C
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM DA_XS_StudentWorks ");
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

		// Token: 0x060000F7 RID: 247 RVA: 0x0000E9D8 File Offset: 0x0000CBD8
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
			stringBuilder.Append(")AS Row, T.*  from DA_XS_StudentWorks T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060000F8 RID: 248 RVA: 0x0000EA8C File Offset: 0x0000CC8C
		public DataSet GetListAndChanegTime(string strWhere, string strTime)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select * ");
			stringBuilder.Append("FROM DA_XS_StudentWorks");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}
	}
}
