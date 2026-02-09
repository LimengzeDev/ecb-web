using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ECB.API.Common;
using ECB.API.Model;

namespace ECB.API.BLL
{
	// Token: 0x02000051 RID: 81
	public class JC_Homework_NoPost
	{
		// Token: 0x06000562 RID: 1378 RVA: 0x0004F2E8 File Offset: 0x0004D4E8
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

		// Token: 0x06000563 RID: 1379 RVA: 0x0004F350 File Offset: 0x0004D550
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

		// Token: 0x06000564 RID: 1380 RVA: 0x0004F510 File Offset: 0x0004D710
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

		// Token: 0x06000565 RID: 1381 RVA: 0x0004F718 File Offset: 0x0004D918
		public bool Delete(Guid HomeworkID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from JC_Homework_NoPost ");
			stringBuilder.Append(" where HomeworkID=@HomeworkID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@HomeworkID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = HomeworkID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000566 RID: 1382 RVA: 0x0004F798 File Offset: 0x0004D998
		public bool DeleteList(string IDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from JC_Homework_NoPost ");
			stringBuilder.Append(" where ID in (" + IDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000567 RID: 1383 RVA: 0x0004F7F4 File Offset: 0x0004D9F4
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
			JC_Homework_NoPost result;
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

		// Token: 0x06000568 RID: 1384 RVA: 0x0004F8AC File Offset: 0x0004DAAC
		public JC_Homework_NoPost DataRowToModel(DataRow row)
		{
			JC_Homework_NoPost jc_Homework_NoPost = new JC_Homework_NoPost();
			if (row != null)
			{
				if (row["ID"] != null && row["ID"].ToString() != "")
				{
					jc_Homework_NoPost.ID = new Guid(row["ID"].ToString());
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					jc_Homework_NoPost.ColumnId = int.Parse(row["ColumnId"].ToString());
				}
				if (row["ColumnPath"] != null)
				{
					jc_Homework_NoPost.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["GradeId"] != null && row["GradeId"].ToString() != "")
				{
					jc_Homework_NoPost.GradeId = new Guid(row["GradeId"].ToString());
				}
				if (row["ClassId"] != null && row["ClassId"].ToString() != "")
				{
					jc_Homework_NoPost.ClassId = new Guid(row["ClassId"].ToString());
				}
				if (row["HomeworkID"] != null && row["HomeworkID"].ToString() != "")
				{
					jc_Homework_NoPost.HomeworkID = new Guid(row["HomeworkID"].ToString());
				}
				if (row["UserID"] != null && row["UserID"].ToString() != "")
				{
					jc_Homework_NoPost.UserID = new Guid(row["UserID"].ToString());
				}
				if (row["CreateTime"] != null && row["CreateTime"].ToString() != "")
				{
					jc_Homework_NoPost.CreateTime = DateTime.Parse(row["CreateTime"].ToString());
				}
				if (row["Remark"] != null)
				{
					jc_Homework_NoPost.Remark = row["Remark"].ToString();
				}
			}
			return jc_Homework_NoPost;
		}

		// Token: 0x06000569 RID: 1385 RVA: 0x0004FB58 File Offset: 0x0004DD58
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ID,ColumnId,ColumnPath,GradeId,ClassId,HomeworkID,UserID,CreateTime,Remark ");
			stringBuilder.Append(" FROM JC_Homework_NoPost ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600056A RID: 1386 RVA: 0x0004FBC0 File Offset: 0x0004DDC0
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" ID,ColumnId,ColumnPath,GradeId,ClassId,HomeworkID,UserID,CreateTime,Remark ");
			stringBuilder.Append(" FROM JC_Homework_NoPost ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600056B RID: 1387 RVA: 0x0004FC6C File Offset: 0x0004DE6C
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM JC_Homework_NoPost ");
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

		// Token: 0x0600056C RID: 1388 RVA: 0x0004FCE0 File Offset: 0x0004DEE0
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
			stringBuilder.Append(")AS Row, T.*  from JC_Homework_NoPost T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600056D RID: 1389 RVA: 0x0004FDA4 File Offset: 0x0004DFA4
		public int GetRecordCount(string table, string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM " + table + " ");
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

		// Token: 0x0600056E RID: 1390 RVA: 0x0004FE24 File Offset: 0x0004E024
		public DataSet GetListByPage(string fileName, string tabName, string strWhere, string orderby, int startIndex, int endIndex)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SELECT * FROM ( ");
			stringBuilder.Append(" SELECT ROW_NUMBER() OVER (");
			if (!string.IsNullOrEmpty(orderby.Trim()))
			{
				stringBuilder.Append("order by  " + orderby);
			}
			else
			{
				stringBuilder.Append("order by  UserId desc");
			}
			stringBuilder.Append(string.Concat(new string[]
			{
				")AS Row, ",
				fileName,
				"  from ",
				tabName,
				"  "
			}));
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600056F RID: 1391 RVA: 0x0004FF14 File Offset: 0x0004E114
		public int GetPostStatus(Guid StudentID, Guid HomeworkID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(" SELECT a.ID,a.Photo,a.StudentName,b.HomeworkID FROM JC_StudentInfos a LEFT JOIN JC_Homework_NoPost b ON a.ID = b.UserID ");
			stringBuilder.Append(" where  b.HomeworkID=@HomeworkID AND a.ID=@StudentID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@StudentID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@HomeworkID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = StudentID;
			array[1].Value = HomeworkID;
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			int result;
			if (dataSet != null && dataSet.Tables.Count > 0 && dataSet.Tables[0].Rows.Count > 0)
			{
				result = 1;
			}
			else
			{
				result = 0;
			}
			return result;
		}

		// Token: 0x06000570 RID: 1392 RVA: 0x0004FFE8 File Offset: 0x0004E1E8
		public string GetSubjectphoto(Guid ClassID, string SubjectCode)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SELECT b.Photo FROM JC_Subjects a inner join aspnet_Membership b on a.TeacherNo=b.UserName WHERE ClassID=@ClassID AND SubjectCode =@SubjectCode AND StatusCode =1");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ClassID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SubjectCode", SqlDbType.NVarChar, 50)
			};
			array[0].Value = ClassID;
			array[1].Value = SubjectCode;
			string result = "";
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			if (dataSet != null && dataSet.Tables.Count > 0 && dataSet.Tables[0].Rows.Count > 0)
			{
				result = dataSet.Tables[0].Rows[0]["Photo"].ToString();
			}
			return result;
		}
	}
}
