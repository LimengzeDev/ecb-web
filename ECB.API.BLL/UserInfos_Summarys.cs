using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ECB.API.Common;
using ECB.API.Model;

namespace ECB.API.BLL
{
	// Token: 0x02000077 RID: 119
	public class UserInfos_Summarys
	{
		// Token: 0x060007DD RID: 2013 RVA: 0x00085770 File Offset: 0x00083970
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

		// Token: 0x060007DE RID: 2014 RVA: 0x000857D4 File Offset: 0x000839D4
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

		// Token: 0x060007DF RID: 2015 RVA: 0x00085878 File Offset: 0x00083A78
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

		// Token: 0x060007E0 RID: 2016 RVA: 0x00085920 File Offset: 0x00083B20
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

		// Token: 0x060007E1 RID: 2017 RVA: 0x00085980 File Offset: 0x00083B80
		public bool DeleteList(string UserIdlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from UserInfos_Summarys ");
			stringBuilder.Append(" where UserId in (" + UserIdlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x060007E2 RID: 2018 RVA: 0x000859DC File Offset: 0x00083BDC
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

		// Token: 0x060007E3 RID: 2019 RVA: 0x00085A78 File Offset: 0x00083C78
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

		// Token: 0x060007E4 RID: 2020 RVA: 0x00085B70 File Offset: 0x00083D70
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

		// Token: 0x060007E5 RID: 2021 RVA: 0x00085BD8 File Offset: 0x00083DD8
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

		// Token: 0x060007E6 RID: 2022 RVA: 0x00085C84 File Offset: 0x00083E84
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

		// Token: 0x060007E7 RID: 2023 RVA: 0x00085CF8 File Offset: 0x00083EF8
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

		// Token: 0x060007E8 RID: 2024 RVA: 0x00085DBC File Offset: 0x00083FBC
		public DataSet GetTNameList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(" SELECT a.TName,b.* FROM dbo.UserInfos a  ");
			stringBuilder.Append(" LEFT JOIN dbo.UserInfos_Summarys b ON a.UserID=b.userId");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}
	}
}
