using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ECB.PC.Model;
using YunEdu.DBUtility;

namespace ECB.PC.BLL
{
	// Token: 0x02000026 RID: 38
	public class ecb_Praise
	{
		// Token: 0x060001ED RID: 493 RVA: 0x0001C9EC File Offset: 0x0001ABEC
		public bool Exists(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from ecb_Praise");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x060001EE RID: 494 RVA: 0x0001CA50 File Offset: 0x0001AC50
		public bool Add(ecb_Praise model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into ecb_Praise(");
			stringBuilder.Append("ID,ColumnId,ColumnPath,TypeId,PraiseLevel,StudentId,PraiseDesc,ImgPath,ClassId,GradeId,TermId,CreateUserId,CreateTime)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@ID,@ColumnId,@ColumnPath,@TypeId,@PraiseLevel,@StudentId,@PraiseDesc,@ImgPath,@ClassId,@GradeId,@TermId,@CreateUserId,@CreateTime)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 255),
				new SqlParameter("@TypeId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@PraiseLevel", SqlDbType.Int, 4),
				new SqlParameter("@StudentId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@PraiseDesc", SqlDbType.NVarChar, -1),
				new SqlParameter("@ImgPath", SqlDbType.NVarChar, -1),
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@GradeId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@TermId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateTime", SqlDbType.DateTime)
			};
			array[0].Value = model.ID;
			array[1].Value = model.ColumnId;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.TypeId;
			array[4].Value = model.PraiseLevel;
			array[5].Value = model.StudentId;
			array[6].Value = model.PraiseDesc;
			array[7].Value = model.ImgPath;
			array[8].Value = model.ClassId;
			array[9].Value = model.GradeId;
			array[10].Value = model.TermId;
			array[11].Value = model.CreateUserId;
			array[12].Value = model.CreateTime;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060001EF RID: 495 RVA: 0x0001CC94 File Offset: 0x0001AE94
		public bool Update(ecb_Praise model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update ecb_Praise set ");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("TypeId=@TypeId,");
			stringBuilder.Append("PraiseLevel=@PraiseLevel,");
			stringBuilder.Append("StudentId=@StudentId,");
			stringBuilder.Append("PraiseDesc=@PraiseDesc,");
			stringBuilder.Append("ImgPath=@ImgPath,");
			stringBuilder.Append("ClassId=@ClassId,");
			stringBuilder.Append("GradeId=@GradeId,");
			stringBuilder.Append("TermId=@TermId,");
			stringBuilder.Append("CreateUserId=@CreateUserId,");
			stringBuilder.Append("CreateTime=@CreateTime");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 255),
				new SqlParameter("@TypeId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@PraiseLevel", SqlDbType.Int, 4),
				new SqlParameter("@StudentId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@PraiseDesc", SqlDbType.NVarChar, -1),
				new SqlParameter("@ImgPath", SqlDbType.NVarChar, -1),
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@GradeId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@TermId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.ColumnId;
			array[1].Value = model.ColumnPath;
			array[2].Value = model.TypeId;
			array[3].Value = model.PraiseLevel;
			array[4].Value = model.StudentId;
			array[5].Value = model.PraiseDesc;
			array[6].Value = model.ImgPath;
			array[7].Value = model.ClassId;
			array[8].Value = model.GradeId;
			array[9].Value = model.TermId;
			array[10].Value = model.CreateUserId;
			array[11].Value = model.CreateTime;
			array[12].Value = model.ID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060001F0 RID: 496 RVA: 0x0001CF50 File Offset: 0x0001B150
		public bool Delete(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_Praise ");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060001F1 RID: 497 RVA: 0x0001CFC8 File Offset: 0x0001B1C8
		public bool DeleteList(string IDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_Praise ");
			stringBuilder.Append(" where ID in (" + IDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x060001F2 RID: 498 RVA: 0x0001D020 File Offset: 0x0001B220
		public ecb_Praise GetModel(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 ID,ColumnId,ColumnPath,TypeId,PraiseLevel,StudentId,PraiseDesc,ImgPath,ClassId,GradeId,TermId,CreateUserId,CreateTime from ecb_Praise ");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			ecb_Praise ecb_Praise = new ecb_Praise();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			bool flag = dataSet.Tables[0].Rows.Count > 0;
			ecb_Praise result;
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

		// Token: 0x060001F3 RID: 499 RVA: 0x0001D0D0 File Offset: 0x0001B2D0
		public ecb_Praise DataRowToModel(DataRow row)
		{
			ecb_Praise ecb_Praise = new ecb_Praise();
			bool flag = row != null;
			if (flag)
			{
				bool flag2 = row["ID"] != null && row["ID"].ToString() != "";
				if (flag2)
				{
					ecb_Praise.ID = new Guid(row["ID"].ToString());
				}
				bool flag3 = row["ColumnId"] != null && row["ColumnId"].ToString() != "";
				if (flag3)
				{
					ecb_Praise.ColumnId = int.Parse(row["ColumnId"].ToString());
				}
				bool flag4 = row["ColumnPath"] != null;
				if (flag4)
				{
					ecb_Praise.ColumnPath = row["ColumnPath"].ToString();
				}
				bool flag5 = row["TypeId"] != null && row["TypeId"].ToString() != "";
				if (flag5)
				{
					ecb_Praise.TypeId = new Guid(row["TypeId"].ToString());
				}
				bool flag6 = row["PraiseLevel"] != null && row["PraiseLevel"].ToString() != "";
				if (flag6)
				{
					ecb_Praise.PraiseLevel = int.Parse(row["PraiseLevel"].ToString());
				}
				bool flag7 = row["StudentId"] != null && row["StudentId"].ToString() != "";
				if (flag7)
				{
					ecb_Praise.StudentId = new Guid(row["StudentId"].ToString());
				}
				bool flag8 = row["PraiseDesc"] != null;
				if (flag8)
				{
					ecb_Praise.PraiseDesc = row["PraiseDesc"].ToString();
				}
				bool flag9 = row["ImgPath"] != null;
				if (flag9)
				{
					ecb_Praise.ImgPath = row["ImgPath"].ToString();
				}
				bool flag10 = row["ClassId"] != null && row["ClassId"].ToString() != "";
				if (flag10)
				{
					ecb_Praise.ClassId = new Guid(row["ClassId"].ToString());
				}
				bool flag11 = row["GradeId"] != null && row["GradeId"].ToString() != "";
				if (flag11)
				{
					ecb_Praise.GradeId = new Guid(row["GradeId"].ToString());
				}
				bool flag12 = row["TermId"] != null && row["TermId"].ToString() != "";
				if (flag12)
				{
					ecb_Praise.TermId = new Guid(row["TermId"].ToString());
				}
				bool flag13 = row["CreateUserId"] != null && row["CreateUserId"].ToString() != "";
				if (flag13)
				{
					ecb_Praise.CreateUserId = new Guid(row["CreateUserId"].ToString());
				}
				bool flag14 = row["CreateTime"] != null && row["CreateTime"].ToString() != "";
				if (flag14)
				{
					ecb_Praise.CreateTime = DateTime.Parse(row["CreateTime"].ToString());
				}
			}
			return ecb_Praise;
		}

		// Token: 0x060001F4 RID: 500 RVA: 0x0001D488 File Offset: 0x0001B688
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ID,ColumnId,ColumnPath,TypeId,PraiseLevel,StudentId,PraiseDesc,ImgPath,ClassId,GradeId,TermId,CreateUserId,CreateTime ");
			stringBuilder.Append(" FROM ecb_Praise ");
			bool flag = strWhere.Trim() != "";
			if (flag)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060001F5 RID: 501 RVA: 0x0001D4EC File Offset: 0x0001B6EC
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			bool flag = Top > 0;
			if (flag)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" ID,ColumnId,ColumnPath,TypeId,PraiseLevel,StudentId,PraiseDesc,ImgPath,ClassId,GradeId,TermId,CreateUserId,CreateTime ");
			stringBuilder.Append(" FROM ecb_Praise ");
			bool flag2 = strWhere.Trim() != "";
			if (flag2)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060001F6 RID: 502 RVA: 0x0001D590 File Offset: 0x0001B790
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM ecb_Praise ");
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

		// Token: 0x060001F7 RID: 503 RVA: 0x0001D600 File Offset: 0x0001B800
		public int GetRecordCount(string file, string table, string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(string.Concat(new string[]
			{
				"select count(1) FROM (SELECT ",
				file,
				" from ",
				table,
				" "
			}));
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

		// Token: 0x060001F8 RID: 504 RVA: 0x0001D6A4 File Offset: 0x0001B8A4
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
				stringBuilder.Append("order by  a.Id desc");
			}
			stringBuilder.Append(string.Concat(new string[]
			{
				" )AS Row, ",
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

		// Token: 0x060001F9 RID: 505 RVA: 0x0001D798 File Offset: 0x0001B998
		public DataSet GetClassPraise(string timeWhere, string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SELECT  ISNULL(CAST(((SELECT COUNT(StudentId) FROM dbo.ecb_Praise WHERE ClassId=a.id)*1.0 /NULLIF((SELECT COUNT(a.ID)  FROM dbo.JC_StudentInfos a LEFT JOIN dbo.JC_GradeInfos b ON a.GradeID=b.ID AND a.ColumnId=b.SchoolColumnId WHERE a.GradeID='2EF9A6ED-DAFF-43E1-8B26-83AE3A0C8391'),0) )*100 AS decimal(18, 2)),0) as pers ,");
			stringBuilder.Append("a.ID,b.GradeName,a.ClassName+':'+CAST((SELECT COUNT(StudentId) FROM dbo.ecb_Praise WHERE ClassId=a.id) AS NVARCHAR(50)) +'人'  AS  name FROM dbo.JC_ClassInfos a LEFT JOIN dbo.JC_GradeInfos b ON a.GradeId=b.ID");
			bool flag = strWhere.Trim() != "";
			if (flag)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" GROUP BY a.ID,b.GradeName,a.ClassName ");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060001FA RID: 506 RVA: 0x0001D808 File Offset: 0x0001BA08
		public DataSet GetClassPraiseC(string timeWhere, string strWhere, Guid gradeId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SELECT a.ClassName name,(SELECT COUNT( DISTINCT StudentId) FROM dbo.ecb_Praise WHERE ClassId=a.id " + timeWhere + ") stuNum,");
			stringBuilder.Append(" (SELECT COUNT(StudentId) FROM dbo.ecb_Praise WHERE ClassId=a.id " + timeWhere + ") praiseNUm,");
			stringBuilder.Append(" ISNULL(CAST(((SELECT COUNT(DISTINCT StudentId) FROM dbo.ecb_Praise WHERE ClassId=a.id " + timeWhere + ")*1.0 /");
			stringBuilder.Append(" NULLIF((SELECT COUNT(ID)  FROM dbo.JC_StudentInfos where  ClassID=a.ID),0) )*100 AS decimal(18, 2)),0) as pers,");
			stringBuilder.Append(" a.ID FROM dbo.JC_ClassInfos a LEFT JOIN dbo.JC_GradeInfos b ON a.GradeId=b.ID");
			bool flag = strWhere.Trim() != "";
			if (flag)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" GROUP BY a.ID,b.GradeName,a.ClassName,a.OrderId order by a.OrderId ");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060001FB RID: 507 RVA: 0x0001D8C0 File Offset: 0x0001BAC0
		public DataSet GetGradePraiseC(string timeWhere, string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SELECT a.GradeName name,(SELECT COUNT(DISTINCT StudentId) FROM dbo.ecb_Praise WHERE GradeId=a.ID " + timeWhere + " ) AS stuNum,");
			stringBuilder.Append(" (SELECT COUNT(StudentId) FROM dbo.ecb_Praise WHERE GradeId=a.ID " + timeWhere + ") praiseNum,");
			stringBuilder.Append(" ISNULL(CAST(((SELECT COUNT(DISTINCT StudentId) FROM dbo.ecb_Praise WHERE GradeId=a.ID " + timeWhere + ")*1.0 /");
			stringBuilder.Append(" NULLIF((SELECT COUNT(ID)  FROM dbo.JC_StudentInfos where  GradeID=a.ID),0))*100 AS decimal(18, 2)),0) as pers,");
			stringBuilder.Append(" a.ID FROM dbo.JC_GradeInfos a ");
			bool flag = strWhere.Trim() != "";
			if (flag)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" GROUP BY a.ID,a.GradeName,a.OrderId order by a.OrderId ");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}
	}
}
