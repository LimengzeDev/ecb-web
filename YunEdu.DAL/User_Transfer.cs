using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YunEdu.DBUtility;
using YunEdu.Model;

namespace YunEdu.DAL
{
	// Token: 0x0200003F RID: 63
	public class User_Transfer
	{
		// Token: 0x06000320 RID: 800 RVA: 0x00052BE8 File Offset: 0x00051BE8
		public bool Exists(Guid TransferID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@TransferID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = TransferID;
			int num2;
			int num = DbHelperSQL.RunProcedure("User_Transfer_Exists", array, out num2, null);
			return num == 1;
		}

		// Token: 0x06000321 RID: 801 RVA: 0x00052C4C File Offset: 0x00051C4C
		public void Add(User_Transfer model)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@TransferID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@OldColumnPath", SqlDbType.VarChar, 500),
				new SqlParameter("@NewColumnPath", SqlDbType.VarChar, 500),
				new SqlParameter("@IsSubmit", SqlDbType.Bit, 1),
				new SqlParameter("@CountySubmitBy", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CountySubmitTime", SqlDbType.DateTime),
				new SqlParameter("@IsPassed", SqlDbType.Bit, 1),
				new SqlParameter("@PassBy", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@PassTime", SqlDbType.DateTime),
				new SqlParameter("@PassComments", SqlDbType.NVarChar, 200),
				new SqlParameter("@IsCountyConfirm", SqlDbType.Bit, 1),
				new SqlParameter("@CountyConfirmBy", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CountyConfirmTime", SqlDbType.DateTime)
			};
			array[0].Value = model.TransferID;
			array[1].Value = model.UserID;
			array[2].Value = model.OldColumnPath;
			array[3].Value = model.NewColumnPath;
			array[4].Value = model.IsSubmit;
			array[5].Value = model.CountyConfirmBy;
			array[6].Value = model.CountySubmitTime;
			array[7].Value = model.IsPassed;
			array[8].Value = model.PassBy;
			array[9].Value = model.PassTime;
			array[10].Value = model.PassComments;
			array[11].Value = model.IsCountyConfirm;
			array[12].Value = model.CountyConfirmBy;
			array[13].Value = model.CountyConfirmTime;
			int num;
			DbHelperSQL.RunProcedure("User_Transfer_ADD", array, out num, null);
		}

		// Token: 0x06000322 RID: 802 RVA: 0x00052E70 File Offset: 0x00051E70
		public bool Update(User_Transfer model)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@TransferID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@OldColumnPath", SqlDbType.VarChar, 500),
				new SqlParameter("@NewColumnPath", SqlDbType.VarChar, 500),
				new SqlParameter("@IsSubmit", SqlDbType.Bit, 1),
				new SqlParameter("@CountySubmitBy", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CountySubmitTime", SqlDbType.DateTime),
				new SqlParameter("@IsPassed", SqlDbType.Bit, 1),
				new SqlParameter("@PassBy", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@PassTime", SqlDbType.DateTime),
				new SqlParameter("@PassComments", SqlDbType.NVarChar, 200),
				new SqlParameter("@IsCountyConfirm", SqlDbType.Bit, 1),
				new SqlParameter("@CountyConfirmBy", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CountyConfirmTime", SqlDbType.DateTime)
			};
			array[0].Value = model.TransferID;
			array[1].Value = model.UserID;
			array[2].Value = model.OldColumnPath;
			array[3].Value = model.NewColumnPath;
			array[4].Value = model.IsSubmit;
			array[5].Value = model.CountySubmitBy;
			array[6].Value = model.CountySubmitTime;
			array[7].Value = model.IsPassed;
			array[8].Value = model.PassBy;
			array[9].Value = model.PassTime;
			array[10].Value = model.PassComments;
			array[11].Value = model.IsCountyConfirm;
			array[12].Value = model.CountyConfirmBy;
			array[13].Value = model.CountyConfirmTime;
			DbHelperSQL.RunProcedure("User_Transfer_Update", array, out num, null);
			return num > 0;
		}

		// Token: 0x06000323 RID: 803 RVA: 0x000530AC File Offset: 0x000520AC
		public bool Delete(Guid TransferID)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@TransferID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = TransferID;
			DbHelperSQL.RunProcedure("User_Transfer_Delete", array, out num, null);
			return num > 0;
		}

		// Token: 0x06000324 RID: 804 RVA: 0x0005310C File Offset: 0x0005210C
		public bool DeleteList(string TransferIDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from User_Transfer ");
			stringBuilder.Append(" where TransferID in (" + TransferIDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000325 RID: 805 RVA: 0x00053168 File Offset: 0x00052168
		public User_Transfer GetModel(Guid TransferID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@TransferID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = TransferID;
			User_Transfer user_Transfer = new User_Transfer();
			DataSet dataSet = DbHelperSQL.RunProcedure("User_Transfer_GetModel", array, "ds", null);
			User_Transfer result;
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				if (dataSet.Tables[0].Rows[0]["TransferID"].ToString() != "")
				{
					user_Transfer.TransferID = new Guid(dataSet.Tables[0].Rows[0]["TransferID"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["UserID"].ToString() != "")
				{
					user_Transfer.UserID = new Guid(dataSet.Tables[0].Rows[0]["UserID"].ToString());
				}
				user_Transfer.OldColumnPath = dataSet.Tables[0].Rows[0]["OldColumnPath"].ToString();
				user_Transfer.NewColumnPath = dataSet.Tables[0].Rows[0]["NewColumnPath"].ToString();
				if (dataSet.Tables[0].Rows[0]["IsSubmit"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["IsSubmit"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsSubmit"].ToString().ToLower() == "true")
					{
						user_Transfer.IsSubmit = new bool?(true);
					}
					else
					{
						user_Transfer.IsSubmit = new bool?(false);
					}
				}
				if (dataSet.Tables[0].Rows[0]["CountySubmitBy"].ToString() != "")
				{
					user_Transfer.CountySubmitBy = new Guid(dataSet.Tables[0].Rows[0]["CountySubmitBy"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["CountySubmitTime"].ToString() != "")
				{
					user_Transfer.CountySubmitTime = new DateTime?(DateTime.Parse(dataSet.Tables[0].Rows[0]["CountySubmitTime"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["IsPassed"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["IsPassed"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsPassed"].ToString().ToLower() == "true")
					{
						user_Transfer.IsPassed = new bool?(true);
					}
					else
					{
						user_Transfer.IsPassed = new bool?(false);
					}
				}
				if (dataSet.Tables[0].Rows[0]["PassBy"].ToString() != "")
				{
					user_Transfer.PassBy = new Guid(dataSet.Tables[0].Rows[0]["PassBy"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["PassTime"].ToString() != "")
				{
					user_Transfer.PassTime = new DateTime?(DateTime.Parse(dataSet.Tables[0].Rows[0]["PassTime"].ToString()));
				}
				user_Transfer.PassComments = dataSet.Tables[0].Rows[0]["PassComments"].ToString();
				if (dataSet.Tables[0].Rows[0]["IsCountyConfirm"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["IsCountyConfirm"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsCountyConfirm"].ToString().ToLower() == "true")
					{
						user_Transfer.IsCountyConfirm = new bool?(true);
					}
					else
					{
						user_Transfer.IsCountyConfirm = new bool?(false);
					}
				}
				if (dataSet.Tables[0].Rows[0]["CountyConfirmBy"].ToString() != "")
				{
					user_Transfer.CountyConfirmBy = new Guid(dataSet.Tables[0].Rows[0]["CountyConfirmBy"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["CountyConfirmTime"].ToString() != "")
				{
					user_Transfer.CountyConfirmTime = new DateTime?(DateTime.Parse(dataSet.Tables[0].Rows[0]["CountyConfirmTime"].ToString()));
				}
				result = user_Transfer;
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06000326 RID: 806 RVA: 0x00053860 File Offset: 0x00052860
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select TransferID,UserID,OldColumnPath,NewColumnPath,IsSubmit,CountySubmitBy,CountySubmitTime,IsPassed,PassBy,PassTime,PassComments,IsCountyConfirm,CountyConfirmBy,CountyConfirmTime ");
			stringBuilder.Append(" FROM User_Transfer ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000327 RID: 807 RVA: 0x000538C8 File Offset: 0x000528C8
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" TransferID,UserID,OldColumnPath,NewColumnPath,IsSubmit,CountySubmitBy,CountySubmitTime,IsPassed,PassBy,PassTime,PassComments,IsCountyConfirm,CountyConfirmBy,CountyConfirmTime ");
			stringBuilder.Append(" FROM User_Transfer ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}
	}
}
