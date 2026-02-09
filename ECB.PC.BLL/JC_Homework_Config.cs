using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ECB.PC.Model;
using YunEdu.DBUtility;

namespace ECB.PC.BLL
{
	// Token: 0x02000047 RID: 71
	public class JC_Homework_Config
	{
		// Token: 0x060003C5 RID: 965 RVA: 0x00035B98 File Offset: 0x00033D98
		public bool Exists(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from JC_Homework_Config");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x060003C6 RID: 966 RVA: 0x00035BFC File Offset: 0x00033DFC
		public bool Add(JC_Homework_Config model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into JC_Homework_Config(");
			stringBuilder.Append("ID,ColumnId,ColumnPath,GradeId,ClassId,UserId,SubjectCode,Type,LastEditor,LastEditTime)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@ID,@ColumnId,@ColumnPath,@GradeId,@ClassId,@UserId,@SubjectCode,@Type,@LastEditor,@LastEditTime)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 255),
				new SqlParameter("@GradeId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SubjectCode", SqlDbType.NVarChar, 2),
				new SqlParameter("@Type", SqlDbType.Int, 4),
				new SqlParameter("@LastEditor", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@LastEditTime", SqlDbType.DateTime)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.ColumnId;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.GradeId;
			array[4].Value = model.ClassId;
			array[5].Value = model.UserId;
			array[6].Value = model.SubjectCode;
			array[7].Value = model.Type;
			array[8].Value = model.LastEditor;
			array[9].Value = model.LastEditTime;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060003C7 RID: 967 RVA: 0x00035DD0 File Offset: 0x00033FD0
		public bool Update(JC_Homework_Config model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update JC_Homework_Config set ");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("GradeId=@GradeId,");
			stringBuilder.Append("ClassId=@ClassId,");
			stringBuilder.Append("UserId=@UserId,");
			stringBuilder.Append("SubjectCode=@SubjectCode,");
			stringBuilder.Append("Type=@Type,");
			stringBuilder.Append("LastEditor=@LastEditor,");
			stringBuilder.Append("LastEditTime=@LastEditTime");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 255),
				new SqlParameter("@GradeId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SubjectCode", SqlDbType.NVarChar, 2),
				new SqlParameter("@Type", SqlDbType.Int, 4),
				new SqlParameter("@LastEditor", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@LastEditTime", SqlDbType.DateTime),
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.ColumnId;
			array[1].Value = model.ColumnPath;
			array[2].Value = model.GradeId;
			array[3].Value = model.ClassId;
			array[4].Value = model.UserId;
			array[5].Value = model.SubjectCode;
			array[6].Value = model.Type;
			array[7].Value = model.LastEditor;
			array[8].Value = model.LastEditTime;
			array[9].Value = model.ID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060003C8 RID: 968 RVA: 0x00035FFC File Offset: 0x000341FC
		public bool Delete(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from JC_Homework_Config ");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060003C9 RID: 969 RVA: 0x00036074 File Offset: 0x00034274
		public bool DeleteList(string IDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from JC_Homework_Config ");
			stringBuilder.Append(" where ID in (" + IDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x060003CA RID: 970 RVA: 0x000360CC File Offset: 0x000342CC
		public JC_Homework_Config GetModel(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 ID,ColumnId,ColumnPath,GradeId,ClassId,UserId,SubjectCode,Type,LastEditor,LastEditTime from JC_Homework_Config ");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			JC_Homework_Config jc_Homework_Config = new JC_Homework_Config();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			bool flag = dataSet.Tables[0].Rows.Count > 0;
			JC_Homework_Config result;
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

		// Token: 0x060003CB RID: 971 RVA: 0x0003617C File Offset: 0x0003437C
		public JC_Homework_Config DataRowToModel(DataRow row)
		{
			JC_Homework_Config jc_Homework_Config = new JC_Homework_Config();
			bool flag = row != null;
			if (flag)
			{
				bool flag2 = row["ID"] != null && row["ID"].ToString() != "";
				if (flag2)
				{
					jc_Homework_Config.ID = new Guid(row["ID"].ToString());
				}
				bool flag3 = row["ColumnId"] != null && row["ColumnId"].ToString() != "";
				if (flag3)
				{
					jc_Homework_Config.ColumnId = int.Parse(row["ColumnId"].ToString());
				}
				bool flag4 = row["ColumnPath"] != null;
				if (flag4)
				{
					jc_Homework_Config.ColumnPath = row["ColumnPath"].ToString();
				}
				bool flag5 = row["GradeId"] != null && row["GradeId"].ToString() != "";
				if (flag5)
				{
					jc_Homework_Config.GradeId = new Guid(row["GradeId"].ToString());
				}
				bool flag6 = row["ClassId"] != null && row["ClassId"].ToString() != "";
				if (flag6)
				{
					jc_Homework_Config.ClassId = new Guid(row["ClassId"].ToString());
				}
				bool flag7 = row["UserId"] != null && row["UserId"].ToString() != "";
				if (flag7)
				{
					jc_Homework_Config.UserId = new Guid(row["UserId"].ToString());
				}
				bool flag8 = row["SubjectCode"] != null;
				if (flag8)
				{
					jc_Homework_Config.SubjectCode = row["SubjectCode"].ToString();
				}
				bool flag9 = row["Type"] != null && row["Type"].ToString() != "";
				if (flag9)
				{
					jc_Homework_Config.Type = int.Parse(row["Type"].ToString());
				}
				bool flag10 = row["LastEditor"] != null && row["LastEditor"].ToString() != "";
				if (flag10)
				{
					jc_Homework_Config.LastEditor = new Guid(row["LastEditor"].ToString());
				}
				bool flag11 = row["LastEditTime"] != null && row["LastEditTime"].ToString() != "";
				if (flag11)
				{
					jc_Homework_Config.LastEditTime = DateTime.Parse(row["LastEditTime"].ToString());
				}
			}
			return jc_Homework_Config;
		}

		// Token: 0x060003CC RID: 972 RVA: 0x0003646C File Offset: 0x0003466C
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ID,ColumnId,ColumnPath,GradeId,ClassId,UserId,SubjectCode,Type,LastEditor,LastEditTime ");
			stringBuilder.Append(" FROM JC_Homework_Config ");
			bool flag = strWhere.Trim() != "";
			if (flag)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060003CD RID: 973 RVA: 0x000364D0 File Offset: 0x000346D0
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			bool flag = Top > 0;
			if (flag)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" ID,ColumnId,ColumnPath,GradeId,ClassId,UserId,SubjectCode,Type,LastEditor,LastEditTime ");
			stringBuilder.Append(" FROM JC_Homework_Config ");
			bool flag2 = strWhere.Trim() != "";
			if (flag2)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060003CE RID: 974 RVA: 0x00036574 File Offset: 0x00034774
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM JC_Homework_Config ");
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

		// Token: 0x060003CF RID: 975 RVA: 0x000365E4 File Offset: 0x000347E4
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
			stringBuilder.Append(")AS Row, T.*  from JC_Homework_Config T ");
			bool flag2 = !string.IsNullOrEmpty(strWhere.Trim());
			if (flag2)
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060003D0 RID: 976 RVA: 0x000366B0 File Offset: 0x000348B0
		public DataSet GetList(string fileName, string tabName, string strWhere, string orderName)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  " + fileName);
			stringBuilder.Append("  FROM  " + tabName);
			bool flag = strWhere.Trim() != "";
			if (flag)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			bool flag2 = orderName.Trim() != "";
			if (flag2)
			{
				stringBuilder.Append(" ORDER BY  " + orderName);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060003D1 RID: 977 RVA: 0x0003674C File Offset: 0x0003494C
		public DataSet GetStudentList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select a.*,StudentName ");
			stringBuilder.Append(" FROM dbo.JC_Homework_Config a LEFT JOIN dbo.JC_StudentInfos b ON a.UserId=b.ID ");
			bool flag = strWhere.Trim() != "";
			if (flag)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060003D2 RID: 978 RVA: 0x000367B0 File Offset: 0x000349B0
		public bool Delete(Guid ClassId, string SubjectCode, int Type)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from JC_Homework_Config ");
			stringBuilder.Append(" where ClassId=@ClassId AND SubjectCode=@SubjectCode AND Type=@Type");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SubjectCode", SqlDbType.NVarChar, 2),
				new SqlParameter("@Type", SqlDbType.Int, 4)
			};
			array[0].Value = ClassId;
			array[1].Value = SubjectCode;
			array[2].Value = Type;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}
	}
}
