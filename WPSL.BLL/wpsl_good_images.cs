using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using WPSL.Model;
using YunEdu.DBUtility;

namespace WPSL.BLL
{
	// Token: 0x02000011 RID: 17
	public class wpsl_good_images
	{
		// Token: 0x060000EB RID: 235 RVA: 0x0000DF64 File Offset: 0x0000C164
		public bool Add(wpsl_good_images model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into wpsl_good_images(");
			stringBuilder.Append("SerialNo,Image,Name)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@SerialNo,@Image,@Name)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@SerialNo", SqlDbType.NVarChar, 50),
				new SqlParameter("@Image", SqlDbType.NVarChar, 1000),
				new SqlParameter("@Name", SqlDbType.NVarChar, 50)
			};
			array[0].Value = model.SerialNo;
			array[1].Value = model.Image;
			array[2].Value = model.Name;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060000EC RID: 236 RVA: 0x0000E028 File Offset: 0x0000C228
		public bool Update(wpsl_good_images model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update wpsl_good_images set ");
			stringBuilder.Append("SerialNo=@SerialNo,");
			stringBuilder.Append("Image=@Image,");
			stringBuilder.Append("Name=@Name");
			stringBuilder.Append(" where SerialNo=@SerialNo");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@SerialNo", SqlDbType.NVarChar, 50),
				new SqlParameter("@Image", SqlDbType.NVarChar, 1000),
				new SqlParameter("@Name", SqlDbType.NVarChar, 50)
			};
			array[0].Value = model.SerialNo;
			array[1].Value = model.Image;
			array[2].Value = model.Name;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060000ED RID: 237 RVA: 0x0000E0F8 File Offset: 0x0000C2F8
		public bool Delete(string SerialNo)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from wpsl_good_images ");
			stringBuilder.Append(" where SerialNo=@SerialNo");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@SerialNo", SqlDbType.NVarChar, 50)
			};
			array[0].Value = SerialNo;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060000EE RID: 238 RVA: 0x0000E15C File Offset: 0x0000C35C
		public wpsl_good_images GetModel(string SerialNo)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 SerialNo,Image,Name from wpsl_good_images ");
			stringBuilder.Append(" where SerialNo=@SerialNo");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@SerialNo", SqlDbType.NVarChar, 50)
			};
			array[0].Value = SerialNo;
			new wpsl_good_images();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			return null;
		}

		// Token: 0x060000EF RID: 239 RVA: 0x0000E1F8 File Offset: 0x0000C3F8
		public wpsl_good_images DataRowToModel(DataRow row)
		{
			wpsl_good_images wpsl_good_images = new wpsl_good_images();
			if (row != null)
			{
				if (row["SerialNo"] != null)
				{
					wpsl_good_images.SerialNo = row["SerialNo"].ToString();
				}
				if (row["Image"] != null)
				{
					wpsl_good_images.Image = row["Image"].ToString();
				}
				if (row["Name"] != null)
				{
					wpsl_good_images.Name = row["Name"].ToString();
				}
			}
			return wpsl_good_images;
		}

		// Token: 0x060000F0 RID: 240 RVA: 0x0000E278 File Offset: 0x0000C478
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select SerialNo,Image,Name ");
			stringBuilder.Append(" FROM wpsl_good_images ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060000F1 RID: 241 RVA: 0x0000E2D4 File Offset: 0x0000C4D4
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" SerialNo,Image,Name ");
			stringBuilder.Append(" FROM wpsl_good_images ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder + "desc");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060000F2 RID: 242 RVA: 0x0000E370 File Offset: 0x0000C570
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM wpsl_good_images ");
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

		// Token: 0x060000F3 RID: 243 RVA: 0x0000E3CC File Offset: 0x0000C5CC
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
			stringBuilder.Append(")AS Row, T.*  from wpsl_good_images T ");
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
