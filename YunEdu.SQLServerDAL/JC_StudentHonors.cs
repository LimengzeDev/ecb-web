using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YunEdu.DBUtility;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.SQLServerDAL
{
	// Token: 0x02000030 RID: 48
	public class JC_StudentHonors : IJC_StudentHonors
	{
		// Token: 0x06000280 RID: 640 RVA: 0x00028050 File Offset: 0x00026250
		public bool Exists(Guid ID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			int num2;
			int num = DbHelperSQL.RunProcedure("UP_JC_StudentHonors_Exists", array, out num2, null);
			return num == 1;
		}

		// Token: 0x06000281 RID: 641 RVA: 0x000280B4 File Offset: 0x000262B4
		public bool Add(JC_StudentHonors model)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnID", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@AwardsName", SqlDbType.NVarChar, 50),
				new SqlParameter("@UserID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@GradeID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ClassID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@StudentCode", SqlDbType.NVarChar, 30),
				new SqlParameter("@TypeCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@LeveCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@RankCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@AwardsDate", SqlDbType.DateTime),
				new SqlParameter("@AwardsDesc", SqlDbType.NVarChar, 255),
				new SqlParameter("@ToAwardsUnit", SqlDbType.NVarChar, 50),
				new SqlParameter("@IsPassSchool", SqlDbType.Bit, 1),
				new SqlParameter("@SchoolPassTime", SqlDbType.DateTime),
				new SqlParameter("@SchoolPassBy", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@IsPassCounty", SqlDbType.Bit, 1),
				new SqlParameter("@CountyPassTime", SqlDbType.DateTime),
				new SqlParameter("@CountyPassBy", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@IsPassCity", SqlDbType.Bit, 1),
				new SqlParameter("@CitylPassTime", SqlDbType.DateTime),
				new SqlParameter("@CityPassBy", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@IsPassProvince", SqlDbType.Bit, 1),
				new SqlParameter("@ProvincePassTime", SqlDbType.DateTime),
				new SqlParameter("@ProvincePassBy", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateDate", SqlDbType.DateTime),
				new SqlParameter("@LastEditDate", SqlDbType.DateTime),
				new SqlParameter("@LastEditBy", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SchoolYear", SqlDbType.NVarChar, 10),
				new SqlParameter("@IsPassTeacher", SqlDbType.Bit, 1),
				new SqlParameter("@TeacherPassBy", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@TeacherPassTime", SqlDbType.DateTime),
				new SqlParameter("@IsShowInClass", SqlDbType.Bit, 1),
				new SqlParameter("@IsShowInSchool", SqlDbType.Bit, 1),
				new SqlParameter("@TermID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Tutor", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.ID;
			array[1].Value = model.ColumnID;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.AwardsName;
			array[4].Value = model.UserID;
			array[5].Value = model.GradeID;
			array[6].Value = model.ClassID;
			array[7].Value = model.StudentCode;
			array[8].Value = model.TypeCode;
			array[9].Value = model.LeveCode;
			array[10].Value = model.RankCode;
			array[11].Value = model.AwardsDate;
			array[12].Value = model.AwardsDesc;
			array[13].Value = model.ToAwardsUnit;
			array[14].Value = model.IsPassSchool;
			array[15].Value = model.SchoolPassTime;
			array[16].Value = model.SchoolPassBy;
			array[17].Value = model.IsPassCounty;
			array[18].Value = model.CountyPassTime;
			array[19].Value = model.CountyPassBy;
			array[20].Value = model.IsPassCity;
			array[21].Value = model.CitylPassTime;
			array[22].Value = model.CityPassBy;
			array[23].Value = model.IsPassProvince;
			array[24].Value = model.ProvincePassTime;
			array[25].Value = model.ProvincePassBy;
			array[26].Value = model.CreateDate;
			array[27].Value = model.LastEditDate;
			array[28].Value = model.LastEditBy;
			array[29].Value = model.SchoolYear;
			array[30].Value = model.IsPassTeacher;
			array[31].Value = model.TeacherPassBy;
			array[32].Value = model.TeacherPassTime;
			array[33].Value = model.IsShowInClass;
			array[34].Value = model.IsShowInSchool;
			array[35].Value = model.TermID;
			array[36].Value = model.Tutor;
			int num;
			DbHelperSQL.RunProcedure("UP_JC_StudentHonors_ADD", array, out num, null);
			return num > 0;
		}

		// Token: 0x06000282 RID: 642 RVA: 0x00028634 File Offset: 0x00026834
		public bool Update(JC_StudentHonors model)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnID", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@AwardsName", SqlDbType.NVarChar, 50),
				new SqlParameter("@UserID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@GradeID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ClassID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@StudentCode", SqlDbType.NVarChar, 30),
				new SqlParameter("@TypeCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@LeveCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@RankCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@AwardsDate", SqlDbType.DateTime),
				new SqlParameter("@AwardsDesc", SqlDbType.NVarChar, 255),
				new SqlParameter("@ToAwardsUnit", SqlDbType.NVarChar, 50),
				new SqlParameter("@IsPassSchool", SqlDbType.Bit, 1),
				new SqlParameter("@SchoolPassTime", SqlDbType.DateTime),
				new SqlParameter("@SchoolPassBy", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@IsPassCounty", SqlDbType.Bit, 1),
				new SqlParameter("@CountyPassTime", SqlDbType.DateTime),
				new SqlParameter("@CountyPassBy", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@IsPassCity", SqlDbType.Bit, 1),
				new SqlParameter("@CitylPassTime", SqlDbType.DateTime),
				new SqlParameter("@CityPassBy", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@IsPassProvince", SqlDbType.Bit, 1),
				new SqlParameter("@ProvincePassTime", SqlDbType.DateTime),
				new SqlParameter("@ProvincePassBy", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateDate", SqlDbType.DateTime),
				new SqlParameter("@LastEditDate", SqlDbType.DateTime),
				new SqlParameter("@LastEditBy", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SchoolYear", SqlDbType.NVarChar, 10),
				new SqlParameter("@IsPassTeacher", SqlDbType.Bit, 1),
				new SqlParameter("@TeacherPassBy", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@TeacherPassTime", SqlDbType.DateTime),
				new SqlParameter("@IsShowInClass", SqlDbType.Bit, 1),
				new SqlParameter("@IsShowInSchool", SqlDbType.Bit, 1),
				new SqlParameter("@TermID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Tutor", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.ID;
			array[1].Value = model.ColumnID;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.AwardsName;
			array[4].Value = model.UserID;
			array[5].Value = model.GradeID;
			array[6].Value = model.ClassID;
			array[7].Value = model.StudentCode;
			array[8].Value = model.TypeCode;
			array[9].Value = model.LeveCode;
			array[10].Value = model.RankCode;
			array[11].Value = model.AwardsDate;
			array[12].Value = model.AwardsDesc;
			array[13].Value = model.ToAwardsUnit;
			array[14].Value = model.IsPassSchool;
			array[15].Value = model.SchoolPassTime;
			array[16].Value = model.SchoolPassBy;
			array[17].Value = model.IsPassCounty;
			array[18].Value = model.CountyPassTime;
			array[19].Value = model.CountyPassBy;
			array[20].Value = model.IsPassCity;
			array[21].Value = model.CitylPassTime;
			array[22].Value = model.CityPassBy;
			array[23].Value = model.IsPassProvince;
			array[24].Value = model.ProvincePassTime;
			array[25].Value = model.ProvincePassBy;
			array[26].Value = model.CreateDate;
			array[27].Value = model.LastEditDate;
			array[28].Value = model.LastEditBy;
			array[29].Value = model.SchoolYear;
			array[30].Value = model.IsPassTeacher;
			array[31].Value = model.TeacherPassBy;
			array[32].Value = model.TeacherPassTime;
			array[33].Value = model.IsShowInClass;
			array[34].Value = model.IsShowInSchool;
			array[35].Value = model.TermID;
			array[36].Value = model.Tutor;
			DbHelperSQL.RunProcedure("UP_JC_StudentHonors_Update", array, out num, null);
			return num > 0;
		}

		// Token: 0x06000283 RID: 643 RVA: 0x00028BB4 File Offset: 0x00026DB4
		public bool Delete(Guid ID)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			DbHelperSQL.RunProcedure("UP_JC_StudentHonors_Delete", array, out num, null);
			return num > 0;
		}

		// Token: 0x06000284 RID: 644 RVA: 0x00028C14 File Offset: 0x00026E14
		public bool DeleteList(string IDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from JC_StudentHonors ");
			stringBuilder.Append(" where ID in (" + IDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000285 RID: 645 RVA: 0x00028C70 File Offset: 0x00026E70
		public JC_StudentHonors GetModel(Guid ID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			JC_StudentHonors jc_StudentHonors = new JC_StudentHonors();
			DataSet dataSet = DbHelperSQL.RunProcedure("UP_JC_StudentHonors_GetModel", array, "ds", null);
			JC_StudentHonors result;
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

		// Token: 0x06000286 RID: 646 RVA: 0x00028D0C File Offset: 0x00026F0C
		public JC_StudentHonors DataRowToModel(DataRow row)
		{
			JC_StudentHonors jc_StudentHonors = new JC_StudentHonors();
			if (row != null)
			{
				if (row["ID"] != null && row["ID"].ToString() != "")
				{
					jc_StudentHonors.ID = new Guid(row["ID"].ToString());
				}
				if (row["ColumnID"] != null && row["ColumnID"].ToString() != "")
				{
					jc_StudentHonors.ColumnID = new int?(int.Parse(row["ColumnID"].ToString()));
				}
				if (row["ColumnPath"] != null)
				{
					jc_StudentHonors.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["AwardsName"] != null)
				{
					jc_StudentHonors.AwardsName = row["AwardsName"].ToString();
				}
				if (row["UserID"] != null && row["UserID"].ToString() != "")
				{
					jc_StudentHonors.UserID = new Guid(row["UserID"].ToString());
				}
				if (row["GradeID"] != null && row["GradeID"].ToString() != "")
				{
					jc_StudentHonors.GradeID = new Guid(row["GradeID"].ToString());
				}
				if (row["ClassID"] != null && row["ClassID"].ToString() != "")
				{
					jc_StudentHonors.ClassID = new Guid(row["ClassID"].ToString());
				}
				if (row["StudentCode"] != null)
				{
					jc_StudentHonors.StudentCode = row["StudentCode"].ToString();
				}
				if (row["TypeCode"] != null)
				{
					jc_StudentHonors.TypeCode = row["TypeCode"].ToString();
				}
				if (row["LeveCode"] != null)
				{
					jc_StudentHonors.LeveCode = row["LeveCode"].ToString();
				}
				if (row["RankCode"] != null)
				{
					jc_StudentHonors.RankCode = row["RankCode"].ToString();
				}
				if (row["AwardsDate"] != null && row["AwardsDate"].ToString() != "")
				{
					jc_StudentHonors.AwardsDate = new DateTime?(DateTime.Parse(row["AwardsDate"].ToString()));
				}
				if (row["AwardsDesc"] != null)
				{
					jc_StudentHonors.AwardsDesc = row["AwardsDesc"].ToString();
				}
				if (row["ToAwardsUnit"] != null)
				{
					jc_StudentHonors.ToAwardsUnit = row["ToAwardsUnit"].ToString();
				}
				if (row["IsPassSchool"] != null && row["IsPassSchool"].ToString() != "")
				{
					if (row["IsPassSchool"].ToString() == "1" || row["IsPassSchool"].ToString().ToLower() == "true")
					{
						jc_StudentHonors.IsPassSchool = true;
					}
					else
					{
						jc_StudentHonors.IsPassSchool = false;
					}
				}
				if (row["SchoolPassTime"] != null && row["SchoolPassTime"].ToString() != "")
				{
					jc_StudentHonors.SchoolPassTime = new DateTime?(DateTime.Parse(row["SchoolPassTime"].ToString()));
				}
				if (row["SchoolPassBy"] != null && row["SchoolPassBy"].ToString() != "")
				{
					jc_StudentHonors.SchoolPassBy = new Guid(row["SchoolPassBy"].ToString());
				}
				if (row["IsPassCounty"] != null && row["IsPassCounty"].ToString() != "")
				{
					if (row["IsPassCounty"].ToString() == "1" || row["IsPassCounty"].ToString().ToLower() == "true")
					{
						jc_StudentHonors.IsPassCounty = true;
					}
					else
					{
						jc_StudentHonors.IsPassCounty = false;
					}
				}
				if (row["CountyPassTime"] != null && row["CountyPassTime"].ToString() != "")
				{
					jc_StudentHonors.CountyPassTime = new DateTime?(DateTime.Parse(row["CountyPassTime"].ToString()));
				}
				if (row["CountyPassBy"] != null && row["CountyPassBy"].ToString() != "")
				{
					jc_StudentHonors.CountyPassBy = new Guid(row["CountyPassBy"].ToString());
				}
				if (row["IsPassCity"] != null && row["IsPassCity"].ToString() != "")
				{
					if (row["IsPassCity"].ToString() == "1" || row["IsPassCity"].ToString().ToLower() == "true")
					{
						jc_StudentHonors.IsPassCity = true;
					}
					else
					{
						jc_StudentHonors.IsPassCity = false;
					}
				}
				if (row["CitylPassTime"] != null && row["CitylPassTime"].ToString() != "")
				{
					jc_StudentHonors.CitylPassTime = new DateTime?(DateTime.Parse(row["CitylPassTime"].ToString()));
				}
				if (row["CityPassBy"] != null && row["CityPassBy"].ToString() != "")
				{
					jc_StudentHonors.CityPassBy = new Guid(row["CityPassBy"].ToString());
				}
				if (row["IsPassProvince"] != null && row["IsPassProvince"].ToString() != "")
				{
					if (row["IsPassProvince"].ToString() == "1" || row["IsPassProvince"].ToString().ToLower() == "true")
					{
						jc_StudentHonors.IsPassProvince = true;
					}
					else
					{
						jc_StudentHonors.IsPassProvince = false;
					}
				}
				if (row["ProvincePassTime"] != null && row["ProvincePassTime"].ToString() != "")
				{
					jc_StudentHonors.ProvincePassTime = new DateTime?(DateTime.Parse(row["ProvincePassTime"].ToString()));
				}
				if (row["ProvincePassBy"] != null && row["ProvincePassBy"].ToString() != "")
				{
					jc_StudentHonors.ProvincePassBy = new Guid(row["ProvincePassBy"].ToString());
				}
				if (row["CreateDate"] != null && row["CreateDate"].ToString() != "")
				{
					jc_StudentHonors.CreateDate = new DateTime?(DateTime.Parse(row["CreateDate"].ToString()));
				}
				if (row["LastEditDate"] != null && row["LastEditDate"].ToString() != "")
				{
					jc_StudentHonors.LastEditDate = new DateTime?(DateTime.Parse(row["LastEditDate"].ToString()));
				}
				if (row["LastEditBy"] != null && row["LastEditBy"].ToString() != "")
				{
					jc_StudentHonors.LastEditBy = new Guid(row["LastEditBy"].ToString());
				}
				if (row["SchoolYear"] != null)
				{
					jc_StudentHonors.SchoolYear = row["SchoolYear"].ToString();
				}
				if (row["IsPassTeacher"] != null && row["IsPassTeacher"].ToString() != "")
				{
					if (row["IsPassTeacher"].ToString() == "1" || row["IsPassTeacher"].ToString().ToLower() == "true")
					{
						jc_StudentHonors.IsPassTeacher = true;
					}
					else
					{
						jc_StudentHonors.IsPassTeacher = false;
					}
				}
				if (row["TeacherPassBy"] != null && row["TeacherPassBy"].ToString() != "")
				{
					jc_StudentHonors.TeacherPassBy = new Guid(row["TeacherPassBy"].ToString());
				}
				if (row["TeacherPassTime"] != null && row["TeacherPassTime"].ToString() != "")
				{
					jc_StudentHonors.TeacherPassTime = new DateTime?(DateTime.Parse(row["TeacherPassTime"].ToString()));
				}
				if (row["IsShowInClass"] != null && row["IsShowInClass"].ToString() != "")
				{
					if (row["IsShowInClass"].ToString() == "1" || row["IsShowInClass"].ToString().ToLower() == "true")
					{
						jc_StudentHonors.IsShowInClass = true;
					}
					else
					{
						jc_StudentHonors.IsShowInClass = false;
					}
				}
				if (row["IsShowInSchool"] != null && row["IsShowInSchool"].ToString() != "")
				{
					if (row["IsShowInSchool"].ToString() == "1" || row["IsShowInSchool"].ToString().ToLower() == "true")
					{
						jc_StudentHonors.IsShowInSchool = true;
					}
					else
					{
						jc_StudentHonors.IsShowInSchool = false;
					}
				}
				if (row["TermID"] != null && row["TermID"].ToString() != "")
				{
					jc_StudentHonors.TermID = new Guid(row["TermID"].ToString());
				}
				if (row["Tutor"] != null && row["Tutor"].ToString() != "")
				{
					jc_StudentHonors.Tutor = new Guid(row["Tutor"].ToString());
				}
			}
			return jc_StudentHonors;
		}

		// Token: 0x06000287 RID: 647 RVA: 0x00029964 File Offset: 0x00027B64
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select * ");
			stringBuilder.Append(" FROM JC_StudentHonors ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000288 RID: 648 RVA: 0x000299CC File Offset: 0x00027BCC
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" * ");
			stringBuilder.Append(" FROM JC_StudentHonors ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000289 RID: 649 RVA: 0x00029A78 File Offset: 0x00027C78
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM JC_StudentHonors ");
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

		// Token: 0x0600028A RID: 650 RVA: 0x00029AEC File Offset: 0x00027CEC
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
			stringBuilder.Append(")AS Row, T.*  from JC_StudentHonors T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600028B RID: 651 RVA: 0x00029BB0 File Offset: 0x00027DB0
		public bool DeleteByStudentId(Guid studentId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from JC_StudentHonors ");
			stringBuilder.Append(" where UserID ='" + studentId + "'");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}
	}
}
