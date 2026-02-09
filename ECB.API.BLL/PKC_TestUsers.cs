using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ECB.API.Common;
using ECB.API.Model;

namespace ECB.API.BLL
{
	// Token: 0x02000071 RID: 113
	public class PKC_TestUsers
	{
		// Token: 0x06000781 RID: 1921 RVA: 0x00073C84 File Offset: 0x00071E84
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

		// Token: 0x06000782 RID: 1922 RVA: 0x00073CEC File Offset: 0x00071EEC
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

		// Token: 0x06000783 RID: 1923 RVA: 0x000740B4 File Offset: 0x000722B4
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

		// Token: 0x06000784 RID: 1924 RVA: 0x0007457C File Offset: 0x0007277C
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

		// Token: 0x06000785 RID: 1925 RVA: 0x000745FC File Offset: 0x000727FC
		public bool DeleteList(string TestUserIdlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from PKC_TestUsers ");
			stringBuilder.Append(" where TestUserId in (" + TestUserIdlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000786 RID: 1926 RVA: 0x00074658 File Offset: 0x00072858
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

		// Token: 0x06000787 RID: 1927 RVA: 0x00074710 File Offset: 0x00072910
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

		// Token: 0x06000788 RID: 1928 RVA: 0x00074F3C File Offset: 0x0007313C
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

		// Token: 0x06000789 RID: 1929 RVA: 0x00074FA4 File Offset: 0x000731A4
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

		// Token: 0x0600078A RID: 1930 RVA: 0x00075050 File Offset: 0x00073250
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

		// Token: 0x0600078B RID: 1931 RVA: 0x000750C4 File Offset: 0x000732C4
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

		// Token: 0x0600078C RID: 1932 RVA: 0x00075188 File Offset: 0x00073388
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

		// Token: 0x0600078D RID: 1933 RVA: 0x00075208 File Offset: 0x00073408
		public DataTable getAllStudent(Guid TestId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(string.Format("SELECT StuInClassNo 学号,\r\n                   StudentName 姓名,c.RoomTitle 考场号,b.SeatNumber 座位号\r\n            FROM   [JC_StudentInfos] a\r\n                   JOIN (\r\n                            SELECT *\r\n                            FROM   PKC_TestUsers\r\n                            WHERE  TestId = '{0}'\r\n                        )b\r\n                        ON  b.UserId = a.ID left JOIN  PKC_Rooms c ON b.RoomId=c.RoomId ORDER BY c.RoomNum,b.SeatNumber", TestId));
			return DbHelperSQL.Query(stringBuilder.ToString(), null).Tables[0];
		}

		// Token: 0x0600078E RID: 1934 RVA: 0x00075250 File Offset: 0x00073450
		public DataTable getTestStudent(string strwhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(string.Format("SELECT a.UserId,a.SeatNumber,b.StudentName FROM (SELECT UserId,SeatNumber\r\n                 from PKC_TestUsers WHERE {0} ) a LEFT JOIN JC_StudentInfos b ON a.UserId=b.ID ORDER BY SeatNumber", strwhere));
			return DbHelperSQL.Query(stringBuilder.ToString(), null).Tables[0];
		}
	}
}
