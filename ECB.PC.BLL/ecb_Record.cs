using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ECB.PC.Model;
using YunEdu.DBUtility;

namespace ECB.PC.BLL
{
	// Token: 0x0200002E RID: 46
	public class ecb_Record
	{
		// Token: 0x06000267 RID: 615 RVA: 0x00022EE8 File Offset: 0x000210E8
		public bool Exists(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from ecb_Record");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000268 RID: 616 RVA: 0x00022F4C File Offset: 0x0002114C
		public bool Add(ecb_Record model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into ecb_Record(");
			stringBuilder.Append("Id,ColumnID,ColumnPath,Title,Remark,StaDate,EndDate,TermId,Creator,CreateTime)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@Id,@ColumnID,@ColumnPath,@Title,@Remark,@StaDate,@EndDate,@TermId,@Creator,@CreateTime)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnID", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 255),
				new SqlParameter("@Title", SqlDbType.NVarChar, 255),
				new SqlParameter("@Remark", SqlDbType.NVarChar, 255),
				new SqlParameter("@StaDate", SqlDbType.Date, 3),
				new SqlParameter("@EndDate", SqlDbType.Date, 3),
				new SqlParameter("@TermId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Creator", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateTime", SqlDbType.DateTime)
			};
			array[0].Value = model.Id;
			array[1].Value = model.ColumnID;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.Title;
			array[4].Value = model.Remark;
			array[5].Value = model.StaDate;
			array[6].Value = model.EndDate;
			array[7].Value = model.TermId;
			array[8].Value = model.Creator;
			array[9].Value = model.CreateTime;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000269 RID: 617 RVA: 0x00023124 File Offset: 0x00021324
		public bool Update(ecb_Record model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update ecb_Record set ");
			stringBuilder.Append("ColumnID=@ColumnID,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("Title=@Title,");
			stringBuilder.Append("Remark=@Remark,");
			stringBuilder.Append("StaDate=@StaDate,");
			stringBuilder.Append("EndDate=@EndDate,");
			stringBuilder.Append("TermId=@TermId,");
			stringBuilder.Append("Creator=@Creator,");
			stringBuilder.Append("CreateTime=@CreateTime");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnID", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 255),
				new SqlParameter("@Title", SqlDbType.NVarChar, 255),
				new SqlParameter("@Remark", SqlDbType.NVarChar, 255),
				new SqlParameter("@StaDate", SqlDbType.Date, 3),
				new SqlParameter("@EndDate", SqlDbType.Date, 3),
				new SqlParameter("@TermId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Creator", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.ColumnID;
			array[1].Value = model.ColumnPath;
			array[2].Value = model.Title;
			array[3].Value = model.Remark;
			array[4].Value = model.StaDate;
			array[5].Value = model.EndDate;
			array[6].Value = model.TermId;
			array[7].Value = model.Creator;
			array[8].Value = model.CreateTime;
			array[9].Value = model.Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600026A RID: 618 RVA: 0x00023350 File Offset: 0x00021550
		public bool Delete(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_Record ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600026B RID: 619 RVA: 0x000233C8 File Offset: 0x000215C8
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_Record ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x0600026C RID: 620 RVA: 0x00023420 File Offset: 0x00021620
		public ecb_Record GetModel(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,ColumnID,ColumnPath,Title,Remark,StaDate,EndDate,TermId,Creator,CreateTime from ecb_Record ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			ecb_Record ecb_Record = new ecb_Record();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			bool flag = dataSet.Tables[0].Rows.Count > 0;
			ecb_Record result;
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

		// Token: 0x0600026D RID: 621 RVA: 0x000234D0 File Offset: 0x000216D0
		public ecb_Record DataRowToModel(DataRow row)
		{
			ecb_Record ecb_Record = new ecb_Record();
			bool flag = row != null;
			if (flag)
			{
				bool flag2 = row["Id"] != null && row["Id"].ToString() != "";
				if (flag2)
				{
					ecb_Record.Id = new Guid(row["Id"].ToString());
				}
				bool flag3 = row["ColumnID"] != null && row["ColumnID"].ToString() != "";
				if (flag3)
				{
					ecb_Record.ColumnID = int.Parse(row["ColumnID"].ToString());
				}
				bool flag4 = row["ColumnPath"] != null;
				if (flag4)
				{
					ecb_Record.ColumnPath = row["ColumnPath"].ToString();
				}
				bool flag5 = row["Title"] != null;
				if (flag5)
				{
					ecb_Record.Title = row["Title"].ToString();
				}
				bool flag6 = row["Remark"] != null;
				if (flag6)
				{
					ecb_Record.Remark = row["Remark"].ToString();
				}
				bool flag7 = row["StaDate"] != null && row["StaDate"].ToString() != "";
				if (flag7)
				{
					ecb_Record.StaDate = DateTime.Parse(row["StaDate"].ToString());
				}
				bool flag8 = row["EndDate"] != null && row["EndDate"].ToString() != "";
				if (flag8)
				{
					ecb_Record.EndDate = DateTime.Parse(row["EndDate"].ToString());
				}
				bool flag9 = row["TermId"] != null && row["TermId"].ToString() != "";
				if (flag9)
				{
					ecb_Record.TermId = new Guid(row["TermId"].ToString());
				}
				bool flag10 = row["Creator"] != null && row["Creator"].ToString() != "";
				if (flag10)
				{
					ecb_Record.Creator = new Guid(row["Creator"].ToString());
				}
				bool flag11 = row["CreateTime"] != null && row["CreateTime"].ToString() != "";
				if (flag11)
				{
					ecb_Record.CreateTime = DateTime.Parse(row["CreateTime"].ToString());
				}
			}
			return ecb_Record;
		}

		// Token: 0x0600026E RID: 622 RVA: 0x000237A0 File Offset: 0x000219A0
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,ColumnID,ColumnPath,Title,Remark,StaDate,EndDate,TermId,Creator,CreateTime ");
			stringBuilder.Append(" FROM ecb_Record ");
			bool flag = strWhere.Trim() != "";
			if (flag)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600026F RID: 623 RVA: 0x00023804 File Offset: 0x00021A04
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			bool flag = Top > 0;
			if (flag)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,ColumnID,ColumnPath,Title,Remark,StaDate,EndDate,TermId,Creator,CreateTime ");
			stringBuilder.Append(" FROM ecb_Record ");
			bool flag2 = strWhere.Trim() != "";
			if (flag2)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000270 RID: 624 RVA: 0x000238A8 File Offset: 0x00021AA8
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM ecb_Record ");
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

		// Token: 0x06000271 RID: 625 RVA: 0x00023918 File Offset: 0x00021B18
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
			stringBuilder.Append(")AS Row, T.*  from ecb_Record T ");
			bool flag2 = !string.IsNullOrEmpty(strWhere.Trim());
			if (flag2)
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000272 RID: 626 RVA: 0x000239E4 File Offset: 0x00021BE4
		public ecb_Record GetModelByTermId(Guid TermId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,ColumnID,ColumnPath,Title,Remark,StaDate,EndDate,TermId,Creator,CreateTime from ecb_Record ");
			stringBuilder.Append(" where TermId=@TermId ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@TermId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = TermId;
			ecb_Record ecb_Record = new ecb_Record();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			bool flag = dataSet.Tables[0].Rows.Count > 0;
			ecb_Record result;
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
	}
}
