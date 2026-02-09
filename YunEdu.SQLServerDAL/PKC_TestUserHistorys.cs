using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YunEdu.DBUtility;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.SQLServerDAL
{
	// Token: 0x02000055 RID: 85
	public class PKC_TestUserHistorys : IPKC_TestUserHistorys
	{
		// Token: 0x060004AF RID: 1199 RVA: 0x000528B4 File Offset: 0x00050AB4
		public bool Exists(Guid TestUserId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from PKC_TestUserHistorys");
			stringBuilder.Append(" where TestUserId=@TestUserId ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@TestUserId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = TestUserId;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x060004B0 RID: 1200 RVA: 0x0005291C File Offset: 0x00050B1C
		public bool Add(PKC_TestUserHistorys model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into PKC_TestUserHistorys(");
			stringBuilder.Append("TestUserId,TestId,UserId,IsEnabled,FromIp,AbilityValue,InformationValue,IsEnd,IsStart,StartTime,EndTime,LeftTimes,IsView,IsViewDate,IsCheat,SeatNumber,RoomId,BaoMingId,CreateTime,TicketNumber,SchoolYear)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@TestUserId,@TestId,@UserId,@IsEnabled,@FromIp,@AbilityValue,@InformationValue,@IsEnd,@IsStart,@StartTime,@EndTime,@LeftTimes,@IsView,@IsViewDate,@IsCheat,@SeatNumber,@RoomId,@BaoMingId,@CreateTime,@TicketNumber,@SchoolYear)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@TestUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@TestId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@IsEnabled", SqlDbType.Bit, 1),
				new SqlParameter("@FromIp", SqlDbType.VarChar, 20),
				new SqlParameter("@AbilityValue", SqlDbType.Decimal, 5),
				new SqlParameter("@InformationValue", SqlDbType.Decimal, 5),
				new SqlParameter("@IsEnd", SqlDbType.Bit, 1),
				new SqlParameter("@IsStart", SqlDbType.Bit, 1),
				new SqlParameter("@StartTime", SqlDbType.DateTime),
				new SqlParameter("@EndTime", SqlDbType.DateTime),
				new SqlParameter("@LeftTimes", SqlDbType.DateTime),
				new SqlParameter("@IsView", SqlDbType.Bit, 1),
				new SqlParameter("@IsViewDate", SqlDbType.DateTime),
				new SqlParameter("@IsCheat", SqlDbType.Bit, 1),
				new SqlParameter("@SeatNumber", SqlDbType.Int, 4),
				new SqlParameter("@RoomId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@BaoMingId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@TicketNumber", SqlDbType.VarChar, 20),
				new SqlParameter("@SchoolYear", SqlDbType.NVarChar, 10)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.TestId;
			array[2].Value = model.UserId;
			array[3].Value = model.IsEnabled;
			array[4].Value = model.FromIp;
			array[5].Value = model.AbilityValue;
			array[6].Value = model.InformationValue;
			array[7].Value = model.IsEnd;
			array[8].Value = model.IsStart;
			array[9].Value = model.StartTime;
			array[10].Value = model.EndTime;
			array[11].Value = model.LeftTimes;
			array[12].Value = model.IsView;
			array[13].Value = model.IsViewDate;
			array[14].Value = model.IsCheat;
			array[15].Value = model.SeatNumber;
			array[16].Value = model.RoomId;
			array[17].Value = model.BaoMingId;
			array[18].Value = model.CreateTime;
			array[19].Value = model.TicketNumber;
			array[20].Value = model.SchoolYear;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060004B1 RID: 1201 RVA: 0x00052C9C File Offset: 0x00050E9C
		public bool Update(PKC_TestUserHistorys model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update PKC_TestUserHistorys set ");
			stringBuilder.Append("TestId=@TestId,");
			stringBuilder.Append("UserId=@UserId,");
			stringBuilder.Append("IsEnabled=@IsEnabled,");
			stringBuilder.Append("FromIp=@FromIp,");
			stringBuilder.Append("AbilityValue=@AbilityValue,");
			stringBuilder.Append("InformationValue=@InformationValue,");
			stringBuilder.Append("IsEnd=@IsEnd,");
			stringBuilder.Append("IsStart=@IsStart,");
			stringBuilder.Append("StartTime=@StartTime,");
			stringBuilder.Append("EndTime=@EndTime,");
			stringBuilder.Append("LeftTimes=@LeftTimes,");
			stringBuilder.Append("IsView=@IsView,");
			stringBuilder.Append("IsViewDate=@IsViewDate,");
			stringBuilder.Append("IsCheat=@IsCheat,");
			stringBuilder.Append("SeatNumber=@SeatNumber,");
			stringBuilder.Append("RoomId=@RoomId,");
			stringBuilder.Append("BaoMingId=@BaoMingId,");
			stringBuilder.Append("CreateTime=@CreateTime,");
			stringBuilder.Append("TicketNumber=@TicketNumber");
			stringBuilder.Append("SchoolYear=@SchoolYear");
			stringBuilder.Append(" where TestUserId=@TestUserId ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@TestId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@IsEnabled", SqlDbType.Bit, 1),
				new SqlParameter("@FromIp", SqlDbType.VarChar, 20),
				new SqlParameter("@AbilityValue", SqlDbType.Decimal, 5),
				new SqlParameter("@InformationValue", SqlDbType.Decimal, 5),
				new SqlParameter("@IsEnd", SqlDbType.Bit, 1),
				new SqlParameter("@IsStart", SqlDbType.Bit, 1),
				new SqlParameter("@StartTime", SqlDbType.DateTime),
				new SqlParameter("@EndTime", SqlDbType.DateTime),
				new SqlParameter("@LeftTimes", SqlDbType.DateTime),
				new SqlParameter("@IsView", SqlDbType.Bit, 1),
				new SqlParameter("@IsViewDate", SqlDbType.DateTime),
				new SqlParameter("@IsCheat", SqlDbType.Bit, 1),
				new SqlParameter("@SeatNumber", SqlDbType.Int, 4),
				new SqlParameter("@RoomId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@BaoMingId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@TicketNumber", SqlDbType.VarChar, 20),
				new SqlParameter("@TestUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SchoolYear", SqlDbType.NVarChar, 10)
			};
			array[0].Value = model.TestId;
			array[1].Value = model.UserId;
			array[2].Value = model.IsEnabled;
			array[3].Value = model.FromIp;
			array[4].Value = model.AbilityValue;
			array[5].Value = model.InformationValue;
			array[6].Value = model.IsEnd;
			array[7].Value = model.IsStart;
			array[8].Value = model.StartTime;
			array[9].Value = model.EndTime;
			array[10].Value = model.LeftTimes;
			array[11].Value = model.IsView;
			array[12].Value = model.IsViewDate;
			array[13].Value = model.IsCheat;
			array[14].Value = model.SeatNumber;
			array[15].Value = model.RoomId;
			array[16].Value = model.BaoMingId;
			array[17].Value = model.CreateTime;
			array[18].Value = model.TicketNumber;
			array[19].Value = model.TestUserId;
			array[20].Value = model.SchoolYear;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060004B2 RID: 1202 RVA: 0x000530F4 File Offset: 0x000512F4
		public bool Delete(Guid TestUserId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from PKC_TestUserHistorys ");
			stringBuilder.Append(" where TestUserId=@TestUserId ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@TestUserId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = TestUserId;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060004B3 RID: 1203 RVA: 0x00053174 File Offset: 0x00051374
		public bool DeleteList(string TestUserIdlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from PKC_TestUserHistorys ");
			stringBuilder.Append(" where TestUserId in (" + TestUserIdlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x060004B4 RID: 1204 RVA: 0x000531D0 File Offset: 0x000513D0
		public PKC_TestUserHistorys GetModel(Guid TestUserId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 TestUserId,TestId,UserId,IsEnabled,FromIp,AbilityValue,InformationValue,IsEnd,IsStart,StartTime,EndTime,LeftTimes,IsView,IsViewDate,IsCheat,SeatNumber,RoomId,BaoMingId,CreateTime,TicketNumber,SchoolYear from PKC_TestUserHistorys ");
			stringBuilder.Append(" where TestUserId=@TestUserId ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@TestUserId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = TestUserId;
			PKC_TestUserHistorys pkc_TestUserHistorys = new PKC_TestUserHistorys();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			PKC_TestUserHistorys result;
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

		// Token: 0x060004B5 RID: 1205 RVA: 0x00053288 File Offset: 0x00051488
		public PKC_TestUserHistorys DataRowToModel(DataRow row)
		{
			PKC_TestUserHistorys pkc_TestUserHistorys = new PKC_TestUserHistorys();
			if (row != null)
			{
				if (row["TestUserId"] != null && row["TestUserId"].ToString() != "")
				{
					pkc_TestUserHistorys.TestUserId = new Guid(row["TestUserId"].ToString());
				}
				if (row["TestId"] != null && row["TestId"].ToString() != "")
				{
					pkc_TestUserHistorys.TestId = new Guid(row["TestId"].ToString());
				}
				if (row["UserId"] != null && row["UserId"].ToString() != "")
				{
					pkc_TestUserHistorys.UserId = new Guid(row["UserId"].ToString());
				}
				if (row["IsEnabled"] != null && row["IsEnabled"].ToString() != "")
				{
					if (row["IsEnabled"].ToString() == "1" || row["IsEnabled"].ToString().ToLower() == "true")
					{
						pkc_TestUserHistorys.IsEnabled = true;
					}
					else
					{
						pkc_TestUserHistorys.IsEnabled = false;
					}
				}
				if (row["FromIp"] != null)
				{
					pkc_TestUserHistorys.FromIp = row["FromIp"].ToString();
				}
				if (row["AbilityValue"] != null && row["AbilityValue"].ToString() != "")
				{
					pkc_TestUserHistorys.AbilityValue = new decimal?(decimal.Parse(row["AbilityValue"].ToString()));
				}
				if (row["InformationValue"] != null && row["InformationValue"].ToString() != "")
				{
					pkc_TestUserHistorys.InformationValue = new decimal?(decimal.Parse(row["InformationValue"].ToString()));
				}
				if (row["IsEnd"] != null && row["IsEnd"].ToString() != "")
				{
					if (row["IsEnd"].ToString() == "1" || row["IsEnd"].ToString().ToLower() == "true")
					{
						pkc_TestUserHistorys.IsEnd = true;
					}
					else
					{
						pkc_TestUserHistorys.IsEnd = false;
					}
				}
				if (row["IsStart"] != null && row["IsStart"].ToString() != "")
				{
					if (row["IsStart"].ToString() == "1" || row["IsStart"].ToString().ToLower() == "true")
					{
						pkc_TestUserHistorys.IsStart = true;
					}
					else
					{
						pkc_TestUserHistorys.IsStart = false;
					}
				}
				if (row["StartTime"] != null && row["StartTime"].ToString() != "")
				{
					pkc_TestUserHistorys.StartTime = new DateTime?(DateTime.Parse(row["StartTime"].ToString()));
				}
				if (row["EndTime"] != null && row["EndTime"].ToString() != "")
				{
					pkc_TestUserHistorys.EndTime = new DateTime?(DateTime.Parse(row["EndTime"].ToString()));
				}
				if (row["LeftTimes"] != null && row["LeftTimes"].ToString() != "")
				{
					pkc_TestUserHistorys.LeftTimes = new DateTime?(DateTime.Parse(row["LeftTimes"].ToString()));
				}
				if (row["IsView"] != null && row["IsView"].ToString() != "")
				{
					if (row["IsView"].ToString() == "1" || row["IsView"].ToString().ToLower() == "true")
					{
						pkc_TestUserHistorys.IsView = true;
					}
					else
					{
						pkc_TestUserHistorys.IsView = false;
					}
				}
				if (row["IsViewDate"] != null && row["IsViewDate"].ToString() != "")
				{
					pkc_TestUserHistorys.IsViewDate = new DateTime?(DateTime.Parse(row["IsViewDate"].ToString()));
				}
				if (row["IsCheat"] != null && row["IsCheat"].ToString() != "")
				{
					if (row["IsCheat"].ToString() == "1" || row["IsCheat"].ToString().ToLower() == "true")
					{
						pkc_TestUserHistorys.IsCheat = true;
					}
					else
					{
						pkc_TestUserHistorys.IsCheat = false;
					}
				}
				if (row["SeatNumber"] != null && row["SeatNumber"].ToString() != "")
				{
					pkc_TestUserHistorys.SeatNumber = new int?(int.Parse(row["SeatNumber"].ToString()));
				}
				if (row["RoomId"] != null && row["RoomId"].ToString() != "")
				{
					pkc_TestUserHistorys.RoomId = new Guid(row["RoomId"].ToString());
				}
				if (row["BaoMingId"] != null && row["BaoMingId"].ToString() != "")
				{
					pkc_TestUserHistorys.BaoMingId = new Guid(row["BaoMingId"].ToString());
				}
				if (row["CreateTime"] != null && row["CreateTime"].ToString() != "")
				{
					pkc_TestUserHistorys.CreateTime = new DateTime?(DateTime.Parse(row["CreateTime"].ToString()));
				}
				if (row["TicketNumber"] != null)
				{
					pkc_TestUserHistorys.TicketNumber = row["TicketNumber"].ToString();
				}
				if (row["SchoolYear"] != null)
				{
					pkc_TestUserHistorys.SchoolYear = row["SchoolYear"].ToString();
				}
			}
			return pkc_TestUserHistorys;
		}

		// Token: 0x060004B6 RID: 1206 RVA: 0x00053A38 File Offset: 0x00051C38
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select TestUserId,TestId,UserId,IsEnabled,FromIp,AbilityValue,InformationValue,IsEnd,IsStart,StartTime,EndTime,LeftTimes,IsView,IsViewDate,IsCheat,SeatNumber,RoomId,BaoMingId,CreateTime,TicketNumber,SchoollYear ");
			stringBuilder.Append(" FROM PKC_TestUserHistorys ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060004B7 RID: 1207 RVA: 0x00053AA0 File Offset: 0x00051CA0
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" TestUserId,TestId,UserId,IsEnabled,FromIp,AbilityValue,InformationValue,IsEnd,IsStart,StartTime,EndTime,LeftTimes,IsView,IsViewDate,IsCheat,SeatNumber,RoomId,BaoMingId,CreateTime,TicketNumber,SchoolYear ");
			stringBuilder.Append(" FROM PKC_TestUserHistorys ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060004B8 RID: 1208 RVA: 0x00053B4C File Offset: 0x00051D4C
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM PKC_TestUserHistorys ");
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

		// Token: 0x060004B9 RID: 1209 RVA: 0x00053BC0 File Offset: 0x00051DC0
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
				stringBuilder.Append("order by T.TestUserId desc");
			}
			stringBuilder.Append(")AS Row, T.*  from PKC_TestUserHistorys T ");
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
