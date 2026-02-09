using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YunEdu.DBUtility;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.SQLServerDAL
{
	// Token: 0x02000056 RID: 86
	public class PKC_TestUsers : IPKC_TestUsers
	{
		// Token: 0x060004BB RID: 1211 RVA: 0x00053C90 File Offset: 0x00051E90
		public bool Exists(Guid TestUserId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from PKC_TestUsers");
			stringBuilder.Append(" where TestUserId=@TestUserId ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@TestUserId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = TestUserId;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x060004BC RID: 1212 RVA: 0x00053CF8 File Offset: 0x00051EF8
		public bool Add(PKC_TestUsers model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into PKC_TestUsers(");
			stringBuilder.Append("TestUserId,TestId,UserId,IsEnabled,FromIp,AbilityValue,InformationValue,IsEnd,IsStart,StartTime,EndTime,LeftTimes,IsView,IsViewDate,IsCheat,SeatNumber,RoomId,BaoMingId,CreateTime,TicketNumber,MyClassId,PropertyCode,SchoolYear)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@TestUserId,@TestId,@UserId,@IsEnabled,@FromIp,@AbilityValue,@InformationValue,@IsEnd,@IsStart,@StartTime,@EndTime,@LeftTimes,@IsView,@IsViewDate,@IsCheat,@SeatNumber,@RoomId,@BaoMingId,@CreateTime,@TicketNumber,@MyClassId,@PropertyCode,@SchoolYear)");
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
				new SqlParameter("@MyClassId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@PropertyCode", SqlDbType.NVarChar, 10),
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
			array[20].Value = model.MyClassId;
			array[21].Value = model.PropertyCode;
			array[22].Value = model.SchoolYear;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060004BD RID: 1213 RVA: 0x000540C0 File Offset: 0x000522C0
		public bool Update(PKC_TestUsers model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update PKC_TestUsers set ");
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
			stringBuilder.Append("BaoMingId=@BaoMingId,");
			stringBuilder.Append("CreateTime=@CreateTime,");
			stringBuilder.Append("TicketNumber=@TicketNumber,");
			stringBuilder.Append("MyClassId=@MyClassId,");
			stringBuilder.Append("PropertyCode=@PropertyCode,");
			stringBuilder.Append("SchoolYear=@SchoolYear,");
			stringBuilder.Append("TestUserId=@TestUserId,");
			stringBuilder.Append("TestId=@TestId,");
			stringBuilder.Append("UserId=@UserId,");
			stringBuilder.Append("RoomId=@RoomId");
			stringBuilder.Append(" where TestUserId=@TestUserId ");
			SqlParameter[] array = new SqlParameter[]
			{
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
				new SqlParameter("@BaoMingId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@TicketNumber", SqlDbType.VarChar, 20),
				new SqlParameter("@MyClassId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@PropertyCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@SchoolYear", SqlDbType.NVarChar, 10),
				new SqlParameter("@TestUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@TestId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@RoomId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.IsEnabled;
			array[1].Value = model.FromIp;
			array[2].Value = model.AbilityValue;
			array[3].Value = model.InformationValue;
			array[4].Value = model.IsEnd;
			array[5].Value = model.IsStart;
			array[6].Value = model.StartTime;
			array[7].Value = model.EndTime;
			array[8].Value = model.LeftTimes;
			array[9].Value = model.IsView;
			array[10].Value = model.IsViewDate;
			array[11].Value = model.IsCheat;
			array[12].Value = model.SeatNumber;
			array[13].Value = model.BaoMingId;
			array[14].Value = model.CreateTime;
			array[15].Value = model.TicketNumber;
			array[16].Value = model.MyClassId;
			array[17].Value = model.PropertyCode;
			array[18].Value = model.SchoolYear;
			array[19].Value = model.TestUserId;
			array[20].Value = model.TestId;
			array[21].Value = model.UserId;
			array[22].Value = model.RoomId;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060004BE RID: 1214 RVA: 0x00054588 File Offset: 0x00052788
		public bool Delete(Guid TestUserId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from PKC_TestUsers ");
			stringBuilder.Append(" where TestUserId=@TestUserId ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@TestUserId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = TestUserId;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060004BF RID: 1215 RVA: 0x00054608 File Offset: 0x00052808
		public bool DeleteList(string TestUserIdlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from PKC_TestUsers ");
			stringBuilder.Append(" where TestUserId in (" + TestUserIdlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x060004C0 RID: 1216 RVA: 0x00054664 File Offset: 0x00052864
		public PKC_TestUsers GetModel(Guid TestUserId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 TestUserId,TestId,UserId,IsEnabled,FromIp,AbilityValue,InformationValue,IsEnd,IsStart,StartTime,EndTime,LeftTimes,IsView,IsViewDate,IsCheat,SeatNumber,RoomId,BaoMingId,CreateTime,TicketNumber,MyClassId,PropertyCode,SchoolYear from PKC_TestUsers ");
			stringBuilder.Append(" where TestUserId=@TestUserId ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@TestUserId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = TestUserId;
			PKC_TestUsers pkc_TestUsers = new PKC_TestUsers();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			PKC_TestUsers result;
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

		// Token: 0x060004C1 RID: 1217 RVA: 0x0005471C File Offset: 0x0005291C
		public PKC_TestUsers DataRowToModel(DataRow row)
		{
			PKC_TestUsers pkc_TestUsers = new PKC_TestUsers();
			if (row != null)
			{
				if (row["TestUserId"] != null && row["TestUserId"].ToString() != "")
				{
					pkc_TestUsers.TestUserId = new Guid(row["TestUserId"].ToString());
				}
				if (row["TestId"] != null && row["TestId"].ToString() != "")
				{
					pkc_TestUsers.TestId = new Guid(row["TestId"].ToString());
				}
				if (row["UserId"] != null && row["UserId"].ToString() != "")
				{
					pkc_TestUsers.UserId = new Guid(row["UserId"].ToString());
				}
				if (row["IsEnabled"] != null && row["IsEnabled"].ToString() != "")
				{
					if (row["IsEnabled"].ToString() == "1" || row["IsEnabled"].ToString().ToLower() == "true")
					{
						pkc_TestUsers.IsEnabled = true;
					}
					else
					{
						pkc_TestUsers.IsEnabled = false;
					}
				}
				if (row["FromIp"] != null)
				{
					pkc_TestUsers.FromIp = row["FromIp"].ToString();
				}
				if (row["AbilityValue"] != null && row["AbilityValue"].ToString() != "")
				{
					pkc_TestUsers.AbilityValue = new decimal?(decimal.Parse(row["AbilityValue"].ToString()));
				}
				if (row["InformationValue"] != null && row["InformationValue"].ToString() != "")
				{
					pkc_TestUsers.InformationValue = new decimal?(decimal.Parse(row["InformationValue"].ToString()));
				}
				if (row["IsEnd"] != null && row["IsEnd"].ToString() != "")
				{
					if (row["IsEnd"].ToString() == "1" || row["IsEnd"].ToString().ToLower() == "true")
					{
						pkc_TestUsers.IsEnd = true;
					}
					else
					{
						pkc_TestUsers.IsEnd = false;
					}
				}
				if (row["IsStart"] != null && row["IsStart"].ToString() != "")
				{
					if (row["IsStart"].ToString() == "1" || row["IsStart"].ToString().ToLower() == "true")
					{
						pkc_TestUsers.IsStart = true;
					}
					else
					{
						pkc_TestUsers.IsStart = false;
					}
				}
				if (row["StartTime"] != null && row["StartTime"].ToString() != "")
				{
					pkc_TestUsers.StartTime = new DateTime?(DateTime.Parse(row["StartTime"].ToString()));
				}
				if (row["EndTime"] != null && row["EndTime"].ToString() != "")
				{
					pkc_TestUsers.EndTime = new DateTime?(DateTime.Parse(row["EndTime"].ToString()));
				}
				if (row["LeftTimes"] != null && row["LeftTimes"].ToString() != "")
				{
					pkc_TestUsers.LeftTimes = new DateTime?(DateTime.Parse(row["LeftTimes"].ToString()));
				}
				if (row["IsView"] != null && row["IsView"].ToString() != "")
				{
					if (row["IsView"].ToString() == "1" || row["IsView"].ToString().ToLower() == "true")
					{
						pkc_TestUsers.IsView = true;
					}
					else
					{
						pkc_TestUsers.IsView = false;
					}
				}
				if (row["IsViewDate"] != null && row["IsViewDate"].ToString() != "")
				{
					pkc_TestUsers.IsViewDate = new DateTime?(DateTime.Parse(row["IsViewDate"].ToString()));
				}
				if (row["IsCheat"] != null && row["IsCheat"].ToString() != "")
				{
					if (row["IsCheat"].ToString() == "1" || row["IsCheat"].ToString().ToLower() == "true")
					{
						pkc_TestUsers.IsCheat = true;
					}
					else
					{
						pkc_TestUsers.IsCheat = false;
					}
				}
				if (row["SeatNumber"] != null && row["SeatNumber"].ToString() != "")
				{
					pkc_TestUsers.SeatNumber = new int?(int.Parse(row["SeatNumber"].ToString()));
				}
				if (row["RoomId"] != null && row["RoomId"].ToString() != "")
				{
					pkc_TestUsers.RoomId = new Guid(row["RoomId"].ToString());
				}
				if (row["BaoMingId"] != null && row["BaoMingId"].ToString() != "")
				{
					pkc_TestUsers.BaoMingId = new Guid(row["BaoMingId"].ToString());
				}
				if (row["CreateTime"] != null && row["CreateTime"].ToString() != "")
				{
					pkc_TestUsers.CreateTime = new DateTime?(DateTime.Parse(row["CreateTime"].ToString()));
				}
				if (row["TicketNumber"] != null)
				{
					pkc_TestUsers.TicketNumber = row["TicketNumber"].ToString();
				}
				if (row["MyClassId"] != null && row["MyClassId"].ToString() != "")
				{
					pkc_TestUsers.MyClassId = new Guid(row["MyClassId"].ToString());
				}
				if (row["PropertyCode"] != null)
				{
					pkc_TestUsers.PropertyCode = row["PropertyCode"].ToString();
				}
				if (row["SchoolYear"] != null)
				{
					pkc_TestUsers.SchoolYear = row["SchoolYear"].ToString();
				}
			}
			return pkc_TestUsers;
		}

		// Token: 0x060004C2 RID: 1218 RVA: 0x00054F48 File Offset: 0x00053148
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select TestUserId,TestId,UserId,IsEnabled,FromIp,AbilityValue,InformationValue,IsEnd,IsStart,StartTime,EndTime,LeftTimes,IsView,IsViewDate,IsCheat,SeatNumber,RoomId,BaoMingId,CreateTime,TicketNumber,MyClassId,PropertyCode,SchoolYear ");
			stringBuilder.Append(" FROM PKC_TestUsers ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060004C3 RID: 1219 RVA: 0x00054FB0 File Offset: 0x000531B0
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" TestUserId,TestId,UserId,IsEnabled,FromIp,AbilityValue,InformationValue,IsEnd,IsStart,StartTime,EndTime,LeftTimes,IsView,IsViewDate,IsCheat,SeatNumber,RoomId,BaoMingId,CreateTime,TicketNumber,MyClassId,PropertyCode,SchoolYear ");
			stringBuilder.Append(" FROM PKC_TestUsers ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060004C4 RID: 1220 RVA: 0x0005505C File Offset: 0x0005325C
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM PKC_TestUsers ");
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

		// Token: 0x060004C5 RID: 1221 RVA: 0x000550D0 File Offset: 0x000532D0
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
			stringBuilder.Append(")AS Row, T.*  from PKC_TestUsers T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060004C6 RID: 1222 RVA: 0x00055194 File Offset: 0x00053394
		public bool DeleteByTestId(Guid TestId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from PKC_TestUsers ");
			stringBuilder.Append(" where TestId=@TestId ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@TestId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = TestId;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060004C7 RID: 1223 RVA: 0x00055214 File Offset: 0x00053414
		public DataTable getAllStudent(Guid TestId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(string.Format("SELECT StuInClassNo 学号,\r\n                   StudentName 姓名,c.RoomTitle 考场号,b.SeatNumber 座位号\r\n            FROM   [JC_StudentInfos] a\r\n                   JOIN (\r\n                            SELECT *\r\n                            FROM   PKC_TestUsers\r\n                            WHERE  TestId = '{0}'\r\n                        )b\r\n                        ON  b.UserId = a.ID left JOIN  PKC_Rooms c ON b.RoomId=c.RoomId ORDER BY c.RoomNum,b.SeatNumber", TestId));
			return DbHelperSQL.Query(stringBuilder.ToString(), null).Tables[0];
		}
	}
}
