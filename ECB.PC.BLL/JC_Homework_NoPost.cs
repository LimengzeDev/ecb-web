using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ECB.PC.Model;
using YunEdu.DBUtility;

namespace ECB.PC.BLL
{
	// Token: 0x02000048 RID: 72
	public class JC_Homework_NoPost
	{
		// Token: 0x060003D4 RID: 980 RVA: 0x00036860 File Offset: 0x00034A60
		public bool Exists(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from JC_Homework_NoPost");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x060003D5 RID: 981 RVA: 0x000368C4 File Offset: 0x00034AC4
		public bool Add(JC_Homework_NoPost model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into JC_Homework_NoPost(");
			stringBuilder.Append("ID,ColumnId,ColumnPath,GradeId,ClassId,HomeworkID,UserID,CreateTime,Remark)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@ID,@ColumnId,@ColumnPath,@GradeId,@ClassId,@HomeworkID,@UserID,@CreateTime,@Remark)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
				new SqlParameter("@GradeId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@HomeworkID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@Remark", SqlDbType.NVarChar, -1)
			};
			array[0].Value = model.ID;
			array[1].Value = model.ColumnId;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.GradeId;
			array[4].Value = model.ClassId;
			array[5].Value = model.HomeworkID;
			array[6].Value = model.UserID;
			array[7].Value = model.CreateTime;
			array[8].Value = model.Remark;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060003D6 RID: 982 RVA: 0x00036A74 File Offset: 0x00034C74
		public bool Update(JC_Homework_NoPost model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update JC_Homework_NoPost set ");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("GradeId=@GradeId,");
			stringBuilder.Append("ClassId=@ClassId,");
			stringBuilder.Append("HomeworkID=@HomeworkID,");
			stringBuilder.Append("UserID=@UserID,");
			stringBuilder.Append("CreateTime=@CreateTime,");
			stringBuilder.Append("Remark=@Remark");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
				new SqlParameter("@GradeId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@HomeworkID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@Remark", SqlDbType.NVarChar, -1),
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.ColumnId;
			array[1].Value = model.ColumnPath;
			array[2].Value = model.GradeId;
			array[3].Value = model.ClassId;
			array[4].Value = model.HomeworkID;
			array[5].Value = model.UserID;
			array[6].Value = model.CreateTime;
			array[7].Value = model.Remark;
			array[8].Value = model.ID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060003D7 RID: 983 RVA: 0x00036C6C File Offset: 0x00034E6C
		public bool DeleteList(string IDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from JC_Homework_NoPost ");
			stringBuilder.Append(" where ID in (" + IDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x060003D8 RID: 984 RVA: 0x00036CC4 File Offset: 0x00034EC4
		public JC_Homework_NoPost GetModel(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 ID,ColumnId,ColumnPath,GradeId,ClassId,HomeworkID,UserID,CreateTime,Remark from JC_Homework_NoPost ");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			JC_Homework_NoPost jc_Homework_NoPost = new JC_Homework_NoPost();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			bool flag = dataSet.Tables[0].Rows.Count > 0;
			JC_Homework_NoPost result;
			if (flag)
			{
				result = this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x060003D9 RID: 985 RVA: 0x00036D74 File Offset: 0x00034F74
		public JC_Homework_NoPost DataRowToModel(DataRow row)
		{
			JC_Homework_NoPost jc_Homework_NoPost = new JC_Homework_NoPost();
			bool flag = row != null;
			if (flag)
			{
				bool flag2 = row["ID"] != null && row["ID"].ToString() != "";
				if (flag2)
				{
					jc_Homework_NoPost.ID = new Guid(row["ID"].ToString());
				}
				bool flag3 = row["ColumnId"] != null && row["ColumnId"].ToString() != "";
				if (flag3)
				{
					jc_Homework_NoPost.ColumnId = int.Parse(row["ColumnId"].ToString());
				}
				bool flag4 = row["ColumnPath"] != null;
				if (flag4)
				{
					jc_Homework_NoPost.ColumnPath = row["ColumnPath"].ToString();
				}
				bool flag5 = row["GradeId"] != null && row["GradeId"].ToString() != "";
				if (flag5)
				{
					jc_Homework_NoPost.GradeId = new Guid(row["GradeId"].ToString());
				}
				bool flag6 = row["ClassId"] != null && row["ClassId"].ToString() != "";
				if (flag6)
				{
					jc_Homework_NoPost.ClassId = new Guid(row["ClassId"].ToString());
				}
				bool flag7 = row["HomeworkID"] != null && row["HomeworkID"].ToString() != "";
				if (flag7)
				{
					jc_Homework_NoPost.HomeworkID = new Guid(row["HomeworkID"].ToString());
				}
				bool flag8 = row["UserID"] != null && row["UserID"].ToString() != "";
				if (flag8)
				{
					jc_Homework_NoPost.UserID = new Guid(row["UserID"].ToString());
				}
				bool flag9 = row["CreateTime"] != null && row["CreateTime"].ToString() != "";
				if (flag9)
				{
					jc_Homework_NoPost.CreateTime = DateTime.Parse(row["CreateTime"].ToString());
				}
				bool flag10 = row["Remark"] != null;
				if (flag10)
				{
					jc_Homework_NoPost.Remark = row["Remark"].ToString();
				}
			}
			return jc_Homework_NoPost;
		}

		// Token: 0x060003DA RID: 986 RVA: 0x00037014 File Offset: 0x00035214
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ID,ColumnId,ColumnPath,GradeId,ClassId,HomeworkID,UserID,CreateTime,Remark ");
			stringBuilder.Append(" FROM JC_Homework_NoPost ");
			bool flag = strWhere.Trim() != "";
			if (flag)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060003DB RID: 987 RVA: 0x00037078 File Offset: 0x00035278
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			bool flag = Top > 0;
			if (flag)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" ID,ColumnId,ColumnPath,GradeId,ClassId,HomeworkID,UserID,CreateTime,Remark ");
			stringBuilder.Append(" FROM JC_Homework_NoPost ");
			bool flag2 = strWhere.Trim() != "";
			if (flag2)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060003DC RID: 988 RVA: 0x0003711C File Offset: 0x0003531C
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM JC_Homework_NoPost ");
			bool flag = strWhere.Trim() != "";
			if (flag)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), null);
			bool flag2 = single == null;
			int result;
			if (flag2)
			{
				result = 0;
			}
			else
			{
				result = Convert.ToInt32(single);
			}
			return result;
		}

		// Token: 0x060003DD RID: 989 RVA: 0x0003718C File Offset: 0x0003538C
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SELECT * FROM ( ");
			stringBuilder.Append(" SELECT ROW_NUMBER() OVER (");
			bool flag = !string.IsNullOrEmpty(orderby.Trim());
			if (flag)
			{
				stringBuilder.Append("order by T." + orderby);
			}
			else
			{
				stringBuilder.Append("order by T.ID desc");
			}
			stringBuilder.Append(")AS Row, T.*  from JC_Homework_NoPost T ");
			bool flag2 = !string.IsNullOrEmpty(strWhere.Trim());
			if (flag2)
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060003DE RID: 990 RVA: 0x00037258 File Offset: 0x00035458
		public int GetRecordCount(string table, string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM (SELECT a.UserID from " + table + " ");
			bool flag = strWhere.Trim() != "";
			if (flag)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" ) tt");
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), null);
			bool flag2 = single == null;
			int result;
			if (flag2)
			{
				result = 0;
			}
			else
			{
				result = Convert.ToInt32(single);
			}
			return result;
		}

		// Token: 0x060003DF RID: 991 RVA: 0x000372E0 File Offset: 0x000354E0
		public DataSet GetListByPage(string fileName, string tabName, string strWhere, string orderby, int startIndex, int endIndex)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SELECT * FROM ( ");
			stringBuilder.Append(" SELECT ROW_NUMBER() OVER (");
			bool flag = !string.IsNullOrEmpty(orderby.Trim());
			if (flag)
			{
				stringBuilder.Append("order by  " + orderby);
			}
			else
			{
				stringBuilder.Append("order by  a.UserId desc");
			}
			stringBuilder.Append(string.Concat(new string[]
			{
				")AS Row, ",
				fileName,
				"  from ",
				tabName,
				"  "
			}));
			bool flag2 = !string.IsNullOrEmpty(strWhere.Trim());
			if (flag2)
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060003E0 RID: 992 RVA: 0x000373D4 File Offset: 0x000355D4
		public DataSet ExecelOut(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(" select 学生编号,学生姓名,学生班级,性别,未交次数 from (");
			stringBuilder.Append("select  a.UserID,e.StudentCode '学生编号',e.StudentName '学生姓名',f.ClassName '学生班级',case e.Sex WHEN '1' THEN '男' WHEN '2' THEN '女' end AS '性别' ,COUNT(1) '未交次数' FROM ");
			stringBuilder.Append(" dbo.JC_Homework_NoPost a LEFT JOIN dbo.JC_Homeworks b ON a.HomeworkID=b.ID  LEFT JOIN dbo.Site_Dictionary c ON b.SubjectCode=c.DictValue LEFT JOIN dbo.JC_Subjects d ON b.SubjectCode=d.SubjectCode AND b.ClassID=d.ClassID LEFT JOIN dbo.JC_StudentInfos e ON a.UserID=e.ID LEFT JOIN dbo.JC_ClassInfos f ON a.ClassID=f.ID");
			bool flag = strWhere.Trim() != "";
			if (flag)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append("  GROUP BY a.UserID,e.StudentCode,e.StudentName,e.Sex,f.ClassName) t order by 学生班级");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060003E1 RID: 993 RVA: 0x00037450 File Offset: 0x00035650
		public bool Delete(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from JC_Homework_NoPost ");
			stringBuilder.Append(" where HomeworkID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060003E2 RID: 994 RVA: 0x000374C8 File Offset: 0x000356C8
		public DataSet GetSubjectPostNum(string fileName, string strWhere, string groupby)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(" SELECT " + fileName + " FROM dbo.JC_Homework_NoPost a ");
			stringBuilder.Append(" LEFT JOIN dbo.JC_Homeworks b ON a.HomeworkID=b.ID ");
			stringBuilder.Append(" LEFT JOIN dbo.Site_Dictionary c ON b.SubjectCode=c.DictValue    ");
			stringBuilder.Append(" LEFT JOIN dbo.JC_Subjects d ON b.SubjectCode=d.SubjectCode AND b.ClassID=d.ClassID");
			stringBuilder.Append(" LEFT JOIN dbo.JC_StudentInfos e ON a.UserID=e.ID");
			bool flag = strWhere.Trim() != "";
			if (flag)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" GROUP BY " + groupby);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}
	}
}
