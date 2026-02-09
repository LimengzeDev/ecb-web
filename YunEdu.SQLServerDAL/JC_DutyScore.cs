using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YunEdu.DBUtility;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.SQLServerDAL
{
	// Token: 0x02000010 RID: 16
	public class JC_DutyScore : IJC_DutyScore
	{
		// Token: 0x060000D8 RID: 216 RVA: 0x0000E810 File Offset: 0x0000CA10
		public bool Exists(Guid ID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			int num2;
			int num = DbHelperSQL.RunProcedure("UP_JC_DutyScore_Exists", array, out num2, null);
			return num == 1;
		}

		// Token: 0x060000D9 RID: 217 RVA: 0x0000E874 File Offset: 0x0000CA74
		public bool Add(JC_DutyScore model)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@DutyId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SchoolColumnID", SqlDbType.Int, 4),
				new SqlParameter("@SchoolColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@TermId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@GradeId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Score", SqlDbType.Int, 4),
				new SqlParameter("@LastEditDate", SqlDbType.DateTime),
				new SqlParameter("@LastEditBy", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SchoolYear", SqlDbType.NVarChar, 10)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.DutyId;
			array[2].Value = model.SchoolColumnID;
			array[3].Value = model.SchoolColumnPath;
			array[4].Value = model.TermId;
			array[5].Value = model.GradeId;
			array[6].Value = model.ClassId;
			if (model.Score == null)
			{
				array[7].Value = DBNull.Value;
			}
			else
			{
				array[7].Value = model.Score;
			}
			array[8].Value = model.LastEditDate;
			array[9].Value = model.LastEditBy;
			array[10].Value = model.SchoolYear;
			int num;
			DbHelperSQL.RunProcedure("UP_JC_DutyScore_ADD", array, out num, null);
			return num > 0;
		}

		// Token: 0x060000DA RID: 218 RVA: 0x0000EA68 File Offset: 0x0000CC68
		public bool Update(JC_DutyScore model)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@DutyId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SchoolColumnID", SqlDbType.Int, 4),
				new SqlParameter("@SchoolColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@TermId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@GradeId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Score", SqlDbType.Int, 4),
				new SqlParameter("@LastEditDate", SqlDbType.DateTime),
				new SqlParameter("@LastEditBy", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SchoolYear", SqlDbType.NVarChar, 10)
			};
			array[0].Value = model.ID;
			array[1].Value = model.DutyId;
			array[2].Value = model.SchoolColumnID;
			array[3].Value = model.SchoolColumnPath;
			array[4].Value = model.TermId;
			array[5].Value = model.GradeId;
			array[6].Value = model.ClassId;
			array[7].Value = model.Score;
			array[8].Value = model.LastEditDate;
			array[9].Value = model.LastEditBy;
			array[10].Value = model.SchoolYear;
			DbHelperSQL.RunProcedure("UP_JC_DutyScore_Update", array, out num, null);
			return num > 0;
		}

		// Token: 0x060000DB RID: 219 RVA: 0x0000EC34 File Offset: 0x0000CE34
		public bool Delete(Guid ID)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			DbHelperSQL.RunProcedure("UP_JC_DutyScore_Delete", array, out num, null);
			return num > 0;
		}

		// Token: 0x060000DC RID: 220 RVA: 0x0000EC94 File Offset: 0x0000CE94
		public bool DeleteList(string IDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from JC_DutyScore ");
			stringBuilder.Append(" where ID in (" + IDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x060000DD RID: 221 RVA: 0x0000ECF0 File Offset: 0x0000CEF0
		public JC_DutyScore GetModel(Guid ID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			JC_DutyScore jc_DutyScore = new JC_DutyScore();
			DataSet dataSet = DbHelperSQL.RunProcedure("UP_JC_DutyScore_GetModel", array, "ds", null);
			JC_DutyScore result;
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

		// Token: 0x060000DE RID: 222 RVA: 0x0000ED8C File Offset: 0x0000CF8C
		public JC_DutyScore DataRowToModel(DataRow row)
		{
			JC_DutyScore jc_DutyScore = new JC_DutyScore();
			if (row != null)
			{
				if (row["ID"] != null && row["ID"].ToString() != "")
				{
					jc_DutyScore.ID = new Guid(row["ID"].ToString());
				}
				if (row["DutyId"] != null && row["DutyId"].ToString() != "")
				{
					jc_DutyScore.DutyId = new Guid(row["DutyId"].ToString());
				}
				if (row["SchoolColumnID"] != null && row["SchoolColumnID"].ToString() != "")
				{
					jc_DutyScore.SchoolColumnID = new int?(int.Parse(row["SchoolColumnID"].ToString()));
				}
				if (row["SchoolColumnPath"] != null)
				{
					jc_DutyScore.SchoolColumnPath = row["SchoolColumnPath"].ToString();
				}
				if (row["TermId"] != null && row["TermId"].ToString() != "")
				{
					jc_DutyScore.TermId = new Guid(row["TermId"].ToString());
				}
				if (row["GradeId"] != null && row["GradeId"].ToString() != "")
				{
					jc_DutyScore.GradeId = new Guid(row["GradeId"].ToString());
				}
				if (row["ClassId"] != null && row["ClassId"].ToString() != "")
				{
					jc_DutyScore.ClassId = new Guid(row["ClassId"].ToString());
				}
				if (row["Score"] != null && row["Score"].ToString() != "")
				{
					jc_DutyScore.Score = new int?(int.Parse(row["Score"].ToString()));
				}
				if (row["LastEditDate"] != null && row["LastEditDate"].ToString() != "")
				{
					jc_DutyScore.LastEditDate = new DateTime?(DateTime.Parse(row["LastEditDate"].ToString()));
				}
				if (row["LastEditBy"] != null && row["LastEditBy"].ToString() != "")
				{
					jc_DutyScore.LastEditBy = new Guid(row["LastEditBy"].ToString());
				}
				if (row["SchoolYear"] != null)
				{
					jc_DutyScore.SchoolYear = row["SchoolYear"].ToString();
				}
			}
			return jc_DutyScore;
		}

		// Token: 0x060000DF RID: 223 RVA: 0x0000F0E8 File Offset: 0x0000D2E8
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ID,DutyId,SchoolColumnID,SchoolColumnPath,TermId,GradeId,ClassId,Score,LastEditDate,LastEditBy,SchoolYear ");
			stringBuilder.Append(" FROM JC_DutyScore ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060000E0 RID: 224 RVA: 0x0000F150 File Offset: 0x0000D350
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" ID,DutyId,SchoolColumnID,SchoolColumnPath,TermId,GradeId,ClassId,Score,LastEditDate,LastEditBy,SchoolYear ");
			stringBuilder.Append(" FROM JC_DutyScore ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060000E1 RID: 225 RVA: 0x0000F1FC File Offset: 0x0000D3FC
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM JC_DutyScore ");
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

		// Token: 0x060000E2 RID: 226 RVA: 0x0000F270 File Offset: 0x0000D470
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
			stringBuilder.Append(")AS Row, T.*  from JC_DutyScore T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060000E3 RID: 227 RVA: 0x0000F334 File Offset: 0x0000D534
		public bool DeleteByWhere(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from JC_DutyScore ");
			stringBuilder.Append(" where " + strWhere);
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}
	}
}
