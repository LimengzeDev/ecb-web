using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using WPSL.Model;
using YunEdu.DBUtility;

namespace WPSL.BLL
{
	// Token: 0x02000014 RID: 20
	public class wpsl_purchase_files
	{
		// Token: 0x06000118 RID: 280 RVA: 0x00010D2C File Offset: 0x0000EF2C
		public bool Add(wpsl_purchase_files model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into wpsl_purchase_files(");
			stringBuilder.Append("PurchaseNo,SerialNo,Name,Path)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@PurchaseNo,@SerialNo,@Name,@Path)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@PurchaseNo", SqlDbType.NVarChar, 50),
				new SqlParameter("@SerialNo", SqlDbType.NVarChar, 50),
				new SqlParameter("@Name", SqlDbType.NVarChar, 230),
				new SqlParameter("@Path", SqlDbType.NVarChar, 1000)
			};
			array[0].Value = model.PurchaseNo;
			array[1].Value = model.SerialNo;
			array[2].Value = model.Name;
			array[3].Value = model.Path;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000119 RID: 281 RVA: 0x00010E10 File Offset: 0x0000F010
		public bool Delete(string PurchaseNo, string SerialNo)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from wpsl_purchase_files ");
			stringBuilder.Append(" where PurchaseNo=@PurchaseNo and SerialNo=@SerialNo");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@PurchaseNo", SqlDbType.NVarChar, 50),
				new SqlParameter("@SerialNo", SqlDbType.NVarChar, 50)
			};
			array[0].Value = PurchaseNo;
			array[1].Value = SerialNo;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600011A RID: 282 RVA: 0x00010E90 File Offset: 0x0000F090
		public wpsl_purchase_files DataRowToModel(DataRow row)
		{
			wpsl_purchase_files wpsl_purchase_files = new wpsl_purchase_files();
			if (row != null)
			{
				if (row["PurchaseNo"] != null)
				{
					wpsl_purchase_files.PurchaseNo = row["PurchaseNo"].ToString();
				}
				if (row["SerialNo"] != null)
				{
					wpsl_purchase_files.SerialNo = row["SerialNo"].ToString();
				}
				if (row["Name"] != null)
				{
					wpsl_purchase_files.Name = row["Name"].ToString();
				}
				if (row["Path"] != null)
				{
					wpsl_purchase_files.Path = row["Path"].ToString();
				}
			}
			return wpsl_purchase_files;
		}

		// Token: 0x0600011B RID: 283 RVA: 0x00010F38 File Offset: 0x0000F138
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select * ");
			stringBuilder.Append(" FROM wpsl_purchase_files ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600011C RID: 284 RVA: 0x00010F94 File Offset: 0x0000F194
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" * ");
			stringBuilder.Append(" FROM wpsl_purchase_files ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600011D RID: 285 RVA: 0x0001102C File Offset: 0x0000F22C
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM wpsl_purchase_files ");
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

		// Token: 0x0600011E RID: 286 RVA: 0x00011088 File Offset: 0x0000F288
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
				stringBuilder.Append("order by T.Path desc");
			}
			stringBuilder.Append(")AS Row, T.*  from wpsl_purchase_files T ");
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
