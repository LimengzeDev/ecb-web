using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using SH.Model;
using YunEdu.DBUtility;

namespace SH.BLL
{
	// Token: 0x02000004 RID: 4
	public class shrz_records
	{
		// Token: 0x06000010 RID: 16 RVA: 0x00002AA0 File Offset: 0x00000CA0
		public bool Exists(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from shrz_records");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000011 RID: 17 RVA: 0x00002B08 File Offset: 0x00000D08
		public bool Add(shrz_records model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into shrz_records(");
			stringBuilder.Append("Id,ColumnId,ColumnPath,GradeId,RoomId,ItemId,ItemValue,ItemScore,Week,DutyId,UserId,CreateTime,ClassId,StuNum)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@Id,@ColumnId,@ColumnPath,@GradeId,@RoomId,@ItemId,@ItemValue,@ItemScore,@Week,@DutyId,@UserId,@CreateTime,@ClassId,@StuNum)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 50),
				new SqlParameter("@GradeId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@RoomId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ItemId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ItemValue", SqlDbType.NVarChar, 20),
				new SqlParameter("@ItemScore", SqlDbType.Decimal, 16),
				new SqlParameter("@Week", SqlDbType.Int, 4),
				new SqlParameter("@DutyId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@StuNum", SqlDbType.Int, 4)
			};
			array[0].Value = model.Id;
			array[1].Value = model.ColumnId;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.GradeId;
			array[4].Value = model.RoomId;
			array[5].Value = model.ItemId;
			array[6].Value = model.ItemValue;
			array[7].Value = model.ItemScore;
			array[8].Value = model.Week;
			array[9].Value = model.DutyId;
			array[10].Value = model.UserId;
			array[11].Value = model.CreateTime;
			array[12].Value = model.ClassId;
			array[13].Value = model.StuNum;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000012 RID: 18 RVA: 0x00002D88 File Offset: 0x00000F88
		public bool Update(shrz_records model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update shrz_records set ");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("GradeId=@GradeId,");
			stringBuilder.Append("RoomId=@RoomId,");
			stringBuilder.Append("ItemId=@ItemId,");
			stringBuilder.Append("ItemValue=@ItemValue,");
			stringBuilder.Append("ItemScore=@ItemScore,");
			stringBuilder.Append("Week=@Week,");
			stringBuilder.Append("DutyId=@DutyId,");
			stringBuilder.Append("UserId=@UserId,");
			stringBuilder.Append("CreateTime=@CreateTime,");
			stringBuilder.Append("ClassId=@ClassId,");
			stringBuilder.Append("StuNum=@StuNum,");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 50),
				new SqlParameter("@GradeId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@RoomId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ItemId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ItemValue", SqlDbType.NVarChar, 20),
				new SqlParameter("@ItemScore", SqlDbType.Decimal, 16),
				new SqlParameter("@Week", SqlDbType.Int, 4),
				new SqlParameter("@DutyId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@StuNum", SqlDbType.Int, 4),
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.ColumnId;
			array[1].Value = model.ColumnPath;
			array[2].Value = model.GradeId;
			array[3].Value = model.RoomId;
			array[4].Value = model.ItemId;
			array[5].Value = model.ItemValue;
			array[6].Value = model.ItemScore;
			array[7].Value = model.Week;
			array[8].Value = model.DutyId;
			array[9].Value = model.UserId;
			array[10].Value = model.CreateTime;
			array[11].Value = model.ClassId;
			array[12].Value = model.StuNum;
			array[13].Value = model.Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000013 RID: 19 RVA: 0x0000308C File Offset: 0x0000128C
		public bool Delete(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from shrz_records ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000014 RID: 20 RVA: 0x0000310C File Offset: 0x0000130C
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from shrz_records ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000015 RID: 21 RVA: 0x00003168 File Offset: 0x00001368
		public shrz_records GetModel(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 * from shrz_records ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			shrz_records shrz_records = new shrz_records();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			shrz_records result;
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

		// Token: 0x06000016 RID: 22 RVA: 0x00003220 File Offset: 0x00001420
		public shrz_records DataRowToModel(DataRow row)
		{
			shrz_records shrz_records = new shrz_records();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					shrz_records.Id = new Guid(row["Id"].ToString());
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					shrz_records.ColumnId = new int?(int.Parse(row["ColumnId"].ToString()));
				}
				if (row["ColumnPath"] != null)
				{
					shrz_records.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["GradeId"] != null && row["GradeId"].ToString() != "")
				{
					shrz_records.GradeId = new Guid(row["GradeId"].ToString());
				}
				if (row["RoomId"] != null && row["RoomId"].ToString() != "")
				{
					shrz_records.RoomId = new Guid(row["RoomId"].ToString());
				}
				if (row["ItemId"] != null && row["ItemId"].ToString() != "")
				{
					shrz_records.ItemId = new Guid(row["ItemId"].ToString());
				}
				if (row["ItemValue"] != null)
				{
					shrz_records.ItemValue = row["ItemValue"].ToString();
				}
				if (row["ItemScore"] != null && row["ItemScore"].ToString() != "")
				{
					shrz_records.ItemScore = decimal.Parse(row["ItemScore"].ToString());
				}
				if (row["Week"] != null && row["Week"].ToString() != "")
				{
					shrz_records.Week = new int?(int.Parse(row["Week"].ToString()));
				}
				if (row["DutyId"] != null && row["DutyId"].ToString() != "")
				{
					shrz_records.DutyId = new Guid(row["DutyId"].ToString());
				}
				if (row["UserId"] != null && row["UserId"].ToString() != "")
				{
					shrz_records.UserId = new Guid(row["UserId"].ToString());
				}
				if (row["CreateTime"] != null && row["CreateTime"].ToString() != "")
				{
					shrz_records.CreateTime = new DateTime?(DateTime.Parse(row["CreateTime"].ToString()));
				}
				if (row["ClassId"] != null && row["ClassId"].ToString() != "")
				{
					shrz_records.ClassId = new Guid(row["ClassId"].ToString());
				}
				if (row["StuNum"] != null && row["StuNum"].ToString() != "")
				{
					shrz_records.StuNum = int.Parse(row["StuNum"].ToString());
				}
			}
			return shrz_records;
		}

		// Token: 0x06000017 RID: 23 RVA: 0x0000366C File Offset: 0x0000186C
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select * ");
			stringBuilder.Append(" FROM shrz_records ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000018 RID: 24 RVA: 0x000036D4 File Offset: 0x000018D4
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" * ");
			stringBuilder.Append(" FROM shrz_records ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000019 RID: 25 RVA: 0x00003780 File Offset: 0x00001980
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM shrz_records ");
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

		// Token: 0x0600001A RID: 26 RVA: 0x000037F4 File Offset: 0x000019F4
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
			stringBuilder.Append(")AS Row, T.*  from shrz_records T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600001B RID: 27 RVA: 0x000038B8 File Offset: 0x00001AB8
		public shrz_records GetModel(Guid roomId, Guid itemId, DateTime createDate, Guid classId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select * from shrz_records ");
			stringBuilder.AppendFormat("where RoomId='{0}'AND ItemId='{1}'AND CONVERT(DATE,CreateTime)='{2}' AND ClassId='{3}'", new object[]
			{
				roomId,
				itemId,
				createDate.ToString("yyyy-MM-dd"),
				classId
			});
			shrz_records shrz_records = new shrz_records();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), null);
			shrz_records result;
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

		// Token: 0x0600001C RID: 28 RVA: 0x0000397C File Offset: 0x00001B7C
		public bool Delete(Guid RoomId, Guid ItemId, DateTime CreateDate)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from shrz_records ");
			stringBuilder.Append(" where RoomId=@RoomId AND ItemId=@ItemId AND CONVERT(DATE,CreateTime)=@CreateDate ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@RoomId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ItemId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateDate", SqlDbType.Date)
			};
			array[0].Value = RoomId;
			array[1].Value = ItemId;
			array[2].Value = CreateDate;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600001D RID: 29 RVA: 0x00003A3C File Offset: 0x00001C3C
		public DataTable CountRoomscoreByClassid(Guid ClassId, Guid RoomId, DateTime StartTime, DateTime EndTime, string ItemCategory, string ItemType)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SELECT SUM(ItemScore)score,MAX(StuNum)stuNum FROM shrz_records ");
			stringBuilder.Append("INNER JOIN nxwrz_items ON nxwrz_items.Id = shrz_records.ItemId AND IsSta=1 AND nxwrz_items.GradeCode=''");
			stringBuilder.AppendFormat("WHERE shrz_records.ClassId='{0}'AND shrz_records.RoomId='{1}'", ClassId, RoomId);
			stringBuilder.AppendFormat("AND nxwrz_items.Category='{0}'AND nxwrz_items.ItemType='{1}'", ItemCategory, ItemType);
			stringBuilder.AppendFormat("AND shrz_records.CreateTime>='{0}'AND shrz_records.CreateTime<='{1}'", StartTime, EndTime);
			return DbHelperSQL.Query(stringBuilder.ToString(), null).Tables[0];
		}
	}
}
