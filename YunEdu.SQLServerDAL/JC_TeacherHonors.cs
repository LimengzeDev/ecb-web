using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YunEdu.DBUtility;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.SQLServerDAL
{
	// Token: 0x02000036 RID: 54
	public class JC_TeacherHonors : IJC_TeacherHonors
	{
		// Token: 0x060002F1 RID: 753 RVA: 0x0003076C File Offset: 0x0002E96C
		public bool Exists(Guid ID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			int num2;
			int num = DbHelperSQL.RunProcedure("UP_JC_TeacherHonors_Exists", array, out num2, null);
			return num == 1;
		}

		// Token: 0x060002F2 RID: 754 RVA: 0x000307D0 File Offset: 0x0002E9D0
		public bool Add(JC_TeacherHonors model)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@TeacherNo", SqlDbType.NVarChar, 18),
				new SqlParameter("@ColumnID", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@AwardsName", SqlDbType.NVarChar, 50),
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
				new SqlParameter("@LastEditBy", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.ID;
			array[1].Value = model.TeacherNo;
			array[2].Value = model.ColumnID;
			array[3].Value = model.ColumnPath;
			array[4].Value = model.AwardsName;
			array[5].Value = model.TypeCode;
			array[6].Value = model.LeveCode;
			array[7].Value = model.RankCode;
			array[8].Value = model.AwardsDate;
			array[9].Value = model.AwardsDesc;
			array[10].Value = model.ToAwardsUnit;
			array[11].Value = model.IsPassSchool;
			array[12].Value = model.SchoolPassTime;
			array[13].Value = model.SchoolPassBy;
			array[14].Value = model.IsPassCounty;
			array[15].Value = model.CountyPassTime;
			array[16].Value = model.CountyPassBy;
			array[17].Value = model.IsPassCity;
			array[18].Value = model.CitylPassTime;
			array[19].Value = model.CityPassBy;
			array[20].Value = model.IsPassProvince;
			array[21].Value = model.ProvincePassTime;
			array[22].Value = model.ProvincePassBy;
			array[23].Value = model.CreateDate;
			array[24].Value = model.LastEditDate;
			array[25].Value = model.LastEditBy;
			int num;
			DbHelperSQL.RunProcedure("UP_JC_TeacherHonors_ADD", array, out num, null);
			return num > 0;
		}

		// Token: 0x060002F3 RID: 755 RVA: 0x00030BB0 File Offset: 0x0002EDB0
		public bool Update(JC_TeacherHonors model)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@TeacherNo", SqlDbType.NVarChar, 18),
				new SqlParameter("@ColumnID", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@AwardsName", SqlDbType.NVarChar, 50),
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
				new SqlParameter("@LastEditDate", SqlDbType.DateTime),
				new SqlParameter("@LastEditBy", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.ID;
			array[1].Value = model.TeacherNo;
			array[2].Value = model.ColumnID;
			array[3].Value = model.ColumnPath;
			array[4].Value = model.AwardsName;
			array[5].Value = model.TypeCode;
			array[6].Value = model.LeveCode;
			array[7].Value = model.RankCode;
			array[8].Value = model.AwardsDate;
			array[9].Value = model.AwardsDesc;
			array[10].Value = model.ToAwardsUnit;
			array[11].Value = model.IsPassSchool;
			array[12].Value = model.SchoolPassTime;
			array[13].Value = model.SchoolPassBy;
			array[14].Value = model.IsPassCounty;
			array[15].Value = model.CountyPassTime;
			array[16].Value = model.CountyPassBy;
			array[17].Value = model.IsPassCity;
			array[18].Value = model.CitylPassTime;
			array[19].Value = model.CityPassBy;
			array[20].Value = model.IsPassProvince;
			array[21].Value = model.ProvincePassTime;
			array[22].Value = model.ProvincePassBy;
			array[23].Value = model.LastEditDate;
			array[24].Value = model.LastEditBy;
			DbHelperSQL.RunProcedure("UP_JC_TeacherHonors_Update", array, out num, null);
			return num > 0;
		}

		// Token: 0x060002F4 RID: 756 RVA: 0x00030F70 File Offset: 0x0002F170
		public bool Delete(Guid ID)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			DbHelperSQL.RunProcedure("UP_JC_TeacherHonors_Delete", array, out num, null);
			return num > 0;
		}

		// Token: 0x060002F5 RID: 757 RVA: 0x00030FD0 File Offset: 0x0002F1D0
		public bool DeleteList(string IDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from JC_TeacherHonors ");
			stringBuilder.Append(" where ID in (" + IDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x060002F6 RID: 758 RVA: 0x0003102C File Offset: 0x0002F22C
		public JC_TeacherHonors GetModel(Guid ID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			JC_TeacherHonors jc_TeacherHonors = new JC_TeacherHonors();
			DataSet dataSet = DbHelperSQL.RunProcedure("UP_JC_TeacherHonors_GetModel", array, "ds", null);
			JC_TeacherHonors result;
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

		// Token: 0x060002F7 RID: 759 RVA: 0x000310C8 File Offset: 0x0002F2C8
		public JC_TeacherHonors DataRowToModel(DataRow row)
		{
			JC_TeacherHonors jc_TeacherHonors = new JC_TeacherHonors();
			if (row != null)
			{
				if (row["ID"] != null && row["ID"].ToString() != "")
				{
					jc_TeacherHonors.ID = new Guid(row["ID"].ToString());
				}
				if (row["TeacherNo"] != null)
				{
					jc_TeacherHonors.TeacherNo = row["TeacherNo"].ToString();
				}
				if (row["ColumnID"] != null && row["ColumnID"].ToString() != "")
				{
					jc_TeacherHonors.ColumnID = new int?(int.Parse(row["ColumnID"].ToString()));
				}
				if (row["ColumnPath"] != null)
				{
					jc_TeacherHonors.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["AwardsName"] != null)
				{
					jc_TeacherHonors.AwardsName = row["AwardsName"].ToString();
				}
				if (row["TypeCode"] != null)
				{
					jc_TeacherHonors.TypeCode = row["TypeCode"].ToString();
				}
				if (row["LeveCode"] != null)
				{
					jc_TeacherHonors.LeveCode = row["LeveCode"].ToString();
				}
				if (row["RankCode"] != null)
				{
					jc_TeacherHonors.RankCode = row["RankCode"].ToString();
				}
				if (row["AwardsDate"] != null && row["AwardsDate"].ToString() != "")
				{
					jc_TeacherHonors.AwardsDate = new DateTime?(DateTime.Parse(row["AwardsDate"].ToString()));
				}
				if (row["AwardsDesc"] != null)
				{
					jc_TeacherHonors.AwardsDesc = row["AwardsDesc"].ToString();
				}
				if (row["ToAwardsUnit"] != null)
				{
					jc_TeacherHonors.ToAwardsUnit = row["ToAwardsUnit"].ToString();
				}
				if (row["IsPassSchool"] != null && row["IsPassSchool"].ToString() != "")
				{
					if (row["IsPassSchool"].ToString() == "1" || row["IsPassSchool"].ToString().ToLower() == "true")
					{
						jc_TeacherHonors.IsPassSchool = true;
					}
					else
					{
						jc_TeacherHonors.IsPassSchool = false;
					}
				}
				if (row["SchoolPassTime"] != null && row["SchoolPassTime"].ToString() != "")
				{
					jc_TeacherHonors.SchoolPassTime = new DateTime?(DateTime.Parse(row["SchoolPassTime"].ToString()));
				}
				if (row["SchoolPassBy"] != null && row["SchoolPassBy"].ToString() != "")
				{
					jc_TeacherHonors.SchoolPassBy = new Guid(row["SchoolPassBy"].ToString());
				}
				if (row["IsPassCounty"] != null && row["IsPassCounty"].ToString() != "")
				{
					if (row["IsPassCounty"].ToString() == "1" || row["IsPassCounty"].ToString().ToLower() == "true")
					{
						jc_TeacherHonors.IsPassCounty = true;
					}
					else
					{
						jc_TeacherHonors.IsPassCounty = false;
					}
				}
				if (row["CountyPassTime"] != null && row["CountyPassTime"].ToString() != "")
				{
					jc_TeacherHonors.CountyPassTime = new DateTime?(DateTime.Parse(row["CountyPassTime"].ToString()));
				}
				if (row["CountyPassBy"] != null && row["CountyPassBy"].ToString() != "")
				{
					jc_TeacherHonors.CountyPassBy = new Guid(row["CountyPassBy"].ToString());
				}
				if (row["IsPassCity"] != null && row["IsPassCity"].ToString() != "")
				{
					if (row["IsPassCity"].ToString() == "1" || row["IsPassCity"].ToString().ToLower() == "true")
					{
						jc_TeacherHonors.IsPassCity = true;
					}
					else
					{
						jc_TeacherHonors.IsPassCity = false;
					}
				}
				if (row["CitylPassTime"] != null && row["CitylPassTime"].ToString() != "")
				{
					jc_TeacherHonors.CitylPassTime = new DateTime?(DateTime.Parse(row["CitylPassTime"].ToString()));
				}
				if (row["CityPassBy"] != null && row["CityPassBy"].ToString() != "")
				{
					jc_TeacherHonors.CityPassBy = new Guid(row["CityPassBy"].ToString());
				}
				if (row["IsPassProvince"] != null && row["IsPassProvince"].ToString() != "")
				{
					if (row["IsPassProvince"].ToString() == "1" || row["IsPassProvince"].ToString().ToLower() == "true")
					{
						jc_TeacherHonors.IsPassProvince = true;
					}
					else
					{
						jc_TeacherHonors.IsPassProvince = false;
					}
				}
				if (row["ProvincePassTime"] != null && row["ProvincePassTime"].ToString() != "")
				{
					jc_TeacherHonors.ProvincePassTime = new DateTime?(DateTime.Parse(row["ProvincePassTime"].ToString()));
				}
				if (row["ProvincePassBy"] != null && row["ProvincePassBy"].ToString() != "")
				{
					jc_TeacherHonors.ProvincePassBy = new Guid(row["ProvincePassBy"].ToString());
				}
				if (row["CreateDate"] != null && row["CreateDate"].ToString() != "")
				{
					jc_TeacherHonors.CreateDate = new DateTime?(DateTime.Parse(row["CreateDate"].ToString()));
				}
				if (row["LastEditDate"] != null && row["LastEditDate"].ToString() != "")
				{
					jc_TeacherHonors.LastEditDate = new DateTime?(DateTime.Parse(row["LastEditDate"].ToString()));
				}
				if (row["LastEditBy"] != null && row["LastEditBy"].ToString() != "")
				{
					jc_TeacherHonors.LastEditBy = new Guid(row["LastEditBy"].ToString());
				}
			}
			return jc_TeacherHonors;
		}

		// Token: 0x060002F8 RID: 760 RVA: 0x00031910 File Offset: 0x0002FB10
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ID,TeacherNo,ColumnID,ColumnPath,AwardsName,TypeCode,LeveCode,RankCode,AwardsDate,AwardsDesc,ToAwardsUnit,IsPassSchool,SchoolPassTime,SchoolPassBy,IsPassCounty,CountyPassTime,CountyPassBy,IsPassCity,CitylPassTime,CityPassBy,IsPassProvince,ProvincePassTime,ProvincePassBy,CreateDate,LastEditDate,LastEditBy ");
			stringBuilder.Append(" FROM JC_TeacherHonors ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060002F9 RID: 761 RVA: 0x00031978 File Offset: 0x0002FB78
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" ID,TeacherNo,ColumnID,ColumnPath,AwardsName,TypeCode,LeveCode,RankCode,AwardsDate,AwardsDesc,ToAwardsUnit,IsPassSchool,SchoolPassTime,SchoolPassBy,IsPassCounty,CountyPassTime,CountyPassBy,IsPassCity,CitylPassTime,CityPassBy,IsPassProvince,ProvincePassTime,ProvincePassBy,CreateDate,LastEditDate,LastEditBy ");
			stringBuilder.Append(" FROM JC_TeacherHonors ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060002FA RID: 762 RVA: 0x00031A24 File Offset: 0x0002FC24
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM JC_TeacherHonors ");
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

		// Token: 0x060002FB RID: 763 RVA: 0x00031A98 File Offset: 0x0002FC98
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
			stringBuilder.Append(")AS Row, T.*  from JC_TeacherHonors T ");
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
