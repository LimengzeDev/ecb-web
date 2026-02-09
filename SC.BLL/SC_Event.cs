using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using SC.Model;
using YunEdu.DBUtility;

namespace SC.BLL
{
	// Token: 0x02000002 RID: 2
	public class SC_Event
	{
		// Token: 0x06000002 RID: 2 RVA: 0x0000205C File Offset: 0x0000025C
		public bool Exists(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from SC_Event");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000003 RID: 3 RVA: 0x000020C4 File Offset: 0x000002C4
		public bool Add(SC_Event model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into SC_Event(");
			stringBuilder.Append("Id,ColumnID,ColumnPath,RecordId,BeginDate,EndDate,Remark,IsHoliday,IsNeedRemind,RemindTitle,AdvanceTimeSpan,CustomAdvanceTimeSpan,SendContents,IsPush)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@Id,@ColumnID,@ColumnPath,@RecordId,@BeginDate,@EndDate,@Remark,@IsHoliday,@IsNeedRemind,@RemindTitle,@AdvanceTimeSpan,@CustomAdvanceTimeSpan,@SendContents,@IsPush)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnID", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
				new SqlParameter("@RecordId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@BeginDate", SqlDbType.Date, 3),
				new SqlParameter("@EndDate", SqlDbType.Date, 3),
				new SqlParameter("@Remark", SqlDbType.NVarChar, 250),
				new SqlParameter("@IsHoliday", SqlDbType.Int, 4),
				new SqlParameter("@IsNeedRemind", SqlDbType.Int, 4),
				new SqlParameter("@RemindTitle", SqlDbType.NVarChar, 150),
				new SqlParameter("@AdvanceTimeSpan", SqlDbType.Int, 4),
				new SqlParameter("@CustomAdvanceTimeSpan", SqlDbType.Int, 4),
				new SqlParameter("@SendContents", SqlDbType.NVarChar, -1),
				new SqlParameter("@IsPush", SqlDbType.Int, 4)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.ColumnID;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.RecordId;
			array[4].Value = model.BeginDate;
			array[5].Value = model.EndDate;
			array[6].Value = model.Remark;
			array[7].Value = model.IsHoliday;
			array[8].Value = model.IsNeedRemind;
			array[9].Value = model.RemindTitle;
			array[10].Value = model.AdvanceTimeSpan;
			array[11].Value = model.CustomAdvanceTimeSpan;
			array[12].Value = model.SendContents;
			array[13].Value = model.IsPush;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000004 RID: 4 RVA: 0x00002340 File Offset: 0x00000540
		public bool Update(SC_Event model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update SC_Event set ");
			stringBuilder.Append("ColumnID=@ColumnID,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("RecordId=@RecordId,");
			stringBuilder.Append("BeginDate=@BeginDate,");
			stringBuilder.Append("EndDate=@EndDate,");
			stringBuilder.Append("Remark=@Remark,");
			stringBuilder.Append("IsHoliday=@IsHoliday,");
			stringBuilder.Append("IsNeedRemind=@IsNeedRemind,");
			stringBuilder.Append("RemindTitle=@RemindTitle,");
			stringBuilder.Append("AdvanceTimeSpan=@AdvanceTimeSpan,");
			stringBuilder.Append("CustomAdvanceTimeSpan=@CustomAdvanceTimeSpan,");
			stringBuilder.Append("SendContents=@SendContents,");
			stringBuilder.Append("IsPush=@IsPush");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnID", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
				new SqlParameter("@RecordId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@BeginDate", SqlDbType.Date, 3),
				new SqlParameter("@EndDate", SqlDbType.Date, 3),
				new SqlParameter("@Remark", SqlDbType.NVarChar, 250),
				new SqlParameter("@IsHoliday", SqlDbType.Int, 4),
				new SqlParameter("@IsNeedRemind", SqlDbType.Int, 4),
				new SqlParameter("@RemindTitle", SqlDbType.NVarChar, 150),
				new SqlParameter("@AdvanceTimeSpan", SqlDbType.Int, 4),
				new SqlParameter("@CustomAdvanceTimeSpan", SqlDbType.Int, 4),
				new SqlParameter("@SendContents", SqlDbType.NVarChar, -1),
				new SqlParameter("@IsPush", SqlDbType.Int, 4),
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.ColumnID;
			array[1].Value = model.ColumnPath;
			array[2].Value = model.RecordId;
			array[3].Value = model.BeginDate;
			array[4].Value = model.EndDate;
			array[5].Value = model.Remark;
			array[6].Value = model.IsHoliday;
			array[7].Value = model.IsNeedRemind;
			array[8].Value = model.RemindTitle;
			array[9].Value = model.AdvanceTimeSpan;
			array[10].Value = model.CustomAdvanceTimeSpan;
			array[11].Value = model.SendContents;
			array[12].Value = model.IsPush;
			array[13].Value = model.Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000005 RID: 5 RVA: 0x00002640 File Offset: 0x00000840
		public bool Delete(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from SC_Event ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000006 RID: 6 RVA: 0x000026C0 File Offset: 0x000008C0
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from SC_Event ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000007 RID: 7 RVA: 0x0000271C File Offset: 0x0000091C
		public SC_Event GetModel(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,ColumnID,ColumnPath,RecordId,BeginDate,EndDate,Remark,IsHoliday,IsNeedRemind,RemindTitle,AdvanceTimeSpan,CustomAdvanceTimeSpan,SendContents,IsPush from SC_Event ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			SC_Event sc_Event = new SC_Event();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			SC_Event result;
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

		// Token: 0x06000008 RID: 8 RVA: 0x000027D4 File Offset: 0x000009D4
		public SC_Event DataRowToModel(DataRow row)
		{
			SC_Event sc_Event = new SC_Event();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					sc_Event.Id = new Guid(row["Id"].ToString());
				}
				if (row["ColumnID"] != null && row["ColumnID"].ToString() != "")
				{
					sc_Event.ColumnID = int.Parse(row["ColumnID"].ToString());
				}
				if (row["ColumnPath"] != null)
				{
					sc_Event.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["RecordId"] != null && row["RecordId"].ToString() != "")
				{
					sc_Event.RecordId = new Guid(row["RecordId"].ToString());
				}
				if (row["BeginDate"] != null && row["BeginDate"].ToString() != "")
				{
					sc_Event.BeginDate = new DateTime?(DateTime.Parse(row["BeginDate"].ToString()));
				}
				if (row["EndDate"] != null && row["EndDate"].ToString() != "")
				{
					sc_Event.EndDate = new DateTime?(DateTime.Parse(row["EndDate"].ToString()));
				}
				if (row["Remark"] != null)
				{
					sc_Event.Remark = row["Remark"].ToString();
				}
				if (row["IsHoliday"] != null && row["IsHoliday"].ToString() != "")
				{
					sc_Event.IsHoliday = int.Parse(row["IsHoliday"].ToString());
				}
				if (row["IsNeedRemind"] != null && row["IsNeedRemind"].ToString() != "")
				{
					sc_Event.IsNeedRemind = int.Parse(row["IsNeedRemind"].ToString());
				}
				if (row["RemindTitle"] != null)
				{
					sc_Event.RemindTitle = row["RemindTitle"].ToString();
				}
				if (row["AdvanceTimeSpan"] != null && row["AdvanceTimeSpan"].ToString() != "")
				{
					sc_Event.AdvanceTimeSpan = new int?(int.Parse(row["AdvanceTimeSpan"].ToString()));
				}
				if (row["CustomAdvanceTimeSpan"] != null && row["CustomAdvanceTimeSpan"].ToString() != "")
				{
					sc_Event.CustomAdvanceTimeSpan = new int?(int.Parse(row["CustomAdvanceTimeSpan"].ToString()));
				}
				if (row["SendContents"] != null)
				{
					sc_Event.SendContents = row["SendContents"].ToString();
				}
				if (row["IsPush"] != null && row["IsPush"].ToString() != "")
				{
					sc_Event.IsPush = int.Parse(row["IsPush"].ToString());
				}
			}
			return sc_Event;
		}

		// Token: 0x06000009 RID: 9 RVA: 0x00002BDC File Offset: 0x00000DDC
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,ColumnID,ColumnPath,RecordId,BeginDate,EndDate,Remark,IsHoliday,IsNeedRemind,RemindTitle,AdvanceTimeSpan,CustomAdvanceTimeSpan,SendContents,IsPush ");
			stringBuilder.Append(" FROM SC_Event ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600000A RID: 10 RVA: 0x00002C44 File Offset: 0x00000E44
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,ColumnID,ColumnPath,RecordId,BeginDate,EndDate,Remark,IsHoliday,IsNeedRemind,RemindTitle,AdvanceTimeSpan,CustomAdvanceTimeSpan,SendContents,IsPush ");
			stringBuilder.Append(" FROM SC_Event ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600000B RID: 11 RVA: 0x00002CF0 File Offset: 0x00000EF0
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM SC_Event ");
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

		// Token: 0x0600000C RID: 12 RVA: 0x00002D64 File Offset: 0x00000F64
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
			stringBuilder.Append(")AS Row, T.*  from SC_Event T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600000D RID: 13 RVA: 0x00002E28 File Offset: 0x00001028
		public SC_Event GetModel(Guid RecordId, DateTime date)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  * from SC_Event ");
			stringBuilder.Append(" where RecordId=@RecordId AND BeginDate<=@date AND EndDate>=@date");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@RecordId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@date", SqlDbType.Date)
			};
			array[0].Value = RecordId;
			array[1].Value = date;
			SC_Event sc_Event = new SC_Event();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			SC_Event result;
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
	}
}
