using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YunEdu.DBUtility;
using YunEdu.Model;

namespace YunEdu.DAL
{
	// Token: 0x02000023 RID: 35
	public class Schools
	{
		// Token: 0x060001E1 RID: 481 RVA: 0x00023C2C File Offset: 0x00022C2C
		public bool Exists(Guid SchoolID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@SchoolID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = SchoolID;
			int num2;
			int num = DbHelperSQL.RunProcedure("Schools_Exists", array, out num2, null);
			return num == 1;
		}

		// Token: 0x060001E2 RID: 482 RVA: 0x00023C90 File Offset: 0x00022C90
		public void Add(Schools model)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@SchoolID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@AreaID", SqlDbType.Int, 4),
				new SqlParameter("@IsSchool", SqlDbType.Bit, 1),
				new SqlParameter("@Name", SqlDbType.NVarChar, 50),
				new SqlParameter("@HigherDepartments", SqlDbType.NVarChar, 50),
				new SqlParameter("@IsDirectlyUnder", SqlDbType.Bit, 1),
				new SqlParameter("@SchoolProperties", SqlDbType.NVarChar, 10),
				new SqlParameter("@SchoolPeriod", SqlDbType.NVarChar, 10),
				new SqlParameter("@Location", SqlDbType.NVarChar, 10),
				new SqlParameter("@Address", SqlDbType.NVarChar, 100),
				new SqlParameter("@Postcode", SqlDbType.NVarChar, 10),
				new SqlParameter("@Phone", SqlDbType.NVarChar, 15)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.AreaID;
			array[2].Value = model.IsSchool;
			array[3].Value = model.Name;
			array[4].Value = model.HigherDepartments;
			array[5].Value = model.IsDirectlyUnder;
			array[6].Value = model.SchoolProperties;
			array[7].Value = model.SchoolPeriod;
			array[8].Value = model.Location;
			array[9].Value = model.Address;
			array[10].Value = model.Postcode;
			array[11].Value = model.Phone;
			int num;
			DbHelperSQL.RunProcedure("Schools_ADD", array, out num, null);
		}

		// Token: 0x060001E3 RID: 483 RVA: 0x00023E4C File Offset: 0x00022E4C
		public bool Update(Schools model)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@SchoolID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@AreaID", SqlDbType.Int, 4),
				new SqlParameter("@IsSchool", SqlDbType.Bit, 1),
				new SqlParameter("@Name", SqlDbType.NVarChar, 50),
				new SqlParameter("@HigherDepartments", SqlDbType.NVarChar, 50),
				new SqlParameter("@IsDirectlyUnder", SqlDbType.Bit, 1),
				new SqlParameter("@SchoolProperties", SqlDbType.NVarChar, 10),
				new SqlParameter("@SchoolPeriod", SqlDbType.NVarChar, 10),
				new SqlParameter("@Location", SqlDbType.NVarChar, 10),
				new SqlParameter("@Address", SqlDbType.NVarChar, 100),
				new SqlParameter("@Postcode", SqlDbType.NVarChar, 10),
				new SqlParameter("@Phone", SqlDbType.NVarChar, 15)
			};
			array[0].Value = model.SchoolID;
			array[1].Value = model.AreaID;
			array[2].Value = model.IsSchool;
			array[3].Value = model.Name;
			array[4].Value = model.HigherDepartments;
			array[5].Value = model.IsDirectlyUnder;
			array[6].Value = model.SchoolProperties;
			array[7].Value = model.SchoolPeriod;
			array[8].Value = model.Location;
			array[9].Value = model.Address;
			array[10].Value = model.Postcode;
			array[11].Value = model.Phone;
			DbHelperSQL.RunProcedure("Schools_Update", array, out num, null);
			return num > 0;
		}

		// Token: 0x060001E4 RID: 484 RVA: 0x00024024 File Offset: 0x00023024
		public bool Delete(Guid SchoolID)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@SchoolID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = SchoolID;
			DbHelperSQL.RunProcedure("Schools_Delete", array, out num, null);
			return num > 0;
		}

		// Token: 0x060001E5 RID: 485 RVA: 0x00024084 File Offset: 0x00023084
		public bool DeleteList(string SchoolIDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from Schools ");
			stringBuilder.Append(" where SchoolID in (" + SchoolIDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x060001E6 RID: 486 RVA: 0x000240E0 File Offset: 0x000230E0
		public Schools GetModel(Guid SchoolID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@SchoolID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = SchoolID;
			Schools schools = new Schools();
			DataSet dataSet = DbHelperSQL.RunProcedure("Schools_GetModel", array, "ds", null);
			Schools result;
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				if (dataSet.Tables[0].Rows[0]["SchoolID"].ToString() != "")
				{
					schools.SchoolID = new Guid(dataSet.Tables[0].Rows[0]["SchoolID"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["AreaID"].ToString() != "")
				{
					schools.AreaID = int.Parse(dataSet.Tables[0].Rows[0]["AreaID"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["IsSchool"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["IsSchool"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsSchool"].ToString().ToLower() == "true")
					{
						schools.IsSchool = true;
					}
					else
					{
						schools.IsSchool = false;
					}
				}
				schools.Name = dataSet.Tables[0].Rows[0]["Name"].ToString();
				schools.HigherDepartments = dataSet.Tables[0].Rows[0]["HigherDepartments"].ToString();
				if (dataSet.Tables[0].Rows[0]["IsDirectlyUnder"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["IsDirectlyUnder"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsDirectlyUnder"].ToString().ToLower() == "true")
					{
						schools.IsDirectlyUnder = true;
					}
					else
					{
						schools.IsDirectlyUnder = false;
					}
				}
				schools.SchoolProperties = dataSet.Tables[0].Rows[0]["SchoolProperties"].ToString();
				schools.SchoolPeriod = dataSet.Tables[0].Rows[0]["SchoolPeriod"].ToString();
				schools.Location = dataSet.Tables[0].Rows[0]["Location"].ToString();
				schools.Address = dataSet.Tables[0].Rows[0]["Address"].ToString();
				schools.Postcode = dataSet.Tables[0].Rows[0]["Postcode"].ToString();
				schools.Phone = dataSet.Tables[0].Rows[0]["Phone"].ToString();
				result = schools;
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x060001E7 RID: 487 RVA: 0x00024534 File Offset: 0x00023534
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select SchoolID,AreaID,IsSchool,Name,HigherDepartments,IsDirectlyUnder,SchoolProperties,SchoolPeriod,Location,Address,Postcode,Phone ");
			stringBuilder.Append(" FROM Schools ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060001E8 RID: 488 RVA: 0x0002459C File Offset: 0x0002359C
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" SchoolID,AreaID,IsSchool,Name,HigherDepartments,IsDirectlyUnder,SchoolProperties,SchoolPeriod,Location,Address,Postcode,Phone ");
			stringBuilder.Append(" FROM Schools ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}
	}
}
