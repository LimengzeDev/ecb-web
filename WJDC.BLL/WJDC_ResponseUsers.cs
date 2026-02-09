using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using WJDC.Model;
using YunEdu.DBUtility;

namespace WJDC.BLL
{
	// Token: 0x02000007 RID: 7
	public class WJDC_ResponseUsers
	{
		// Token: 0x0600004A RID: 74 RVA: 0x00005A5C File Offset: 0x00003C5C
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

		// Token: 0x0600004B RID: 75 RVA: 0x00005AC0 File Offset: 0x00003CC0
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

		// Token: 0x0600004C RID: 76 RVA: 0x00005C5C File Offset: 0x00003E5C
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

		// Token: 0x0600004D RID: 77 RVA: 0x00005DFC File Offset: 0x00003FFC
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

		// Token: 0x0600004E RID: 78 RVA: 0x00005E5C File Offset: 0x0000405C
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from WJDC_ResponseUsers ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x0600004F RID: 79 RVA: 0x00005EB8 File Offset: 0x000040B8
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

		// Token: 0x06000050 RID: 80 RVA: 0x00005F54 File Offset: 0x00004154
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

		// Token: 0x06000051 RID: 81 RVA: 0x0000623C File Offset: 0x0000443C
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

		// Token: 0x06000052 RID: 82 RVA: 0x000062A4 File Offset: 0x000044A4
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

		// Token: 0x06000053 RID: 83 RVA: 0x00006350 File Offset: 0x00004550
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

		// Token: 0x06000054 RID: 84 RVA: 0x000063C4 File Offset: 0x000045C4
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

		// Token: 0x06000055 RID: 85 RVA: 0x00006488 File Offset: 0x00004688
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

		// Token: 0x06000056 RID: 86 RVA: 0x00006540 File Offset: 0x00004740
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

		// Token: 0x06000057 RID: 87 RVA: 0x00006618 File Offset: 0x00004818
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

		// Token: 0x06000058 RID: 88 RVA: 0x000066CC File Offset: 0x000048CC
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
