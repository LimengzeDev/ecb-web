using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ECB.API.Common;
using ECB.API.Model;

namespace ECB.API.BLL
{
	// Token: 0x0200001D RID: 29
	public class ecb_Event
	{
		// Token: 0x060001F2 RID: 498 RVA: 0x00020BB0 File Offset: 0x0001EDB0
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

		// Token: 0x060001F3 RID: 499 RVA: 0x00020C18 File Offset: 0x0001EE18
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

		// Token: 0x060001F4 RID: 500 RVA: 0x00020E00 File Offset: 0x0001F000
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

		// Token: 0x060001F5 RID: 501 RVA: 0x0002103C File Offset: 0x0001F23C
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

		// Token: 0x060001F6 RID: 502 RVA: 0x000210BC File Offset: 0x0001F2BC
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_Event ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x060001F7 RID: 503 RVA: 0x00021118 File Offset: 0x0001F318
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
			ecb_Event result;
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

		// Token: 0x060001F8 RID: 504 RVA: 0x000211D0 File Offset: 0x0001F3D0
		public ecb_Event DataRowToModel(DataRow row)
		{
			ecb_Event ecb_Event = new ecb_Event();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					ecb_Event.Id = new Guid(row["Id"].ToString());
				}
				if (row["ColumnID"] != null && row["ColumnID"].ToString() != "")
				{
					ecb_Event.ColumnID = int.Parse(row["ColumnID"].ToString());
				}
				if (row["ColumnPath"] != null)
				{
					ecb_Event.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["RecordId"] != null && row["RecordId"].ToString() != "")
				{
					ecb_Event.RecordId = new Guid(row["RecordId"].ToString());
				}
				if (row["StaDate"] != null && row["StaDate"].ToString() != "")
				{
					ecb_Event.StaDate = DateTime.Parse(row["StaDate"].ToString());
				}
				if (row["EndDate"] != null && row["EndDate"].ToString() != "")
				{
					ecb_Event.EndDate = new DateTime?(DateTime.Parse(row["EndDate"].ToString()));
				}
				if (row["Remark"] != null)
				{
					ecb_Event.Remark = row["Remark"].ToString();
				}
				if (row["Type"] != null && row["Type"].ToString() != "")
				{
					ecb_Event.Type = int.Parse(row["Type"].ToString());
				}
				if (row["Creator"] != null && row["Creator"].ToString() != "")
				{
					ecb_Event.Creator = new Guid(row["Creator"].ToString());
				}
				if (row["CreateTime"] != null && row["CreateTime"].ToString() != "")
				{
					ecb_Event.CreateTime = DateTime.Parse(row["CreateTime"].ToString());
				}
			}
			return ecb_Event;
		}

		// Token: 0x060001F9 RID: 505 RVA: 0x000214D4 File Offset: 0x0001F6D4
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,ColumnID,ColumnPath,RecordId,StaDate,EndDate,Remark,Type,Creator,CreateTime ");
			stringBuilder.Append(" FROM ecb_Event ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060001FA RID: 506 RVA: 0x0002153C File Offset: 0x0001F73C
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,ColumnID,ColumnPath,RecordId,StaDate,EndDate,Remark,Type,Creator,CreateTime ");
			stringBuilder.Append(" FROM ecb_Event ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060001FB RID: 507 RVA: 0x000215E8 File Offset: 0x0001F7E8
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM ecb_Event ");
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

		// Token: 0x060001FC RID: 508 RVA: 0x0002165C File Offset: 0x0001F85C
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
			stringBuilder.Append(")AS Row, T.*  from ecb_Event T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060001FD RID: 509 RVA: 0x00021720 File Offset: 0x0001F920
		public ecb_Event GetModel(Guid RecordId, DateTime date)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,ColumnID,ColumnPath,RecordId,StaDate,EndDate,Remark,Type,Creator,CreateTime from ecb_Event ");
			stringBuilder.Append(" where  RecordId=@RecordId AND ((StaDate<=@date AND EndDate>=@date AND Type!=2 ) OR (StaDate=@date AND Type=2))");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@RecordId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@date", SqlDbType.Date, 3)
			};
			array[0].Value = RecordId;
			array[1].Value = date;
			ecb_Event ecb_Event = new ecb_Event();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			ecb_Event result;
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

		// Token: 0x060001FE RID: 510 RVA: 0x000217F8 File Offset: 0x0001F9F8
		public DataSet GetListRemark(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Remark,Type");
			stringBuilder.Append(" FROM ecb_Event ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060001FF RID: 511 RVA: 0x00021860 File Offset: 0x0001FA60
		public bool Delete(Guid RecordId, string where)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_Event ");
			stringBuilder.Append(string.Concat(new object[]
			{
				" where  RecordId='",
				RecordId,
				"'",
				where
			}));
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000200 RID: 512 RVA: 0x000218D8 File Offset: 0x0001FAD8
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
			ecb_Event result;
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

		// Token: 0x06000201 RID: 513 RVA: 0x000219AC File Offset: 0x0001FBAC
		public ecb_Event GetReplaceHoliday(int columnId, DateTime date)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,ColumnID,ColumnPath,RecordId,StaDate,EndDate,Remark,Type,Creator,CreateTime from ecb_Event ");
			stringBuilder.Append(" where RecordId =(select TOP 1 ID from ecb_Record where TermId=(select TOP 1 ID from JC_TermInfos where IsCurrentTerm=1 and SchoolColumnId=@columnId)) AND DATEDIFF(day,StaDate,@date)=0 and Type!=2");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnID", SqlDbType.Int, 4),
				new SqlParameter("@date", SqlDbType.DateTime)
			};
			array[0].Value = columnId;
			array[1].Value = date;
			ecb_Event ecb_Event = new ecb_Event();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			ecb_Event result;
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

		// Token: 0x06000202 RID: 514 RVA: 0x00021A80 File Offset: 0x0001FC80
		public int GetHolidayCount(int columnId, DateTime dteDay)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(string.Concat(new object[]
			{
				"select count(1) FROM ecb_Event where RecordId =(select TOP 1 ID from ecb_Record where TermId=(select TOP 1 ID from JC_TermInfos where IsCurrentTerm=1 and SchoolColumnId=",
				columnId,
				")) AND StaDate<='",
				dteDay,
				"' and EndDate>='",
				dteDay,
				"' and Type!=2"
			}));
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
	}
}
