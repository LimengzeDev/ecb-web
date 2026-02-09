using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YunEdu.DBUtility;
using ZBXT.Model;

namespace ZBXT.BLL
{
	// Token: 0x02000003 RID: 3
	public class JC_SchoolInfos_Extend
	{
		// Token: 0x0600000F RID: 15 RVA: 0x00002DEC File Offset: 0x00000FEC
		public bool Add(JC_SchoolInfos_Extend model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into JC_SchoolInfos_Extend(");
			stringBuilder.Append("ColumnId,ColumnPath,StageType,GradeNum,ClassNum,TeaNum,StuNum,BuildArea,TotalArea,SportArea,LifeArea,WorkArea,CanteenArea,ClassRoomNum,ClassRoomArea,FunctionNum,FunctionArea,WCAreaWom,WCAreaMan,PitWomNum,PitManNum,PCNum,BookNum,HeathyStuNum,TaskTeaNum,CollegeTeaNum,SeniorTeaNum,GraduationNum,EnrolStuNum,DeviceNum,ProTeaNum,ArtTeaNum,MediaRoomNum,AssistArea)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@ColumnId,@ColumnPath,@StageType,@GradeNum,@ClassNum,@TeaNum,@StuNum,@BuildArea,@TotalArea,@SportArea,@LifeArea,@WorkArea,@CanteenArea,@ClassRoomNum,@ClassRoomArea,@FunctionNum,@FunctionArea,@WCAreaWom,@WCAreaMan,@PitWomNum,@PitManNum,@PCNum,@BookNum,@HeathyStuNum,@TaskTeaNum,@CollegeTeaNum,@SeniorTeaNum,@GraduationNum,@EnrolStuNum,@DeviceNum,@ProTeaNum,@ArtTeaNum,@MediaRoomNum,@AssistArea)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 50),
				new SqlParameter("@StageType", SqlDbType.Int, 4),
				new SqlParameter("@GradeNum", SqlDbType.Int, 4),
				new SqlParameter("@ClassNum", SqlDbType.Int, 4),
				new SqlParameter("@TeaNum", SqlDbType.Int, 4),
				new SqlParameter("@StuNum", SqlDbType.Int, 4),
				new SqlParameter("@BuildArea", SqlDbType.Decimal, 9),
				new SqlParameter("@TotalArea", SqlDbType.Decimal, 9),
				new SqlParameter("@SportArea", SqlDbType.Decimal, 9),
				new SqlParameter("@LifeArea", SqlDbType.Decimal, 9),
				new SqlParameter("@WorkArea", SqlDbType.Decimal, 9),
				new SqlParameter("@CanteenArea", SqlDbType.Decimal, 9),
				new SqlParameter("@ClassRoomNum", SqlDbType.Int, 4),
				new SqlParameter("@ClassRoomArea", SqlDbType.Decimal, 9),
				new SqlParameter("@FunctionNum", SqlDbType.Int, 4),
				new SqlParameter("@FunctionArea", SqlDbType.Decimal, 9),
				new SqlParameter("@WCAreaWom", SqlDbType.Decimal, 9),
				new SqlParameter("@WCAreaMan", SqlDbType.Decimal, 9),
				new SqlParameter("@PitWomNum", SqlDbType.Int, 4),
				new SqlParameter("@PitManNum", SqlDbType.Int, 4),
				new SqlParameter("@PCNum", SqlDbType.Int, 4),
				new SqlParameter("@BookNum", SqlDbType.Int, 4),
				new SqlParameter("@HeathyStuNum", SqlDbType.Int, 4),
				new SqlParameter("@TaskTeaNum", SqlDbType.Int, 4),
				new SqlParameter("@CollegeTeaNum", SqlDbType.Int, 4),
				new SqlParameter("@SeniorTeaNum", SqlDbType.Int, 4),
				new SqlParameter("@GraduationNum", SqlDbType.Int, 4),
				new SqlParameter("@EnrolStuNum", SqlDbType.Int, 4),
				new SqlParameter("@DeviceNum", SqlDbType.Int, 4),
				new SqlParameter("@ProTeaNum", SqlDbType.Int, 4),
				new SqlParameter("@ArtTeaNum", SqlDbType.Int, 4),
				new SqlParameter("@MediaRoomNum", SqlDbType.Int, 4),
				new SqlParameter("@AssistArea", SqlDbType.Decimal, 9)
			};
			array[0].Value = model.ColumnId;
			array[1].Value = model.ColumnPath;
			array[2].Value = model.StageType;
			array[3].Value = model.GradeNum;
			array[4].Value = model.ClassNum;
			array[5].Value = model.TeaNum;
			array[6].Value = model.StuNum;
			array[7].Value = model.BuildArea;
			array[8].Value = model.TotalArea;
			array[9].Value = model.SportArea;
			array[10].Value = model.LifeArea;
			array[11].Value = model.WorkArea;
			array[12].Value = model.CanteenArea;
			array[13].Value = model.ClassRoomNum;
			array[14].Value = model.ClassRoomArea;
			array[15].Value = model.FunctionNum;
			array[16].Value = model.FunctionArea;
			array[17].Value = model.WCAreaWom;
			array[18].Value = model.WCAreaMan;
			array[19].Value = model.PitWomNum;
			array[20].Value = model.PitManNum;
			array[21].Value = model.PCNum;
			array[22].Value = model.BookNum;
			array[23].Value = model.HeathyStuNum;
			array[24].Value = model.TaskTeaNum;
			array[25].Value = model.CollegeTeaNum;
			array[26].Value = model.SeniorTeaNum;
			array[27].Value = model.GraduationNum;
			array[28].Value = model.EnrolStuNum;
			array[29].Value = model.DeviceNum;
			array[30].Value = model.ProTeaNum;
			array[31].Value = model.ArtTeaNum;
			array[32].Value = model.MediaRoomNum;
			array[33].Value = model.AssistArea;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000010 RID: 16 RVA: 0x0000330C File Offset: 0x0000150C
		public bool Update(JC_SchoolInfos_Extend model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update JC_SchoolInfos_Extend set ");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("GradeNum=@GradeNum,");
			stringBuilder.Append("ClassNum=@ClassNum,");
			stringBuilder.Append("TeaNum=@TeaNum,");
			stringBuilder.Append("StuNum=@StuNum,");
			stringBuilder.Append("BuildArea=@BuildArea,");
			stringBuilder.Append("TotalArea=@TotalArea,");
			stringBuilder.Append("SportArea=@SportArea,");
			stringBuilder.Append("LifeArea=@LifeArea,");
			stringBuilder.Append("WorkArea=@WorkArea,");
			stringBuilder.Append("CanteenArea=@CanteenArea,");
			stringBuilder.Append("ClassRoomNum=@ClassRoomNum,");
			stringBuilder.Append("ClassRoomArea=@ClassRoomArea,");
			stringBuilder.Append("FunctionNum=@FunctionNum,");
			stringBuilder.Append("FunctionArea=@FunctionArea,");
			stringBuilder.Append("WCAreaWom=@WCAreaWom,");
			stringBuilder.Append("WCAreaMan=@WCAreaMan,");
			stringBuilder.Append("PitWomNum=@PitWomNum,");
			stringBuilder.Append("PitManNum=@PitManNum,");
			stringBuilder.Append("PCNum=@PCNum,");
			stringBuilder.Append("BookNum=@BookNum,");
			stringBuilder.Append("HeathyStuNum=@HeathyStuNum,");
			stringBuilder.Append("TaskTeaNum=@TaskTeaNum,");
			stringBuilder.Append("CollegeTeaNum=@CollegeTeaNum,");
			stringBuilder.Append("SeniorTeaNum=@SeniorTeaNum,");
			stringBuilder.Append("GraduationNum=@GraduationNum,");
			stringBuilder.Append("EnrolStuNum=@EnrolStuNum,");
			stringBuilder.Append("DeviceNum=@DeviceNum,");
			stringBuilder.Append("ProTeaNum=@ProTeaNum,");
			stringBuilder.Append("ArtTeaNum=@ArtTeaNum,");
			stringBuilder.Append("MediaRoomNum=@MediaRoomNum,");
			stringBuilder.Append("AssistArea=@AssistArea");
			stringBuilder.Append(" where ColumnId=@ColumnId and StageType=@StageType");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 50),
				new SqlParameter("@StageType", SqlDbType.Int, 4),
				new SqlParameter("@GradeNum", SqlDbType.Int, 4),
				new SqlParameter("@ClassNum", SqlDbType.Int, 4),
				new SqlParameter("@TeaNum", SqlDbType.Int, 4),
				new SqlParameter("@StuNum", SqlDbType.Int, 4),
				new SqlParameter("@BuildArea", SqlDbType.Decimal, 9),
				new SqlParameter("@TotalArea", SqlDbType.Decimal, 9),
				new SqlParameter("@SportArea", SqlDbType.Decimal, 9),
				new SqlParameter("@LifeArea", SqlDbType.Decimal, 9),
				new SqlParameter("@WorkArea", SqlDbType.Decimal, 9),
				new SqlParameter("@CanteenArea", SqlDbType.Decimal, 9),
				new SqlParameter("@ClassRoomNum", SqlDbType.Int, 4),
				new SqlParameter("@ClassRoomArea", SqlDbType.Decimal, 9),
				new SqlParameter("@FunctionNum", SqlDbType.Int, 4),
				new SqlParameter("@FunctionArea", SqlDbType.Decimal, 9),
				new SqlParameter("@WCAreaWom", SqlDbType.Decimal, 9),
				new SqlParameter("@WCAreaMan", SqlDbType.Decimal, 9),
				new SqlParameter("@PitWomNum", SqlDbType.Int, 4),
				new SqlParameter("@PitManNum", SqlDbType.Int, 4),
				new SqlParameter("@PCNum", SqlDbType.Int, 4),
				new SqlParameter("@BookNum", SqlDbType.Int, 4),
				new SqlParameter("@HeathyStuNum", SqlDbType.Int, 4),
				new SqlParameter("@TaskTeaNum", SqlDbType.Int, 4),
				new SqlParameter("@CollegeTeaNum", SqlDbType.Int, 4),
				new SqlParameter("@SeniorTeaNum", SqlDbType.Int, 4),
				new SqlParameter("@GraduationNum", SqlDbType.Int, 4),
				new SqlParameter("@EnrolStuNum", SqlDbType.Int, 4),
				new SqlParameter("@DeviceNum", SqlDbType.Int, 4),
				new SqlParameter("@ProTeaNum", SqlDbType.Int, 4),
				new SqlParameter("@ArtTeaNum", SqlDbType.Int, 4),
				new SqlParameter("@MediaRoomNum", SqlDbType.Int, 4),
				new SqlParameter("@AssistArea", SqlDbType.Decimal, 9)
			};
			array[0].Value = model.ColumnId;
			array[1].Value = model.ColumnPath;
			array[2].Value = model.StageType;
			array[3].Value = model.GradeNum;
			array[4].Value = model.ClassNum;
			array[5].Value = model.TeaNum;
			array[6].Value = model.StuNum;
			array[7].Value = model.BuildArea;
			array[8].Value = model.TotalArea;
			array[9].Value = model.SportArea;
			array[10].Value = model.LifeArea;
			array[11].Value = model.WorkArea;
			array[12].Value = model.CanteenArea;
			array[13].Value = model.ClassRoomNum;
			array[14].Value = model.ClassRoomArea;
			array[15].Value = model.FunctionNum;
			array[16].Value = model.FunctionArea;
			array[17].Value = model.WCAreaWom;
			array[18].Value = model.WCAreaMan;
			array[19].Value = model.PitWomNum;
			array[20].Value = model.PitManNum;
			array[21].Value = model.PCNum;
			array[22].Value = model.BookNum;
			array[23].Value = model.HeathyStuNum;
			array[24].Value = model.TaskTeaNum;
			array[25].Value = model.CollegeTeaNum;
			array[26].Value = model.SeniorTeaNum;
			array[27].Value = model.GraduationNum;
			array[28].Value = model.EnrolStuNum;
			array[29].Value = model.DeviceNum;
			array[30].Value = model.ProTeaNum;
			array[31].Value = model.ArtTeaNum;
			array[32].Value = model.MediaRoomNum;
			array[33].Value = model.AssistArea;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000011 RID: 17 RVA: 0x00003994 File Offset: 0x00001B94
		public bool Delete(int ColumnId, int StageType)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from JC_SchoolInfos_Extend ");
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

		// Token: 0x06000012 RID: 18 RVA: 0x00003A18 File Offset: 0x00001C18
		public JC_SchoolInfos_Extend GetModel(int ColumnId, int StageType)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 * from JC_SchoolInfos_Extend ");
			stringBuilder.Append(" where ColumnId=@ColumnId and StageType=@StageType");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@StageType", SqlDbType.Int, 4)
			};
			array[0].Value = ColumnId;
			array[1].Value = StageType;
			new JC_SchoolInfos_Extend();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			return null;
		}

