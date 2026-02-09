using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YunEdu.DBUtility;
using YunEdu.Model;

namespace YunEdu.DAL
{
	// Token: 0x0200001C RID: 28
	public class aspnet_Profile
	{
		// Token: 0x06000166 RID: 358 RVA: 0x0001C52C File Offset: 0x0001B52C
		public bool Exists(Guid UserId)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = UserId;
			int num2;
			int num = DbHelperSQL.RunProcedure("aspnet_Profile_Exists", array, out num2, DbHelperSQL.CommonConnection);
			return num == 1;
		}

		// Token: 0x06000167 RID: 359 RVA: 0x0001C594 File Offset: 0x0001B594
		public void Add(aspnet_Profile model)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@PropertyNames", SqlDbType.NText),
				new SqlParameter("@PropertyValuesString", SqlDbType.NText),
				new SqlParameter("@PropertyValuesBinary", SqlDbType.Image),
				new SqlParameter("@LastUpdatedDate", SqlDbType.DateTime)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.PropertyNames;
			array[2].Value = model.PropertyValuesString;
			array[3].Value = model.PropertyValuesBinary;
			array[4].Value = model.LastUpdatedDate;
			int num;
			DbHelperSQL.RunProcedure("aspnet_Profile_ADD", array, out num, DbHelperSQL.CommonConnection);
		}

		// Token: 0x06000168 RID: 360 RVA: 0x0001C660 File Offset: 0x0001B660
		public bool Update(aspnet_Profile model)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@PropertyNames", SqlDbType.NText),
				new SqlParameter("@PropertyValuesString", SqlDbType.NText),
				new SqlParameter("@PropertyValuesBinary", SqlDbType.Image),
				new SqlParameter("@LastUpdatedDate", SqlDbType.DateTime)
			};
			array[0].Value = model.UserId;
			array[1].Value = model.PropertyNames;
			array[2].Value = model.PropertyValuesString;
			array[3].Value = model.PropertyValuesBinary;
			array[4].Value = model.LastUpdatedDate;
			DbHelperSQL.RunProcedure("aspnet_Profile_Update", array, out num, DbHelperSQL.CommonConnection);
			return num > 0;
		}

		// Token: 0x06000169 RID: 361 RVA: 0x0001C744 File Offset: 0x0001B744
		public bool Delete(Guid UserId)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = UserId;
			DbHelperSQL.RunProcedure("aspnet_Profile_Delete", array, out num, DbHelperSQL.CommonConnection);
			return num > 0;
		}

		// Token: 0x0600016A RID: 362 RVA: 0x0001C7A8 File Offset: 0x0001B7A8
		public bool DeleteList(string UserIdlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from aspnet_Profile ");
			stringBuilder.Append(" where UserId in (" + UserIdlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), DbHelperSQL.CommonConnection);
			return num > 0;
		}

		// Token: 0x0600016B RID: 363 RVA: 0x0001C808 File Offset: 0x0001B808
		public aspnet_Profile GetModel(Guid UserId)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = UserId;
			aspnet_Profile aspnet_Profile = new aspnet_Profile();
			DataSet dataSet = DbHelperSQL.RunProcedure("aspnet_Profile_GetModel", array, "ds", DbHelperSQL.CommonConnection);
			aspnet_Profile result;
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				if (dataSet.Tables[0].Rows[0]["UserId"].ToString() != "")
				{
					aspnet_Profile.UserId = new Guid(dataSet.Tables[0].Rows[0]["UserId"].ToString());
				}
				aspnet_Profile.PropertyNames = dataSet.Tables[0].Rows[0]["PropertyNames"].ToString();
				aspnet_Profile.PropertyValuesString = dataSet.Tables[0].Rows[0]["PropertyValuesString"].ToString();
				if (dataSet.Tables[0].Rows[0]["PropertyValuesBinary"].ToString() != "")
				{
					aspnet_Profile.PropertyValuesBinary = (byte[])dataSet.Tables[0].Rows[0]["PropertyValuesBinary"];
				}
				if (dataSet.Tables[0].Rows[0]["LastUpdatedDate"].ToString() != "")
				{
					aspnet_Profile.LastUpdatedDate = DateTime.Parse(dataSet.Tables[0].Rows[0]["LastUpdatedDate"].ToString());
				}
				result = aspnet_Profile;
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x0600016C RID: 364 RVA: 0x0001CA2C File Offset: 0x0001BA2C
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select UserId,PropertyNames,PropertyValuesString,PropertyValuesBinary,LastUpdatedDate ");
			stringBuilder.Append(" FROM aspnet_Profile ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), DbHelperSQL.CommonConnection);
		}

		// Token: 0x0600016D RID: 365 RVA: 0x0001CA98 File Offset: 0x0001BA98
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" UserId,PropertyNames,PropertyValuesString,PropertyValuesBinary,LastUpdatedDate ");
			stringBuilder.Append(" FROM aspnet_Profile ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), DbHelperSQL.CommonConnection);
		}
	}
}
