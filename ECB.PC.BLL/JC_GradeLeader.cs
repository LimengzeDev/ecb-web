using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ECB.PC.Model;
using YunEdu.DBUtility;

namespace ECB.PC.BLL
{
	// Token: 0x02000044 RID: 68
	public class JC_GradeLeader
	{
		// Token: 0x0600039F RID: 927 RVA: 0x0003382C File Offset: 0x00031A2C
		public bool Exists(Guid ID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			string storedProcName = "UP_JC_GradeLeader_Exists";
			IDataParameter[] parameters = array;
			int num2;
			int num = DbHelperSQL.RunProcedure(storedProcName, parameters, out num2, null);
			return num == 1;
		}

		// Token: 0x060003A0 RID: 928 RVA: 0x0003388C File Offset: 0x00031A8C
		public bool Add(JC_GradeLeader model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("INSERT INTO [dbo].[JC_GradeLeader]");
			stringBuilder.AppendLine("([ID],[GradeID],[GradeLeaderId],[DutyTypeCode],[StatusCode],[SchoolColumnID],[SchoolColumnPath],[SchoolYear])");
			stringBuilder.AppendLine(string.Concat(new string[]
			{
				"VALUES(NEWID(),'",
				model.GradeID.ToString(),
				"','",
				model.GradeLeaderId.ToString(),
				"','",
				model.DutyTypeCode,
				"','",
				model.StatusCode,
				"',",
				model.SchoolColumnID.ToString(),
				",'",
				model.SchoolColumnPath,
				"','",
				model.SchoolYear,
				"')"
			}));
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x060003A1 RID: 929 RVA: 0x000339A0 File Offset: 0x00031BA0
		public bool Update(JC_GradeLeader model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("UPDATE [dbo].[JC_GradeLeader]");
			stringBuilder.AppendLine(string.Concat(new string[]
			{
				"SET [GradeID] = '",
				model.GradeID.ToString(),
				"',[GradeLeaderId] = '",
				model.GradeLeaderId.ToString(),
				"',[DutyTypeCode] = '",
				model.DutyTypeCode,
				"',[StatusCode] = '",
				model.StatusCode,
				"',[SchoolColumnID] = ",
				model.SchoolColumnID.ToString(),
				",[SchoolColumnPath] = '",
				model.SchoolColumnPath,
				"',[SchoolYear] = ",
				model.SchoolYear,
				"'"
			}));
			stringBuilder.AppendLine("WHERE ID='" + model.ID.ToString() + "'");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x060003A2 RID: 930 RVA: 0x00033AD4 File Offset: 0x00031CD4
		public bool Delete(Guid ID)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			string storedProcName = "UP_JC_GradeLeader_Delete";
			IDataParameter[] parameters = array;
			DbHelperSQL.RunProcedure(storedProcName, parameters, out num, null);
			return num > 0;
		}

		// Token: 0x060003A3 RID: 931 RVA: 0x00033B34 File Offset: 0x00031D34
		public bool DeleteList(string IDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from JC_GradeLeader ");
			stringBuilder.Append(" where ID in (" + IDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x060003A4 RID: 932 RVA: 0x00033B8C File Offset: 0x00031D8C
		public JC_GradeLeader GetModel(Guid ID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			JC_GradeLeader jc_GradeLeader = new JC_GradeLeader();
			string storedProcName = "UP_JC_GradeLeader_GetModel";
			IDataParameter[] parameters = array;
			DataSet dataSet = DbHelperSQL.RunProcedure(storedProcName, parameters, "ds", null);
			bool flag = dataSet.Tables[0].Rows.Count > 0;
			JC_GradeLeader result;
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

		// Token: 0x060003A5 RID: 933 RVA: 0x00033C24 File Offset: 0x00031E24
		public JC_GradeLeader DataRowToModel(DataRow row)
		{
			JC_GradeLeader jc_GradeLeader = new JC_GradeLeader();
			bool flag = row != null;
			if (flag)
			{
				bool flag2 = row["ID"] != null && row["ID"].ToString() != "";
				if (flag2)
				{
					jc_GradeLeader.ID = new Guid(row["ID"].ToString());
				}
				bool flag3 = row["GradeID"] != null && row["GradeID"].ToString() != "";
				if (flag3)
				{
					jc_GradeLeader.GradeID = new Guid(row["GradeID"].ToString());
				}
				bool flag4 = row["GradeLeaderId"] != null && row["GradeLeaderId"].ToString() != "";
				if (flag4)
				{
					jc_GradeLeader.GradeLeaderId = new Guid(row["GradeLeaderId"].ToString());
				}
				bool flag5 = row["DutyTypeCode"] != null;
				if (flag5)
				{
					jc_GradeLeader.DutyTypeCode = row["DutyTypeCode"].ToString();
				}
				bool flag6 = row["StatusCode"] != null;
				if (flag6)
				{
					jc_GradeLeader.StatusCode = row["StatusCode"].ToString();
				}
				bool flag7 = row["SchoolYear"] != null;
				if (flag7)
				{
					jc_GradeLeader.SchoolYear = row["SchoolYear"].ToString();
				}
			}
			return jc_GradeLeader;
		}

		// Token: 0x060003A6 RID: 934 RVA: 0x00033DB8 File Offset: 0x00031FB8
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select * ");
			stringBuilder.Append(" FROM JC_GradeLeader ");
			bool flag = strWhere.Trim() != "";
			if (flag)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060003A7 RID: 935 RVA: 0x00033E1C File Offset: 0x0003201C
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			bool flag = Top > 0;
			if (flag)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" * ");
			stringBuilder.Append(" FROM JC_GradeLeader ");
			bool flag2 = strWhere.Trim() != "";
			if (flag2)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060003A8 RID: 936 RVA: 0x00033EC0 File Offset: 0x000320C0
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM JC_GradeLeader ");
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

		// Token: 0x060003A9 RID: 937 RVA: 0x00033F30 File Offset: 0x00032130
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
			stringBuilder.Append(")AS Row, T.*  from JC_GradeLeader T ");
			bool flag2 = !string.IsNullOrEmpty(strWhere.Trim());
			if (flag2)
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060003AA RID: 938 RVA: 0x00033FFC File Offset: 0x000321FC
		public bool IsGradeLeader(int columnId, Guid userId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM JC_GradeLeader where SchoolColumnID=@SchoolColumnID and DutyTypeCode=4 and GradeLeaderId=@GradeLeaderId ");
			stringBuilder.Append("and SchoolYear=(select SchoolYear from JC_TermInfos where SchoolColumnId=@SchoolColumnID and IsCurrentTerm=1)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@SchoolColumnID", SqlDbType.Int, 4),
				new SqlParameter("@GradeLeaderId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = columnId;
			array[1].Value = userId;
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), array, null);
			bool flag = single == null;
			return !flag && Convert.ToInt32(single) > 0;
		}

		// Token: 0x060003AB RID: 939 RVA: 0x0003409C File Offset: 0x0003229C
		public DataSet GetGrades(int columnId, Guid userId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select b.ID,b.GradeName from JC_GradeLeader a left join JC_GradeInfos b on a.GradeID=b.ID where a.SchoolColumnID=@SchoolColumnID and DutyTypeCode=4 ");
			stringBuilder.Append("and a.GradeLeaderId=@GradeLeaderId and a.SchoolYear=(select SchoolYear from JC_TermInfos where SchoolColumnId=@SchoolColumnID and IsCurrentTerm=1)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@SchoolColumnID", SqlDbType.Int, 4),
				new SqlParameter("@GradeLeaderId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = columnId;
			array[1].Value = userId;
			return DbHelperSQL.Query(stringBuilder.ToString(), array, null);
		}
	}
}
