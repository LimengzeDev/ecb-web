using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YunEdu.DBUtility;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.SQLServerDAL
{
	// Token: 0x02000050 RID: 80
	public class PKC_Rooms : IPKC_Rooms
	{
		// Token: 0x0600046F RID: 1135 RVA: 0x0004D660 File Offset: 0x0004B860
		public bool Exists(Guid RoomId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from PKC_Rooms");
			stringBuilder.Append(" where RoomId=@RoomId ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@RoomId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = RoomId;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000470 RID: 1136 RVA: 0x0004D6C8 File Offset: 0x0004B8C8
		public bool Add(PKC_Rooms model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into PKC_Rooms(");
			stringBuilder.Append("RoomId,RoomTitle,RoomNum,SchoolId,SchoolPath,UserId,BaoMingId,PostDate,TestStartdate,TestNum,RoomLocation,TestEnddate,AreaId,RoomType,IsEnabled,IsFull,RoomLayout,TestId,CreateDate,RoomCapacity,RoomInstruction,IsUsing,SchoolYear,ClassId)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@RoomId,@RoomTitle,@RoomNum,@SchoolId,@SchoolPath,@UserId,@BaoMingId,@PostDate,@TestStartdate,@TestNum,@RoomLocation,@TestEnddate,@AreaId,@RoomType,@IsEnabled,@IsFull,@RoomLayout,@TestId,@CreateDate,@RoomCapacity,@RoomInstruction,@IsUsing,@SchoolYear,@ClassId)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@RoomId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@RoomTitle", SqlDbType.NVarChar, 50),
				new SqlParameter("@RoomNum", SqlDbType.Int, 4),
				new SqlParameter("@SchoolId", SqlDbType.Int, 4),
				new SqlParameter("@SchoolPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@BaoMingId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@PostDate", SqlDbType.DateTime),
				new SqlParameter("@TestStartdate", SqlDbType.DateTime),
				new SqlParameter("@TestNum", SqlDbType.NVarChar, 10),
				new SqlParameter("@RoomLocation", SqlDbType.NVarChar, 250),
				new SqlParameter("@TestEnddate", SqlDbType.DateTime),
				new SqlParameter("@AreaId", SqlDbType.Int, 4),
				new SqlParameter("@RoomType", SqlDbType.Int, 4),
				new SqlParameter("@IsEnabled", SqlDbType.Bit, 1),
				new SqlParameter("@IsFull", SqlDbType.Bit, 1),
				new SqlParameter("@RoomLayout", SqlDbType.VarChar, 50),
				new SqlParameter("@TestId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateDate", SqlDbType.DateTime),
				new SqlParameter("@RoomCapacity", SqlDbType.Int, 4),
				new SqlParameter("@RoomInstruction", SqlDbType.NChar, 10),
				new SqlParameter("@IsUsing", SqlDbType.Bit, 1),
				new SqlParameter("@SchoolYear", SqlDbType.NVarChar, 10),
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.RoomTitle;
			array[2].Value = model.RoomNum;
			array[3].Value = model.SchoolId;
			array[4].Value = model.SchoolPath;
			array[5].Value = model.UserId;
			array[6].Value = model.BaoMingId;
			array[7].Value = model.PostDate;
			array[8].Value = model.TestStartdate;
			array[9].Value = model.TestNum;
			array[10].Value = model.RoomLocation;
			array[11].Value = model.TestEnddate;
			array[12].Value = model.AreaId;
			array[13].Value = model.RoomType;
			array[14].Value = model.IsEnabled;
			array[15].Value = model.IsFull;
			array[16].Value = model.RoomLayout;
			array[17].Value = model.TestId;
			array[18].Value = model.CreateDate;
			array[19].Value = model.RoomCapacity;
			array[20].Value = model.RoomInstruction;
			array[21].Value = model.IsUsing;
			array[22].Value = model.SchoolYear;
			array[23].Value = model.ClassId;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000471 RID: 1137 RVA: 0x0004DAB0 File Offset: 0x0004BCB0
		public bool Update(PKC_Rooms model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update PKC_Rooms set ");
			stringBuilder.Append("RoomTitle=@RoomTitle,");
			stringBuilder.Append("RoomNum=@RoomNum,");
			stringBuilder.Append("SchoolId=@SchoolId,");
			stringBuilder.Append("SchoolPath=@SchoolPath,");
			stringBuilder.Append("UserId=@UserId,");
			stringBuilder.Append("BaoMingId=@BaoMingId,");
			stringBuilder.Append("PostDate=@PostDate,");
			stringBuilder.Append("TestStartdate=@TestStartdate,");
			stringBuilder.Append("TestNum=@TestNum,");
			stringBuilder.Append("RoomLocation=@RoomLocation,");
			stringBuilder.Append("TestEnddate=@TestEnddate,");
			stringBuilder.Append("AreaId=@AreaId,");
			stringBuilder.Append("RoomType=@RoomType,");
			stringBuilder.Append("IsEnabled=@IsEnabled,");
			stringBuilder.Append("IsFull=@IsFull,");
			stringBuilder.Append("RoomLayout=@RoomLayout,");
			stringBuilder.Append("TestId=@TestId,");
			stringBuilder.Append("CreateDate=@CreateDate,");
			stringBuilder.Append("RoomCapacity=@RoomCapacity,");
			stringBuilder.Append("RoomInstruction=@RoomInstruction,");
			stringBuilder.Append("IsUsing=@IsUsing,");
			stringBuilder.Append("SchoolYear=@SchoolYear,");
			stringBuilder.Append("ClassId=@ClassId");
			stringBuilder.Append(" where RoomId=@RoomId ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@RoomTitle", SqlDbType.NVarChar, 50),
				new SqlParameter("@RoomNum", SqlDbType.Int, 4),
				new SqlParameter("@SchoolId", SqlDbType.Int, 4),
				new SqlParameter("@SchoolPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@BaoMingId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@PostDate", SqlDbType.DateTime),
				new SqlParameter("@TestStartdate", SqlDbType.DateTime),
				new SqlParameter("@TestNum", SqlDbType.NVarChar, 10),
				new SqlParameter("@RoomLocation", SqlDbType.NVarChar, 250),
				new SqlParameter("@TestEnddate", SqlDbType.DateTime),
				new SqlParameter("@AreaId", SqlDbType.Int, 4),
				new SqlParameter("@RoomType", SqlDbType.Int, 4),
				new SqlParameter("@IsEnabled", SqlDbType.Bit, 1),
				new SqlParameter("@IsFull", SqlDbType.Bit, 1),
				new SqlParameter("@RoomLayout", SqlDbType.VarChar, 50),
				new SqlParameter("@TestId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateDate", SqlDbType.DateTime),
				new SqlParameter("@RoomCapacity", SqlDbType.Int, 4),
				new SqlParameter("@RoomInstruction", SqlDbType.NChar, 10),
				new SqlParameter("@IsUsing", SqlDbType.Bit, 1),
				new SqlParameter("@SchoolYear", SqlDbType.NVarChar, 10),
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@RoomId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.RoomTitle;
			array[1].Value = model.RoomNum;
			array[2].Value = model.SchoolId;
			array[3].Value = model.SchoolPath;
			array[4].Value = model.UserId;
			array[5].Value = model.BaoMingId;
			array[6].Value = model.PostDate;
			array[7].Value = model.TestStartdate;
			array[8].Value = model.TestNum;
			array[9].Value = model.RoomLocation;
			array[10].Value = model.TestEnddate;
			array[11].Value = model.AreaId;
			array[12].Value = model.RoomType;
			array[13].Value = model.IsEnabled;
			array[14].Value = model.IsFull;
			array[15].Value = model.RoomLayout;
			array[16].Value = model.TestId;
			array[17].Value = model.CreateDate;
			array[18].Value = model.RoomCapacity;
			array[19].Value = model.RoomInstruction;
			array[20].Value = model.IsUsing;
			array[21].Value = model.SchoolYear;
			array[22].Value = model.ClassId;
			array[23].Value = model.RoomId;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000472 RID: 1138 RVA: 0x0004DF94 File Offset: 0x0004C194
		public bool Delete(Guid RoomId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from PKC_Rooms ");
			stringBuilder.Append(" where RoomId=@RoomId ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@RoomId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = RoomId;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000473 RID: 1139 RVA: 0x0004E014 File Offset: 0x0004C214
		public bool DeleteList(string RoomIdlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from PKC_Rooms ");
			stringBuilder.Append(" where RoomId in (" + RoomIdlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000474 RID: 1140 RVA: 0x0004E070 File Offset: 0x0004C270
		public PKC_Rooms GetModel(Guid RoomId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 * from PKC_Rooms ");
			stringBuilder.Append(" where RoomId=@RoomId ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@RoomId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = RoomId;
			PKC_Rooms pkc_Rooms = new PKC_Rooms();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			PKC_Rooms result;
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

		// Token: 0x06000475 RID: 1141 RVA: 0x0004E128 File Offset: 0x0004C328
		public PKC_Rooms DataRowToModel(DataRow row)
		{
			PKC_Rooms pkc_Rooms = new PKC_Rooms();
			if (row != null)
			{
				if (row["RoomId"] != null && row["RoomId"].ToString() != "")
				{
					pkc_Rooms.RoomId = new Guid(row["RoomId"].ToString());
				}
				if (row["RoomTitle"] != null)
				{
					pkc_Rooms.RoomTitle = row["RoomTitle"].ToString();
				}
				if (row["RoomNum"] != null && row["RoomNum"].ToString() != "")
				{
					pkc_Rooms.RoomNum = new int?(int.Parse(row["RoomNum"].ToString()));
				}
				if (row["SchoolId"] != null && row["SchoolId"].ToString() != "")
				{
					pkc_Rooms.SchoolId = new int?(int.Parse(row["SchoolId"].ToString()));
				}
				if (row["SchoolPath"] != null)
				{
					pkc_Rooms.SchoolPath = row["SchoolPath"].ToString();
				}
				if (row["UserId"] != null && row["UserId"].ToString() != "")
				{
					pkc_Rooms.UserId = new Guid(row["UserId"].ToString());
				}
				if (row["BaoMingId"] != null && row["BaoMingId"].ToString() != "")
				{
					pkc_Rooms.BaoMingId = new Guid(row["BaoMingId"].ToString());
				}
				if (row["PostDate"] != null && row["PostDate"].ToString() != "")
				{
					pkc_Rooms.PostDate = new DateTime?(DateTime.Parse(row["PostDate"].ToString()));
				}
				if (row["TestStartdate"] != null && row["TestStartdate"].ToString() != "")
				{
					pkc_Rooms.TestStartdate = new DateTime?(DateTime.Parse(row["TestStartdate"].ToString()));
				}
				if (row["TestNum"] != null)
				{
					pkc_Rooms.TestNum = row["TestNum"].ToString();
				}
				if (row["RoomLocation"] != null)
				{
					pkc_Rooms.RoomLocation = row["RoomLocation"].ToString();
				}
				if (row["TestEnddate"] != null && row["TestEnddate"].ToString() != "")
				{
					pkc_Rooms.TestEnddate = new DateTime?(DateTime.Parse(row["TestEnddate"].ToString()));
				}
				if (row["AreaId"] != null && row["AreaId"].ToString() != "")
				{
					pkc_Rooms.AreaId = new int?(int.Parse(row["AreaId"].ToString()));
				}
				if (row["RoomType"] != null && row["RoomType"].ToString() != "")
				{
					pkc_Rooms.RoomType = new int?(int.Parse(row["RoomType"].ToString()));
				}
				if (row["IsEnabled"] != null && row["IsEnabled"].ToString() != "")
				{
					if (row["IsEnabled"].ToString() == "1" || row["IsEnabled"].ToString().ToLower() == "true")
					{
						pkc_Rooms.IsEnabled = true;
					}
					else
					{
						pkc_Rooms.IsEnabled = false;
					}
				}
				if (row["IsFull"] != null && row["IsFull"].ToString() != "")
				{
					if (row["IsFull"].ToString() == "1" || row["IsFull"].ToString().ToLower() == "true")
					{
						pkc_Rooms.IsFull = true;
					}
					else
					{
						pkc_Rooms.IsFull = false;
					}
				}
				if (row["RoomLayout"] != null)
				{
					pkc_Rooms.RoomLayout = row["RoomLayout"].ToString();
				}
				if (row["TestId"] != null && row["TestId"].ToString() != "")
				{
					pkc_Rooms.TestId = new Guid(row["TestId"].ToString());
				}
				if (row["CreateDate"] != null && row["CreateDate"].ToString() != "")
				{
					pkc_Rooms.CreateDate = new DateTime?(DateTime.Parse(row["CreateDate"].ToString()));
				}
				if (row["RoomCapacity"] != null && row["RoomCapacity"].ToString() != "")
				{
					pkc_Rooms.RoomCapacity = new int?(int.Parse(row["RoomCapacity"].ToString()));
				}
				if (row["RoomInstruction"] != null)
				{
					pkc_Rooms.RoomInstruction = row["RoomInstruction"].ToString();
				}
				if (row["IsUsing"] != null && row["IsUsing"].ToString() != "")
				{
					if (row["IsUsing"].ToString() == "1" || row["IsUsing"].ToString().ToLower() == "true")
					{
						pkc_Rooms.IsUsing = true;
					}
					else
					{
						pkc_Rooms.IsUsing = false;
					}
				}
				if (row["SchoolYear"] != null)
				{
					pkc_Rooms.SchoolYear = row["SchoolYear"].ToString();
				}
				if (row["ClassId"] != null && row["ClassId"].ToString() != "")
				{
					pkc_Rooms.ClassId = new Guid(row["ClassId"].ToString());
				}
			}
			return pkc_Rooms;
		}

		// Token: 0x06000476 RID: 1142 RVA: 0x0004E8B8 File Offset: 0x0004CAB8
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select * ");
			stringBuilder.Append(" FROM PKC_Rooms ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000477 RID: 1143 RVA: 0x0004E920 File Offset: 0x0004CB20
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" * ");
			stringBuilder.Append(" FROM PKC_Rooms ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000478 RID: 1144 RVA: 0x0004E9CC File Offset: 0x0004CBCC
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM PKC_Rooms ");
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

		// Token: 0x06000479 RID: 1145 RVA: 0x0004EA40 File Offset: 0x0004CC40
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
				stringBuilder.Append("order by T.RoomId desc");
			}
			stringBuilder.Append(")AS Row, T.*  from PKC_Rooms T ");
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
