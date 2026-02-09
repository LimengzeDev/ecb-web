using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YunEdu.DBUtility;
using YunEdu.Model;

namespace YunEdu.DAL
{
	// Token: 0x02000034 RID: 52
	public class UserInfos_Summarys
	{
		// Token: 0x060002A3 RID: 675 RVA: 0x0003FBA8 File Offset: 0x0003EBA8
		public bool Exists(Guid UserId)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = UserId;
			int num2;
			int num = DbHelperSQL.RunProcedure("UserInfos_Summarys_Exists", array, out num2, null);
			return num == 1;
		}

		// Token: 0x060002A4 RID: 676 RVA: 0x0003FC0C File Offset: 0x0003EC0C
		public bool Add(UserInfos_Summarys model)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserSummary", SqlDbType.Text),
				new SqlParameter("@CreateDate", SqlDbType.DateTime)
			};
			array[0].Value = model.UserId;
			array[1].Value = model.UserSummary;
			array[2].Value = model.CreateDate;
			int num;
			DbHelperSQL.RunProcedure("UserInfos_Summarys_ADD", array, out num, null);
			return num > 0;
		}

		// Token: 0x060002A5 RID: 677 RVA: 0x0003FCB0 File Offset: 0x0003ECB0
		public bool Update(UserInfos_Summarys model)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserSummary", SqlDbType.Text),
				new SqlParameter("@CreateDate", SqlDbType.DateTime)
			};
			array[0].Value = model.UserId;
			array[1].Value = model.UserSummary;
			array[2].Value = model.CreateDate;
			DbHelperSQL.RunProcedure("UserInfos_Summarys_Update", array, out num, null);
			return num > 0;
		}

		// Token: 0x060002A6 RID: 678 RVA: 0x0003FD58 File Offset: 0x0003ED58
		public bool Delete(Guid UserId)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = UserId;
			DbHelperSQL.RunProcedure("UserInfos_Summarys_Delete", array, out num, null);
			return num > 0;
		}

		// Token: 0x060002A7 RID: 679 RVA: 0x0003FDB8 File Offset: 0x0003EDB8
		public bool DeleteList(string UserIdlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from UserInfos_Summarys ");
			stringBuilder.Append(" where UserId in (" + UserIdlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x060002A8 RID: 680 RVA: 0x0003FE14 File Offset: 0x0003EE14
		public UserInfos_Summarys GetModel(Guid UserId)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = UserId;
			UserInfos_Summarys userInfos_Summarys = new UserInfos_Summarys();
			DataSet dataSet = DbHelperSQL.RunProcedure("UserInfos_Summarys_GetModel", array, "ds", null);
			UserInfos_Summarys result;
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

		// Token: 0x060002A9 RID: 681 RVA: 0x0003FEB0 File Offset: 0x0003EEB0
		public UserInfos_Summarys DataRowToModel(DataRow row)
		{
			UserInfos_Summarys userInfos_Summarys = new UserInfos_Summarys();
			if (row != null)
			{
				if (row["UserId"] != null && row["UserId"].ToString() != "")
				{
					userInfos_Summarys.UserId = new Guid(row["UserId"].ToString());
				}
				if (row["UserSummary"] != null)
				{
					userInfos_Summarys.UserSummary = row["UserSummary"].ToString();
				}
				if (row["CreateDate"] != null && row["CreateDate"].ToString() != "")
				{
					userInfos_Summarys.CreateDate = new DateTime?(DateTime.Parse(row["CreateDate"].ToString()));
				}
			}
			return userInfos_Summarys;
		}

		// Token: 0x060002AA RID: 682 RVA: 0x0003FFA8 File Offset: 0x0003EFA8
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select UserId,UserSummary,CreateDate ");
			stringBuilder.Append(" FROM UserInfos_Summarys ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060002AB RID: 683 RVA: 0x00040010 File Offset: 0x0003F010
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" UserId,UserSummary,CreateDate ");
			stringBuilder.Append(" FROM UserInfos_Summarys ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060002AC RID: 684 RVA: 0x000400BC File Offset: 0x0003F0BC
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM UserInfos_Summarys ");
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

		// Token: 0x060002AD RID: 685 RVA: 0x00040130 File Offset: 0x0003F130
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
				stringBuilder.Append("order by T.UserId desc");
			}
			stringBuilder.Append(")AS Row, T.*  from UserInfos_Summarys T ");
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
