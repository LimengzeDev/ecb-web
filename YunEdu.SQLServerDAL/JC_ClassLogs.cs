using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YunEdu.DBUtility;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.SQLServerDAL
{
	// Token: 0x0200000C RID: 12
	public class JC_ClassLogs : IJC_ClassLogs
	{
		// Token: 0x0600009B RID: 155 RVA: 0x0000B0C4 File Offset: 0x000092C4
		public bool Exists(Guid ID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			int num2;
			int num = DbHelperSQL.RunProcedure("UP_JC_ClassLogs_Exists", array, out num2, null);
			return num == 1;
		}

		// Token: 0x0600009C RID: 156 RVA: 0x0000B128 File Offset: 0x00009328
		public bool Add(JC_ClassLogs model)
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
				new SqlParameter("@LogTime", SqlDbType.DateTime),
				new SqlParameter("@TypeCode", SqlDbType.NVarChar, 10),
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
			array[8].Value = model.LogTime;
			array[9].Value = model.TypeCode;
			array[10].Value = model.Contents;
			array[11].Value = model.SchoolYear;
			int num;
			DbHelperSQL.RunProcedure("UP_JC_ClassLogs_ADD", array, out num, null);
			return num > 0;
		}

		// Token: 0x0600009D RID: 157 RVA: 0x0000B310 File Offset: 0x00009510
		public bool Update(JC_ClassLogs model)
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
				new SqlParameter("@LogTime", SqlDbType.DateTime),
				new SqlParameter("@TypeCode", SqlDbType.NVarChar, 10),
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
			array[8].Value = model.LogTime;
			array[9].Value = model.TypeCode;
			array[10].Value = model.Contents;
			array[11].Value = model.SchoolYear;
			DbHelperSQL.RunProcedure("UP_JC_ClassLogs_Update", array, out num, null);
			return num > 0;
		}

		// Token: 0x0600009E RID: 158 RVA: 0x0000B4FC File Offset: 0x000096FC
		public bool Delete(Guid ID)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			DbHelperSQL.RunProcedure("UP_JC_ClassLogs_Delete", array, out num, null);
			return num > 0;
		}

		// Token: 0x0600009F RID: 159 RVA: 0x0000B55C File Offset: 0x0000975C
		public bool DeleteList(string IDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from JC_ClassLogs ");
			stringBuilder.Append(" where ID in (" + IDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x060000A0 RID: 160 RVA: 0x0000B5B8 File Offset: 0x000097B8
		public JC_ClassLogs GetModel(Guid ID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			JC_ClassLogs jc_ClassLogs = new JC_ClassLogs();
			DataSet dataSet = DbHelperSQL.RunProcedure("UP_JC_ClassLogs_GetModel", array, "ds", null);
			JC_ClassLogs result;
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

		// Token: 0x060000A1 RID: 161 RVA: 0x0000B654 File Offset: 0x00009854
		public JC_ClassLogs DataRowToModel(DataRow row)
		{
			JC_ClassLogs jc_ClassLogs = new JC_ClassLogs();
			if (row != null)
			{
				if (row["ID"] != null && row["ID"].ToString() != "")
				{
					jc_ClassLogs.ID = new Guid(row["ID"].ToString());
				}
				if (row["SchoolColumnID"] != null && row["SchoolColumnID"].ToString() != "")
				{
					jc_ClassLogs.SchoolColumnID = new int?(int.Parse(row["SchoolColumnID"].ToString()));
				}
				if (row["SchoolColumnPath"] != null)
				{
					jc_ClassLogs.SchoolColumnPath = row["SchoolColumnPath"].ToString();
				}
				if (row["TermId"] != null && row["TermId"].ToString() != "")
				{
					jc_ClassLogs.TermId = new Guid(row["TermId"].ToString());
				}
				if (row["GradeId"] != null && row["GradeId"].ToString() != "")
				{
					jc_ClassLogs.GradeId = new Guid(row["GradeId"].ToString());
				}
				if (row["ClassId"] != null && row["ClassId"].ToString() != "")
				{
					jc_ClassLogs.ClassId = new Guid(row["ClassId"].ToString());
				}
				if (row["StudentId"] != null && row["StudentId"].ToString() != "")
				{
					jc_ClassLogs.StudentId = new Guid(row["StudentId"].ToString());
				}
				if (row["TeacherId"] != null && row["TeacherId"].ToString() != "")
				{
					jc_ClassLogs.TeacherId = new Guid(row["TeacherId"].ToString());
				}
				if (row["LogTime"] != null && row["LogTime"].ToString() != "")
				{
					jc_ClassLogs.LogTime = new DateTime?(DateTime.Parse(row["LogTime"].ToString()));
				}
				if (row["TypeCode"] != null)
				{
					jc_ClassLogs.TypeCode = row["TypeCode"].ToString();
				}
				if (row["Contents"] != null)
				{
					jc_ClassLogs.Contents = row["Contents"].ToString();
				}
				if (row["SchoolYear"] != null)
				{
					jc_ClassLogs.SchoolYear = row["SchoolYear"].ToString();
				}
			}
			return jc_ClassLogs;
		}

		// Token: 0x060000A2 RID: 162 RVA: 0x0000B9B0 File Offset: 0x00009BB0
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ID,SchoolColumnID,SchoolColumnPath,TermId,GradeId,ClassId,StudentId,TeacherId,LogTime,TypeCode,Contents,SchoolYear ");
			stringBuilder.Append(" FROM JC_ClassLogs ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060000A3 RID: 163 RVA: 0x0000BA18 File Offset: 0x00009C18
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" ID,SchoolColumnID,SchoolColumnPath,TermId,GradeId,ClassId,StudentId,TeacherId,LogTime,TypeCode,Contents,SchoolYear ");
			stringBuilder.Append(" FROM JC_ClassLogs ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060000A4 RID: 164 RVA: 0x0000BAC4 File Offset: 0x00009CC4
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM JC_ClassLogs ");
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

		// Token: 0x060000A5 RID: 165 RVA: 0x0000BB38 File Offset: 0x00009D38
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
			stringBuilder.Append(")AS Row, T.*  from JC_ClassLogs T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}
	}
}
