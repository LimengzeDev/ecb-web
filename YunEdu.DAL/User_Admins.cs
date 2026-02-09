using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YunEdu.DBUtility;
using YunEdu.Model;

namespace YunEdu.DAL
{
	// Token: 0x02000038 RID: 56
	public class User_Admins
	{
		// Token: 0x060002D1 RID: 721 RVA: 0x00042928 File Offset: 0x00041928
		public bool Exists(Guid AdminID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@AdminID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = AdminID;
			int num2;
			int num = DbHelperSQL.RunProcedure("User_Admins_Exists", array, out num2, null);
			return num == 1;
		}

		// Token: 0x060002D2 RID: 722 RVA: 0x0004298C File Offset: 0x0004198C
		public void Add(User_Admins model)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@AdminID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserName", SqlDbType.VarChar, 20),
				new SqlParameter("@TName", SqlDbType.NVarChar, 10),
				new SqlParameter("@WorkDepartment", SqlDbType.NVarChar, 50),
				new SqlParameter("@OfficePhone", SqlDbType.NVarChar, 15),
				new SqlParameter("@MobilePhone", SqlDbType.NVarChar, 15),
				new SqlParameter("@Email", SqlDbType.NVarChar, 50),
				new SqlParameter("@Address", SqlDbType.NVarChar, 100),
				new SqlParameter("@Postcode", SqlDbType.NVarChar, 50),
				new SqlParameter("@QQ", SqlDbType.NVarChar, 15),
				new SqlParameter("@IsDelete", SqlDbType.Bit, 1),
				new SqlParameter("@LastEditBy", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.VarChar, 400),
				new SqlParameter("@UserTypeId", SqlDbType.Int, 4),
				new SqlParameter("@LastEditDate", SqlDbType.DateTime)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.UserName;
			array[2].Value = model.TName;
			array[3].Value = model.WorkDepartment;
			array[4].Value = model.OfficePhone;
			array[5].Value = model.MobilePhone;
			array[6].Value = model.Email;
			array[7].Value = model.Address;
			array[8].Value = model.Postcode;
			array[9].Value = model.QQ;
			array[10].Value = model.IsDelete;
			array[11].Value = Guid.NewGuid();
			array[12].Value = model.ColumnId;
			array[13].Value = model.ColumnPath;
			array[14].Value = model.UserTypeId;
			array[15].Value = model.LastEditDate;
			int num;
			DbHelperSQL.RunProcedure("User_Admins_ADD", array, out num, null);
		}

