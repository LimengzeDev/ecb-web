using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YunEdu.DBUtility;
using ZBXT.Model;

namespace ZBXT.BLL
{
	// Token: 0x02000004 RID: 4
	public class JC_SchoolStandard_Rule
	{
		// Token: 0x0600001C RID: 28 RVA: 0x00004800 File Offset: 0x00002A00
		public bool Add(JC_SchoolStandard_Rule model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into JC_SchoolStandard_Rule(");
			stringBuilder.Append("ColumnId,ColumnPath,StageType,AvgTotalArea,AvgBuildArea,AvgSportArea,AvgDeviceNum,AvgAssistArea,AvgBookNum,AvgPCNum,AvgClassNum,AvgTaskTeaNum,AvgCollegeTeaNum,AvgSeniorTeaNum,AvgGraduationNum,AvgHeathyStuNum)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@ColumnId,@ColumnPath,@StageType,@AvgTotalArea,@AvgBuildArea,@AvgSportArea,@AvgDeviceNum,@AvgAssistArea,@AvgBookNum,@AvgPCNum,@AvgClassNum,@AvgTaskTeaNum,@AvgCollegeTeaNum,@AvgSeniorTeaNum,@AvgGraduationNum,@AvgHeathyStuNum)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 50),
				new SqlParameter("@StageType", SqlDbType.Int, 4),
				new SqlParameter("@AvgTotalArea", SqlDbType.Decimal, 9),
				new SqlParameter("@AvgBuildArea", SqlDbType.Decimal, 9),
				new SqlParameter("@AvgSportArea", SqlDbType.Decimal, 9),
				new SqlParameter("@AvgDeviceNum", SqlDbType.Decimal, 9),
				new SqlParameter("@AvgAssistArea", SqlDbType.Decimal, 9),
				new SqlParameter("@AvgBookNum", SqlDbType.Decimal, 9),
				new SqlParameter("@AvgPCNum", SqlDbType.Decimal, 9),
				new SqlParameter("@AvgClassNum", SqlDbType.Decimal, 9),
				new SqlParameter("@AvgTaskTeaNum", SqlDbType.Decimal, 9),
				new SqlParameter("@AvgCollegeTeaNum", SqlDbType.Decimal, 9),
				new SqlParameter("@AvgSeniorTeaNum", SqlDbType.Decimal, 9),
				new SqlParameter("@AvgGraduationNum", SqlDbType.Decimal, 9),
				new SqlParameter("@AvgHeathyStuNum", SqlDbType.Decimal, 9)
			};
			array[0].Value = model.ColumnId;
			array[1].Value = model.ColumnPath;
			array[2].Value = model.StageType;
			array[3].Value = model.AvgTotalArea;
			array[4].Value = model.AvgBuildArea;
			array[5].Value = model.AvgSportArea;
			array[6].Value = model.AvgDeviceNum;
			array[7].Value = model.AvgAssistArea;
			array[8].Value = model.AvgBookNum;
			array[9].Value = model.AvgPCNum;
			array[10].Value = model.AvgClassNum;
			array[11].Value = model.AvgTaskTeaNum;
			array[12].Value = model.AvgCollegeTeaNum;
			array[13].Value = model.AvgSeniorTeaNum;
			array[14].Value = model.AvgGraduationNum;
			array[15].Value = model.AvgHeathyStuNum;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600001D RID: 29 RVA: 0x00004A9C File Offset: 0x00002C9C
		public bool Update(JC_SchoolStandard_Rule model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update JC_SchoolStandard_Rule set ");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("StageType=@StageType,");
			stringBuilder.Append("AvgTotalArea=@AvgTotalArea,");
			stringBuilder.Append("AvgBuildArea=@AvgBuildArea,");
			stringBuilder.Append("AvgSportArea=@AvgSportArea,");
			stringBuilder.Append("AvgDeviceNum=@AvgDeviceNum,");
			stringBuilder.Append("AvgAssistArea=@AvgAssistArea,");
			stringBuilder.Append("AvgBookNum=@AvgBookNum,");
			stringBuilder.Append("AvgPCNum=@AvgPCNum,");
			stringBuilder.Append("AvgClassNum=@AvgClassNum,");
			stringBuilder.Append("AvgTaskTeaNum=@AvgTaskTeaNum,");
			stringBuilder.Append("AvgCollegeTeaNum=@AvgCollegeTeaNum,");
			stringBuilder.Append("AvgSeniorTeaNum=@AvgSeniorTeaNum,");
			stringBuilder.Append("AvgGraduationNum=@AvgGraduationNum,");
			stringBuilder.Append("AvgHeathyStuNum=@AvgHeathyStuNum");
			stringBuilder.Append(" where ColumnId=@ColumnId and StageType=@StageType");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 50),
				new SqlParameter("@StageType", SqlDbType.Int, 4),
				new SqlParameter("@AvgTotalArea", SqlDbType.Decimal, 9),
				new SqlParameter("@AvgBuildArea", SqlDbType.Decimal, 9),
				new SqlParameter("@AvgSportArea", SqlDbType.Decimal, 9),
				new SqlParameter("@AvgDeviceNum", SqlDbType.Decimal, 9),
				new SqlParameter("@AvgAssistArea", SqlDbType.Decimal, 9),
				new SqlParameter("@AvgBookNum", SqlDbType.Decimal, 9),
				new SqlParameter("@AvgPCNum", SqlDbType.Decimal, 9),
				new SqlParameter("@AvgClassNum", SqlDbType.Decimal, 9),
				new SqlParameter("@AvgTaskTeaNum", SqlDbType.Decimal, 9),
				new SqlParameter("@AvgCollegeTeaNum", SqlDbType.Decimal, 9),
				new SqlParameter("@AvgSeniorTeaNum", SqlDbType.Decimal, 9),
				new SqlParameter("@AvgGraduationNum", SqlDbType.Decimal, 9),
				new SqlParameter("@AvgHeathyStuNum", SqlDbType.Decimal, 9)
			};
			array[0].Value = model.ColumnId;
			array[1].Value = model.ColumnPath;
			array[2].Value = model.StageType;
			array[3].Value = model.AvgTotalArea;
			array[4].Value = model.AvgBuildArea;
			array[5].Value = model.AvgSportArea;
			array[6].Value = model.AvgDeviceNum;
			array[7].Value = model.AvgAssistArea;
			array[8].Value = model.AvgBookNum;
			array[9].Value = model.AvgPCNum;
			array[10].Value = model.AvgClassNum;
			array[11].Value = model.AvgTaskTeaNum;
			array[12].Value = model.AvgCollegeTeaNum;
			array[13].Value = model.AvgSeniorTeaNum;
			array[14].Value = model.AvgGraduationNum;
			array[15].Value = model.AvgHeathyStuNum;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600001E RID: 30 RVA: 0x00004DE0 File Offset: 0x00002FE0
		public bool Delete(int ColumnId, int StageType)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from JC_SchoolStandard_Rule ");
			stringBuilder.Append(" where ColumnId=@ColumnId and StageType=@StageType");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@StageType", SqlDbType.Int, 4)
			};
			array[0].Value = ColumnId;
			array[1].Value = StageType;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600001F RID: 31 RVA: 0x00004E64 File Offset: 0x00003064
		public JC_SchoolStandard_Rule GetModel(int ColumnId, int StageType)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 ColumnId,ColumnPath,StageType,AvgTotalArea,AvgBuildArea,AvgSportArea,AvgDeviceNum,AvgAssistArea,AvgBookNum,AvgPCNum,AvgClassNum,AvgTaskTeaNum,AvgCollegeTeaNum,AvgSeniorTeaNum,AvgGraduationNum,AvgHeathyStuNum from JC_SchoolStandard_Rule ");
			stringBuilder.Append(" where ColumnId=@ColumnId and StageType=@StageType");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@StageType", SqlDbType.Int, 4)
			};
			array[0].Value = ColumnId;
			array[1].Value = StageType;
			new JC_SchoolStandard_Rule();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			return null;
		}

		// Token: 0x06000020 RID: 32 RVA: 0x00004F20 File Offset: 0x00003120
		public JC_SchoolStandard_Rule DataRowToModel(DataRow row)
		{
			JC_SchoolStandard_Rule jc_SchoolStandard_Rule = new JC_SchoolStandard_Rule();
			if (row != null)
			{
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					jc_SchoolStandard_Rule.ColumnId = new int?(int.Parse(row["ColumnId"].ToString()));
				}
				if (row["ColumnPath"] != null)
				{
					jc_SchoolStandard_Rule.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["StageType"] != null && row["StageType"].ToString() != "")
				{
					jc_SchoolStandard_Rule.StageType = new int?(int.Parse(row["StageType"].ToString()));
				}
				if (row["AvgTotalArea"] != null && row["AvgTotalArea"].ToString() != "")
				{
					jc_SchoolStandard_Rule.AvgTotalArea = new decimal?(decimal.Parse(row["AvgTotalArea"].ToString()));
				}
				if (row["AvgBuildArea"] != null && row["AvgBuildArea"].ToString() != "")
				{
					jc_SchoolStandard_Rule.AvgBuildArea = new decimal?(decimal.Parse(row["AvgBuildArea"].ToString()));
				}
				if (row["AvgSportArea"] != null && row["AvgSportArea"].ToString() != "")
				{
					jc_SchoolStandard_Rule.AvgSportArea = new decimal?(decimal.Parse(row["AvgSportArea"].ToString()));
				}
				if (row["AvgDeviceNum"] != null && row["AvgDeviceNum"].ToString() != "")
				{
					jc_SchoolStandard_Rule.AvgDeviceNum = new decimal?(decimal.Parse(row["AvgDeviceNum"].ToString()));
				}
				if (row["AvgAssistArea"] != null && row["AvgAssistArea"].ToString() != "")
				{
					jc_SchoolStandard_Rule.AvgAssistArea = new decimal?(decimal.Parse(row["AvgAssistArea"].ToString()));
				}
				if (row["AvgBookNum"] != null && row["AvgBookNum"].ToString() != "")
				{
					jc_SchoolStandard_Rule.AvgBookNum = new decimal?(decimal.Parse(row["AvgBookNum"].ToString()));
				}
				if (row["AvgPCNum"] != null && row["AvgPCNum"].ToString() != "")
				{
					jc_SchoolStandard_Rule.AvgPCNum = new decimal?(decimal.Parse(row["AvgPCNum"].ToString()));
				}
				if (row["AvgClassNum"] != null && row["AvgClassNum"].ToString() != "")
				{
					jc_SchoolStandard_Rule.AvgClassNum = new decimal?(decimal.Parse(row["AvgClassNum"].ToString()));
				}
				if (row["AvgTaskTeaNum"] != null && row["AvgTaskTeaNum"].ToString() != "")
				{
					jc_SchoolStandard_Rule.AvgTaskTeaNum = new decimal?(decimal.Parse(row["AvgTaskTeaNum"].ToString()));
				}
				if (row["AvgCollegeTeaNum"] != null && row["AvgCollegeTeaNum"].ToString() != "")
				{
					jc_SchoolStandard_Rule.AvgCollegeTeaNum = new decimal?(decimal.Parse(row["AvgCollegeTeaNum"].ToString()));
				}
				if (row["AvgSeniorTeaNum"] != null && row["AvgSeniorTeaNum"].ToString() != "")
				{
					jc_SchoolStandard_Rule.AvgSeniorTeaNum = new decimal?(decimal.Parse(row["AvgSeniorTeaNum"].ToString()));
				}
				if (row["AvgGraduationNum"] != null && row["AvgGraduationNum"].ToString() != "")
				{
					jc_SchoolStandard_Rule.AvgGraduationNum = new decimal?(decimal.Parse(row["AvgGraduationNum"].ToString()));
				}
				if (row["AvgHeathyStuNum"] != null && row["AvgHeathyStuNum"].ToString() != "")
				{
					jc_SchoolStandard_Rule.AvgHeathyStuNum = new decimal?(decimal.Parse(row["AvgHeathyStuNum"].ToString()));
				}
			}
			return jc_SchoolStandard_Rule;
		}

		// Token: 0x06000021 RID: 33 RVA: 0x000053A4 File Offset: 0x000035A4
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ColumnId,ColumnPath,StageType,AvgTotalArea,AvgBuildArea,AvgSportArea,cast (AvgDeviceNum as decimal(20,1)) AvgDeviceNum,AvgAssistArea,cast (AvgBookNum as decimal(20,1)) AvgBookNum,cast (AvgPCNum as decimal(20,1)) AvgPCNum,cast (AvgClassNum as decimal(20,1)) AvgClassNum,cast (AvgTaskTeaNum as decimal(20,1)) AvgTaskTeaNum,AvgCollegeTeaNum,AvgSeniorTeaNum,AvgGraduationNum,AvgHeathyStuNum ");
			stringBuilder.Append(" FROM JC_SchoolStandard_Rule ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000022 RID: 34 RVA: 0x00005400 File Offset: 0x00003600
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" ColumnId,ColumnPath,StageType,AvgTotalArea,AvgBuildArea,AvgSportArea,AvgDeviceNum,AvgAssistArea,AvgBookNum,AvgPCNum,AvgClassNum,AvgTaskTeaNum,AvgCollegeTeaNum,AvgSeniorTeaNum,AvgGraduationNum,AvgHeathyStuNum ");
			stringBuilder.Append(" FROM JC_SchoolStandard_Rule ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000023 RID: 35 RVA: 0x00005498 File Offset: 0x00003698
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM JC_SchoolStandard_Rule ");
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

		// Token: 0x06000024 RID: 36 RVA: 0x000054F4 File Offset: 0x000036F4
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
				stringBuilder.Append("order by T. desc");
			}
			stringBuilder.Append(")AS Row, T.*  from JC_SchoolStandard_Rule T ");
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
