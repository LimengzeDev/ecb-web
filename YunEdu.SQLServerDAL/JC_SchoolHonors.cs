using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YunEdu.DBUtility;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.SQLServerDAL
{
	// Token: 0x02000024 RID: 36
	public class JC_SchoolHonors : IJC_SchoolHonors
	{
		// Token: 0x060001EF RID: 495 RVA: 0x0001E014 File Offset: 0x0001C214
		public bool Exists(Guid ID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			int num2;
			int num = DbHelperSQL.RunProcedure("UP_JC_SchoolHonors_Exists", array, out num2, null);
			return num == 1;
		}

		// Token: 0x060001F0 RID: 496 RVA: 0x0001E078 File Offset: 0x0001C278
		public bool Add(JC_SchoolHonors model)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnID", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@AwardsName", SqlDbType.NVarChar, 50),
				new SqlParameter("@TypeCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@LeveCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@RankCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@AwardsDate", SqlDbType.DateTime),
				new SqlParameter("@AwardsDesc", SqlDbType.NVarChar, 255),
				new SqlParameter("@ToAwardsUnit", SqlDbType.NVarChar, 50),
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
				new SqlParameter("@LastEditBy", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.ID;
			array[1].Value = model.ColumnID;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.AwardsName;
			array[4].Value = model.TypeCode;
			array[5].Value = model.LeveCode;
			array[6].Value = model.RankCode;
			array[7].Value = model.AwardsDate;
			array[8].Value = model.AwardsDesc;
			array[9].Value = model.ToAwardsUnit;
			array[10].Value = model.IsPassCounty;
			array[11].Value = model.CountyPassTime;
			array[12].Value = model.CountyPassBy;
			array[13].Value = model.IsPassCity;
			array[14].Value = model.CitylPassTime;
			array[15].Value = model.CityPassBy;
			array[16].Value = model.IsPassProvince;
			array[17].Value = model.ProvincePassTime;
			array[18].Value = model.ProvincePassBy;
			array[19].Value = model.CreateDate;
			array[20].Value = model.LastEditDate;
			array[21].Value = model.LastEditBy;
			int num;
			DbHelperSQL.RunProcedure("UP_JC_SchoolHonors_ADD", array, out num, null);
			return num > 0;
		}

		// Token: 0x060001F1 RID: 497 RVA: 0x0001E3C8 File Offset: 0x0001C5C8
		public bool Update(JC_SchoolHonors model)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnID", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@AwardsName", SqlDbType.NVarChar, 50),
				new SqlParameter("@TypeCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@LeveCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@RankCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@AwardsDate", SqlDbType.DateTime),
				new SqlParameter("@AwardsDesc", SqlDbType.NVarChar, 255),
				new SqlParameter("@ToAwardsUnit", SqlDbType.NVarChar, 50),
				new SqlParameter("@IsPassCounty", SqlDbType.Bit, 1),
				new SqlParameter("@CountyPassTime", SqlDbType.DateTime),
				new SqlParameter("@CountyPassBy", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@IsPassCity", SqlDbType.Bit, 1),
				new SqlParameter("@CitylPassTime", SqlDbType.DateTime),
				new SqlParameter("@CityPassBy", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@IsPassProvince", SqlDbType.Bit, 1),
				new SqlParameter("@ProvincePassTime", SqlDbType.DateTime),
				new SqlParameter("@ProvincePassBy", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@LastEditDate", SqlDbType.DateTime),
				new SqlParameter("@LastEditBy", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.ID;
			array[1].Value = model.ColumnID;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.AwardsName;
			array[4].Value = model.TypeCode;
			array[5].Value = model.LeveCode;
			array[6].Value = model.RankCode;
			array[7].Value = model.AwardsDate;
			array[8].Value = model.AwardsDesc;
			array[9].Value = model.ToAwardsUnit;
			array[10].Value = model.IsPassCounty;
			array[11].Value = model.CountyPassTime;
			array[12].Value = model.CountyPassBy;
			array[13].Value = model.IsPassCity;
			array[14].Value = model.CitylPassTime;
			array[15].Value = model.CityPassBy;
			array[16].Value = model.IsPassProvince;
			array[17].Value = model.ProvincePassTime;
			array[18].Value = model.ProvincePassBy;
			array[19].Value = model.LastEditDate;
			array[20].Value = model.LastEditBy;
			DbHelperSQL.RunProcedure("UP_JC_SchoolHonors_Update", array, out num, null);
			return num > 0;
		}

		// Token: 0x060001F2 RID: 498 RVA: 0x0001E6F4 File Offset: 0x0001C8F4
		public bool Delete(Guid ID)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			DbHelperSQL.RunProcedure("UP_JC_SchoolHonors_Delete", array, out num, null);
			return num > 0;
		}

		// Token: 0x060001F3 RID: 499 RVA: 0x0001E754 File Offset: 0x0001C954
		public bool DeleteList(string IDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from JC_SchoolHonors ");
			stringBuilder.Append(" where ID in (" + IDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x060001F4 RID: 500 RVA: 0x0001E7B0 File Offset: 0x0001C9B0
		public JC_SchoolHonors GetModel(Guid ID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			JC_SchoolHonors jc_SchoolHonors = new JC_SchoolHonors();
			DataSet dataSet = DbHelperSQL.RunProcedure("UP_JC_SchoolHonors_GetModel", array, "ds", null);
			JC_SchoolHonors result;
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

		// Token: 0x060001F5 RID: 501 RVA: 0x0001E84C File Offset: 0x0001CA4C
		public JC_SchoolHonors DataRowToModel(DataRow row)
		{
			JC_SchoolHonors jc_SchoolHonors = new JC_SchoolHonors();
			if (row != null)
			{
				if (row["ID"] != null && row["ID"].ToString() != "")
				{
					jc_SchoolHonors.ID = new Guid(row["ID"].ToString());
				}
				if (row["ColumnID"] != null && row["ColumnID"].ToString() != "")
				{
					jc_SchoolHonors.ColumnID = new int?(int.Parse(row["ColumnID"].ToString()));
				}
				if (row["ColumnPath"] != null)
				{
					jc_SchoolHonors.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["AwardsName"] != null)
				{
					jc_SchoolHonors.AwardsName = row["AwardsName"].ToString();
				}
				if (row["TypeCode"] != null)
				{
					jc_SchoolHonors.TypeCode = row["TypeCode"].ToString();
				}
				if (row["LeveCode"] != null)
				{
					jc_SchoolHonors.LeveCode = row["LeveCode"].ToString();
				}
				if (row["RankCode"] != null)
				{
					jc_SchoolHonors.RankCode = row["RankCode"].ToString();
				}
				if (row["AwardsDate"] != null && row["AwardsDate"].ToString() != "")
				{
					jc_SchoolHonors.AwardsDate = new DateTime?(DateTime.Parse(row["AwardsDate"].ToString()));
				}
				if (row["AwardsDesc"] != null)
				{
					jc_SchoolHonors.AwardsDesc = row["AwardsDesc"].ToString();
				}
				if (row["ToAwardsUnit"] != null)
				{
					jc_SchoolHonors.ToAwardsUnit = row["ToAwardsUnit"].ToString();
				}
				if (row["IsPassCounty"] != null && row["IsPassCounty"].ToString() != "")
				{
					if (row["IsPassCounty"].ToString() == "1" || row["IsPassCounty"].ToString().ToLower() == "true")
					{
						jc_SchoolHonors.IsPassCounty = true;
					}
					else
					{
						jc_SchoolHonors.IsPassCounty = false;
					}
				}
				if (row["CountyPassTime"] != null && row["CountyPassTime"].ToString() != "")
				{
					jc_SchoolHonors.CountyPassTime = new DateTime?(DateTime.Parse(row["CountyPassTime"].ToString()));
				}
				if (row["CountyPassBy"] != null && row["CountyPassBy"].ToString() != "")
				{
					jc_SchoolHonors.CountyPassBy = new Guid(row["CountyPassBy"].ToString());
				}
				if (row["IsPassCity"] != null && row["IsPassCity"].ToString() != "")
				{
					if (row["IsPassCity"].ToString() == "1" || row["IsPassCity"].ToString().ToLower() == "true")
					{
						jc_SchoolHonors.IsPassCity = true;
					}
					else
					{
						jc_SchoolHonors.IsPassCity = false;
					}
				}
				if (row["CitylPassTime"] != null && row["CitylPassTime"].ToString() != "")
				{
					jc_SchoolHonors.CitylPassTime = new DateTime?(DateTime.Parse(row["CitylPassTime"].ToString()));
				}
				if (row["CityPassBy"] != null && row["CityPassBy"].ToString() != "")
				{
					jc_SchoolHonors.CityPassBy = new Guid(row["CityPassBy"].ToString());
				}
				if (row["IsPassProvince"] != null && row["IsPassProvince"].ToString() != "")
				{
					if (row["IsPassProvince"].ToString() == "1" || row["IsPassProvince"].ToString().ToLower() == "true")
					{
						jc_SchoolHonors.IsPassProvince = true;
					}
					else
					{
						jc_SchoolHonors.IsPassProvince = false;
					}
				}
				if (row["ProvincePassTime"] != null && row["ProvincePassTime"].ToString() != "")
				{
					jc_SchoolHonors.ProvincePassTime = new DateTime?(DateTime.Parse(row["ProvincePassTime"].ToString()));
				}
				if (row["ProvincePassBy"] != null && row["ProvincePassBy"].ToString() != "")
				{
					jc_SchoolHonors.ProvincePassBy = new Guid(row["ProvincePassBy"].ToString());
				}
				if (row["CreateDate"] != null && row["CreateDate"].ToString() != "")
				{
					jc_SchoolHonors.CreateDate = new DateTime?(DateTime.Parse(row["CreateDate"].ToString()));
				}
				if (row["LastEditDate"] != null && row["LastEditDate"].ToString() != "")
				{
					jc_SchoolHonors.LastEditDate = new DateTime?(DateTime.Parse(row["LastEditDate"].ToString()));
				}
				if (row["LastEditBy"] != null && row["LastEditBy"].ToString() != "")
				{
					jc_SchoolHonors.LastEditBy = new Guid(row["LastEditBy"].ToString());
				}
			}
			return jc_SchoolHonors;
		}

		// Token: 0x060001F6 RID: 502 RVA: 0x0001EF34 File Offset: 0x0001D134
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ID,ColumnID,ColumnPath,AwardsName,TypeCode,LeveCode,RankCode,AwardsDate,AwardsDesc,ToAwardsUnit,IsPassCounty,CountyPassTime,CountyPassBy,IsPassCity,CitylPassTime,CityPassBy,IsPassProvince,ProvincePassTime,ProvincePassBy,CreateDate,LastEditDate,LastEditBy ");
			stringBuilder.Append(" FROM JC_SchoolHonors ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060001F7 RID: 503 RVA: 0x0001EF9C File Offset: 0x0001D19C
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" ID,ColumnID,ColumnPath,AwardsName,TypeCode,LeveCode,RankCode,AwardsDate,AwardsDesc,ToAwardsUnit,IsPassCounty,CountyPassTime,CountyPassBy,IsPassCity,CitylPassTime,CityPassBy,IsPassProvince,ProvincePassTime,ProvincePassBy,CreateDate,LastEditDate,LastEditBy ");
			stringBuilder.Append(" FROM JC_SchoolHonors ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060001F8 RID: 504 RVA: 0x0001F048 File Offset: 0x0001D248
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM JC_SchoolHonors ");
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

		// Token: 0x060001F9 RID: 505 RVA: 0x0001F0BC File Offset: 0x0001D2BC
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
			stringBuilder.Append(")AS Row, T.*  from JC_SchoolHonors T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060001FA RID: 506 RVA: 0x0001F180 File Offset: 0x0001D380
		public DataSet GetList(string strWhere, string filedName)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select " + filedName);
			stringBuilder.Append(" FROM JC_SchoolHonors ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}
	}
}
