using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ECB.API.Common;
using ECB.API.Model;

namespace ECB.API.BLL
{
	// Token: 0x0200007D RID: 125
	public class WJDC_ResponseUsers
	{
		// Token: 0x0600082A RID: 2090 RVA: 0x0008A2E0 File Offset: 0x000884E0
		public bool Exists(Guid Id)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			int num2;
			int num = DbHelperSQL.RunProcedure("UP_WJDC_ResponseUsers_Exists", array, out num2, null);
			return num == 1;
		}

		// Token: 0x0600082B RID: 2091 RVA: 0x0008A344 File Offset: 0x00088544
		public bool Add(WJDC_ResponseUsers model)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SuerveryId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@FromIP", SqlDbType.NVarChar, 50),
				new SqlParameter("@StartTime", SqlDbType.DateTime),
				new SqlParameter("@PostTime", SqlDbType.DateTime),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@TermId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SchoolYear", SqlDbType.NVarChar, 10)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.UserId;
			array[2].Value = model.SuerveryId;
			array[3].Value = model.FromIP;
			array[4].Value = model.StartTime;
			array[5].Value = model.PostTime;
			array[6].Value = model.ColumnId;
			array[7].Value = model.ColumnPath;
			array[8].Value = model.TermId;
			array[9].Value = model.SchoolYear;
			int num;
			DbHelperSQL.RunProcedure("UP_WJDC_ResponseUsers_ADD", array, out num, null);
			return num > 0;
		}

		// Token: 0x0600082C RID: 2092 RVA: 0x0008A4E0 File Offset: 0x000886E0
		public bool Update(WJDC_ResponseUsers model)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SuerveryId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@FromIP", SqlDbType.NVarChar, 50),
				new SqlParameter("@StartTime", SqlDbType.DateTime),
				new SqlParameter("@PostTime", SqlDbType.DateTime),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@TermId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SchoolYear", SqlDbType.NVarChar, 10)
			};
			array[0].Value = model.Id;
			array[1].Value = model.UserId;
			array[2].Value = model.SuerveryId;
			array[3].Value = model.FromIP;
			array[4].Value = model.StartTime;
			array[5].Value = model.PostTime;
			array[6].Value = model.ColumnId;
			array[7].Value = model.ColumnPath;
			array[8].Value = model.TermId;
			array[9].Value = model.SchoolYear;
			DbHelperSQL.RunProcedure("UP_WJDC_ResponseUsers_Update", array, out num, null);
			return num > 0;
		}

		// Token: 0x0600082D RID: 2093 RVA: 0x0008A680 File Offset: 0x00088880
		public bool Delete(Guid Id)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			DbHelperSQL.RunProcedure("UP_WJDC_ResponseUsers_Delete", array, out num, null);
			return num > 0;
		}

		// Token: 0x0600082E RID: 2094 RVA: 0x0008A6E0 File Offset: 0x000888E0
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from WJDC_ResponseUsers ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x0600082F RID: 2095 RVA: 0x0008A73C File Offset: 0x0008893C
		public WJDC_ResponseUsers GetModel(Guid Id)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			WJDC_ResponseUsers wjdc_ResponseUsers = new WJDC_ResponseUsers();
			DataSet dataSet = DbHelperSQL.RunProcedure("UP_WJDC_ResponseUsers_GetModel", array, "ds", null);
			WJDC_ResponseUsers result;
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

		// Token: 0x06000830 RID: 2096 RVA: 0x0008A7D8 File Offset: 0x000889D8
		public WJDC_ResponseUsers DataRowToModel(DataRow row)
		{
			WJDC_ResponseUsers wjdc_ResponseUsers = new WJDC_ResponseUsers();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					wjdc_ResponseUsers.Id = new Guid(row["Id"].ToString());
				}
				if (row["UserId"] != null && row["UserId"].ToString() != "")
				{
					wjdc_ResponseUsers.UserId = new Guid(row["UserId"].ToString());
				}
				if (row["SuerveryId"] != null && row["SuerveryId"].ToString() != "")
				{
					wjdc_ResponseUsers.SuerveryId = new Guid(row["SuerveryId"].ToString());
				}
				if (row["FromIP"] != null)
				{
					wjdc_ResponseUsers.FromIP = row["FromIP"].ToString();
				}
				if (row["StartTime"] != null && row["StartTime"].ToString() != "")
				{
					wjdc_ResponseUsers.StartTime = new DateTime?(DateTime.Parse(row["StartTime"].ToString()));
				}
				if (row["PostTime"] != null && row["PostTime"].ToString() != "")
				{
					wjdc_ResponseUsers.PostTime = new DateTime?(DateTime.Parse(row["PostTime"].ToString()));
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					wjdc_ResponseUsers.ColumnId = new int?(int.Parse(row["ColumnId"].ToString()));
				}
				if (row["ColumnPath"] != null)
				{
					wjdc_ResponseUsers.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["TermId"] != null && row["TermId"].ToString() != "")
				{
					wjdc_ResponseUsers.TermId = new Guid(row["TermId"].ToString());
				}
				if (row["SchoolYear"] != null)
				{
					wjdc_ResponseUsers.SchoolYear = row["SchoolYear"].ToString();
				}
			}
			return wjdc_ResponseUsers;
		}

		// Token: 0x06000831 RID: 2097 RVA: 0x0008AAC0 File Offset: 0x00088CC0
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,UserId,SuerveryId,FromIP,StartTime,PostTime,ColumnId,ColumnPath,TermId,SchoolYear ");
			stringBuilder.Append(" FROM WJDC_ResponseUsers ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000832 RID: 2098 RVA: 0x0008AB28 File Offset: 0x00088D28
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,UserId,SuerveryId,FromIP,StartTime,PostTime,ColumnId,ColumnPath,TermId,SchoolYear ");
			stringBuilder.Append(" FROM WJDC_ResponseUsers ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000833 RID: 2099 RVA: 0x0008ABD4 File Offset: 0x00088DD4
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM WJDC_ResponseUsers ");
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

		// Token: 0x06000834 RID: 2100 RVA: 0x0008AC48 File Offset: 0x00088E48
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
			stringBuilder.Append(")AS Row, T.*  from WJDC_ResponseUsers T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000835 RID: 2101 RVA: 0x0008AD0C File Offset: 0x00088F0C
		public WJDC_ResponseUsers GetModel(Guid SuerveryId, Guid UserId)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@SuerveryId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = SuerveryId;
			array[1].Value = UserId;
			WJDC_ResponseUsers wjdc_ResponseUsers = new WJDC_ResponseUsers();
			DataSet dataSet = DbHelperSQL.Query("select * from WJDC_ResponseUsers where SuerveryId=@SuerveryId and UserId=@UserId AND PostTime is null ", array, null);
			WJDC_ResponseUsers result;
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

		// Token: 0x06000836 RID: 2102 RVA: 0x0008ADC4 File Offset: 0x00088FC4
		public WJDC_ResponseUsers GetModel(Guid SuerveryId, Guid UserId, Guid ResponseUsersId)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@SuerveryId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ResponseUsersId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = SuerveryId;
			array[1].Value = UserId;
			array[2].Value = ResponseUsersId;
			WJDC_ResponseUsers wjdc_ResponseUsers = new WJDC_ResponseUsers();
			DataSet dataSet = DbHelperSQL.Query("select * from WJDC_ResponseUsers where SuerveryId=@SuerveryId and UserId=@UserId and Id=@ResponseUsersId ", array, null);
			WJDC_ResponseUsers result;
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

		// Token: 0x06000837 RID: 2103 RVA: 0x0008AE9C File Offset: 0x0008909C
		public WJDC_ResponseUsers GetModel(Guid SuerveryId, string FromIP)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@SuerveryId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@FromIP", SqlDbType.NVarChar, 50)
			};
			array[0].Value = SuerveryId;
			array[1].Value = FromIP;
			WJDC_ResponseUsers wjdc_ResponseUsers = new WJDC_ResponseUsers();
			DataSet dataSet = DbHelperSQL.Query("select * from WJDC_ResponseUsers where SuerveryId=@SuerveryId and FromIP=@FromIP and PostTime is null ", array, null);
			WJDC_ResponseUsers result;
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

		// Token: 0x06000838 RID: 2104 RVA: 0x0008AF50 File Offset: 0x00089150
		public bool DeleteBySuerveryId(Guid SuerveryId)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@SuerveryId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = SuerveryId;
			int num = DbHelperSQL.ExecuteSql("DELETE WJDC_ResponseUsers WHERE SuerveryId=@SuerveryId", array, null);
			return num > 0;
		}
	}
}
