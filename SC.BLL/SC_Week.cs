using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using SC.Model;
using YunEdu.DBUtility;

namespace SC.BLL
{
	// Token: 0x02000004 RID: 4
	public class SC_Week
	{
		// Token: 0x0600001C RID: 28 RVA: 0x00003BF8 File Offset: 0x00001DF8
		public bool Exists(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from SC_Week");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x0600001D RID: 29 RVA: 0x00003C60 File Offset: 0x00001E60
		public bool Add(SC_Week model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into SC_Week(");
			stringBuilder.Append("Id,ColumnID,ColumnPath,RecordId,BeginDate,EndDate,WeekNo,Remark)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@Id,@ColumnID,@ColumnPath,@RecordId,@BeginDate,@EndDate,@WeekNo,@Remark)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnID", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
				new SqlParameter("@RecordId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@BeginDate", SqlDbType.Date, 3),
				new SqlParameter("@EndDate", SqlDbType.Date, 3),
				new SqlParameter("@WeekNo", SqlDbType.Int, 4),
				new SqlParameter("@Remark", SqlDbType.NVarChar, 500)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.ColumnID;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.RecordId;
			array[4].Value = model.BeginDate;
			array[5].Value = model.EndDate;
			array[6].Value = model.WeekNo;
			array[7].Value = model.Remark;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600001E RID: 30 RVA: 0x00003DFC File Offset: 0x00001FFC
		public bool Update(SC_Week model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update SC_Week set ");
			stringBuilder.Append("ColumnID=@ColumnID,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("RecordId=@RecordId,");
			stringBuilder.Append("BeginDate=@BeginDate,");
			stringBuilder.Append("EndDate=@EndDate,");
			stringBuilder.Append("WeekNo=@WeekNo,");
			stringBuilder.Append("Remark=@Remark");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnID", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
				new SqlParameter("@RecordId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@BeginDate", SqlDbType.Date, 3),
				new SqlParameter("@EndDate", SqlDbType.Date, 3),
				new SqlParameter("@WeekNo", SqlDbType.Int, 4),
				new SqlParameter("@Remark", SqlDbType.NVarChar, 500),
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.ColumnID;
			array[1].Value = model.ColumnPath;
			array[2].Value = model.RecordId;
			array[3].Value = model.BeginDate;
			array[4].Value = model.EndDate;
			array[5].Value = model.WeekNo;
			array[6].Value = model.Remark;
			array[7].Value = model.Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600001F RID: 31 RVA: 0x00003FD4 File Offset: 0x000021D4
		public bool Delete(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from SC_Week ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000020 RID: 32 RVA: 0x00004054 File Offset: 0x00002254
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from SC_Week ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000021 RID: 33 RVA: 0x000040B0 File Offset: 0x000022B0
		public SC_Week GetModel(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,ColumnID,ColumnPath,RecordId,BeginDate,EndDate,WeekNo,Remark from SC_Week ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			SC_Week sc_Week = new SC_Week();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			SC_Week result;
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

		// Token: 0x06000022 RID: 34 RVA: 0x00004168 File Offset: 0x00002368
		public SC_Week DataRowToModel(DataRow row)
		{
			SC_Week sc_Week = new SC_Week();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					sc_Week.Id = new Guid(row["Id"].ToString());
				}
				if (row["ColumnID"] != null && row["ColumnID"].ToString() != "")
				{
					sc_Week.ColumnID = int.Parse(row["ColumnID"].ToString());
				}
				if (row["ColumnPath"] != null)
				{
					sc_Week.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["RecordId"] != null && row["RecordId"].ToString() != "")
				{
					sc_Week.RecordId = new Guid(row["RecordId"].ToString());
				}
				if (row["BeginDate"] != null && row["BeginDate"].ToString() != "")
				{
					sc_Week.BeginDate = new DateTime?(DateTime.Parse(row["BeginDate"].ToString()));
				}
				if (row["EndDate"] != null && row["EndDate"].ToString() != "")
				{
					sc_Week.EndDate = new DateTime?(DateTime.Parse(row["EndDate"].ToString()));
				}
				if (row["WeekNo"] != null && row["WeekNo"].ToString() != "")
				{
					sc_Week.WeekNo = int.Parse(row["WeekNo"].ToString());
				}
				if (row["Remark"] != null)
				{
					sc_Week.Remark = row["Remark"].ToString();
				}
			}
			return sc_Week;
		}

		// Token: 0x06000023 RID: 35 RVA: 0x000043D0 File Offset: 0x000025D0
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,ColumnID,ColumnPath,RecordId,BeginDate,EndDate,WeekNo,Remark ");
			stringBuilder.Append(" FROM SC_Week ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000024 RID: 36 RVA: 0x00004438 File Offset: 0x00002638
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,ColumnID,ColumnPath,RecordId,BeginDate,EndDate,WeekNo,Remark ");
			stringBuilder.Append(" FROM SC_Week ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000025 RID: 37 RVA: 0x000044E4 File Offset: 0x000026E4
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM SC_Week ");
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

		// Token: 0x06000026 RID: 38 RVA: 0x00004558 File Offset: 0x00002758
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
			stringBuilder.Append(")AS Row, T.*  from SC_Week T ");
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