		// Token: 0x060002D3 RID: 723 RVA: 0x00042BD8 File Offset: 0x00041BD8
		public bool Update(User_Admins model)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@AdminID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserName", SqlDbType.VarChar, 20),
				new SqlParameter("@TName", SqlDbType.NVarChar, 10),
				new SqlParameter("@WorkDepartment", SqlDbType.NVarChar, 50),
				new SqlParameter("@OfficePhone", SqlDbType.NVarChar, 15),
				new SqlParameter("@MobilePhone", SqlDbType.NVarChar, 15),
				new SqlParameter("@Email", SqlDbType.NVarChar, 50),
				new SqlParameter("@Address", SqlDbType.NVarChar, 100),
				new SqlParameter("@Postcode", SqlDbType.NVarChar, 50),
				new SqlParameter("@QQ", SqlDbType.NVarChar, 15),
				new SqlParameter("@IsDelete", SqlDbType.Bit, 1),
				new SqlParameter("@LastEditBy", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.VarChar, 400),
				new SqlParameter("@UserTypeId", SqlDbType.Int, 4),
				new SqlParameter("@LastEditDate", SqlDbType.DateTime)
			};
			array[0].Value = model.AdminID;
			array[1].Value = model.UserName;
			array[2].Value = model.TName;
			array[3].Value = model.WorkDepartment;
			array[4].Value = model.OfficePhone;
			array[5].Value = model.MobilePhone;
			array[6].Value = model.Email;
			array[7].Value = model.Address;
			array[8].Value = model.Postcode;
			array[9].Value = model.QQ;
			array[10].Value = model.IsDelete;
			array[11].Value = model.LastEditBy;
			array[12].Value = model.ColumnId;
			array[13].Value = model.ColumnPath;
			array[14].Value = model.UserTypeId;
			array[15].Value = model.LastEditDate;
			DbHelperSQL.RunProcedure("User_Admins_Update", array, out num, null);
			return num > 0;
		}

		// Token: 0x060002D4 RID: 724 RVA: 0x00042E40 File Offset: 0x00041E40
		public bool Delete(Guid AdminID)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@AdminID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = AdminID;
			DbHelperSQL.RunProcedure("User_Admins_Delete", array, out num, null);
			return num > 0;
		}

		// Token: 0x060002D5 RID: 725 RVA: 0x00042EA0 File Offset: 0x00041EA0
		public bool DeleteList(string AdminIDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from User_Admins ");
			stringBuilder.Append(" where AdminID in (" + AdminIDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x060002D6 RID: 726 RVA: 0x00042EFC File Offset: 0x00041EFC
		public User_Admins GetModel(Guid AdminID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@AdminID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = AdminID;
			User_Admins user_Admins = new User_Admins();
			DataSet dataSet = DbHelperSQL.RunProcedure("User_Admins_GetModel", array, "ds", null);
			User_Admins result;
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				if (dataSet.Tables[0].Rows[0]["AdminID"].ToString() != "")
				{
					user_Admins.AdminID = new Guid(dataSet.Tables[0].Rows[0]["AdminID"].ToString());
				}
				user_Admins.UserName = dataSet.Tables[0].Rows[0]["UserName"].ToString();
				user_Admins.TName = dataSet.Tables[0].Rows[0]["TName"].ToString();
				user_Admins.WorkDepartment = dataSet.Tables[0].Rows[0]["WorkDepartment"].ToString();
				user_Admins.OfficePhone = dataSet.Tables[0].Rows[0]["OfficePhone"].ToString();
				user_Admins.MobilePhone = dataSet.Tables[0].Rows[0]["MobilePhone"].ToString();
				user_Admins.Email = dataSet.Tables[0].Rows[0]["Email"].ToString();
				user_Admins.Address = dataSet.Tables[0].Rows[0]["Address"].ToString();
				user_Admins.Postcode = dataSet.Tables[0].Rows[0]["Postcode"].ToString();
				user_Admins.QQ = dataSet.Tables[0].Rows[0]["QQ"].ToString();
				if (dataSet.Tables[0].Rows[0]["IsDelete"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["IsDelete"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsDelete"].ToString().ToLower() == "true")
					{
						user_Admins.IsDelete = true;
					}
					else
					{
						user_Admins.IsDelete = false;
					}
				}
				if (dataSet.Tables[0].Rows[0]["LastEditBy"].ToString() != "")
				{
					user_Admins.LastEditBy = new Guid(dataSet.Tables[0].Rows[0]["LastEditBy"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["LastEditDate"].ToString() != "")
				{
					user_Admins.LastEditDate = DateTime.Parse(dataSet.Tables[0].Rows[0]["LastEditDate"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["UserTypeId"].ToString() != "")
				{
					user_Admins.UserTypeId = int.Parse(dataSet.Tables[0].Rows[0]["UserTypeId"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["ColumnId"].ToString() != "")
				{
					user_Admins.ColumnId = int.Parse(dataSet.Tables[0].Rows[0]["ColumnId"].ToString());
				}
				user_Admins.ColumnPath = dataSet.Tables[0].Rows[0]["ColumnPath"].ToString();
				result = user_Admins;
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x060002D7 RID: 727 RVA: 0x0004342C File Offset: 0x0004242C
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select * ");
			stringBuilder.Append(" FROM User_Admins ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060002D8 RID: 728 RVA: 0x00043494 File Offset: 0x00042494
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" * ");
			stringBuilder.Append(" FROM User_Admins ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060002D9 RID: 729 RVA: 0x00043540 File Offset: 0x00042540
		public int GetListCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SELECT count(*) from vw_UserAllAdmins");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return int.Parse(DbHelperSQL.GetSingle(stringBuilder.ToString(), null).ToString());
		}
	}
}