		// Token: 0x06000013 RID: 19 RVA: 0x00003AD4 File Offset: 0x00001CD4
		public JC_SchoolInfos_Extend DataRowToModel(DataRow row)
		{
			JC_SchoolInfos_Extend jc_SchoolInfos_Extend = new JC_SchoolInfos_Extend();
			if (row != null)
			{
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					jc_SchoolInfos_Extend.ColumnId = int.Parse(row["ColumnId"].ToString());
				}
				if (row["ColumnPath"] != null)
				{
					jc_SchoolInfos_Extend.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["StageType"] != null && row["StageType"].ToString() != "")
				{
					jc_SchoolInfos_Extend.StageType = new int?(int.Parse(row["StageType"].ToString()));
				}
				if (row["GradeNum"] != null && row["GradeNum"].ToString() != "")
				{
					jc_SchoolInfos_Extend.GradeNum = new int?(int.Parse(row["GradeNum"].ToString()));
				}
				if (row["ClassNum"] != null && row["ClassNum"].ToString() != "")
				{
					jc_SchoolInfos_Extend.ClassNum = new int?(int.Parse(row["ClassNum"].ToString()));
				}
				if (row["TeaNum"] != null && row["TeaNum"].ToString() != "")
				{
					jc_SchoolInfos_Extend.TeaNum = new int?(int.Parse(row["TeaNum"].ToString()));
				}
				if (row["StuNum"] != null && row["StuNum"].ToString() != "")
				{
					jc_SchoolInfos_Extend.StuNum = new int?(int.Parse(row["StuNum"].ToString()));
				}
				if (row["BuildArea"] != null && row["BuildArea"].ToString() != "")
				{
					jc_SchoolInfos_Extend.BuildArea = new decimal?(decimal.Parse(row["BuildArea"].ToString()));
				}
				if (row["TotalArea"] != null && row["TotalArea"].ToString() != "")
				{
					jc_SchoolInfos_Extend.TotalArea = new decimal?(decimal.Parse(row["TotalArea"].ToString()));
				}
				if (row["SportArea"] != null && row["SportArea"].ToString() != "")
				{
					jc_SchoolInfos_Extend.SportArea = new decimal?(decimal.Parse(row["SportArea"].ToString()));
				}
				if (row["AssistArea"] != null && row["AssistArea"].ToString() != "")
				{
					jc_SchoolInfos_Extend.AssistArea = new decimal?(decimal.Parse(row["AssistArea"].ToString()));
				}
				if (row["LifeArea"] != null && row["LifeArea"].ToString() != "")
				{
					jc_SchoolInfos_Extend.LifeArea = new decimal?(decimal.Parse(row["LifeArea"].ToString()));
				}
				if (row["WorkArea"] != null && row["WorkArea"].ToString() != "")
				{
					jc_SchoolInfos_Extend.WorkArea = new decimal?(decimal.Parse(row["WorkArea"].ToString()));
				}
				if (row["CanteenArea"] != null && row["CanteenArea"].ToString() != "")
				{
					jc_SchoolInfos_Extend.CanteenArea = new decimal?(decimal.Parse(row["CanteenArea"].ToString()));
				}
				if (row["ClassRoomNum"] != null && row["ClassRoomNum"].ToString() != "")
				{
					jc_SchoolInfos_Extend.ClassRoomNum = new int?(int.Parse(row["ClassRoomNum"].ToString()));
				}
				if (row["ClassRoomArea"] != null && row["ClassRoomArea"].ToString() != "")
				{
					jc_SchoolInfos_Extend.ClassRoomArea = new decimal?(decimal.Parse(row["ClassRoomArea"].ToString()));
				}
				if (row["FunctionNum"] != null && row["FunctionNum"].ToString() != "")
				{
					jc_SchoolInfos_Extend.FunctionNum = new int?(int.Parse(row["FunctionNum"].ToString()));
				}
				if (row["FunctionArea"] != null && row["FunctionArea"].ToString() != "")
				{
					jc_SchoolInfos_Extend.FunctionArea = new decimal?(decimal.Parse(row["FunctionArea"].ToString()));
				}
				if (row["WCAreaWom"] != null && row["WCAreaWom"].ToString() != "")
				{
					jc_SchoolInfos_Extend.WCAreaWom = new decimal?(decimal.Parse(row["WCAreaWom"].ToString()));
				}
				if (row["WCAreaMan"] != null && row["WCAreaMan"].ToString() != "")
				{
					jc_SchoolInfos_Extend.WCAreaMan = new decimal?(decimal.Parse(row["WCAreaMan"].ToString()));
				}
				if (row["PitWomNum"] != null && row["PitWomNum"].ToString() != "")
				{
					jc_SchoolInfos_Extend.PitWomNum = new int?(int.Parse(row["PitWomNum"].ToString()));
				}
				if (row["PitManNum"] != null && row["PitManNum"].ToString() != "")
				{
					jc_SchoolInfos_Extend.PitManNum = new int?(int.Parse(row["PitManNum"].ToString()));
				}
				if (row["PCNum"] != null && row["PCNum"].ToString() != "")
				{
					jc_SchoolInfos_Extend.PCNum = new int?(int.Parse(row["PCNum"].ToString()));
				}
				if (row["BookNum"] != null && row["BookNum"].ToString() != "")
				{
					jc_SchoolInfos_Extend.BookNum = new int?(int.Parse(row["BookNum"].ToString()));
				}
				if (row["HeathyStuNum"] != null && row["HeathyStuNum"].ToString() != "")
				{
					jc_SchoolInfos_Extend.HeathyStuNum = new int?(int.Parse(row["HeathyStuNum"].ToString()));
				}
				if (row["TaskTeaNum"] != null && row["TaskTeaNum"].ToString() != "")
				{
					jc_SchoolInfos_Extend.TaskTeaNum = new int?(int.Parse(row["TaskTeaNum"].ToString()));
				}
				if (row["CollegeTeaNum"] != null && row["CollegeTeaNum"].ToString() != "")
				{
					jc_SchoolInfos_Extend.CollegeTeaNum = new int?(int.Parse(row["CollegeTeaNum"].ToString()));
				}
				if (row["SeniorTeaNum"] != null && row["SeniorTeaNum"].ToString() != "")
				{
					jc_SchoolInfos_Extend.SeniorTeaNum = new int?(int.Parse(row["SeniorTeaNum"].ToString()));
				}
				if (row["GraduationNum"] != null && row["GraduationNum"].ToString() != "")
				{
					jc_SchoolInfos_Extend.GraduationNum = new int?(int.Parse(row["GraduationNum"].ToString()));
				}
				if (row["EnrolStuNum"] != null && row["EnrolStuNum"].ToString() != "")
				{
					jc_SchoolInfos_Extend.EnrolStuNum = new int?(int.Parse(row["EnrolStuNum"].ToString()));
				}
				if (row["DeviceNum"] != null && row["DeviceNum"].ToString() != "")
				{
					jc_SchoolInfos_Extend.DeviceNum = new int?(int.Parse(row["DeviceNum"].ToString()));
				}
				if (row["ProTeaNum"] != null && row["ProTeaNum"].ToString() != "")
				{
					jc_SchoolInfos_Extend.ProTeaNum = new int?(int.Parse(row["ProTeaNum"].ToString()));
				}
				if (row["ArtTeaNum"] != null && row["ArtTeaNum"].ToString() != "")
				{
					jc_SchoolInfos_Extend.ArtTeaNum = new int?(int.Parse(row["ArtTeaNum"].ToString()));
				}
				if (row["MediaRoomNum"] != null && row["MediaRoomNum"].ToString() != "")
				{
					jc_SchoolInfos_Extend.MediaRoomNum = new int?(int.Parse(row["MediaRoomNum"].ToString()));
				}
			}
			return jc_SchoolInfos_Extend;
		}

		// Token: 0x06000014 RID: 20 RVA: 0x00004478 File Offset: 0x00002678
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select * ");
			stringBuilder.Append(" FROM JC_SchoolInfos_Extend ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000015 RID: 21 RVA: 0x000044D4 File Offset: 0x000026D4
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" * ");
			stringBuilder.Append(" FROM JC_SchoolInfos_Extend ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000016 RID: 22 RVA: 0x0000456C File Offset: 0x0000276C
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM JC_SchoolInfos_Extend ");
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

		// Token: 0x06000017 RID: 23 RVA: 0x000045C8 File Offset: 0x000027C8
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
				stringBuilder.Append("order by T.ColumnId desc");
			}
			stringBuilder.Append(")AS Row, T.*  from JC_SchoolInfos_Extend T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000018 RID: 24 RVA: 0x0000467C File Offset: 0x0000287C
		public string GetSingle(string filed, string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select " + filed + " FROM JC_SchoolInfos_Extend ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), null);
			if (single == null)
			{
				return "0";
			}
			return single.ToString();
		}

		// Token: 0x06000019 RID: 25 RVA: 0x000046E8 File Offset: 0x000028E8
		public DataTable GetAvg(int ColumnId, int StageType)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  CAST(TotalArea/StuNum AS decimal(20,2)) AvgTotalArea\r\n                ,CAST(BuildArea/StuNum AS decimal(20,2)) AvgBuildArea\r\n                ,CAST(SportArea/StuNum AS decimal(20,2)) AvgSportArea\r\n                ,CAST(AssistArea/StuNum AS decimal(20,2)) AvgAssistArea\r\n                ,CAST(ClassRoomArea/StuNum AS decimal(20,2)) AvgClassRoomArea\r\n                ,CAST( CAST(FunctionNum AS decimal(20,2))/StuNum AS decimal(20,2)) AvgFunctionNum\r\n                ,CAST(FunctionArea/StuNum AS decimal(20,2)) AvgFunctionArea\r\n                ,CAST(LifeArea/StuNum AS decimal(20,2)) AvgLifeArea\r\n                ,'1:'+CAST(CASE TaskTeaNum when 0 THEN 0 else CAST( CAST(StuNum AS decimal(20,2))/TaskTeaNum AS decimal(20,1)) end as NVARCHAR(20)) AvgTaskTeaNum\r\n                ,CASE TeaNum when 0 THEN 0 else CAST( CAST(StuNum AS decimal(20,2))/ClassNum AS decimal(20,1)) END  AvgClassNum\r\n                ,CAST(CASE PCNum when 0 THEN 0 else CAST( CAST(StuNum AS decimal(20,2))/PCNum AS decimal(20,1)) END AS NVARCHAR(20))+':1' AvgPCNum\r\n                ,CAST( CAST(BookNum AS decimal(20,2))/StuNum AS decimal(20,1)) AvgBookNum\r\n                ,CAST(CAST(DeviceNum AS decimal(20,2))/StuNum AS decimal(20,1)) AvgDeviceNum\r\n                ,CAST(CAST(MediaRoomNum AS decimal(20,2))*100/StuNum AS decimal(20,2)) AvgMediaRoomNum\r\n                ,CAST(CAST(ArtTeaNum AS decimal(20,2))*100/StuNum AS decimal(20,2)) AvgArtTeaNum\r\n                ,CASE TeaNum when 0 THEN 0 else CAST(CAST(CollegeTeaNum AS decimal(20,2))/TeaNum AS decimal(20,2))*100 end AvgCollegeTeaNum\r\n                ,CAST(CAST(CollegeTeaNum AS decimal(20,2))/StuNum AS decimal(20,2)) AvgCollegeStu\r\n                ,CASE TeaNum when 0 THEN 0 else CAST(CAST(SeniorTeaNum AS decimal(20,2))/TeaNum AS decimal(20,2))*100 end AvgSeniorTeaNum\r\n                ,CAST(CAST(SeniorTeaNum AS decimal(20,2))/StuNum AS decimal(20,2))  AvgSeniorStu\r\n                ,CAST(CAST(ProTeaNum AS decimal(20,2))*100/StuNum AS decimal(20,2))  AvgProTeaNum\r\n                ,CASE EnrolStuNum when 0 THEN 0 else CAST(CAST(GraduationNum AS decimal(20,2))/EnrolStuNum AS decimal(20,2))*100 end AvgGraduationNum\r\n                ,CAST(CAST(HeathyStuNum AS decimal(20,2))/StuNum AS decimal(20,2))*100 AvgHeathyStuNum,ColumnId,ColumnPath,StageType FROM JC_SchoolInfos_Extend  ");
			stringBuilder.Append(" where ColumnId=@ColumnId and StageType=@StageType and StuNum>0");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@StageType", SqlDbType.Int, 4)
			};
			array[0].Value = ColumnId;
			array[1].Value = StageType;
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			return dataSet.Tables[0];
		}

		// Token: 0x0600001A RID: 26 RVA: 0x00004770 File Offset: 0x00002970
		public DataTable GetAvgDiff(string ColumnPath, int StageType)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  \r\n                SportArea/StuNum  AvgSportArea\r\n                ,AssistArea/StuNum  AvgAssistArea\r\n                , CAST(TaskTeaNum AS decimal(20,2))/StuNum  AvgTaskTeaNum\r\n                ,CAST(PCNum*100 AS decimal(20,2))/StuNum AvgPCNum\r\n                ,CAST(BookNum AS decimal(20,2))/StuNum  AvgBookNum\r\n                ,CAST(DeviceNum AS decimal(20,2))/StuNum  AvgDeviceNum\r\n                ,CAST(CollegeTeaNum AS decimal(20,2))/StuNum  AvgCollegeTeaNum\r\n                ,CAST(SeniorTeaNum AS decimal(20,2))/StuNum   AvgSeniorStu\r\n                 FROM JC_SchoolInfos_Extend");
			stringBuilder.Append(" where ColumnPath like @ColumnId+'|%' and StageType=@StageType and StuNum>0");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.NVarChar, 255),
				new SqlParameter("@StageType", SqlDbType.Int, 4)
			};
			array[0].Value = ColumnPath;
			array[1].Value = StageType;
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			return dataSet.Tables[0];
		}
	}
}
