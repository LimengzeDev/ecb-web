using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YunEdu.DBUtility;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.SQLServerDAL
{
	// Token: 0x02000016 RID: 22
	public class JC_GradeLeader : IJC_GradeLeader
	{
		// Token: 0x06000130 RID: 304 RVA: 0x00013A4C File Offset: 0x00011C4C
		public bool Exists(Guid ID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			int num2;
			int num = DbHelperSQL.RunProcedure("UP_JC_GradeLeader_Exists", array, out num2, null);
			return num == 1;
		}

		// Token: 0x06000131 RID: 305 RVA: 0x00013AB0 File Offset: 0x00011CB0
		public bool Add(JC_GradeLeader model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("INSERT INTO [dbo].[JC_GradeLeader]");
			stringBuilder.AppendLine("([ID],[GradeID],[GradeLeaderId],[DutyTypeCode],[StatusCode],[SchoolColumnID],[SchoolColumnPath],[SchoolYear])");
			stringBuilder.AppendLine(string.Concat(new object[]
			{
				"VALUES(NEWID(),'",
				model.GradeID,
				"','",
				model.GradeLeaderId,
				"','",
				model.DutyTypeCode,
				"','",
				model.StatusCode,
				"',",
				model.SchoolColumnID,
				",'",
				model.SchoolColumnPath,
				"','",
				model.SchoolYear,
				"')"
			}));
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000132 RID: 306 RVA: 0x00013BAC File Offset: 0x00011DAC
		public bool Update(JC_GradeLeader model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("UPDATE [dbo].[JC_GradeLeader]");
			stringBuilder.AppendLine(string.Concat(new object[]
			{
				"SET [GradeID] = '",
				model.GradeID,
				"',[GradeLeaderId] = '",
				model.GradeLeaderId,
				"',[DutyTypeCode] = '",
				model.DutyTypeCode,
				"',[StatusCode] = '",
				model.StatusCode,
				"',[SchoolColumnID] = ",
				model.SchoolColumnID,
				",[SchoolColumnPath] = '",
				model.SchoolColumnPath,
				"',[SchoolYear] = ",
				model.SchoolYear,
				"'"
			}));
			stringBuilder.AppendLine("WHERE ID='" + model.ID + "'");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000133 RID: 307 RVA: 0x00013CBC File Offset: 0x00011EBC
		public bool Delete(Guid ID)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			DbHelperSQL.RunProcedure("UP_JC_GradeLeader_Delete", array, out num, null);
			return num > 0;
		}

		// Token: 0x06000134 RID: 308 RVA: 0x00013D1C File Offset: 0x00011F1C
		public bool DeleteList(string IDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from JC_GradeLeader ");
			stringBuilder.Append(" where ID in (" + IDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000135 RID: 309 RVA: 0x00013D78 File Offset: 0x00011F78
		public JC_GradeLeader GetModel(Guid ID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			JC_GradeLeader jc_GradeLeader = new JC_GradeLeader();
			DataSet dataSet = DbHelperSQL.RunProcedure("UP_JC_GradeLeader_GetModel", array, "ds", null);
			JC_GradeLeader result;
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

		// Token: 0x06000136 RID: 310 RVA: 0x00013E14 File Offset: 0x00012014
		public JC_GradeLeader DataRowToModel(DataRow row)
		{
			JC_GradeLeader jc_GradeLeader = new JC_GradeLeader();
			if (row != null)
			{
				if (row["ID"] != null && row["ID"].ToString() != "")
				{
					jc_GradeLeader.ID = new Guid(row["ID"].ToString());
				}
				if (row["GradeID"] != null && row["GradeID"].ToString() != "")
				{
					jc_GradeLeader.GradeID = new Guid(row["GradeID"].ToString());
				}
				if (row["GradeLeaderId"] != null && row["GradeLeaderId"].ToString() != "")
				{
					jc_GradeLeader.GradeLeaderId = new Guid(row["GradeLeaderId"].ToString());
				}
				if (row["DutyTypeCode"] != null)
				{
					jc_GradeLeader.DutyTypeCode = row["DutyTypeCode"].ToString();
				}
				if (row["StatusCode"] != null)
				{
					jc_GradeLeader.StatusCode = row["StatusCode"].ToString();
				}
				if (row["SchoolYear"] != null)
				{
					jc_GradeLeader.SchoolYear = row["SchoolYear"].ToString();
				}
			}
			return jc_GradeLeader;
		}

		// Token: 0x06000137 RID: 311 RVA: 0x00013FAC File Offset: 0x000121AC
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select * ");
			stringBuilder.Append(" FROM JC_GradeLeader ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000138 RID: 312 RVA: 0x00014014 File Offset: 0x00012214
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" * ");
			stringBuilder.Append(" FROM JC_GradeLeader ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000139 RID: 313 RVA: 0x000140C0 File Offset: 0x000122C0
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM JC_GradeLeader ");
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

		// Token: 0x0600013A RID: 314 RVA: 0x00014134 File Offset: 0x00012334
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
			stringBuilder.Append(")AS Row, T.*  from JC_GradeLeader T ");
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
