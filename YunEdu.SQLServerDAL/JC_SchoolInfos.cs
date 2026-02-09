using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YunEdu.DBUtility;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.SQLServerDAL
{
	// Token: 0x02000025 RID: 37
	public class JC_SchoolInfos : IJC_SchoolInfos
	{
		// Token: 0x060001FC RID: 508 RVA: 0x0001F1F8 File Offset: 0x0001D3F8
		public int GetMaxId()
		{
			return DbHelperSQL.GetMaxID("ColumnID", "JC_SchoolInfos");
		}

		// Token: 0x060001FD RID: 509 RVA: 0x0001F21C File Offset: 0x0001D41C
		public bool Exists(int ColumnID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnID", SqlDbType.Int, 4)
			};
			array[0].Value = ColumnID;
			int num2;
			int num = DbHelperSQL.RunProcedure("UP_JC_SchoolInfos_Exists", array, out num2, null);
			return num == 1;
		}

		// Token: 0x060001FE RID: 510 RVA: 0x0001F27C File Offset: 0x0001D47C
		public bool Add(JC_SchoolInfos model)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnID", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@SchoolCode", SqlDbType.NVarChar, 20),
				new SqlParameter("@SchoolName", SqlDbType.NVarChar, 50),
				new SqlParameter("@SchoolNameEN", SqlDbType.NVarChar, 100),
				new SqlParameter("@AreaCode", SqlDbType.NVarChar, 20),
				new SqlParameter("@Address", SqlDbType.NVarChar, 50),
				new SqlParameter("@StationTypeCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@EduAdminName", SqlDbType.NVarChar, 50),
				new SqlParameter("@EduAdminCode", SqlDbType.NVarChar, 20),
				new SqlParameter("@BelongEduAdminName", SqlDbType.NVarChar, 50),
				new SqlParameter("@BelongEduAdminCode", SqlDbType.NVarChar, 20),
				new SqlParameter("@EduTypeCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@SponsorTypeCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@HeadmasterName", SqlDbType.NVarChar, 10),
				new SqlParameter("@HeadmasterPhone", SqlDbType.NVarChar, 15),
				new SqlParameter("@OfficePhone", SqlDbType.NVarChar, 50),
				new SqlParameter("@FaxPhone", SqlDbType.NVarChar, 50),
				new SqlParameter("@PostalCode", SqlDbType.NVarChar, 6),
				new SqlParameter("@HomePage", SqlDbType.NVarChar, 255),
				new SqlParameter("@SchoolEmail", SqlDbType.NVarChar, 50),
				new SqlParameter("@PreparerEmail", SqlDbType.NVarChar, 50),
				new SqlParameter("@SetClassTypeCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@SchoolingLength", SqlDbType.NChar, 1),
				new SqlParameter("@OrgCode", SqlDbType.NVarChar, 20),
				new SqlParameter("@LegalPersonCode", SqlDbType.NVarChar, 20),
				new SqlParameter("@SchoolYear", SqlDbType.Int, 4),
				new SqlParameter("@SchoolDay", SqlDbType.DateTime),
				new SqlParameter("@SchoolLandRights", SqlDbType.NVarChar, 10),
				new SqlParameter("@LandCardNo", SqlDbType.NVarChar, 60),
				new SqlParameter("@lodgeTypeCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@Altitude", SqlDbType.Float, 8),
				new SqlParameter("@Longitude", SqlDbType.Float, 8),
				new SqlParameter("@Latitude", SqlDbType.Float, 8),
				new SqlParameter("@LocationEconomicCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@LocationNationCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@LocationAreaCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@RecruitRadius", SqlDbType.NVarChar, 50),
				new SqlParameter("@FirstTeachingLanguage", SqlDbType.NVarChar, 10),
				new SqlParameter("@SecondTeachingLanguage", SqlDbType.NVarChar, 10),
				new SqlParameter("@IsIndependentMinoritySchool", SqlDbType.Bit, 1),
				new SqlParameter("@HistoricalDevelopment", SqlDbType.NVarChar, -1)
			};
			array[0].Value = model.ColumnID;
			array[1].Value = model.ColumnPath;
			array[2].Value = model.SchoolCode;
			array[3].Value = model.SchoolName;
			array[4].Value = model.SchoolNameEN;
			array[5].Value = model.AreaCode;
			array[6].Value = model.Address;
			array[7].Value = model.StationTypeCode;
			array[8].Value = model.EduAdminName;
			array[9].Value = model.EduAdminCode;
			array[10].Value = model.BelongEduAdminName;
			array[11].Value = model.BelongEduAdminCode;
			array[12].Value = model.EduTypeCode;
			array[13].Value = model.SponsorTypeCode;
			array[14].Value = model.HeadmasterName;
			array[15].Value = model.HeadmasterPhone;
			array[16].Value = model.OfficePhone;
			array[17].Value = model.FaxPhone;
			array[18].Value = model.PostalCode;
			array[19].Value = model.HomePage;
			array[20].Value = model.SchoolEmail;
			array[21].Value = model.PreparerEmail;
			array[22].Value = model.SetClassTypeCode;
			array[23].Value = model.SchoolingLength;
			array[24].Value = model.OrgCode;
			array[25].Value = model.LegalPersonCode;
			array[26].Value = model.SchoolYear;
			array[27].Value = model.SchoolDay;
			array[28].Value = model.SchoolLandRights;
			array[29].Value = model.LandCardNo;
			array[30].Value = model.lodgeTypeCode;
			array[31].Value = model.Altitude;
			array[32].Value = model.Longitude;
			array[33].Value = model.Latitude;
			array[34].Value = model.LocationEconomicCode;
			array[35].Value = model.LocationNationCode;
			array[36].Value = model.LocationAreaCode;
			array[37].Value = model.RecruitRadius;
			array[38].Value = model.FirstTeachingLanguage;
			array[39].Value = model.SecondTeachingLanguage;
			array[40].Value = model.IsIndependentMinoritySchool;
			array[41].Value = model.HistoricalDevelopment;
			int num;
			DbHelperSQL.RunProcedure("UP_JC_SchoolInfos_ADD", array, out num, null);
			return num > 0;
		}

		// Token: 0x060001FF RID: 511 RVA: 0x0001F854 File Offset: 0x0001DA54
		public bool Update(JC_SchoolInfos model)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnID", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@SchoolCode", SqlDbType.NVarChar, 20),
				new SqlParameter("@SchoolName", SqlDbType.NVarChar, 50),
				new SqlParameter("@SchoolNameEN", SqlDbType.NVarChar, 100),
				new SqlParameter("@AreaCode", SqlDbType.NVarChar, 20),
				new SqlParameter("@Address", SqlDbType.NVarChar, 50),
				new SqlParameter("@StationTypeCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@EduAdminName", SqlDbType.NVarChar, 50),
				new SqlParameter("@EduAdminCode", SqlDbType.NVarChar, 20),
				new SqlParameter("@BelongEduAdminName", SqlDbType.NVarChar, 50),
				new SqlParameter("@BelongEduAdminCode", SqlDbType.NVarChar, 20),
				new SqlParameter("@EduTypeCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@SponsorTypeCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@HeadmasterName", SqlDbType.NVarChar, 10),
				new SqlParameter("@HeadmasterPhone", SqlDbType.NVarChar, 15),
				new SqlParameter("@OfficePhone", SqlDbType.NVarChar, 50),
				new SqlParameter("@FaxPhone", SqlDbType.NVarChar, 50),
				new SqlParameter("@PostalCode", SqlDbType.NVarChar, 6),
				new SqlParameter("@HomePage", SqlDbType.NVarChar, 255),
				new SqlParameter("@SchoolEmail", SqlDbType.NVarChar, 50),
				new SqlParameter("@PreparerEmail", SqlDbType.NVarChar, 50),
				new SqlParameter("@SetClassTypeCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@SchoolingLength", SqlDbType.NChar, 1),
				new SqlParameter("@OrgCode", SqlDbType.NVarChar, 20),
				new SqlParameter("@LegalPersonCode", SqlDbType.NVarChar, 20),
				new SqlParameter("@SchoolYear", SqlDbType.Int, 4),
				new SqlParameter("@SchoolDay", SqlDbType.DateTime),
				new SqlParameter("@SchoolLandRights", SqlDbType.NVarChar, 10),
				new SqlParameter("@LandCardNo", SqlDbType.NVarChar, 60),
				new SqlParameter("@lodgeTypeCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@Altitude", SqlDbType.Float, 8),
				new SqlParameter("@Longitude", SqlDbType.Float, 8),
				new SqlParameter("@Latitude", SqlDbType.Float, 8),
				new SqlParameter("@LocationEconomicCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@LocationNationCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@LocationAreaCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@RecruitRadius", SqlDbType.NVarChar, 50),
				new SqlParameter("@FirstTeachingLanguage", SqlDbType.NVarChar, 10),
				new SqlParameter("@SecondTeachingLanguage", SqlDbType.NVarChar, 10),
				new SqlParameter("@IsIndependentMinoritySchool", SqlDbType.Bit, 1),
				new SqlParameter("@HistoricalDevelopment", SqlDbType.NVarChar, -1)
			};
			array[0].Value = model.ColumnID;
			array[1].Value = model.ColumnPath;
			array[2].Value = model.SchoolCode;
			array[3].Value = model.SchoolName;
			array[4].Value = model.SchoolNameEN;
			array[5].Value = model.AreaCode;
			array[6].Value = model.Address;
			array[7].Value = model.StationTypeCode;
			array[8].Value = model.EduAdminName;
			array[9].Value = model.EduAdminCode;
			array[10].Value = model.BelongEduAdminName;
			array[11].Value = model.BelongEduAdminCode;
			array[12].Value = model.EduTypeCode;
			array[13].Value = model.SponsorTypeCode;
			array[14].Value = model.HeadmasterName;
			array[15].Value = model.HeadmasterPhone;
			array[16].Value = model.OfficePhone;
			array[17].Value = model.FaxPhone;
			array[18].Value = model.PostalCode;
			array[19].Value = model.HomePage;
			array[20].Value = model.SchoolEmail;
			array[21].Value = model.PreparerEmail;
			array[22].Value = model.SetClassTypeCode;
			array[23].Value = model.SchoolingLength;
			array[24].Value = model.OrgCode;
			array[25].Value = model.LegalPersonCode;
			array[26].Value = model.SchoolYear;
			array[27].Value = model.SchoolDay;
			array[28].Value = model.SchoolLandRights;
			array[29].Value = model.LandCardNo;
			array[30].Value = model.lodgeTypeCode;
			array[31].Value = model.Altitude;
			array[32].Value = model.Longitude;
			array[33].Value = model.Latitude;
			array[34].Value = model.LocationEconomicCode;
			array[35].Value = model.LocationNationCode;
			array[36].Value = model.LocationAreaCode;
			array[37].Value = model.RecruitRadius;
			array[38].Value = model.FirstTeachingLanguage;
			array[39].Value = model.SecondTeachingLanguage;
			array[40].Value = model.IsIndependentMinoritySchool;
			array[41].Value = model.HistoricalDevelopment;
			DbHelperSQL.RunProcedure("UP_JC_SchoolInfos_Update", array, out num, null);
			return num > 0;
		}

		// Token: 0x06000200 RID: 512 RVA: 0x0001FE2C File Offset: 0x0001E02C
		public bool Delete(int ColumnID)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnID", SqlDbType.Int, 4)
			};
			array[0].Value = ColumnID;
			DbHelperSQL.RunProcedure("UP_JC_SchoolInfos_Delete", array, out num, null);
			return num > 0;
		}

		// Token: 0x06000201 RID: 513 RVA: 0x0001FE8C File Offset: 0x0001E08C
		public bool DeleteList(string ColumnIDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from JC_SchoolInfos ");
			stringBuilder.Append(" where ColumnID in (" + ColumnIDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000202 RID: 514 RVA: 0x0001FEE8 File Offset: 0x0001E0E8
		public JC_SchoolInfos GetModel(int ColumnID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnID", SqlDbType.Int, 4)
			};
			array[0].Value = ColumnID;
			JC_SchoolInfos jc_SchoolInfos = new JC_SchoolInfos();
			DataSet dataSet = DbHelperSQL.RunProcedure("UP_JC_SchoolInfos_GetModel", array, "ds", null);
			JC_SchoolInfos result;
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

		// Token: 0x06000203 RID: 515 RVA: 0x0001FF84 File Offset: 0x0001E184
		public JC_SchoolInfos DataRowToModel(DataRow row)
		{
			JC_SchoolInfos jc_SchoolInfos = new JC_SchoolInfos();
			if (row != null)
			{
				if (row["ColumnID"] != null && row["ColumnID"].ToString() != "")
				{
					jc_SchoolInfos.ColumnID = int.Parse(row["ColumnID"].ToString());
				}
				if (row["ColumnPath"] != null)
				{
					jc_SchoolInfos.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["SchoolCode"] != null)
				{
					jc_SchoolInfos.SchoolCode = row["SchoolCode"].ToString();
				}
				if (row["SchoolName"] != null)
				{
					jc_SchoolInfos.SchoolName = row["SchoolName"].ToString();
				}
				if (row["SchoolNameEN"] != null)
				{
					jc_SchoolInfos.SchoolNameEN = row["SchoolNameEN"].ToString();
				}
				if (row["AreaCode"] != null)
				{
					jc_SchoolInfos.AreaCode = row["AreaCode"].ToString();
				}
				if (row["Address"] != null)
				{
					jc_SchoolInfos.Address = row["Address"].ToString();
				}
				if (row["StationTypeCode"] != null)
				{
					jc_SchoolInfos.StationTypeCode = row["StationTypeCode"].ToString();
				}
				if (row["EduAdminName"] != null)
				{
					jc_SchoolInfos.EduAdminName = row["EduAdminName"].ToString();
				}
				if (row["EduAdminCode"] != null)
				{
					jc_SchoolInfos.EduAdminCode = row["EduAdminCode"].ToString();
				}
				if (row["BelongEduAdminName"] != null)
				{
					jc_SchoolInfos.BelongEduAdminName = row["BelongEduAdminName"].ToString();
				}
				if (row["BelongEduAdminCode"] != null)
				{
					jc_SchoolInfos.BelongEduAdminCode = row["BelongEduAdminCode"].ToString();
				}
				if (row["EduTypeCode"] != null)
				{
					jc_SchoolInfos.EduTypeCode = row["EduTypeCode"].ToString();
				}
				if (row["SponsorTypeCode"] != null)
				{
					jc_SchoolInfos.SponsorTypeCode = row["SponsorTypeCode"].ToString();
				}
				if (row["HeadmasterName"] != null)
				{
					jc_SchoolInfos.HeadmasterName = row["HeadmasterName"].ToString();
				}
				if (row["HeadmasterPhone"] != null)
				{
					jc_SchoolInfos.HeadmasterPhone = row["HeadmasterPhone"].ToString();
				}
				if (row["OfficePhone"] != null)
				{
					jc_SchoolInfos.OfficePhone = row["OfficePhone"].ToString();
				}
				if (row["FaxPhone"] != null)
				{
					jc_SchoolInfos.FaxPhone = row["FaxPhone"].ToString();
				}
				if (row["PostalCode"] != null)
				{
					jc_SchoolInfos.PostalCode = row["PostalCode"].ToString();
				}
				if (row["HomePage"] != null)
				{
					jc_SchoolInfos.HomePage = row["HomePage"].ToString();
				}
				if (row["SchoolEmail"] != null)
				{
					jc_SchoolInfos.SchoolEmail = row["SchoolEmail"].ToString();
				}
				if (row["PreparerEmail"] != null)
				{
					jc_SchoolInfos.PreparerEmail = row["PreparerEmail"].ToString();
				}
				if (row["SetClassTypeCode"] != null)
				{
					jc_SchoolInfos.SetClassTypeCode = row["SetClassTypeCode"].ToString();
				}
				if (row["SchoolingLength"] != null)
				{
					jc_SchoolInfos.SchoolingLength = row["SchoolingLength"].ToString();
				}
				if (row["OrgCode"] != null)
				{
					jc_SchoolInfos.OrgCode = row["OrgCode"].ToString();
				}
				if (row["LegalPersonCode"] != null)
				{
					jc_SchoolInfos.LegalPersonCode = row["LegalPersonCode"].ToString();
				}
				if (row["SchoolYear"] != null && row["SchoolYear"].ToString() != "")
				{
					jc_SchoolInfos.SchoolYear = new int?(int.Parse(row["SchoolYear"].ToString()));
				}
				if (row["SchoolDay"] != null && row["SchoolDay"].ToString() != "")
				{
					jc_SchoolInfos.SchoolDay = new DateTime?(DateTime.Parse(row["SchoolDay"].ToString()));
				}
				if (row["SchoolLandRights"] != null)
				{
					jc_SchoolInfos.SchoolLandRights = row["SchoolLandRights"].ToString();
				}
				if (row["LandCardNo"] != null)
				{
					jc_SchoolInfos.LandCardNo = row["LandCardNo"].ToString();
				}
				if (row["lodgeTypeCode"] != null)
				{
					jc_SchoolInfos.lodgeTypeCode = row["lodgeTypeCode"].ToString();
				}
				if (row["Altitude"] != null && row["Altitude"].ToString() != "")
				{
					jc_SchoolInfos.Altitude = new decimal?(decimal.Parse(row["Altitude"].ToString()));
				}
				if (row["Longitude"] != null && row["Longitude"].ToString() != "")
				{
					jc_SchoolInfos.Longitude = new decimal?(decimal.Parse(row["Longitude"].ToString()));
				}
				if (row["Latitude"] != null && row["Latitude"].ToString() != "")
				{
					jc_SchoolInfos.Latitude = new decimal?(decimal.Parse(row["Latitude"].ToString()));
				}
				if (row["LocationEconomicCode"] != null)
				{
					jc_SchoolInfos.LocationEconomicCode = row["LocationEconomicCode"].ToString();
				}
				if (row["LocationNationCode"] != null)
				{
					jc_SchoolInfos.LocationNationCode = row["LocationNationCode"].ToString();
				}
				if (row["LocationAreaCode"] != null)
				{
					jc_SchoolInfos.LocationAreaCode = row["LocationAreaCode"].ToString();
				}
				if (row["RecruitRadius"] != null)
				{
					jc_SchoolInfos.RecruitRadius = row["RecruitRadius"].ToString();
				}
				if (row["FirstTeachingLanguage"] != null)
				{
					jc_SchoolInfos.FirstTeachingLanguage = row["FirstTeachingLanguage"].ToString();
				}
				if (row["SecondTeachingLanguage"] != null)
				{
					jc_SchoolInfos.SecondTeachingLanguage = row["SecondTeachingLanguage"].ToString();
				}
				if (row["IsIndependentMinoritySchool"] != null && row["IsIndependentMinoritySchool"].ToString() != "")
				{
					if (row["IsIndependentMinoritySchool"].ToString() == "1" || row["IsIndependentMinoritySchool"].ToString().ToLower() == "true")
					{
						jc_SchoolInfos.IsIndependentMinoritySchool = true;
					}
					else
					{
						jc_SchoolInfos.IsIndependentMinoritySchool = false;
					}
				}
				if (row["HistoricalDevelopment"] != null)
				{
					jc_SchoolInfos.HistoricalDevelopment = row["HistoricalDevelopment"].ToString();
				}
			}
			return jc_SchoolInfos;
		}

		// Token: 0x06000204 RID: 516 RVA: 0x00020814 File Offset: 0x0001EA14
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ColumnID,ColumnPath,SchoolCode,SchoolName,SchoolNameEN,AreaCode,Address,StationTypeCode,EduAdminName,EduAdminCode,BelongEduAdminName,BelongEduAdminCode,EduTypeCode,SponsorTypeCode,HeadmasterName,HeadmasterPhone,OfficePhone,FaxPhone,PostalCode,HomePage,SchoolEmail,PreparerEmail,SetClassTypeCode,SchoolingLength,OrgCode,LegalPersonCode,SchoolYear,SchoolDay,SchoolLandRights,LandCardNo,lodgeTypeCode,Altitude,Longitude,Latitude,LocationEconomicCode,LocationNationCode,LocationAreaCode,RecruitRadius,FirstTeachingLanguage,SecondTeachingLanguage,IsIndependentMinoritySchool,HistoricalDevelopment ");
			stringBuilder.Append(" FROM JC_SchoolInfos ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000205 RID: 517 RVA: 0x0002087C File Offset: 0x0001EA7C
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" ColumnID,ColumnPath,SchoolCode,SchoolName,SchoolNameEN,AreaCode,Address,StationTypeCode,EduAdminName,EduAdminCode,BelongEduAdminName,BelongEduAdminCode,EduTypeCode,SponsorTypeCode,HeadmasterName,HeadmasterPhone,OfficePhone,FaxPhone,PostalCode,HomePage,SchoolEmail,PreparerEmail,SetClassTypeCode,SchoolingLength,OrgCode,LegalPersonCode,SchoolYear,SchoolDay,SchoolLandRights,LandCardNo,lodgeTypeCode,Altitude,Longitude,Latitude,LocationEconomicCode,LocationNationCode,LocationAreaCode,RecruitRadius,FirstTeachingLanguage,SecondTeachingLanguage,IsIndependentMinoritySchool,HistoricalDevelopment ");
			stringBuilder.Append(" FROM JC_SchoolInfos ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000206 RID: 518 RVA: 0x00020928 File Offset: 0x0001EB28
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM JC_SchoolInfos ");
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

		// Token: 0x06000207 RID: 519 RVA: 0x0002099C File Offset: 0x0001EB9C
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
				stringBuilder.Append("order by T.ColumnID desc");
			}
			stringBuilder.Append(")AS Row, T.*  from JC_SchoolInfos T ");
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
