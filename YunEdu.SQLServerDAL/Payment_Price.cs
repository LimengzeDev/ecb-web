using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YunEdu.DBUtility;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.SQLServerDAL
{
	// Token: 0x0200004F RID: 79
	public class Payment_Price : IPayment_Price
	{
		// Token: 0x06000462 RID: 1122 RVA: 0x0004CB80 File Offset: 0x0004AD80
		public bool Exists(int Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from Payment_Price");
			stringBuilder.Append(" where Id=@Id");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.Int, 4)
			};
			array[0].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000463 RID: 1123 RVA: 0x0004CBE4 File Offset: 0x0004ADE4
		public int Add(Payment_Price model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into Payment_Price(");
			stringBuilder.Append("Name,MonthCount,Price,ModuleId,Creator,CreateTime,Sortid)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@Name,@MonthCount,@Price,@ModuleId,@Creator,@CreateTime,@Sortid)");
			stringBuilder.Append(";select @@IDENTITY");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Name", SqlDbType.NVarChar, 20),
				new SqlParameter("@MonthCount", SqlDbType.Int, 4),
				new SqlParameter("@Price", SqlDbType.Decimal, 9),
				new SqlParameter("@ModuleId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Creator", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@Sortid", SqlDbType.Int, 4)
			};
			array[0].Value = model.Name;
			array[1].Value = model.MonthCount;
			array[2].Value = model.Price;
			array[3].Value = model.ModuleId;
			array[4].Value = model.Creator;
			array[5].Value = model.CreateTime;
			array[6].Value = model.Sortid;
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), array, null);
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

		// Token: 0x06000464 RID: 1124 RVA: 0x0004CD68 File Offset: 0x0004AF68
		public bool Update(Payment_Price model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update Payment_Price set ");
			stringBuilder.Append("Name=@Name,");
			stringBuilder.Append("MonthCount=@MonthCount,");
			stringBuilder.Append("Price=@Price,");
			stringBuilder.Append("ModuleId=@ModuleId,");
			stringBuilder.Append("Creator=@Creator,");
			stringBuilder.Append("CreateTime=@CreateTime,");
			stringBuilder.Append("Sortid=@Sortid");
			stringBuilder.Append(" where Id=@Id");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Name", SqlDbType.NVarChar, 20),
				new SqlParameter("@MonthCount", SqlDbType.Int, 4),
				new SqlParameter("@Price", SqlDbType.Decimal, 9),
				new SqlParameter("@ModuleId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Creator", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@Sortid", SqlDbType.Int, 4),
				new SqlParameter("@Id", SqlDbType.Int, 4)
			};
			array[0].Value = model.Name;
			array[1].Value = model.MonthCount;
			array[2].Value = model.Price;
			array[3].Value = model.ModuleId;
			array[4].Value = model.Creator;
			array[5].Value = model.CreateTime;
			array[6].Value = model.Sortid;
			array[7].Value = model.Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000465 RID: 1125 RVA: 0x0004CF3C File Offset: 0x0004B13C
		public bool Delete(int Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from Payment_Price ");
			stringBuilder.Append(" where Id=@Id");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.Int, 4)
			};
			array[0].Value = Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000466 RID: 1126 RVA: 0x0004CFB8 File Offset: 0x0004B1B8
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from Payment_Price ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000467 RID: 1127 RVA: 0x0004D014 File Offset: 0x0004B214
		public Payment_Price GetModel(int Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,Name,MonthCount,Price,ModuleId,Creator,CreateTime,Sortid from Payment_Price ");
			stringBuilder.Append(" where Id=@Id");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.Int, 4)
			};
			array[0].Value = Id;
			Payment_Price payment_Price = new Payment_Price();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			Payment_Price result;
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

		// Token: 0x06000468 RID: 1128 RVA: 0x0004D0CC File Offset: 0x0004B2CC
		public Payment_Price DataRowToModel(DataRow row)
		{
			Payment_Price payment_Price = new Payment_Price();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					payment_Price.Id = int.Parse(row["Id"].ToString());
				}
				if (row["Name"] != null)
				{
					payment_Price.Name = row["Name"].ToString();
				}
				if (row["MonthCount"] != null && row["MonthCount"].ToString() != "")
				{
					payment_Price.MonthCount = new int?(int.Parse(row["MonthCount"].ToString()));
				}
				if (row["Price"] != null && row["Price"].ToString() != "")
				{
					payment_Price.Price = new decimal?(decimal.Parse(row["Price"].ToString()));
				}
				if (row["ModuleId"] != null && row["ModuleId"].ToString() != "")
				{
					payment_Price.ModuleId = new Guid(row["ModuleId"].ToString());
				}
				if (row["Creator"] != null && row["Creator"].ToString() != "")
				{
					payment_Price.Creator = new Guid(row["Creator"].ToString());
				}
				if (row["CreateTime"] != null && row["CreateTime"].ToString() != "")
				{
					payment_Price.CreateTime = new DateTime?(DateTime.Parse(row["CreateTime"].ToString()));
				}
				if (row["Sortid"] != null && row["Sortid"].ToString() != "")
				{
					payment_Price.Sortid = new int?(int.Parse(row["Sortid"].ToString()));
				}
			}
			return payment_Price;
		}

		// Token: 0x06000469 RID: 1129 RVA: 0x0004D364 File Offset: 0x0004B564
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,Name,MonthCount,Price,ModuleId,Creator,CreateTime,Sortid ");
			stringBuilder.Append(" FROM Payment_Price ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600046A RID: 1130 RVA: 0x0004D3CC File Offset: 0x0004B5CC
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,Name,MonthCount,Price,ModuleId,Creator,CreateTime,Sortid ");
			stringBuilder.Append(" FROM Payment_Price ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600046B RID: 1131 RVA: 0x0004D478 File Offset: 0x0004B678
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM Payment_Price ");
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

		// Token: 0x0600046C RID: 1132 RVA: 0x0004D4EC File Offset: 0x0004B6EC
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
			stringBuilder.Append(")AS Row, T.*  from Payment_Price T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600046D RID: 1133 RVA: 0x0004D5B0 File Offset: 0x0004B7B0
		public bool Update(string strSet, string strWhere)
		{
			bool result = false;
			StringBuilder stringBuilder = new StringBuilder();
			if (strSet.Trim() != string.Empty)
			{
				stringBuilder.Append("UPDATE Payment_Price ");
				stringBuilder.Append(" SET " + strSet);
				if (strWhere.Trim() != string.Empty)
				{
					stringBuilder.Append(" WHERE " + strWhere);
				}
				int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
				result = (num > 0);
			}
			return result;
		}
	}
}
