using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ECB.API.Common;
using ECB.API.Model;

namespace ECB.API.BLL
{
	// Token: 0x02000035 RID: 53
	public class ecb_Record
	{
		// Token: 0x0600039E RID: 926 RVA: 0x00037AB8 File Offset: 0x00035CB8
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

		// Token: 0x0600039F RID: 927 RVA: 0x00037B20 File Offset: 0x00035D20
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

		// Token: 0x060003A0 RID: 928 RVA: 0x00037D08 File Offset: 0x00035F08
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

		// Token: 0x060003A1 RID: 929 RVA: 0x00037F44 File Offset: 0x00036144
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

		// Token: 0x060003A2 RID: 930 RVA: 0x00037FC4 File Offset: 0x000361C4
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_Record ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x060003A3 RID: 931 RVA: 0x00038020 File Offset: 0x00036220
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
			ecb_Record result;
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

		// Token: 0x060003A4 RID: 932 RVA: 0x000380D8 File Offset: 0x000362D8
		public ecb_Record DataRowToModel(DataRow row)
		{
			ecb_Record ecb_Record = new ecb_Record();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					ecb_Record.Id = new Guid(row["Id"].ToString());
				}
				if (row["ColumnID"] != null && row["ColumnID"].ToString() != "")
				{
					ecb_Record.ColumnID = int.Parse(row["ColumnID"].ToString());
				}
				if (row["ColumnPath"] != null)
				{
					ecb_Record.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["Title"] != null)
				{
					ecb_Record.Title = row["Title"].ToString();
				}
				if (row["Remark"] != null)
				{
					ecb_Record.Remark = row["Remark"].ToString();
				}
				if (row["StaDate"] != null && row["StaDate"].ToString() != "")
				{
					ecb_Record.StaDate = DateTime.Parse(row["StaDate"].ToString());
				}
				if (row["EndDate"] != null && row["EndDate"].ToString() != "")
				{
					ecb_Record.EndDate = DateTime.Parse(row["EndDate"].ToString());
				}
				if (row["TermId"] != null && row["TermId"].ToString() != "")
				{
					ecb_Record.TermId = new Guid(row["TermId"].ToString());
				}
				if (row["Creator"] != null && row["Creator"].ToString() != "")
				{
					ecb_Record.Creator = new Guid(row["Creator"].ToString());
				}
				if (row["CreateTime"] != null && row["CreateTime"].ToString() != "")
				{
					ecb_Record.CreateTime = DateTime.Parse(row["CreateTime"].ToString());
				}
			}
			return ecb_Record;
		}

		// Token: 0x060003A5 RID: 933 RVA: 0x000383B0 File Offset: 0x000365B0
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,ColumnID,ColumnPath,Title,Remark,StaDate,EndDate,TermId,Creator,CreateTime ");
			stringBuilder.Append(" FROM ecb_Record ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060003A6 RID: 934 RVA: 0x00038418 File Offset: 0x00036618
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,ColumnID,ColumnPath,Title,Remark,StaDate,EndDate,TermId,Creator,CreateTime ");
			stringBuilder.Append(" FROM ecb_Record ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060003A7 RID: 935 RVA: 0x000384C4 File Offset: 0x000366C4
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM ecb_Record ");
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

		// Token: 0x060003A8 RID: 936 RVA: 0x00038538 File Offset: 0x00036738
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
			stringBuilder.Append(")AS Row, T.*  from ecb_Record T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060003A9 RID: 937 RVA: 0x000385FC File Offset: 0x000367FC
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
			ecb_Record result;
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

		// Token: 0x060003AA RID: 938 RVA: 0x000386B4 File Offset: 0x000368B4
		public ecb_Record GetModelByColumnId(int ColumnId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,ColumnID,ColumnPath,Title,Remark,StaDate,EndDate,TermId,Creator,CreateTime from ecb_Record ");
			stringBuilder.Append(" where TermId=(SELECT TOP 1 ID FROM jc_TermInfos WHERE SchoolColumnId=@ColumnId AND IsCurrentTerm=1) ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4)
			};
			array[0].Value = ColumnId;
			ecb_Record ecb_Record = new ecb_Record();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			ecb_Record result;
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
