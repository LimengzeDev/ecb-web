using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ECB.API.Common;
using ECB.API.Model;

namespace ECB.API.BLL
{
	// Token: 0x02000086 RID: 134
	public class wpsl_goods
	{
		// Token: 0x060008B1 RID: 2225 RVA: 0x0009252C File Offset: 0x0009072C
		public bool Exists(string Name, int ColumnId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from wpsl_goods");
			stringBuilder.Append(" where Name=@Name and ColumnId=@ColumnId");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Name", SqlDbType.NVarChar, 150),
				new SqlParameter("@ColumnId", SqlDbType.Int)
			};
			array[0].Value = Name;
			array[1].Value = ColumnId;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x060008B2 RID: 2226 RVA: 0x000925B0 File Offset: 0x000907B0
		public bool Add(wpsl_goods model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into wpsl_goods(");
			stringBuilder.Append("SerialNo,Name,TypeId,BrandId,Unit,Description,Creator,CreateTime,LastEditor,LastEditTime,ColumnId,ColumnPath)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@SerialNo,@Name,@TypeId,@BrandId,@Unit,@Description,@Creator,@CreateTime,@LastEditor,@LastEditTime,@ColumnId,@ColumnPath)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@SerialNo", SqlDbType.NVarChar, 50),
				new SqlParameter("@Name", SqlDbType.NVarChar, 150),
				new SqlParameter("@TypeId", SqlDbType.Int, 4),
				new SqlParameter("@BrandId", SqlDbType.Int, 4),
				new SqlParameter("@Unit", SqlDbType.NVarChar, 20),
				new SqlParameter("@Description", SqlDbType.NVarChar, 200),
				new SqlParameter("@Creator", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@LastEditor", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@LastEditTime", SqlDbType.DateTime),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500)
			};
			array[0].Value = model.SerialNo;
			array[1].Value = model.Name;
			array[2].Value = model.TypeId;
			array[3].Value = model.BrandId;
			array[4].Value = model.Unit;
			array[5].Value = model.Description;
			array[6].Value = Guid.NewGuid();
			array[7].Value = model.CreateTime;
			array[8].Value = Guid.NewGuid();
			array[9].Value = model.LastEditTime;
			array[10].Value = model.ColumnId;
			array[11].Value = model.ColumnPath;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060008B3 RID: 2227 RVA: 0x000927D8 File Offset: 0x000909D8
		public bool Update(wpsl_goods model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update wpsl_goods set ");
			stringBuilder.Append("Name=@Name,");
			stringBuilder.Append("TypeId=@TypeId,");
			stringBuilder.Append("BrandId=@BrandId,");
			stringBuilder.Append("Unit=@Unit,");
			stringBuilder.Append("Description=@Description,");
			stringBuilder.Append("Creator=@Creator,");
			stringBuilder.Append("CreateTime=@CreateTime,");
			stringBuilder.Append("LastEditor=@LastEditor,");
			stringBuilder.Append("LastEditTime=@LastEditTime,");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath");
			stringBuilder.Append(" where SerialNo=@SerialNo ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Name", SqlDbType.NVarChar, 150),
				new SqlParameter("@TypeId", SqlDbType.Int, 4),
				new SqlParameter("@BrandId", SqlDbType.Int, 4),
				new SqlParameter("@Unit", SqlDbType.NVarChar, 20),
				new SqlParameter("@Description", SqlDbType.NVarChar, 200),
				new SqlParameter("@Creator", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@LastEditor", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@LastEditTime", SqlDbType.DateTime),
				new SqlParameter("@SerialNo", SqlDbType.NVarChar, 50),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500)
			};
			array[0].Value = model.Name;
			array[1].Value = model.TypeId;
			array[2].Value = model.BrandId;
			array[3].Value = model.Unit;
			array[4].Value = model.Description;
			array[5].Value = model.Creator;
			array[6].Value = model.CreateTime;
			array[7].Value = model.LastEditor;
			array[8].Value = model.LastEditTime;
			array[9].Value = model.SerialNo;
			array[10].Value = model.ColumnId;
			array[11].Value = model.ColumnPath;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060008B4 RID: 2228 RVA: 0x00092A6C File Offset: 0x00090C6C
		public bool Delete(string SerialNo)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from wpsl_goods ");
			stringBuilder.Append(" where SerialNo=@SerialNo ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@SerialNo", SqlDbType.NVarChar, 50)
			};
			array[0].Value = SerialNo;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060008B5 RID: 2229 RVA: 0x00092AE8 File Offset: 0x00090CE8
		public bool DeleteList(string SerialNolist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from wpsl_goods ");
			stringBuilder.Append(" where SerialNo in (" + SerialNolist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x060008B6 RID: 2230 RVA: 0x00092B44 File Offset: 0x00090D44
		public wpsl_goods GetModel(string SerialNo)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 SerialNo,Name,TypeId,BrandId,Unit,Description,Creator,CreateTime,LastEditor,LastEditTime,ColumnId,ColumnPath from wpsl_goods ");
			stringBuilder.Append(" where SerialNo=@SerialNo ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@SerialNo", SqlDbType.NVarChar, 50)
			};
			array[0].Value = SerialNo;
			wpsl_goods wpsl_goods = new wpsl_goods();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			wpsl_goods result;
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

		// Token: 0x060008B7 RID: 2231 RVA: 0x00092BF8 File Offset: 0x00090DF8
		public wpsl_goods DataRowToModel(DataRow row)
		{
			wpsl_goods wpsl_goods = new wpsl_goods();
			if (row != null)
			{
				if (row["SerialNo"] != null)
				{
					wpsl_goods.SerialNo = row["SerialNo"].ToString();
				}
				if (row["Name"] != null)
				{
					wpsl_goods.Name = row["Name"].ToString();
				}
				if (row["TypeId"] != null && row["TypeId"].ToString() != "")
				{
					wpsl_goods.TypeId = new int?(int.Parse(row["TypeId"].ToString()));
				}
				if (row["BrandId"] != null && row["BrandId"].ToString() != "")
				{
					wpsl_goods.BrandId = new int?(int.Parse(row["BrandId"].ToString()));
				}
				if (row["Unit"] != null)
				{
					wpsl_goods.Unit = row["Unit"].ToString();
				}
				if (row["Description"] != null)
				{
					wpsl_goods.Description = row["Description"].ToString();
				}
				if (row["Creator"] != null && row["Creator"].ToString() != "")
				{
					wpsl_goods.Creator = new Guid(row["Creator"].ToString());
				}
				if (row["CreateTime"] != null && row["CreateTime"].ToString() != "")
				{
					wpsl_goods.CreateTime = new DateTime?(DateTime.Parse(row["CreateTime"].ToString()));
				}
				if (row["LastEditor"] != null && row["LastEditor"].ToString() != "")
				{
					wpsl_goods.LastEditor = new Guid(row["LastEditor"].ToString());
				}
				if (row["LastEditTime"] != null && row["LastEditTime"].ToString() != "")
				{
					wpsl_goods.LastEditTime = new DateTime?(DateTime.Parse(row["LastEditTime"].ToString()));
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					wpsl_goods.ColumnId = int.Parse(row["ColumnId"].ToString());
				}
				if (row["ColumnPath"] != null && row["ColumnPath"].ToString() != "")
				{
					wpsl_goods.ColumnPath = row["ColumnPath"].ToString();
				}
			}
			return wpsl_goods;
		}

		// Token: 0x060008B8 RID: 2232 RVA: 0x00092F5C File Offset: 0x0009115C
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select SerialNo,Name,TypeId,BrandId,Unit,Description,Creator,CreateTime,LastEditor,LastEditTime,ColumnId,ColumnPath ");
			stringBuilder.Append(" FROM wpsl_goods ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060008B9 RID: 2233 RVA: 0x00092FC4 File Offset: 0x000911C4
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" SerialNo,Name,TypeId,BrandId,Unit,Description,Creator,CreateTime,LastEditor,LastEditTime,ColumnId,ColumnPath  ");
			stringBuilder.Append(" FROM wpsl_goods ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060008BA RID: 2234 RVA: 0x00093070 File Offset: 0x00091270
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM wpsl_goods ");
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

		// Token: 0x060008BB RID: 2235 RVA: 0x000930E4 File Offset: 0x000912E4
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
				stringBuilder.Append("order by T.SerialNo desc");
			}
			stringBuilder.Append(")AS Row, T.*  from wpsl_goods T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060008BC RID: 2236 RVA: 0x000931A8 File Offset: 0x000913A8
		public bool Exists(string SerialNo, string Name, int ColumnId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from wpsl_goods");
			stringBuilder.Append(" where Name=@Name and SerialNo!=@SerialNo and ColumnId=@ColumnId");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@SerialNo", SqlDbType.NVarChar, 50),
				new SqlParameter("@Name", SqlDbType.NVarChar, 150),
				new SqlParameter("@ColumnId", SqlDbType.Int)
			};
			array[0].Value = SerialNo;
			array[1].Value = Name;
			array[2].Value = ColumnId;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x060008BD RID: 2237 RVA: 0x00093244 File Offset: 0x00091444
		public string getGoodsSerialNo()
		{
			string result = "";
			DateTime today = DateTime.Today;
			string str = string.Format("{0:yyyyMMdd}", today);
			DataTable dataTable = new wpsl_goods().GetList(" SerialNo like '%" + str + "%' order by SerialNo desc").Tables[0];
			if (dataTable != null && dataTable.Rows.Count > 0)
			{
				int num = 0;
				foreach (object obj in dataTable.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					if (num >= 1)
					{
						break;
					}
					if (!string.IsNullOrEmpty(dataRow["SerialNo"].ToString()))
					{
						string text = dataRow["SerialNo"].ToString().Substring(10, 4);
						text = "WP" + str + (int.Parse(text) + 1).ToString();
						result = text;
						num++;
					}
				}
			}
			else
			{
				result = "WP" + str + "1001";
			}
			return result;
		}
	}
}
