using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using OA.Model;
using YunEdu.DBUtility;

namespace OA.BLL
{
	// Token: 0x02000049 RID: 73
	public class OA_TimeSheets
	{
		// Token: 0x060003DA RID: 986 RVA: 0x0003F980 File Offset: 0x0003DB80
		public bool Exists(int SheetID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from OA_TimeSheets");
			stringBuilder.Append(" where SheetID=@SheetID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@SheetID", SqlDbType.Int, 4)
			};
			array[0].Value = SheetID;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x060003DB RID: 987 RVA: 0x0003F9E0 File Offset: 0x0003DBE0
		public int Add(OA_TimeSheets model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into OA_TimeSheets(");
			stringBuilder.Append("WorkBeginTime,WorkEndTime,KaoQingTime,Type,UserID,CheckUserID,CheckTime,CheckStatus,Remark,AreaId,AreaPath)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@WorkBeginTime,@WorkEndTime,@KaoQingTime,@Type,@UserID,@CheckUserID,@CheckTime,@CheckStatus,@Remark,@AreaId,@AreaPath)");
			stringBuilder.Append(";select @@IDENTITY");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@WorkBeginTime", SqlDbType.VarChar, 10),
				new SqlParameter("@WorkEndTime", SqlDbType.VarChar, 10),
				new SqlParameter("@KaoQingTime", SqlDbType.DateTime),
				new SqlParameter("@Type", SqlDbType.Int, 4),
				new SqlParameter("@UserID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CheckUserID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CheckTime", SqlDbType.DateTime),
				new SqlParameter("@CheckStatus", SqlDbType.Int, 4),
				new SqlParameter("@Remark", SqlDbType.NVarChar, 150),
				new SqlParameter("@AreaId", SqlDbType.Int, 4),
				new SqlParameter("@AreaPath", SqlDbType.VarChar, 50)
			};
			array[0].Value = model.WorkBeginTime;
			array[1].Value = model.WorkEndTime;
			array[2].Value = model.KaoQingTime;
			array[3].Value = model.Type;
			array[4].Value = model.UserID;
			array[5].Value = model.CheckUserID;
			array[6].Value = model.CheckTime;
			array[7].Value = model.CheckStatus;
			array[8].Value = model.Remark;
			array[9].Value = model.AreaId;
			array[10].Value = model.AreaPath;
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), array, null);
			if (single == null)
			{
				return 0;
			}
			return Convert.ToInt32(single);
		}

		// Token: 0x060003DC RID: 988 RVA: 0x0003FBC8 File Offset: 0x0003DDC8
		public bool Update(OA_TimeSheets model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update OA_TimeSheets set ");
			stringBuilder.Append("WorkBeginTime=@WorkBeginTime,");
			stringBuilder.Append("WorkEndTime=@WorkEndTime,");
			stringBuilder.Append("KaoQingTime=@KaoQingTime,");
			stringBuilder.Append("Type=@Type,");
			stringBuilder.Append("UserID=@UserID,");
			stringBuilder.Append("CheckUserID=@CheckUserID,");
			stringBuilder.Append("CheckTime=@CheckTime,");
			stringBuilder.Append("CheckStatus=@CheckStatus,");
			stringBuilder.Append("Remark=@Remark,");
			stringBuilder.Append("AreaId=@AreaId,");
			stringBuilder.Append("AreaPath=@AreaPath");
			stringBuilder.Append(" where SheetID=@SheetID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@WorkBeginTime", SqlDbType.VarChar, 10),
				new SqlParameter("@WorkEndTime", SqlDbType.VarChar, 10),
				new SqlParameter("@KaoQingTime", SqlDbType.DateTime),
				new SqlParameter("@Type", SqlDbType.Int, 4),
				new SqlParameter("@UserID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CheckUserID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CheckTime", SqlDbType.DateTime),
				new SqlParameter("@CheckStatus", SqlDbType.Int, 4),
				new SqlParameter("@Remark", SqlDbType.NVarChar, 150),
				new SqlParameter("@AreaId", SqlDbType.Int, 4),
				new SqlParameter("@AreaPath", SqlDbType.VarChar, 50),
				new SqlParameter("@SheetID", SqlDbType.Int, 4)
			};
			array[0].Value = model.WorkBeginTime;
			array[1].Value = model.WorkEndTime;
			array[2].Value = model.KaoQingTime;
			array[3].Value = model.Type;
			array[4].Value = model.UserID;
			array[5].Value = model.CheckUserID;
			array[6].Value = model.CheckTime;
			array[7].Value = model.CheckStatus;
			array[8].Value = model.Remark;
			array[9].Value = model.AreaId;
			array[10].Value = model.AreaPath;
			array[11].Value = model.SheetID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060003DD RID: 989 RVA: 0x0003FE30 File Offset: 0x0003E030
		public bool Delete(int SheetID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from OA_TimeSheets ");
			stringBuilder.Append(" where SheetID=@SheetID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@SheetID", SqlDbType.Int, 4)
			};
			array[0].Value = SheetID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060003DE RID: 990 RVA: 0x0003FE98 File Offset: 0x0003E098
		public bool DeleteList(string SheetIDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from OA_TimeSheets ");
			stringBuilder.Append(" where SheetID in (" + SheetIDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x060003DF RID: 991 RVA: 0x0003FEE4 File Offset: 0x0003E0E4
		public OA_TimeSheets GetModel(int SheetID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 SheetID,WorkBeginTime,WorkEndTime,KaoQingTime,Type,UserID,CheckUserID,CheckTime,CheckStatus,Remark,AreaId,AreaPath from OA_TimeSheets ");
			stringBuilder.Append(" where SheetID=@SheetID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@SheetID", SqlDbType.Int, 4)
			};
			array[0].Value = SheetID;
			new OA_TimeSheets();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			return null;
		}

		// Token: 0x060003E0 RID: 992 RVA: 0x0003FF84 File Offset: 0x0003E184
		public OA_TimeSheets DataRowToModel(DataRow row)
		{
			OA_TimeSheets oa_TimeSheets = new OA_TimeSheets();
			if (row != null)
			{
				if (row["SheetID"] != null && row["SheetID"].ToString() != "")
				{
					oa_TimeSheets.SheetID = int.Parse(row["SheetID"].ToString());
				}
				if (row["WorkBeginTime"] != null)
				{
					oa_TimeSheets.WorkBeginTime = row["WorkBeginTime"].ToString();
				}
				if (row["WorkEndTime"] != null)
				{
					oa_TimeSheets.WorkEndTime = row["WorkEndTime"].ToString();
				}
				if (row["KaoQingTime"] != null && row["KaoQingTime"].ToString() != "")
				{
					oa_TimeSheets.KaoQingTime = new DateTime?(DateTime.Parse(row["KaoQingTime"].ToString()));
				}
				if (row["Type"] != null && row["Type"].ToString() != "")
				{
					oa_TimeSheets.Type = new int?(int.Parse(row["Type"].ToString()));
				}
				if (row["UserID"] != null && row["UserID"].ToString() != "")
				{
					oa_TimeSheets.UserID = new Guid(row["UserID"].ToString());
				}
				if (row["CheckUserID"] != null && row["CheckUserID"].ToString() != "")
				{
					oa_TimeSheets.CheckUserID = new Guid(row["CheckUserID"].ToString());
				}
				if (row["CheckTime"] != null && row["CheckTime"].ToString() != "")
				{
					oa_TimeSheets.CheckTime = new DateTime?(DateTime.Parse(row["CheckTime"].ToString()));
				}
				if (row["CheckStatus"] != null && row["CheckStatus"].ToString() != "")
				{
					oa_TimeSheets.CheckStatus = new int?(int.Parse(row["CheckStatus"].ToString()));
				}
				if (row["Remark"] != null)
				{
					oa_TimeSheets.Remark = row["Remark"].ToString();
				}
				if (row["AreaId"] != null && row["AreaId"].ToString() != "")
				{
					oa_TimeSheets.AreaId = new int?(int.Parse(row["AreaId"].ToString()));
				}
				if (row["AreaPath"] != null)
				{
					oa_TimeSheets.AreaPath = row["AreaPath"].ToString();
				}
			}
			return oa_TimeSheets;
		}

		// Token: 0x060003E1 RID: 993 RVA: 0x00040264 File Offset: 0x0003E464
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select SheetID,WorkBeginTime,WorkEndTime,KaoQingTime,Type,UserID,CheckUserID,CheckTime,CheckStatus,Remark,AreaId,AreaPath ");
			stringBuilder.Append(" FROM OA_TimeSheets ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060003E2 RID: 994 RVA: 0x000402C0 File Offset: 0x0003E4C0
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" SheetID,WorkBeginTime,WorkEndTime,KaoQingTime,Type,UserID,CheckUserID,CheckTime,CheckStatus,Remark,AreaId,AreaPath ");
			stringBuilder.Append(" FROM OA_TimeSheets ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060003E3 RID: 995 RVA: 0x00040358 File Offset: 0x0003E558
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM OA_TimeSheets ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), null);
			if (single == null)
			{
				return 0;
			}
			return Convert.ToInt32(single);
		}

		// Token: 0x060003E4 RID: 996 RVA: 0x000403B4 File Offset: 0x0003E5B4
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
				stringBuilder.Append("order by T.SheetID desc");
			}
			stringBuilder.Append(")AS Row, T.*  from OA_TimeSheets T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060003E5 RID: 997 RVA: 0x00040468 File Offset: 0x0003E668
		public DataSet GetChiDaoZaoTui(DateTime beginTime, DateTime endTime)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@beginTime", SqlDbType.DateTime),
				new SqlParameter("@endTime", SqlDbType.DateTime)
			};
			array[0].Value = beginTime;
			array[1].Value = endTime;
			return DbHelperSQL.RunProcedure("UP_Office_SearhChiDaoZaoTuiByTime", array, "ds", null);
		}

		// Token: 0x060003E6 RID: 998 RVA: 0x000404C8 File Offset: 0x0003E6C8
		public DataSet GetListByGroup(int Top, string strWhere, string groupBy)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" " + groupBy + " ");
			stringBuilder.Append(" FROM OA_TimeSheets ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" group by " + groupBy);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}
	}
}
