using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YunEdu.DBUtility;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.SQLServerDAL
{
	// Token: 0x02000011 RID: 17
	public class JC_DutyWeekInfos : IJC_DutyWeekInfos
	{
		// Token: 0x060000E5 RID: 229 RVA: 0x0000F394 File Offset: 0x0000D594
		public bool Exists(Guid ID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			int num2;
			int num = DbHelperSQL.RunProcedure("UP_JC_DutyWeekInfos_Exists", array, out num2, null);
			return num == 1;
		}

		// Token: 0x060000E6 RID: 230 RVA: 0x0000F3F8 File Offset: 0x0000D5F8
		public bool Add(JC_DutyWeekInfos model)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SchoolColumnID", SqlDbType.Int, 4),
				new SqlParameter("@SchoolColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@TermId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Week", SqlDbType.Int, 4),
				new SqlParameter("@WeekBeginDate", SqlDbType.DateTime, 3),
				new SqlParameter("@WeekEndDate", SqlDbType.DateTime, 3),
				new SqlParameter("@TeacherNos", SqlDbType.NVarChar, -1),
				new SqlParameter("@TNames", SqlDbType.NVarChar, -1),
				new SqlParameter("@LastEditDate", SqlDbType.DateTime),
				new SqlParameter("@LastEditBy", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SchoolYear", SqlDbType.NVarChar, 10)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.SchoolColumnID;
			array[2].Value = model.SchoolColumnPath;
			array[3].Value = model.TermId;
			array[4].Value = model.Week;
			array[5].Value = model.WeekBeginDate;
			array[6].Value = model.WeekEndDate;
			array[7].Value = model.TeacherNos;
			array[8].Value = model.TNames;
			array[9].Value = model.LastEditDate;
			array[10].Value = model.LastEditBy;
			array[11].Value = model.SchoolYear;
			int num;
			DbHelperSQL.RunProcedure("UP_JC_DutyWeekInfos_ADD", array, out num, null);
			return num > 0;
		}

		// Token: 0x060000E7 RID: 231 RVA: 0x0000F5D8 File Offset: 0x0000D7D8
		public bool Update(JC_DutyWeekInfos model)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SchoolColumnID", SqlDbType.Int, 4),
				new SqlParameter("@SchoolColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@TermId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Week", SqlDbType.Int, 4),
				new SqlParameter("@WeekBeginDate", SqlDbType.DateTime, 3),
				new SqlParameter("@WeekEndDate", SqlDbType.DateTime, 3),
				new SqlParameter("@TeacherNos", SqlDbType.NVarChar, -1),
				new SqlParameter("@TNames", SqlDbType.NVarChar, -1),
				new SqlParameter("@LastEditDate", SqlDbType.DateTime),
				new SqlParameter("@LastEditBy", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SchoolYear", SqlDbType.NVarChar, 10)
			};
			array[0].Value = model.ID;
			array[1].Value = model.SchoolColumnID;
			array[2].Value = model.SchoolColumnPath;
			array[3].Value = model.TermId;
			array[4].Value = model.Week;
			array[5].Value = model.WeekBeginDate;
			array[6].Value = model.WeekEndDate;
			array[7].Value = model.TeacherNos;
			array[8].Value = model.TNames;
			array[9].Value = model.LastEditDate;
			array[10].Value = model.LastEditBy;
			array[11].Value = model.SchoolYear;
			DbHelperSQL.RunProcedure("UP_JC_DutyWeekInfos_Update", array, out num, null);
			return num > 0;
		}

		// Token: 0x060000E8 RID: 232 RVA: 0x0000F7BC File Offset: 0x0000D9BC
		public bool Delete(Guid ID)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			DbHelperSQL.RunProcedure("UP_JC_DutyWeekInfos_Delete", array, out num, null);
			return num > 0;
		}

		// Token: 0x060000E9 RID: 233 RVA: 0x0000F81C File Offset: 0x0000DA1C
		public bool DeleteList(string IDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from JC_DutyWeekInfos ");
			stringBuilder.Append(" where ID in (" + IDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x060000EA RID: 234 RVA: 0x0000F878 File Offset: 0x0000DA78
		public JC_DutyWeekInfos GetModel(Guid ID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			JC_DutyWeekInfos jc_DutyWeekInfos = new JC_DutyWeekInfos();
			DataSet dataSet = DbHelperSQL.RunProcedure("UP_JC_DutyWeekInfos_GetModel", array, "ds", null);
			JC_DutyWeekInfos result;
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

		// Token: 0x060000EB RID: 235 RVA: 0x0000F914 File Offset: 0x0000DB14
		public JC_DutyWeekInfos DataRowToModel(DataRow row)
		{
			JC_DutyWeekInfos jc_DutyWeekInfos = new JC_DutyWeekInfos();
			if (row != null)
			{
				if (row["ID"] != null && row["ID"].ToString() != "")
				{
					jc_DutyWeekInfos.ID = new Guid(row["ID"].ToString());
				}
				if (row["SchoolColumnID"] != null && row["SchoolColumnID"].ToString() != "")
				{
					jc_DutyWeekInfos.SchoolColumnID = new int?(int.Parse(row["SchoolColumnID"].ToString()));
				}
				if (row["SchoolColumnPath"] != null)
				{
					jc_DutyWeekInfos.SchoolColumnPath = row["SchoolColumnPath"].ToString();
				}
				if (row["TermId"] != null && row["TermId"].ToString() != "")
				{
					jc_DutyWeekInfos.TermId = new Guid(row["TermId"].ToString());
				}
				if (row["Week"] != null && row["Week"].ToString() != "")
				{
					jc_DutyWeekInfos.Week = new int?(int.Parse(row["Week"].ToString()));
				}
				if (row["WeekBeginDate"] != null && row["WeekBeginDate"].ToString() != "")
				{
					jc_DutyWeekInfos.WeekBeginDate = new DateTime?(DateTime.Parse(row["WeekBeginDate"].ToString()));
				}
				if (row["WeekEndDate"] != null && row["WeekEndDate"].ToString() != "")
				{
					jc_DutyWeekInfos.WeekEndDate = new DateTime?(DateTime.Parse(row["WeekEndDate"].ToString()));
				}
				if (row["TeacherNos"] != null)
				{
					jc_DutyWeekInfos.TeacherNos = row["TeacherNos"].ToString();
				}
				if (row["TNames"] != null)
				{
					jc_DutyWeekInfos.TNames = row["TNames"].ToString();
				}
				if (row["LastEditDate"] != null && row["LastEditDate"].ToString() != "")
				{
					jc_DutyWeekInfos.LastEditDate = new DateTime?(DateTime.Parse(row["LastEditDate"].ToString()));
				}
				if (row["LastEditBy"] != null && row["LastEditBy"].ToString() != "")
				{
					jc_DutyWeekInfos.LastEditBy = new Guid(row["LastEditBy"].ToString());
				}
				if (row["SchoolYear"] != null)
				{
					jc_DutyWeekInfos.SchoolYear = row["SchoolYear"].ToString();
				}
			}
			return jc_DutyWeekInfos;
		}

		// Token: 0x060000EC RID: 236 RVA: 0x0000FC80 File Offset: 0x0000DE80
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ID,SchoolColumnID,SchoolColumnPath,TermId,Week,WeekBeginDate,WeekEndDate,TeacherNos,TNames,LastEditDate,LastEditBy,SchoolYear ");
			stringBuilder.Append(" FROM JC_DutyWeekInfos ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060000ED RID: 237 RVA: 0x0000FCE8 File Offset: 0x0000DEE8
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" ID,SchoolColumnID,SchoolColumnPath,TermId,Week,WeekBeginDate,WeekEndDate,TeacherNos,TNames,LastEditDate,LastEditBy,SchoolYear");
			stringBuilder.Append(" FROM JC_DutyWeekInfos ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060000EE RID: 238 RVA: 0x0000FD94 File Offset: 0x0000DF94
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM JC_DutyWeekInfos ");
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

		// Token: 0x060000EF RID: 239 RVA: 0x0000FE08 File Offset: 0x0000E008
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
			stringBuilder.Append(")AS Row, T.*  from JC_DutyWeekInfos T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060000F0 RID: 240 RVA: 0x0000FECC File Offset: 0x0000E0CC
		public bool DeleteByWhere(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from JC_DutyWeekInfos ");
			stringBuilder.Append(" where " + strWhere);
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}
	}
}
