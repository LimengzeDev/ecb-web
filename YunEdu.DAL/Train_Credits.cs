using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YunEdu.DBUtility;
using YunEdu.Model;

namespace YunEdu.DAL
{
	// Token: 0x02000028 RID: 40
	public class Train_Credits
	{
		// Token: 0x06000215 RID: 533 RVA: 0x000268BC File Offset: 0x000258BC
		public bool Exists(Guid CreditID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@CreditID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = CreditID;
			int num2;
			int num = DbHelperSQL.RunProcedure("Train_Credits_Exists", array, out num2, null);
			return num == 1;
		}

		// Token: 0x06000216 RID: 534 RVA: 0x00026920 File Offset: 0x00025920
		public int Add(Train_Credits model)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@CreditID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@TeacherID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@TeacherIdCard", SqlDbType.VarChar, 100),
				new SqlParameter("@EducationId", SqlDbType.Int, 4),
				new SqlParameter("@CreditSummary", SqlDbType.Text),
				new SqlParameter("@SchoolProfessional", SqlDbType.VarChar, 100),
				new SqlParameter("@CreditScore", SqlDbType.Int, 4),
				new SqlParameter("@PlanID", SqlDbType.Int, 4),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@IsPassSchool", SqlDbType.Bit, 1),
				new SqlParameter("@SchoolPassBy", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ShoolPassTime", SqlDbType.DateTime),
				new SqlParameter("@ShoolPassSummary", SqlDbType.NVarChar, 200),
				new SqlParameter("@IsPassCounty", SqlDbType.Bit, 1),
				new SqlParameter("@CountyPassBy", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CountyPassTime", SqlDbType.DateTime),
				new SqlParameter("@CountyPassSummary", SqlDbType.NVarChar, 200),
				new SqlParameter("@IsOver", SqlDbType.Bit, 1),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.VarChar, 100),
				new SqlParameter("@FilePath1", SqlDbType.VarChar, 200),
				new SqlParameter("@FilePath2", SqlDbType.VarChar, 200),
				new SqlParameter("@FilePath3", SqlDbType.VarChar, 200),
				new SqlParameter("@FilePath4", SqlDbType.VarChar, 200),
				new SqlParameter("@FilePath5", SqlDbType.VarChar, 200),
				new SqlParameter("@FilePath6", SqlDbType.VarChar, 200),
				new SqlParameter("@FilePath7", SqlDbType.VarChar, 200),
				new SqlParameter("@CreditYear", SqlDbType.Int, 4),
				new SqlParameter("@IsPassProvince", SqlDbType.Bit, 1),
				new SqlParameter("@ProvincePassTime", SqlDbType.DateTime),
				new SqlParameter("@ProvincePassBy", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.CreditID;
			array[1].Value = model.TeacherID;
			array[2].Value = model.TeacherIdCard;
			array[3].Value = model.EducationId;
			array[4].Value = model.CreditSummary;
			array[5].Value = model.SchoolProfessional;
			array[6].Value = model.CreditScore;
			array[7].Value = model.PlanID;
			array[8].Value = model.CreateTime;
			array[9].Value = model.IsPassSchool;
			array[10].Value = model.SchoolPassBy;
			array[11].Value = model.ShoolPassTime;
			array[12].Value = model.ShoolPassSummary;
			array[13].Value = model.IsPassCounty;
			array[14].Value = model.CountyPassBy;
			array[15].Value = model.CountyPassTime;
			array[16].Value = model.CountyPassSummary;
			array[17].Value = model.IsOver;
			array[18].Value = model.ColumnId;
			array[19].Value = model.ColumnPath;
			array[20].Value = model.FilePath1;
			array[21].Value = model.FilePath2;
			array[22].Value = model.FilePath3;
			array[23].Value = model.FilePath4;
			array[24].Value = model.FilePath5;
			array[25].Value = model.FilePath6;
			array[26].Value = model.FilePath7;
			array[27].Value = model.CreditYear;
			array[28].Value = model.IsPassProvince;
			array[29].Value = model.ProvincePassTime;
			array[30].Value = model.ProvincePassBy;
			int num;
			return DbHelperSQL.RunProcedure("Train_Credits_ADD", array, out num, null);
		}

		// Token: 0x06000217 RID: 535 RVA: 0x00026DAC File Offset: 0x00025DAC
		public bool Update(Train_Credits model)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@CreditID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@TeacherID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@TeacherIdCard", SqlDbType.VarChar, 100),
				new SqlParameter("@EducationId", SqlDbType.Int, 4),
				new SqlParameter("@CreditSummary", SqlDbType.Text),
				new SqlParameter("@SchoolProfessional", SqlDbType.VarChar, 100),
				new SqlParameter("@CreditScore", SqlDbType.Int, 4),
				new SqlParameter("@PlanID", SqlDbType.Int, 4),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@IsPassSchool", SqlDbType.Bit, 1),
				new SqlParameter("@SchoolPassBy", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ShoolPassTime", SqlDbType.DateTime),
				new SqlParameter("@ShoolPassSummary", SqlDbType.NVarChar, 200),
				new SqlParameter("@IsPassCounty", SqlDbType.Bit, 1),
				new SqlParameter("@CountyPassBy", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CountyPassTime", SqlDbType.DateTime),
				new SqlParameter("@CountyPassSummary", SqlDbType.NVarChar, 200),
				new SqlParameter("@IsOver", SqlDbType.Bit, 1),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.VarChar, 100),
				new SqlParameter("@FilePath1", SqlDbType.VarChar, 200),
				new SqlParameter("@FilePath2", SqlDbType.VarChar, 200),
				new SqlParameter("@FilePath3", SqlDbType.VarChar, 200),
				new SqlParameter("@FilePath4", SqlDbType.VarChar, 200),
				new SqlParameter("@FilePath5", SqlDbType.VarChar, 200),
				new SqlParameter("@FilePath6", SqlDbType.VarChar, 200),
				new SqlParameter("@FilePath7", SqlDbType.VarChar, 200),
				new SqlParameter("@CreditYear", SqlDbType.Int, 4),
				new SqlParameter("@IsPassProvince", SqlDbType.Bit, 1),
				new SqlParameter("@ProvincePassTime", SqlDbType.DateTime),
				new SqlParameter("@ProvincePassBy", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.CreditID;
			array[1].Value = model.TeacherID;
			array[2].Value = model.TeacherIdCard;
			array[3].Value = model.EducationId;
			array[4].Value = model.CreditSummary;
			array[5].Value = model.SchoolProfessional;
			array[6].Value = model.CreditScore;
			array[7].Value = model.PlanID;
			array[8].Value = model.CreateTime;
			array[9].Value = model.IsPassSchool;
			array[10].Value = model.SchoolPassBy;
			array[11].Value = model.ShoolPassTime;
			array[12].Value = model.ShoolPassSummary;
			array[13].Value = model.IsPassCounty;
			array[14].Value = model.CountyPassBy;
			array[15].Value = model.CountyPassTime;
			array[16].Value = model.CountyPassSummary;
			array[17].Value = model.IsOver;
			array[18].Value = model.ColumnId;
			array[19].Value = model.ColumnPath;
			array[20].Value = model.FilePath1;
			array[21].Value = model.FilePath2;
			array[22].Value = model.FilePath3;
			array[23].Value = model.FilePath4;
			array[24].Value = model.FilePath5;
			array[25].Value = model.FilePath6;
			array[26].Value = model.FilePath7;
			array[27].Value = model.CreditYear;
			array[28].Value = model.IsPassProvince;
			array[29].Value = model.ProvincePassTime;
			array[30].Value = model.ProvincePassBy;
			DbHelperSQL.RunProcedure("Train_Credits_Update", array, out num, null);
			return num > 0;
		}

		// Token: 0x06000218 RID: 536 RVA: 0x00027250 File Offset: 0x00026250
		public bool Delete(Guid CreditID)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@CreditID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = CreditID;
			DbHelperSQL.RunProcedure("Train_Credits_Delete", array, out num, null);
			return num > 0;
		}

		// Token: 0x06000219 RID: 537 RVA: 0x000272B0 File Offset: 0x000262B0
		public bool DeleteList(string CreditIDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from Train_Credits ");
			stringBuilder.Append(" where CreditID in (" + CreditIDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x0600021A RID: 538 RVA: 0x0002730C File Offset: 0x0002630C
		public Train_Credits GetModel(Guid CreditID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@CreditID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = CreditID;
			Train_Credits train_Credits = new Train_Credits();
			DataSet dataSet = DbHelperSQL.RunProcedure("Train_Credits_GetModel", array, "ds", null);
			Train_Credits result;
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				if (dataSet.Tables[0].Rows[0]["CreditID"] != null && dataSet.Tables[0].Rows[0]["CreditID"].ToString() != "")
				{
					train_Credits.CreditID = new Guid(dataSet.Tables[0].Rows[0]["CreditID"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["TeacherID"] != null && dataSet.Tables[0].Rows[0]["TeacherID"].ToString() != "")
				{
					train_Credits.TeacherID = new Guid(dataSet.Tables[0].Rows[0]["TeacherID"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["TeacherIdCard"] != null && dataSet.Tables[0].Rows[0]["TeacherIdCard"].ToString() != "")
				{
					train_Credits.TeacherIdCard = dataSet.Tables[0].Rows[0]["TeacherIdCard"].ToString();
				}
				if (dataSet.Tables[0].Rows[0]["EducationId"] != null && dataSet.Tables[0].Rows[0]["EducationId"].ToString() != "")
				{
					train_Credits.EducationId = int.Parse(dataSet.Tables[0].Rows[0]["EducationId"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["CreditSummary"] != null && dataSet.Tables[0].Rows[0]["CreditSummary"].ToString() != "")
				{
					train_Credits.CreditSummary = dataSet.Tables[0].Rows[0]["CreditSummary"].ToString();
				}
				if (dataSet.Tables[0].Rows[0]["SchoolProfessional"] != null && dataSet.Tables[0].Rows[0]["SchoolProfessional"].ToString() != "")
				{
					train_Credits.SchoolProfessional = dataSet.Tables[0].Rows[0]["SchoolProfessional"].ToString();
				}
				if (dataSet.Tables[0].Rows[0]["CreditScore"] != null && dataSet.Tables[0].Rows[0]["CreditScore"].ToString() != "")
				{
					train_Credits.CreditScore = int.Parse(dataSet.Tables[0].Rows[0]["CreditScore"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["PlanID"] != null && dataSet.Tables[0].Rows[0]["PlanID"].ToString() != "")
				{
					train_Credits.PlanID = int.Parse(dataSet.Tables[0].Rows[0]["PlanID"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["CreateTime"] != null && dataSet.Tables[0].Rows[0]["CreateTime"].ToString() != "")
				{
					train_Credits.CreateTime = DateTime.Parse(dataSet.Tables[0].Rows[0]["CreateTime"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["IsPassSchool"] != null && dataSet.Tables[0].Rows[0]["IsPassSchool"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["IsPassSchool"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsPassSchool"].ToString().ToLower() == "true")
					{
						train_Credits.IsPassSchool = true;
					}
					else
					{
						train_Credits.IsPassSchool = false;
					}
				}
				if (dataSet.Tables[0].Rows[0]["SchoolPassBy"] != null && dataSet.Tables[0].Rows[0]["SchoolPassBy"].ToString() != "")
				{
					train_Credits.SchoolPassBy = new Guid(dataSet.Tables[0].Rows[0]["SchoolPassBy"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["ShoolPassTime"] != null && dataSet.Tables[0].Rows[0]["ShoolPassTime"].ToString() != "")
				{
					train_Credits.ShoolPassTime = DateTime.Parse(dataSet.Tables[0].Rows[0]["ShoolPassTime"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["ShoolPassSummary"] != null && dataSet.Tables[0].Rows[0]["ShoolPassSummary"].ToString() != "")
				{
					train_Credits.ShoolPassSummary = dataSet.Tables[0].Rows[0]["ShoolPassSummary"].ToString();
				}
				if (dataSet.Tables[0].Rows[0]["IsPassCounty"] != null && dataSet.Tables[0].Rows[0]["IsPassCounty"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["IsPassCounty"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsPassCounty"].ToString().ToLower() == "true")
					{
						train_Credits.IsPassCounty = true;
					}
					else
					{
						train_Credits.IsPassCounty = false;
					}
				}
				if (dataSet.Tables[0].Rows[0]["CountyPassBy"] != null && dataSet.Tables[0].Rows[0]["CountyPassBy"].ToString() != "")
				{
					train_Credits.CountyPassBy = new Guid(dataSet.Tables[0].Rows[0]["CountyPassBy"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["CountyPassTime"] != null && dataSet.Tables[0].Rows[0]["CountyPassTime"].ToString() != "")
				{
					train_Credits.CountyPassTime = DateTime.Parse(dataSet.Tables[0].Rows[0]["CountyPassTime"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["CountyPassSummary"] != null && dataSet.Tables[0].Rows[0]["CountyPassSummary"].ToString() != "")
				{
					train_Credits.CountyPassSummary = dataSet.Tables[0].Rows[0]["CountyPassSummary"].ToString();
				}
				if (dataSet.Tables[0].Rows[0]["IsOver"] != null && dataSet.Tables[0].Rows[0]["IsOver"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["IsOver"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsOver"].ToString().ToLower() == "true")
					{
						train_Credits.IsOver = true;
					}
					else
					{
						train_Credits.IsOver = false;
					}
				}
				if (dataSet.Tables[0].Rows[0]["ColumnId"] != null && dataSet.Tables[0].Rows[0]["ColumnId"].ToString() != "")
				{
					train_Credits.ColumnId = int.Parse(dataSet.Tables[0].Rows[0]["ColumnId"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["ColumnPath"] != null && dataSet.Tables[0].Rows[0]["ColumnPath"].ToString() != "")
				{
					train_Credits.ColumnPath = dataSet.Tables[0].Rows[0]["ColumnPath"].ToString();
				}
				if (dataSet.Tables[0].Rows[0]["FilePath1"] != null && dataSet.Tables[0].Rows[0]["FilePath1"].ToString() != "")
				{
					train_Credits.FilePath1 = dataSet.Tables[0].Rows[0]["FilePath1"].ToString();
				}
				if (dataSet.Tables[0].Rows[0]["FilePath2"] != null && dataSet.Tables[0].Rows[0]["FilePath2"].ToString() != "")
				{
					train_Credits.FilePath2 = dataSet.Tables[0].Rows[0]["FilePath2"].ToString();
				}
				if (dataSet.Tables[0].Rows[0]["FilePath3"] != null && dataSet.Tables[0].Rows[0]["FilePath3"].ToString() != "")
				{
					train_Credits.FilePath3 = dataSet.Tables[0].Rows[0]["FilePath3"].ToString();
				}
				if (dataSet.Tables[0].Rows[0]["FilePath4"] != null && dataSet.Tables[0].Rows[0]["FilePath4"].ToString() != "")
				{
					train_Credits.FilePath4 = dataSet.Tables[0].Rows[0]["FilePath4"].ToString();
				}
				if (dataSet.Tables[0].Rows[0]["FilePath5"] != null && dataSet.Tables[0].Rows[0]["FilePath5"].ToString() != "")
				{
					train_Credits.FilePath5 = dataSet.Tables[0].Rows[0]["FilePath5"].ToString();
				}
				if (dataSet.Tables[0].Rows[0]["FilePath6"] != null && dataSet.Tables[0].Rows[0]["FilePath6"].ToString() != "")
				{
					train_Credits.FilePath6 = dataSet.Tables[0].Rows[0]["FilePath6"].ToString();
				}
				if (dataSet.Tables[0].Rows[0]["FilePath7"] != null && dataSet.Tables[0].Rows[0]["FilePath7"].ToString() != "")
				{
					train_Credits.FilePath7 = dataSet.Tables[0].Rows[0]["FilePath7"].ToString();
				}
				if (dataSet.Tables[0].Rows[0]["CreditYear"] != null && dataSet.Tables[0].Rows[0]["CreditYear"].ToString() != "")
				{
					train_Credits.CreditYear = int.Parse(dataSet.Tables[0].Rows[0]["CreditYear"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["IsPassProvince"] != null && dataSet.Tables[0].Rows[0]["IsPassProvince"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["IsPassProvince"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsPassProvince"].ToString().ToLower() == "true")
					{
						train_Credits.IsPassProvince = new bool?(true);
					}
					else
					{
						train_Credits.IsPassProvince = new bool?(false);
					}
				}
				if (dataSet.Tables[0].Rows[0]["ProvincePassTime"] != null && dataSet.Tables[0].Rows[0]["ProvincePassTime"].ToString() != "")
				{
					train_Credits.ProvincePassTime = new DateTime?(DateTime.Parse(dataSet.Tables[0].Rows[0]["ProvincePassTime"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["ProvincePassBy"] != null && dataSet.Tables[0].Rows[0]["ProvincePassBy"].ToString() != "")
				{
					train_Credits.ProvincePassBy = new Guid(dataSet.Tables[0].Rows[0]["ProvincePassBy"].ToString());
				}
				result = train_Credits;
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x0600021B RID: 539 RVA: 0x000286B4 File Offset: 0x000276B4
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select *  ");
			stringBuilder.Append(" FROM Train_Credits ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600021C RID: 540 RVA: 0x0002871C File Offset: 0x0002771C
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" * ");
			stringBuilder.Append(" FROM Train_Credits ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600021D RID: 541 RVA: 0x000287C8 File Offset: 0x000277C8
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM Train_Credits ");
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

		// Token: 0x0600021E RID: 542 RVA: 0x0002883C File Offset: 0x0002783C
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
				stringBuilder.Append("order by T.CreditID desc");
			}
			stringBuilder.Append(")AS Row, T.*  from Train_Credits T ");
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
