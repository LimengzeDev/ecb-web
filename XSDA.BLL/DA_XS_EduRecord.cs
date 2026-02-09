using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using XSDA.Model;
using YunEdu.DBUtility;

namespace XSDA.BLL
{
	// Token: 0x0200000C RID: 12
	public class DA_XS_EduRecord
	{
		// Token: 0x06000090 RID: 144 RVA: 0x00008CC0 File Offset: 0x00006EC0
		public bool Exists(Guid ID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			int num2;
			int num = DbHelperSQL.RunProcedure("UP_DA_XS_EduRecord_Exists", array, out num2, null);
			return num == 1;
		}

		// Token: 0x06000091 RID: 145 RVA: 0x00008D0C File Offset: 0x00006F0C
		public bool Add(DA_XS_EduRecord model)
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
				new SqlParameter("@WeekNum", SqlDbType.Int, 4),
				new SqlParameter("@Theme", SqlDbType.NVarChar, 100),
				new SqlParameter("@Description", SqlDbType.NVarChar, 255),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@CreatorUserId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.SchoolColumnId;
			array[2].Value = model.SchoolColumnPath;
			array[3].Value = model.SchoolYear;
			array[4].Value = model.TermId;
			array[5].Value = model.GradeId;
			array[6].Value = model.ClassId;
			array[7].Value = model.WeekNum;
			array[8].Value = model.Theme;
			array[9].Value = model.Description;
			array[10].Value = model.CreateTime;
			array[11].Value = model.CreatorUserId;
			int num;
			DbHelperSQL.RunProcedure("UP_DA_XS_EduRecord_ADD", array, out num, null);
			return num > 0;
		}

