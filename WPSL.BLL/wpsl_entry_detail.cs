using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using WPSL.Model;
using YunEdu.DBUtility;

namespace WPSL.BLL
{
	// Token: 0x02000009 RID: 9
	public class wpsl_entry_detail
	{
		// Token: 0x06000069 RID: 105 RVA: 0x00007FE4 File Offset: 0x000061E4
		public bool Exists(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from wpsl_entry_detail");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x0600006A RID: 106 RVA: 0x00008044 File Offset: 0x00006244
		public bool Add(wpsl_entry_detail model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into wpsl_entry_detail(");
			stringBuilder.Append("Id,EntryNo,SerialNo,Num,Price,TotalPrice,ColumnId,ColumnPath)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@Id,@EntryNo,@SerialNo,@Num,@Price,@TotalPrice,@ColumnId,@ColumnPath)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@EntryNo", SqlDbType.NVarChar, 50),
				new SqlParameter("@SerialNo", SqlDbType.NVarChar, 50),
				new SqlParameter("@Num", SqlDbType.Int, 4),
				new SqlParameter("@Price", SqlDbType.Decimal, 5),
				new SqlParameter("@TotalPrice", SqlDbType.Decimal, 9),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.EntryNo;
			array[2].Value = model.SerialNo;
			array[3].Value = model.Num;
			array[4].Value = model.Price;
			array[5].Value = model.TotalPrice;
			array[6].Value = model.ColumnId;
			array[7].Value = model.ColumnPath;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600006B RID: 107 RVA: 0x000081B4 File Offset: 0x000063B4
		public bool Update(wpsl_entry_detail model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update wpsl_entry_detail set ");
			stringBuilder.Append("EntryNo=@EntryNo,");
			stringBuilder.Append("SerialNo=@SerialNo,");
			stringBuilder.Append("Num=@Num,");
			stringBuilder.Append("Price=@Price,");
			stringBuilder.Append("TotalPrice=@TotalPrice,");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@EntryNo", SqlDbType.NVarChar, 50),
				new SqlParameter("@SerialNo", SqlDbType.NVarChar, 50),
				new SqlParameter("@Num", SqlDbType.Int, 4),
				new SqlParameter("@Price", SqlDbType.Decimal, 5),
				new SqlParameter("@TotalPrice", SqlDbType.Decimal, 9),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.EntryNo;
			array[1].Value = model.SerialNo;
			array[2].Value = model.Num;
			array[3].Value = model.Price;
			array[4].Value = model.TotalPrice;
			array[5].Value = model.ColumnId;
			array[6].Value = model.ColumnPath;
			array[7].Value = model.Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600006C RID: 108 RVA: 0x00008360 File Offset: 0x00006560
		public bool Delete(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from wpsl_entry_detail ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600006D RID: 109 RVA: 0x000083C8 File Offset: 0x000065C8
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from wpsl_entry_detail ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x0600006E RID: 110 RVA: 0x00008414 File Offset: 0x00006614
		public wpsl_entry_detail GetModel(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,EntryNo,SerialNo,Num,Price,TotalPrice,ColumnId,ColumnPath from wpsl_entry_detail ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			new wpsl_entry_detail();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			return null;
		}

		// Token: 0x0600006F RID: 111 RVA: 0x000084B4 File Offset: 0x000066B4
		public wpsl_entry_detail DataRowToModel(DataRow row)
		{
			wpsl_entry_detail wpsl_entry_detail = new wpsl_entry_detail();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					wpsl_entry_detail.Id = new Guid(row["Id"].ToString());
				}
				if (row["EntryNo"] != null)
				{
					wpsl_entry_detail.EntryNo = row["EntryNo"].ToString();
				}
				if (row["SerialNo"] != null)
				{
					wpsl_entry_detail.SerialNo = row["SerialNo"].ToString();
				}
				if (row["Num"] != null && row["Num"].ToString() != "")
				{
					wpsl_entry_detail.Num = new int?(int.Parse(row["Num"].ToString()));
				}
				if (row["Price"] != null && row["Price"].ToString() != "")
				{
					wpsl_entry_detail.Price = new decimal?(decimal.Parse(row["Price"].ToString()));
				}
				if (row["TotalPrice"] != null && row["TotalPrice"].ToString() != "")
				{
					wpsl_entry_detail.TotalPrice = new decimal?(decimal.Parse(row["TotalPrice"].ToString()));
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					wpsl_entry_detail.ColumnId = int.Parse(row["ColumnId"].ToString());
				}
				if (row["ColumnPath"] != null)
				{
					wpsl_entry_detail.ColumnPath = row["ColumnPath"].ToString();
				}
			}
			return wpsl_entry_detail;
		}

		// Token: 0x06000070 RID: 112 RVA: 0x0000869C File Offset: 0x0000689C
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,EntryNo,SerialNo,Num,Price,TotalPrice,ColumnId,ColumnPath ");
			stringBuilder.Append(" FROM wpsl_entry_detail ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000071 RID: 113 RVA: 0x000086F8 File Offset: 0x000068F8
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,EntryNo,SerialNo,Num,Price,TotalPrice,ColumnId,ColumnPath ");
			stringBuilder.Append(" FROM wpsl_entry_detail ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000072 RID: 114 RVA: 0x00008790 File Offset: 0x00006990
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM wpsl_entry_detail ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), null);
			if (single == null)
			{
				return 0;
			}
			return Convert.ToInt32(single);
		}

		// Token: 0x06000073 RID: 115 RVA: 0x000087EC File Offset: 0x000069EC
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
			stringBuilder.Append(")AS Row, T.*  from wpsl_entry_detail T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000074 RID: 116 RVA: 0x000088A0 File Offset: 0x00006AA0
		public wpsl_entry_detail GetModelBySGNo(string EntryNo, string SerialNo, int ColumnId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,EntryNo,SerialNo,Num,Price,TotalPrice,ColumnId,ColumnPath from wpsl_entry_detail ");
			stringBuilder.Append(" where EntryNo=@EntryNo and SerialNo=@SerialNo and  ColumnId=@ColumnId");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@EntryNo", SqlDbType.NVarChar, 50),
				new SqlParameter("@SerialNo", SqlDbType.NVarChar, 50),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4)
			};
			array[0].Value = EntryNo;
			array[1].Value = SerialNo;
			array[2].Value = ColumnId;
			new wpsl_entry_detail();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			return null;
		}
	}
}
