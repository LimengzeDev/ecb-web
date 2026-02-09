using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YunEdu.DBUtility;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.SQLServerDAL
{
	// Token: 0x02000038 RID: 56
	public class JC_TeacherResearchs : IJC_TeacherResearchs
	{
		// Token: 0x06000309 RID: 777 RVA: 0x00032B5C File Offset: 0x00030D5C
		public bool Exists(Guid ID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			int num2;
			int num = DbHelperSQL.RunProcedure("UP_JC_TeacherResearchs_Exists", array, out num2, null);
			return num == 1;
		}

		// Token: 0x0600030A RID: 778 RVA: 0x00032BC0 File Offset: 0x00030DC0
		public bool Add(JC_TeacherResearchs model)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@TeacherNo", SqlDbType.NVarChar, 18),
				new SqlParameter("@ColumnID", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@AwardsName", SqlDbType.NVarChar, 100),
				new SqlParameter("@ResearchName", SqlDbType.NVarChar, 100),
				new SqlParameter("@TypeCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@LeveCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@RankCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@PublishUnit", SqlDbType.NVarChar, 50),
				new SqlParameter("@PublishDate", SqlDbType.DateTime),
				new SqlParameter("@IsFirstAuthor", SqlDbType.Bit, 1),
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
			array[5].Value = model.ResearchName;
			array[6].Value = model.TypeCode;
			array[7].Value = model.LeveCode;
			array[8].Value = model.RankCode;
			array[9].Value = model.PublishUnit;
			array[10].Value = model.PublishDate;
			array[11].Value = model.IsFirstAuthor;
			array[12].Value = model.AwardsDate;
			array[13].Value = model.AwardsDesc;
			array[14].Value = model.ToAwardsUnit;
			array[15].Value = model.IsPassSchool;
			array[16].Value = model.SchoolPassTime;
			array[17].Value = model.SchoolPassBy;
			array[18].Value = model.IsPassCounty;
			array[19].Value = model.CountyPassTime;
			array[20].Value = model.CountyPassBy;
			array[21].Value = model.IsPassCity;
			array[22].Value = model.CitylPassTime;
			array[23].Value = model.CityPassBy;
			array[24].Value = model.IsPassProvince;
			array[25].Value = model.ProvincePassTime;
			array[26].Value = model.ProvincePassBy;
			array[27].Value = model.CreateDate;
			array[28].Value = model.LastEditDate;
			array[29].Value = model.LastEditBy;
			int num;
			DbHelperSQL.RunProcedure("UP_JC_TeacherResearchs_ADD", array, out num, null);
			return num > 0;
		}

		// Token: 0x0600030B RID: 779 RVA: 0x0003302C File Offset: 0x0003122C
		public bool Update(JC_TeacherResearchs model)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@TeacherNo", SqlDbType.NVarChar, 18),
				new SqlParameter("@ColumnID", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@AwardsName", SqlDbType.NVarChar, 100),
				new SqlParameter("@ResearchName", SqlDbType.NVarChar, 100),
				new SqlParameter("@TypeCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@LeveCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@RankCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@PublishUnit", SqlDbType.NVarChar, 50),
				new SqlParameter("@PublishDate", SqlDbType.DateTime),
				new SqlParameter("@IsFirstAuthor", SqlDbType.Bit, 1),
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
			array[5].Value = model.ResearchName;
			array[6].Value = model.TypeCode;
			array[7].Value = model.LeveCode;
			array[8].Value = model.RankCode;
			array[9].Value = model.PublishUnit;
			array[10].Value = model.PublishDate;
			array[11].Value = model.IsFirstAuthor;
			array[12].Value = model.AwardsDate;
			array[13].Value = model.AwardsDesc;
			array[14].Value = model.ToAwardsUnit;
			array[15].Value = model.IsPassSchool;
			array[16].Value = model.SchoolPassTime;
			array[17].Value = model.SchoolPassBy;
			array[18].Value = model.IsPassCounty;
			array[19].Value = model.CountyPassTime;
			array[20].Value = model.CountyPassBy;
			array[21].Value = model.IsPassCity;
			array[22].Value = model.CitylPassTime;
			array[23].Value = model.CityPassBy;
			array[24].Value = model.IsPassProvince;
			array[25].Value = model.ProvincePassTime;
			array[26].Value = model.ProvincePassBy;
			array[27].Value = model.LastEditDate;
			array[28].Value = model.LastEditBy;
			DbHelperSQL.RunProcedure("UP_JC_TeacherResearchs_Update", array, out num, null);
			return num > 0;
		}

		// Token: 0x0600030C RID: 780 RVA: 0x00033478 File Offset: 0x00031678
		public bool Delete(Guid ID)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			DbHelperSQL.RunProcedure("UP_JC_TeacherResearchs_Delete", array, out num, null);
			return num > 0;
		}

		// Token: 0x0600030D RID: 781 RVA: 0x000334D8 File Offset: 0x000316D8
		public bool DeleteList(string IDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from JC_TeacherResearchs ");
			stringBuilder.Append(" where ID in (" + IDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x0600030E RID: 782 RVA: 0x00033534 File Offset: 0x00031734
		public JC_TeacherResearchs GetModel(Guid ID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			JC_TeacherResearchs jc_TeacherResearchs = new JC_TeacherResearchs();
			DataSet dataSet = DbHelperSQL.RunProcedure("UP_JC_TeacherResearchs_GetModel", array, "ds", null);
			JC_TeacherResearchs result;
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

		// Token: 0x0600030F RID: 783 RVA: 0x000335D0 File Offset: 0x000317D0
		public JC_TeacherResearchs DataRowToModel(DataRow row)
		{
			JC_TeacherResearchs jc_TeacherResearchs = new JC_TeacherResearchs();
			if (row != null)
			{
				if (row["ID"] != null && row["ID"].ToString() != "")
				{
					jc_TeacherResearchs.ID = new Guid(row["ID"].ToString());
				}
				if (row["TeacherNo"] != null)
				{
					jc_TeacherResearchs.TeacherNo = row["TeacherNo"].ToString();
				}
				if (row["ColumnID"] != null && row["ColumnID"].ToString() != "")
				{
					jc_TeacherResearchs.ColumnID = new int?(int.Parse(row["ColumnID"].ToString()));
				}
				if (row["ColumnPath"] != null)
				{
					jc_TeacherResearchs.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["AwardsName"] != null)
				{
					jc_TeacherResearchs.AwardsName = row["AwardsName"].ToString();
				}
				if (row["ResearchName"] != null)
				{
					jc_TeacherResearchs.ResearchName = row["ResearchName"].ToString();
				}
				if (row["TypeCode"] != null)
				{
					jc_TeacherResearchs.TypeCode = row["TypeCode"].ToString();
				}
				if (row["LeveCode"] != null)
				{
					jc_TeacherResearchs.LeveCode = row["LeveCode"].ToString();
				}
				if (row["RankCode"] != null)
				{
					jc_TeacherResearchs.RankCode = row["RankCode"].ToString();
				}
				if (row["PublishUnit"] != null)
				{
					jc_TeacherResearchs.PublishUnit = row["PublishUnit"].ToString();
				}
				if (row["PublishDate"] != null && row["PublishDate"].ToString() != "")
				{
					jc_TeacherResearchs.PublishDate = new DateTime?(DateTime.Parse(row["PublishDate"].ToString()));
				}
				if (row["IsFirstAuthor"] != null && row["IsFirstAuthor"].ToString() != "")
				{
					if (row["IsFirstAuthor"].ToString() == "1" || row["IsFirstAuthor"].ToString().ToLower() == "true")
					{
						jc_TeacherResearchs.IsFirstAuthor = true;
					}
					else
					{
						jc_TeacherResearchs.IsFirstAuthor = false;
					}
				}
				if (row["AwardsDate"] != null && row["AwardsDate"].ToString() != "")
				{
					jc_TeacherResearchs.AwardsDate = new DateTime?(DateTime.Parse(row["AwardsDate"].ToString()));
				}
				if (row["AwardsDesc"] != null)
				{
					jc_TeacherResearchs.AwardsDesc = row["AwardsDesc"].ToString();
				}
				if (row["ToAwardsUnit"] != null)
				{
					jc_TeacherResearchs.ToAwardsUnit = row["ToAwardsUnit"].ToString();
				}
				if (row["IsPassSchool"] != null && row["IsPassSchool"].ToString() != "")
				{
					if (row["IsPassSchool"].ToString() == "1" || row["IsPassSchool"].ToString().ToLower() == "true")
					{
						jc_TeacherResearchs.IsPassSchool = true;
					}
					else
					{
						jc_TeacherResearchs.IsPassSchool = false;
					}
				}
				if (row["SchoolPassTime"] != null && row["SchoolPassTime"].ToString() != "")
				{
					jc_TeacherResearchs.SchoolPassTime = new DateTime?(DateTime.Parse(row["SchoolPassTime"].ToString()));
				}
				if (row["SchoolPassBy"] != null && row["SchoolPassBy"].ToString() != "")
				{
					jc_TeacherResearchs.SchoolPassBy = new Guid(row["SchoolPassBy"].ToString());
				}
				if (row["IsPassCounty"] != null && row["IsPassCounty"].ToString() != "")
				{
					if (row["IsPassCounty"].ToString() == "1" || row["IsPassCounty"].ToString().ToLower() == "true")
					{
						jc_TeacherResearchs.IsPassCounty = true;
					}
					else
					{
						jc_TeacherResearchs.IsPassCounty = false;
					}
				}
				if (row["CountyPassTime"] != null && row["CountyPassTime"].ToString() != "")
				{
					jc_TeacherResearchs.CountyPassTime = new DateTime?(DateTime.Parse(row["CountyPassTime"].ToString()));
				}
				if (row["CountyPassBy"] != null && row["CountyPassBy"].ToString() != "")
				{
					jc_TeacherResearchs.CountyPassBy = new Guid(row["CountyPassBy"].ToString());
				}
				if (row["IsPassCity"] != null && row["IsPassCity"].ToString() != "")
				{
					if (row["IsPassCity"].ToString() == "1" || row["IsPassCity"].ToString().ToLower() == "true")
					{
						jc_TeacherResearchs.IsPassCity = true;
					}
					else
					{
						jc_TeacherResearchs.IsPassCity = false;
					}
				}
				if (row["CitylPassTime"] != null && row["CitylPassTime"].ToString() != "")
				{
					jc_TeacherResearchs.CitylPassTime = new DateTime?(DateTime.Parse(row["CitylPassTime"].ToString()));
				}
				if (row["CityPassBy"] != null && row["CityPassBy"].ToString() != "")
				{
					jc_TeacherResearchs.CityPassBy = new Guid(row["CityPassBy"].ToString());
				}
				if (row["IsPassProvince"] != null && row["IsPassProvince"].ToString() != "")
				{
					if (row["IsPassProvince"].ToString() == "1" || row["IsPassProvince"].ToString().ToLower() == "true")
					{
						jc_TeacherResearchs.IsPassProvince = true;
					}
					else
					{
						jc_TeacherResearchs.IsPassProvince = false;
					}
				}
				if (row["ProvincePassTime"] != null && row["ProvincePassTime"].ToString() != "")
				{
					jc_TeacherResearchs.ProvincePassTime = new DateTime?(DateTime.Parse(row["ProvincePassTime"].ToString()));
				}
				if (row["ProvincePassBy"] != null && row["ProvincePassBy"].ToString() != "")
				{
					jc_TeacherResearchs.ProvincePassBy = new Guid(row["ProvincePassBy"].ToString());
				}
				if (row["CreateDate"] != null && row["CreateDate"].ToString() != "")
				{
					jc_TeacherResearchs.CreateDate = new DateTime?(DateTime.Parse(row["CreateDate"].ToString()));
				}
				if (row["LastEditDate"] != null && row["LastEditDate"].ToString() != "")
				{
					jc_TeacherResearchs.LastEditDate = new DateTime?(DateTime.Parse(row["LastEditDate"].ToString()));
				}
				if (row["LastEditBy"] != null && row["LastEditBy"].ToString() != "")
				{
					jc_TeacherResearchs.LastEditBy = new Guid(row["LastEditBy"].ToString());
				}
			}
			return jc_TeacherResearchs;
		}

		// Token: 0x06000310 RID: 784 RVA: 0x00033F54 File Offset: 0x00032154
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ID,TeacherNo,ColumnID,ColumnPath,AwardsName,ResearchName,TypeCode,LeveCode,RankCode,PublishUnit,PublishDate,IsFirstAuthor,AwardsDate,AwardsDesc,ToAwardsUnit,IsPassSchool,SchoolPassTime,SchoolPassBy,IsPassCounty,CountyPassTime,CountyPassBy,IsPassCity,CitylPassTime,CityPassBy,IsPassProvince,ProvincePassTime,ProvincePassBy,CreateDate,LastEditDate,LastEditBy ");
			stringBuilder.Append(" FROM JC_TeacherResearchs ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000311 RID: 785 RVA: 0x00033FBC File Offset: 0x000321BC
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" ID,TeacherNo,ColumnID,ColumnPath,AwardsName,ResearchName,TypeCode,LeveCode,RankCode,PublishUnit,PublishDate,IsFirstAuthor,AwardsDate,AwardsDesc,ToAwardsUnit,IsPassSchool,SchoolPassTime,SchoolPassBy,IsPassCounty,CountyPassTime,CountyPassBy,IsPassCity,CitylPassTime,CityPassBy,IsPassProvince,ProvincePassTime,ProvincePassBy,CreateDate,LastEditDate,LastEditBy ");
			stringBuilder.Append(" FROM JC_TeacherResearchs ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000312 RID: 786 RVA: 0x00034068 File Offset: 0x00032268
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM JC_TeacherResearchs ");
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

		// Token: 0x06000313 RID: 787 RVA: 0x000340DC File Offset: 0x000322DC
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
			stringBuilder.Append(")AS Row, T.*  from JC_TeacherResearchs T ");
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
