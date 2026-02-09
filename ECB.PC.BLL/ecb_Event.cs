using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ECB.PC.Model;
using YunEdu.DBUtility;

namespace ECB.PC.BLL
{
	// Token: 0x02000017 RID: 23
	public class ecb_Event
	{
		// Token: 0x06000121 RID: 289 RVA: 0x000126E4 File Offset: 0x000108E4
		public bool Exists(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from ecb_Event");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000122 RID: 290 RVA: 0x00012748 File Offset: 0x00010948
		public bool Add(ecb_Event model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into ecb_Event(");
			stringBuilder.Append("Id,ColumnID,ColumnPath,RecordId,StaDate,EndDate,Remark,Type,Creator,CreateTime)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@Id,@ColumnID,@ColumnPath,@RecordId,@StaDate,@EndDate,@Remark,@Type,@Creator,@CreateTime)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnID", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 255),
				new SqlParameter("@RecordId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@StaDate", SqlDbType.Date, 3),
				new SqlParameter("@EndDate", SqlDbType.Date, 3),
				new SqlParameter("@Remark", SqlDbType.NVarChar, 255),
				new SqlParameter("@Type", SqlDbType.Int, 4),
				new SqlParameter("@Creator", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateTime", SqlDbType.DateTime)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.ColumnID;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.RecordId;
			array[4].Value = model.StaDate;
			array[5].Value = model.EndDate;
			array[6].Value = model.Remark;
			array[7].Value = model.Type;
			array[8].Value = model.Creator;
			array[9].Value = model.CreateTime;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000123 RID: 291 RVA: 0x00012920 File Offset: 0x00010B20
		public bool Update(ecb_Event model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update ecb_Event set ");
			stringBuilder.Append("ColumnID=@ColumnID,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("RecordId=@RecordId,");
			stringBuilder.Append("StaDate=@StaDate,");
			stringBuilder.Append("EndDate=@EndDate,");
			stringBuilder.Append("Remark=@Remark,");
			stringBuilder.Append("Type=@Type,");
			stringBuilder.Append("Creator=@Creator,");
			stringBuilder.Append("CreateTime=@CreateTime");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnID", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 255),
				new SqlParameter("@RecordId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@StaDate", SqlDbType.Date, 3),
				new SqlParameter("@EndDate", SqlDbType.Date, 3),
				new SqlParameter("@Remark", SqlDbType.NVarChar, 255),
				new SqlParameter("@Type", SqlDbType.Int, 4),
				new SqlParameter("@Creator", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.ColumnID;
			array[1].Value = model.ColumnPath;
			array[2].Value = model.RecordId;
			array[3].Value = model.StaDate;
			array[4].Value = model.EndDate;
			array[5].Value = model.Remark;
			array[6].Value = model.Type;
			array[7].Value = model.Creator;
			array[8].Value = model.CreateTime;
			array[9].Value = model.Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000124 RID: 292 RVA: 0x00012B4C File Offset: 0x00010D4C
		public bool Delete(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_Event ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000125 RID: 293 RVA: 0x00012BC4 File Offset: 0x00010DC4
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_Event ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000126 RID: 294 RVA: 0x00012C1C File Offset: 0x00010E1C
		public ecb_Event GetModel(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,ColumnID,ColumnPath,RecordId,StaDate,EndDate,Remark,Type,Creator,CreateTime from ecb_Event ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			ecb_Event ecb_Event = new ecb_Event();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			bool flag = dataSet.Tables[0].Rows.Count > 0;
			ecb_Event result;
			if (flag)
			{
				result = this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06000127 RID: 295 RVA: 0x00012CCC File Offset: 0x00010ECC
		public ecb_Event DataRowToModel(DataRow row)
		{
			ecb_Event ecb_Event = new ecb_Event();
			bool flag = row != null;
			if (flag)
			{
				bool flag2 = row["Id"] != null && row["Id"].ToString() != "";
				if (flag2)
				{
					ecb_Event.Id = new Guid(row["Id"].ToString());
				}
				bool flag3 = row["ColumnID"] != null && row["ColumnID"].ToString() != "";
				if (flag3)
				{
					ecb_Event.ColumnID = int.Parse(row["ColumnID"].ToString());
				}
				bool flag4 = row["ColumnPath"] != null;
				if (flag4)
				{
					ecb_Event.ColumnPath = row["ColumnPath"].ToString();
				}
				bool flag5 = row["RecordId"] != null && row["RecordId"].ToString() != "";
				if (flag5)
				{
					ecb_Event.RecordId = new Guid(row["RecordId"].ToString());
				}
				bool flag6 = row["StaDate"] != null && row["StaDate"].ToString() != "";
				if (flag6)
				{
					ecb_Event.StaDate = DateTime.Parse(row["StaDate"].ToString());
				}
				bool flag7 = row["EndDate"] != null && row["EndDate"].ToString() != "";
				if (flag7)
				{
					ecb_Event.EndDate = new DateTime?(DateTime.Parse(row["EndDate"].ToString()));
				}
				bool flag8 = row["Remark"] != null;
				if (flag8)
				{
					ecb_Event.Remark = row["Remark"].ToString();
				}
				bool flag9 = row["Type"] != null && row["Type"].ToString() != "";
				if (flag9)
				{
					ecb_Event.Type = int.Parse(row["Type"].ToString());
				}
				bool flag10 = row["Creator"] != null && row["Creator"].ToString() != "";
				if (flag10)
				{
					ecb_Event.Creator = new Guid(row["Creator"].ToString());
				}
				bool flag11 = row["CreateTime"] != null && row["CreateTime"].ToString() != "";
				if (flag11)
				{
					ecb_Event.CreateTime = DateTime.Parse(row["CreateTime"].ToString());
				}
			}
			return ecb_Event;
		}

		// Token: 0x06000128 RID: 296 RVA: 0x00012FC0 File Offset: 0x000111C0
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,ColumnID,ColumnPath,RecordId,StaDate,EndDate,Remark,Type,Creator,CreateTime ");
			stringBuilder.Append(" FROM ecb_Event ");
			bool flag = strWhere.Trim() != "";
			if (flag)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000129 RID: 297 RVA: 0x00013024 File Offset: 0x00011224
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			bool flag = Top > 0;
			if (flag)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,ColumnID,ColumnPath,RecordId,StaDate,EndDate,Remark,Type,Creator,CreateTime ");
			stringBuilder.Append(" FROM ecb_Event ");
			bool flag2 = strWhere.Trim() != "";
			if (flag2)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600012A RID: 298 RVA: 0x000130C8 File Offset: 0x000112C8
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM ecb_Event ");
			bool flag = strWhere.Trim() != "";
			if (flag)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), null);
			bool flag2 = single == null;
			int result;
			if (flag2)
			{
				result = 0;
			}
			else
			{
				result = Convert.ToInt32(single);
			}
			return result;
		}

		// Token: 0x0600012B RID: 299 RVA: 0x00013138 File Offset: 0x00011338
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SELECT * FROM ( ");
			stringBuilder.Append(" SELECT ROW_NUMBER() OVER (");
			bool flag = !string.IsNullOrEmpty(orderby.Trim());
			if (flag)
			{
				stringBuilder.Append("order by T." + orderby);
			}
			else
			{
				stringBuilder.Append("order by T.Id desc");
			}
			stringBuilder.Append(")AS Row, T.*  from ecb_Event T ");
			bool flag2 = !string.IsNullOrEmpty(strWhere.Trim());
			if (flag2)
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600012C RID: 300 RVA: 0x00013204 File Offset: 0x00011404
		public ecb_Event GetModel(Guid RecordId, DateTime date)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,ColumnID,ColumnPath,RecordId,StaDate,EndDate,Remark,Type,Creator,CreateTime from ecb_Event ");
			stringBuilder.Append(" where RecordId=@RecordId AND ((StaDate<=@date AND EndDate>=@date AND Type!=2 ) OR (StaDate=@date AND Type=2) )  ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@RecordId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@date", SqlDbType.DateTime)
			};
			array[0].Value = RecordId;
			array[1].Value = date;
			ecb_Event ecb_Event = new ecb_Event();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			bool flag = dataSet.Tables[0].Rows.Count > 0;
			ecb_Event result;
			if (flag)
			{
				result = this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x0600012D RID: 301 RVA: 0x000132D4 File Offset: 0x000114D4
		public bool DeleteByRecord(Guid RecordId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_Event ");
			stringBuilder.Append(" where RecordId=@RecordId ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@RecordId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = RecordId;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600012E RID: 302 RVA: 0x0001334C File Offset: 0x0001154C
		public bool Delete(Guid RecordId, string where)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_Event ");
			StringBuilder stringBuilder2 = stringBuilder;
			string str = " where  RecordId='";
			Guid guid = RecordId;
			stringBuilder2.Append(str + guid.ToString() + "'" + where);
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x0600012F RID: 303 RVA: 0x000133B8 File Offset: 0x000115B8
		public ecb_Event GetReplaceSubject(int columnId, DateTime date)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,ColumnID,ColumnPath,RecordId,StaDate,EndDate,Remark,Type,Creator,CreateTime from ecb_Event ");
			stringBuilder.Append(" where ColumnID=@ColumnID AND DATEDIFF(day,StaDate,@date)=0 and Type=2");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnID", SqlDbType.Int, 4),
				new SqlParameter("@date", SqlDbType.DateTime)
			};
			array[0].Value = columnId;
			array[1].Value = date;
			ecb_Event ecb_Event = new ecb_Event();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			bool flag = dataSet.Tables[0].Rows.Count > 0;
			ecb_Event result;
			if (flag)
			{
				result = this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06000130 RID: 304 RVA: 0x00013484 File Offset: 0x00011684
		public int GetHolidayCount(int columnId, DateTime dteDay)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(string.Concat(new string[]
			{
				"select count(1) FROM ecb_Event where RecordId =(select TOP 1 ID from ecb_Record where TermId=(select TOP 1 ID from JC_TermInfos where IsCurrentTerm=1 and SchoolColumnId=",
				columnId.ToString(),
				")) AND StaDate<='",
				dteDay.ToString(),
				"' and EndDate>='",
				dteDay.ToString(),
				"' and Type!=2"
			}));
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), null);
			bool flag = single == null;
			int result;
			if (flag)
			{
				result = 0;
			}
			else
			{
				result = Convert.ToInt32(single);
			}
			return result;
		}
	}
}
