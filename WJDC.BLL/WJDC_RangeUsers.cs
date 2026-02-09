using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using WJDC.Model;
using YunEdu.DBUtility;

namespace WJDC.BLL
{
	// Token: 0x02000005 RID: 5
	public class WJDC_RangeUsers
	{
		// Token: 0x0600002D RID: 45 RVA: 0x00004710 File Offset: 0x00002910
		public bool Exists(Guid Id)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			int num2;
			int num = DbHelperSQL.RunProcedure("UP_WJDC_RangeUsers_Exists", array, out num2, null);
			return num == 1;
		}

		// Token: 0x0600002E RID: 46 RVA: 0x00004774 File Offset: 0x00002974
		public bool Add(WJDC_RangeUsers model)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SuerveryId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.SuerveryId;
			array[2].Value = model.UserId;
			int num;
			DbHelperSQL.RunProcedure("UP_WJDC_RangeUsers_ADD", array, out num, null);
			return num > 0;
		}

		// Token: 0x0600002F RID: 47 RVA: 0x00004820 File Offset: 0x00002A20
		public bool Update(WJDC_RangeUsers model)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SuerveryId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.Id;
			array[1].Value = model.SuerveryId;
			array[2].Value = model.UserId;
			DbHelperSQL.RunProcedure("UP_WJDC_RangeUsers_Update", array, out num, null);
			return num > 0;
		}

		// Token: 0x06000030 RID: 48 RVA: 0x000048D0 File Offset: 0x00002AD0
		public bool Delete(Guid Id)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			DbHelperSQL.RunProcedure("UP_WJDC_RangeUsers_Delete", array, out num, null);
			return num > 0;
		}

		// Token: 0x06000031 RID: 49 RVA: 0x00004930 File Offset: 0x00002B30
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from WJDC_RangeUsers ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000032 RID: 50 RVA: 0x0000498C File Offset: 0x00002B8C
		public WJDC_RangeUsers GetModel(Guid Id)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			WJDC_RangeUsers wjdc_RangeUsers = new WJDC_RangeUsers();
			DataSet dataSet = DbHelperSQL.RunProcedure("UP_WJDC_RangeUsers_GetModel", array, "ds", null);
			WJDC_RangeUsers result;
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

		// Token: 0x06000033 RID: 51 RVA: 0x00004A28 File Offset: 0x00002C28
		public WJDC_RangeUsers DataRowToModel(DataRow row)
		{
			WJDC_RangeUsers wjdc_RangeUsers = new WJDC_RangeUsers();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					wjdc_RangeUsers.Id = new Guid(row["Id"].ToString());
				}
				if (row["SuerveryId"] != null && row["SuerveryId"].ToString() != "")
				{
					wjdc_RangeUsers.SuerveryId = new Guid(row["SuerveryId"].ToString());
				}
				if (row["UserId"] != null && row["UserId"].ToString() != "")
				{
					wjdc_RangeUsers.UserId = new Guid(row["UserId"].ToString());
				}
			}
			return wjdc_RangeUsers;
		}

		// Token: 0x06000034 RID: 52 RVA: 0x00004B40 File Offset: 0x00002D40
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select * ");
			stringBuilder.Append(" FROM WJDC_RangeUsers ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000035 RID: 53 RVA: 0x00004BA8 File Offset: 0x00002DA8
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" * ");
			stringBuilder.Append(" FROM WJDC_RangeUsers ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000036 RID: 54 RVA: 0x00004C54 File Offset: 0x00002E54
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM WJDC_RangeUsers ");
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

		// Token: 0x06000037 RID: 55 RVA: 0x00004CC8 File Offset: 0x00002EC8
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
				stringBuilder.Append("order by T.Id desc");
			}
			stringBuilder.Append(")AS Row, T.*  from WJDC_RangeUsers T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000038 RID: 56 RVA: 0x00004D8C File Offset: 0x00002F8C
		public bool Exists(Guid SuerveryId, Guid UserId)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@SuerveryId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = SuerveryId;
			array[1].Value = UserId;
			DataSet dataSet = DbHelperSQL.Query("select * from WJDC_ResponseUsers where SuerveryId=@SuerveryId and UserId=@UserId and PostTime is not NULL", array, null);
			return dataSet.Tables[0].Rows.Count > 0;
		}

		// Token: 0x06000039 RID: 57 RVA: 0x00004E20 File Offset: 0x00003020
		public bool DeleteBySuerveryId(Guid SuerveryId)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@SuerveryId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = SuerveryId;
			int num = DbHelperSQL.ExecuteSql("DELETE WJDC_RangeUsers WHERE SuerveryId=@SuerveryId", array, null);
			return num > 0;
		}
	}
}
