using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YunEdu.DBUtility;
using YunEdu.Model;

namespace YunEdu.DAL
{
	// Token: 0x02000015 RID: 21
	public class Other_Users
	{
		// Token: 0x06000109 RID: 265 RVA: 0x00017038 File Offset: 0x00016038
		public bool Exists(Guid UserID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@UserID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = UserID;
			int num2;
			int num = DbHelperSQL.RunProcedure("Other_Users_Exists", array, out num2, null);
			return num == 1;
		}

		// Token: 0x0600010A RID: 266 RVA: 0x0001709C File Offset: 0x0001609C
		public void Add(Other_Users model)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@UserID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserNo", SqlDbType.VarChar, 50),
				new SqlParameter("@UserName", SqlDbType.NVarChar, 50),
				new SqlParameter("@UserPwd", SqlDbType.VarChar, 50),
				new SqlParameter("@ColumnParh", SqlDbType.VarChar, 50),
				new SqlParameter("@ColumnDepth", SqlDbType.Int, 4)
			};
			array[0].Value = model.UserID;
			array[1].Value = model.UserNo;
			array[2].Value = model.UserName;
			array[3].Value = model.UserPwd;
			array[4].Value = model.ColumnParh;
			array[5].Value = model.ColumnDepth;
			int num;
			DbHelperSQL.RunProcedure("Other_Users_ADD", array, out num, null);
		}

		// Token: 0x0600010B RID: 267 RVA: 0x0001718C File Offset: 0x0001618C
		public bool Update(Other_Users model)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@UserID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserNo", SqlDbType.VarChar, 50),
				new SqlParameter("@UserName", SqlDbType.NVarChar, 50),
				new SqlParameter("@UserPwd", SqlDbType.VarChar, 50),
				new SqlParameter("@ColumnParh", SqlDbType.VarChar, 50),
				new SqlParameter("@ColumnDepth", SqlDbType.Int, 4)
			};
			array[0].Value = model.UserID;
			array[1].Value = model.UserNo;
			array[2].Value = model.UserName;
			array[3].Value = model.UserPwd;
			array[4].Value = model.ColumnParh;
			array[5].Value = model.ColumnDepth;
			DbHelperSQL.RunProcedure("Other_Users_Update", array, out num, null);
			return num > 0;
		}

		// Token: 0x0600010C RID: 268 RVA: 0x00017294 File Offset: 0x00016294
		public bool Delete(Guid UserID)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@UserID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = UserID;
			DbHelperSQL.RunProcedure("Other_Users_Delete", array, out num, null);
			return num > 0;
		}

		// Token: 0x0600010D RID: 269 RVA: 0x000172F4 File Offset: 0x000162F4
		public bool DeleteList(string UserIDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from Other_Users ");
			stringBuilder.Append(" where UserID in (" + UserIDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x0600010E RID: 270 RVA: 0x00017350 File Offset: 0x00016350
		public Other_Users GetModel(Guid UserID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@UserID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = UserID;
			Other_Users other_Users = new Other_Users();
			DataSet dataSet = DbHelperSQL.RunProcedure("Other_Users_GetModel", array, "ds", null);
			Other_Users result;
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				if (dataSet.Tables[0].Rows[0]["UserID"].ToString() != "")
				{
					other_Users.UserID = new Guid(dataSet.Tables[0].Rows[0]["UserID"].ToString());
				}
				other_Users.UserNo = dataSet.Tables[0].Rows[0]["UserNo"].ToString();
				other_Users.UserName = dataSet.Tables[0].Rows[0]["UserName"].ToString();
				other_Users.UserPwd = dataSet.Tables[0].Rows[0]["UserPwd"].ToString();
				other_Users.ColumnParh = dataSet.Tables[0].Rows[0]["ColumnParh"].ToString();
				if (dataSet.Tables[0].Rows[0]["ColumnDepth"].ToString() != "")
				{
					other_Users.ColumnDepth = new int?(int.Parse(dataSet.Tables[0].Rows[0]["ColumnDepth"].ToString()));
				}
				result = other_Users;
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x0600010F RID: 271 RVA: 0x00017568 File Offset: 0x00016568
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select UserID,UserNo,UserName,UserPwd,ColumnParh,ColumnDepth ");
			stringBuilder.Append(" FROM Other_Users ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000110 RID: 272 RVA: 0x000175D0 File Offset: 0x000165D0
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" UserID,UserNo,UserName,UserPwd,ColumnParh,ColumnDepth ");
			stringBuilder.Append(" FROM Other_Users ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}
	}
}
