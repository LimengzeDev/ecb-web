using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Text;
using WXZB.Model;
using YunEdu.DBUtility;

namespace WXZB.BLL
{
	// Token: 0x0200000F RID: 15
	public class ZB_MaintenanceInfo
	{
		// Token: 0x060000C5 RID: 197 RVA: 0x0000E720 File Offset: 0x0000C920
		public bool Exists(Guid MaintenanceId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from ZB_MaintenanceInfo");
			stringBuilder.Append(" where MaintenanceId=@MaintenanceId ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@MaintenanceId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = MaintenanceId;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x060000C6 RID: 198 RVA: 0x0000E788 File Offset: 0x0000C988
		public bool Add(ZB_MaintenanceInfo model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into ZB_MaintenanceInfo(");
			stringBuilder.Append("MaintenanceId,DeviceId,RepairCode,RepairUser,RepairTime,FaultyDescription,IsResponse,ResponseTime,MaintenanceUser,MaintenanceFinishTime,MaintenanceDescription,IsMaintenanceFinish,IsAccept,AcceptUser,AcceptTIme,AcceptOpinion,ColumnPath,ColumnId,DeviceState,ApplyClearingState,ApplyClearingUser,ApplyClearingTime,MaintenanceType,ComBackReason,Pictrue)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@MaintenanceId,@DeviceId,@RepairCode,@RepairUser,@RepairTime,@FaultyDescription,@IsResponse,@ResponseTime,@MaintenanceUser,@MaintenanceFinishTime,@MaintenanceDescription,@IsMaintenanceFinish,@IsAccept,@AcceptUser,@AcceptTIme,@AcceptOpinion,@ColumnPath,@ColumnId,@DeviceState,@ApplyClearingState,@ApplyClearingUser,@ApplyClearingTime,@MaintenanceType,@ComBackReason,@Pictrue)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@MaintenanceId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@DeviceId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@RepairCode", SqlDbType.NVarChar, 100),
				new SqlParameter("@RepairUser", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@RepairTime", SqlDbType.DateTime),
				new SqlParameter("@FaultyDescription", SqlDbType.NVarChar, -1),
				new SqlParameter("@IsResponse", SqlDbType.Bit, 1),
				new SqlParameter("@ResponseTime", SqlDbType.DateTime),
				new SqlParameter("@MaintenanceUser", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@MaintenanceFinishTime", SqlDbType.DateTime),
				new SqlParameter("@MaintenanceDescription", SqlDbType.NVarChar, -1),
				new SqlParameter("@IsMaintenanceFinish", SqlDbType.Bit, 1),
				new SqlParameter("@IsAccept", SqlDbType.Bit, 1),
				new SqlParameter("@AcceptUser", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@AcceptTIme", SqlDbType.DateTime),
				new SqlParameter("@AcceptOpinion", SqlDbType.NVarChar, -1),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@DeviceState", SqlDbType.Int, 4),
				new SqlParameter("@ApplyClearingState", SqlDbType.Int, 4),
				new SqlParameter("@ApplyClearingUser", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ApplyClearingTime", SqlDbType.DateTime),
				new SqlParameter("@MaintenanceType", SqlDbType.Int, 1),
				new SqlParameter("@ComBackReason", SqlDbType.NVarChar, -1),
				new SqlParameter("@Pictrue", SqlDbType.NVarChar, -1)
			};
			array[0].Value = model.MaintenanceId;
			array[1].Value = model.DeviceId;
			array[2].Value = model.RepairCode;
			array[3].Value = model.RepairUser;
			array[4].Value = model.RepairTime;
			array[5].Value = model.FaultyDescription;
			array[6].Value = model.IsResponse;
			array[7].Value = model.ResponseTime;
			array[8].Value = model.MaintenanceUser;
			array[9].Value = model.MaintenanceFinishTime;
			array[10].Value = model.MaintenanceDescription;
			array[11].Value = model.IsMaintenanceFinish;
			array[12].Value = model.IsAccept;
			array[13].Value = model.AcceptUser;
			array[14].Value = model.AcceptTIme;
			array[15].Value = model.AcceptOpinion;
			array[16].Value = model.ColumnPath;
			array[17].Value = model.ColumnId;
			array[18].Value = model.DeviceState;
			array[19].Value = model.ApplyClearingState;
			array[20].Value = model.ApplyClearingUser;
			array[21].Value = model.ApplyClearingTime;
			array[22].Value = model.MaintenanceType;
			array[23].Value = model.ComBackReason;
			array[24].Value = model.Pictrue;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060000C7 RID: 199 RVA: 0x0000EB90 File Offset: 0x0000CD90
		public bool Update(ZB_MaintenanceInfo model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update ZB_MaintenanceInfo set ");
			stringBuilder.Append("DeviceId=@DeviceId,");
			stringBuilder.Append("RepairCode=@RepairCode,");
			stringBuilder.Append("RepairUser=@RepairUser,");
			stringBuilder.Append("RepairTime=@RepairTime,");
			stringBuilder.Append("FaultyDescription=@FaultyDescription,");
			stringBuilder.Append("IsResponse=@IsResponse,");
			stringBuilder.Append("ResponseTime=@ResponseTime,");
			stringBuilder.Append("MaintenanceUser=@MaintenanceUser,");
			stringBuilder.Append("MaintenanceFinishTime=@MaintenanceFinishTime,");
			stringBuilder.Append("MaintenanceDescription=@MaintenanceDescription,");
			stringBuilder.Append("IsMaintenanceFinish=@IsMaintenanceFinish,");
			stringBuilder.Append("IsAccept=@IsAccept,");
			stringBuilder.Append("AcceptUser=@AcceptUser,");
			stringBuilder.Append("AcceptTIme=@AcceptTIme,");
			stringBuilder.Append("AcceptOpinion=@AcceptOpinion,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("DeviceState=@DeviceState,");
			stringBuilder.Append("ApplyClearingState=@ApplyClearingState,");
			stringBuilder.Append("ApplyClearingUser=@ApplyClearingUser,");
			stringBuilder.Append("ApplyClearingTime=@ApplyClearingTime,");
			stringBuilder.Append("MaintenanceType=@MaintenanceType,");
			stringBuilder.Append("ComBackReason=@ComBackReason,");
			stringBuilder.Append("Pictrue=@Pictrue");
			stringBuilder.Append(" where MaintenanceId=@MaintenanceId ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@DeviceId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@RepairCode", SqlDbType.NVarChar, 100),
				new SqlParameter("@RepairUser", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@RepairTime", SqlDbType.DateTime),
				new SqlParameter("@FaultyDescription", SqlDbType.NVarChar, -1),
				new SqlParameter("@IsResponse", SqlDbType.Bit, 1),
				new SqlParameter("@ResponseTime", SqlDbType.DateTime),
				new SqlParameter("@MaintenanceUser", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@MaintenanceFinishTime", SqlDbType.DateTime),
				new SqlParameter("@MaintenanceDescription", SqlDbType.NVarChar, -1),
				new SqlParameter("@IsMaintenanceFinish", SqlDbType.Bit, 1),
				new SqlParameter("@IsAccept", SqlDbType.Bit, 1),
				new SqlParameter("@AcceptUser", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@AcceptTIme", SqlDbType.DateTime),
				new SqlParameter("@AcceptOpinion", SqlDbType.NVarChar, -1),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@DeviceState", SqlDbType.Int, 4),
				new SqlParameter("@ApplyClearingState", SqlDbType.Int, 4),
				new SqlParameter("@ApplyClearingUser", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ApplyClearingTime", SqlDbType.DateTime),
				new SqlParameter("@MaintenanceType", SqlDbType.Int, 1),
				new SqlParameter("@MaintenanceId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ComBackReason", SqlDbType.NVarChar, -1),
				new SqlParameter("@Pictrue", SqlDbType.NVarChar, -1)
			};
			array[0].Value = model.DeviceId;
			array[1].Value = model.RepairCode;
			array[2].Value = model.RepairUser;
			array[3].Value = model.RepairTime;
			array[4].Value = model.FaultyDescription;
			array[5].Value = model.IsResponse;
			array[6].Value = model.ResponseTime;
			array[7].Value = model.MaintenanceUser;
			array[8].Value = model.MaintenanceFinishTime;
			array[9].Value = model.MaintenanceDescription;
			array[10].Value = model.IsMaintenanceFinish;
			array[11].Value = model.IsAccept;
			array[12].Value = model.AcceptUser;
			array[13].Value = model.AcceptTIme;
			array[14].Value = model.AcceptOpinion;
			array[15].Value = model.ColumnPath;
			array[16].Value = model.ColumnId;
			array[17].Value = model.DeviceState;
			array[18].Value = model.ApplyClearingState;
			array[19].Value = model.ApplyClearingUser;
			array[20].Value = model.ApplyClearingTime;
			array[21].Value = model.MaintenanceType;
			array[22].Value = model.MaintenanceId;
			array[23].Value = model.ComBackReason;
			array[24].Value = model.Pictrue;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060000C8 RID: 200 RVA: 0x0000F0A0 File Offset: 0x0000D2A0
		public bool Delete(Guid MaintenanceId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ZB_MaintenanceInfo ");
			stringBuilder.Append(" where MaintenanceId=@MaintenanceId ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@MaintenanceId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = MaintenanceId;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060000C9 RID: 201 RVA: 0x0000F120 File Offset: 0x0000D320
		public bool DeleteList(string MaintenanceIdlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ZB_MaintenanceInfo ");
			stringBuilder.Append(" where MaintenanceId in (" + MaintenanceIdlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x060000CA RID: 202 RVA: 0x0000F17C File Offset: 0x0000D37C
		public ZB_MaintenanceInfo GetModel(Guid MaintenanceId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 MaintenanceId,DeviceId,RepairCode,RepairUser,RepairTime,FaultyDescription,IsResponse,ResponseTime,MaintenanceUser,MaintenanceFinishTime,MaintenanceDescription,IsMaintenanceFinish,IsAccept,AcceptUser,AcceptTIme,AcceptOpinion,ColumnPath,ColumnId,DeviceState,ApplyClearingState,ApplyClearingUser,ApplyClearingTime,MaintenanceType,ComBackReason,Pictrue from ZB_MaintenanceInfo ");
			stringBuilder.Append(" where MaintenanceId=@MaintenanceId ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@MaintenanceId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = MaintenanceId;
			ZB_MaintenanceInfo zb_MaintenanceInfo = new ZB_MaintenanceInfo();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			ZB_MaintenanceInfo result;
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

		// Token: 0x060000CB RID: 203 RVA: 0x0000F234 File Offset: 0x0000D434
		public ZB_MaintenanceInfo DataRowToModel(DataRow row)
		{
			ZB_MaintenanceInfo zb_MaintenanceInfo = new ZB_MaintenanceInfo();
			if (row != null)
			{
				if (row["MaintenanceId"] != null && row["MaintenanceId"].ToString() != "")
				{
					zb_MaintenanceInfo.MaintenanceId = new Guid(row["MaintenanceId"].ToString());
				}
				if (row["DeviceId"] != null && row["DeviceId"].ToString() != "")
				{
					zb_MaintenanceInfo.DeviceId = new Guid(row["DeviceId"].ToString());
				}
				if (row["RepairCode"] != null)
				{
					zb_MaintenanceInfo.RepairCode = row["RepairCode"].ToString();
				}
				if (row["RepairUser"] != null && row["RepairUser"].ToString() != "")
				{
					zb_MaintenanceInfo.RepairUser = new Guid(row["RepairUser"].ToString());
				}
				if (row["RepairTime"] != null && row["RepairTime"].ToString() != "")
				{
					zb_MaintenanceInfo.RepairTime = new DateTime?(DateTime.Parse(row["RepairTime"].ToString()));
				}
				if (row["FaultyDescription"] != null)
				{
					zb_MaintenanceInfo.FaultyDescription = row["FaultyDescription"].ToString();
				}
				if (row["IsResponse"] != null && row["IsResponse"].ToString() != "")
				{
					if (row["IsResponse"].ToString() == "1" || row["IsResponse"].ToString().ToLower() == "true")
					{
						zb_MaintenanceInfo.IsResponse = true;
					}
					else
					{
						zb_MaintenanceInfo.IsResponse = false;
					}
				}
				if (row["ResponseTime"] != null && row["ResponseTime"].ToString() != "")
				{
					zb_MaintenanceInfo.ResponseTime = new DateTime?(DateTime.Parse(row["ResponseTime"].ToString()));
				}
				if (row["MaintenanceUser"] != null && row["MaintenanceUser"].ToString() != "")
				{
					zb_MaintenanceInfo.MaintenanceUser = new Guid(row["MaintenanceUser"].ToString());
				}
				if (row["MaintenanceFinishTime"] != null && row["MaintenanceFinishTime"].ToString() != "")
				{
					zb_MaintenanceInfo.MaintenanceFinishTime = new DateTime?(DateTime.Parse(row["MaintenanceFinishTime"].ToString()));
				}
				if (row["MaintenanceDescription"] != null)
				{
					zb_MaintenanceInfo.MaintenanceDescription = row["MaintenanceDescription"].ToString();
				}
				if (row["IsMaintenanceFinish"] != null && row["IsMaintenanceFinish"].ToString() != "")
				{
					if (row["IsMaintenanceFinish"].ToString() == "1" || row["IsMaintenanceFinish"].ToString().ToLower() == "true")
					{
						zb_MaintenanceInfo.IsMaintenanceFinish = true;
					}
					else
					{
						zb_MaintenanceInfo.IsMaintenanceFinish = false;
					}
				}
				if (row["IsAccept"] != null && row["IsAccept"].ToString() != "")
				{
					if (row["IsAccept"].ToString() == "1" || row["IsAccept"].ToString().ToLower() == "true")
					{
						zb_MaintenanceInfo.IsAccept = true;
					}
					else
					{
						zb_MaintenanceInfo.IsAccept = false;
					}
				}
				if (row["AcceptUser"] != null && row["AcceptUser"].ToString() != "")
				{
					zb_MaintenanceInfo.AcceptUser = new Guid(row["AcceptUser"].ToString());
				}
				if (row["AcceptTIme"] != null && row["AcceptTIme"].ToString() != "")
				{
					zb_MaintenanceInfo.AcceptTIme = new DateTime?(DateTime.Parse(row["AcceptTIme"].ToString()));
				}
				if (row["AcceptOpinion"] != null)
				{
					zb_MaintenanceInfo.AcceptOpinion = row["AcceptOpinion"].ToString();
				}
				if (row["ColumnPath"] != null)
				{
					zb_MaintenanceInfo.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					zb_MaintenanceInfo.ColumnId = new int?(int.Parse(row["ColumnId"].ToString()));
				}
				if (row["DeviceState"] != null && row["DeviceState"].ToString() != "")
				{
					zb_MaintenanceInfo.DeviceState = new int?(int.Parse(row["DeviceState"].ToString()));
				}
				if (row["ApplyClearingState"] != null && row["ApplyClearingState"].ToString() != "")
				{
					zb_MaintenanceInfo.ApplyClearingState = new int?(int.Parse(row["ApplyClearingState"].ToString()));
				}
				if (row["ApplyClearingUser"] != null && row["ApplyClearingUser"].ToString() != "")
				{
					zb_MaintenanceInfo.ApplyClearingUser = new Guid(row["ApplyClearingUser"].ToString());
				}
				if (row["ApplyClearingTime"] != null && row["ApplyClearingTime"].ToString() != "")
				{
					zb_MaintenanceInfo.ApplyClearingTime = new DateTime?(DateTime.Parse(row["ApplyClearingTime"].ToString()));
				}
				if (row["MaintenanceType"] != null && row["MaintenanceType"].ToString() != "")
				{
					if (row["MaintenanceType"] != null || row["MaintenanceType"].ToString() != "")
					{
						zb_MaintenanceInfo.MaintenanceType = new int?(Convert.ToInt32(row["MaintenanceType"].ToString()));
					}
					else
					{
						zb_MaintenanceInfo.MaintenanceType = null;
					}
				}
				if (row["ComBackReason"] != null)
				{
					zb_MaintenanceInfo.ComBackReason = row["ComBackReason"].ToString();
				}
				if (row["Pictrue"] != null)
				{
					zb_MaintenanceInfo.ComBackReason = row["Pictrue"].ToString();
				}
			}
			return zb_MaintenanceInfo;
		}

		// Token: 0x060000CC RID: 204 RVA: 0x0000FA5C File Offset: 0x0000DC5C
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select MaintenanceId,DeviceId,RepairCode,RepairUser,RepairTime,FaultyDescription,IsResponse,ResponseTime,MaintenanceUser,MaintenanceFinishTime,MaintenanceDescription,IsMaintenanceFinish,IsAccept,AcceptUser,AcceptTIme,AcceptOpinion,ColumnPath,ColumnId,DeviceState,ApplyClearingState,ApplyClearingUser,ApplyClearingTime,MaintenanceType,ComBackReason,Pictrue ");
			stringBuilder.Append(" FROM ZB_MaintenanceInfo ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060000CD RID: 205 RVA: 0x0000FAC4 File Offset: 0x0000DCC4
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" MaintenanceId,DeviceId,RepairCode,RepairUser,RepairTime,FaultyDescription,IsResponse,ResponseTime,MaintenanceUser,MaintenanceFinishTime,MaintenanceDescription,IsMaintenanceFinish,IsAccept,AcceptUser,AcceptTIme,AcceptOpinion,ColumnPath,ColumnId,DeviceState,ApplyClearingState,ApplyClearingUser,ApplyClearingTime,MaintenanceType,ComBackReason,Pictrue ");
			stringBuilder.Append(" FROM ZB_MaintenanceInfo ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060000CE RID: 206 RVA: 0x0000FB70 File Offset: 0x0000DD70
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM ZB_MaintenanceInfo  ");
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

		// Token: 0x060000CF RID: 207 RVA: 0x0000FBE4 File Offset: 0x0000DDE4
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
				stringBuilder.Append("order by T.MaintenanceId desc");
			}
			stringBuilder.Append(")AS Row, T.*  from ZB_MaintenanceInfo T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060000D0 RID: 208 RVA: 0x0000FCA8 File Offset: 0x0000DEA8
		public string GetNewRepairCode(int columnid)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("\r\n\r\n  SELECT RepairCode FROM ZB_MaintenanceInfo  WHERE ColumnId = '" + columnid.ToString() + "' ORDER BY RepairTime DESC  ");
			DataTable dataTable = DbHelperSQL.Query(stringBuilder.ToString(), null).Tables[0];
			string result = string.Empty;
			if (dataTable.Rows.Count > 0)
			{
				string text = dataTable.Rows[0][0].ToString();
				if (!string.IsNullOrEmpty(text))
				{
					result = (long.Parse(text) + 1L).ToString();
				}
				else
				{
					StringBuilder stringBuilder2 = new StringBuilder();
					stringBuilder2.Append(DateTime.Now.ToString("yyyyMMdd", DateTimeFormatInfo.InvariantInfo) + "00000");
					result = stringBuilder2.ToString();
				}
			}
			else
			{
				StringBuilder stringBuilder2 = new StringBuilder();
				stringBuilder2.Append(DateTime.Now.ToString("yyyyMMdd", DateTimeFormatInfo.InvariantInfo) + "00000");
				result = stringBuilder2.ToString();
			}
			return result;
		}
	}
}