		// Token: 0x06000092 RID: 146 RVA: 0x00008ED8 File Offset: 0x000070D8
		public bool Update(DA_XS_EduRecord model)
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
				new SqlParameter("@WeekNum", SqlDbType.Int, 4),
				new SqlParameter("@Theme", SqlDbType.NVarChar, 100),
				new SqlParameter("@Description", SqlDbType.NVarChar, 255),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@CreatorUserId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.ID;
			array[1].Value = model.SchoolColumnId;
			array[2].Value = model.SchoolColumnPath;
			array[3].Value = model.SchoolYear;
			array[4].Value = model.TermId;
			array[5].Value = model.GradeId;
			array[6].Value = model.ClassId;
			array[7].Value = model.WeekNum;
			array[8].Value = model.Theme;
			array[9].Value = model.Description;
			array[10].Value = model.CreateTime;
			array[11].Value = model.CreatorUserId;
			DbHelperSQL.RunProcedure("UP_DA_XS_EduRecord_Update", array, out num, null);
			return num > 0;
		}

		// Token: 0x06000093 RID: 147 RVA: 0x000090A8 File Offset: 0x000072A8
		public bool Delete(Guid ID)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			DbHelperSQL.RunProcedure("UP_DA_XS_EduRecord_Delete", array, out num, null);
			return num > 0;
		}

		// Token: 0x06000094 RID: 148 RVA: 0x000090F8 File Offset: 0x000072F8
		public bool DeleteList(string IDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from DA_XS_EduRecord ");
			stringBuilder.Append(" where ID in (" + IDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000095 RID: 149 RVA: 0x00009144 File Offset: 0x00007344
		public DA_XS_EduRecord GetModel(Guid ID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			new DA_XS_EduRecord();
			DataSet dataSet = DbHelperSQL.RunProcedure("UP_DA_XS_EduRecord_GetModel", array, "ds", null);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			return null;
		}

		// Token: 0x06000096 RID: 150 RVA: 0x000091CC File Offset: 0x000073CC
		public DA_XS_EduRecord DataRowToModel(DataRow row)
		{
			DA_XS_EduRecord da_XS_EduRecord = new DA_XS_EduRecord();
			if (row != null)
			{
				if (row["ID"] != null && row["ID"].ToString() != "")
				{
					da_XS_EduRecord.ID = new Guid(row["ID"].ToString());
				}
				if (row["SchoolColumnId"] != null && row["SchoolColumnId"].ToString() != "")
				{
					da_XS_EduRecord.SchoolColumnId = new int?(int.Parse(row["SchoolColumnId"].ToString()));
				}
				if (row["SchoolColumnPath"] != null)
				{
					da_XS_EduRecord.SchoolColumnPath = row["SchoolColumnPath"].ToString();
				}
				if (row["SchoolYear"] != null)
				{
					da_XS_EduRecord.SchoolYear = row["SchoolYear"].ToString();
				}
				if (row["TermId"] != null && row["TermId"].ToString() != "")
				{
					da_XS_EduRecord.TermId = new Guid(row["TermId"].ToString());
				}
				if (row["GradeId"] != null && row["GradeId"].ToString() != "")
				{
					da_XS_EduRecord.GradeId = new Guid(row["GradeId"].ToString());
				}
				if (row["ClassId"] != null && row["ClassId"].ToString() != "")
				{
					da_XS_EduRecord.ClassId = new Guid(row["ClassId"].ToString());
				}
				if (row["WeekNum"] != null && row["WeekNum"].ToString() != "")
				{
					da_XS_EduRecord.WeekNum = new int?(int.Parse(row["WeekNum"].ToString()));
				}
				if (row["Theme"] != null)
				{
					da_XS_EduRecord.Theme = row["Theme"].ToString();
				}
				if (row["Description"] != null)
				{
					da_XS_EduRecord.Description = row["Description"].ToString();
				}
				if (row["CreateTime"] != null && row["CreateTime"].ToString() != "")
				{
					da_XS_EduRecord.CreateTime = new DateTime?(DateTime.Parse(row["CreateTime"].ToString()));
				}
				if (row["CreatorUserId"] != null && row["CreatorUserId"].ToString() != "")
				{
					da_XS_EduRecord.CreatorUserId = new Guid(row["CreatorUserId"].ToString());
				}
			}
			return da_XS_EduRecord;
		}

		// Token: 0x06000097 RID: 151 RVA: 0x000094A4 File Offset: 0x000076A4
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ID,SchoolColumnId,SchoolColumnPath,SchoolYear,TermId,GradeId,ClassId,WeekNum,Theme,Description,CreateTime,CreatorUserId ");
			stringBuilder.Append(" FROM DA_XS_EduRecord ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000098 RID: 152 RVA: 0x00009500 File Offset: 0x00007700
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" ID,SchoolColumnId,SchoolColumnPath,SchoolYear,TermId,GradeId,ClassId,WeekNum,Theme,Description,CreateTime,CreatorUserId ");
			stringBuilder.Append(" FROM DA_XS_EduRecord ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000099 RID: 153 RVA: 0x00009598 File Offset: 0x00007798
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM DA_XS_EduRecord ");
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

		// Token: 0x0600009A RID: 154 RVA: 0x000095F4 File Offset: 0x000077F4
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
			stringBuilder.Append(")AS Row, T.*  from DA_XS_EduRecord T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600009B RID: 155 RVA: 0x000096A8 File Offset: 0x000078A8
		public bool DeleteEduComment(Guid EduRecordId)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@EduRecordId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = EduRecordId;
			int num = DbHelperSQL.ExecuteSql("DELETE FROM DA_XS_EduCommentTeacher WHERE EduRecordId = @EduRecordId;DELETE FROM DA_XS_EduCommentClassTeacher WHERE EduRecordId = @EduRecordId;DELETE FROM DA_XS_EduCommentParent WHERE EduRecordId = @EduRecordId;DELETE FROM DA_XS_EduCommentSelf WHERE EduRecordId = @EduRecordId;", array, null);
			return num > 0;
		}
	}
}
