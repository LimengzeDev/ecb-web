using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using OA.Model;
using YunEdu.DBUtility;

namespace OA.BLL
{
	// Token: 0x02000019 RID: 25
	public class OA_Flow_NumRule
	{
		// Token: 0x06000120 RID: 288 RVA: 0x00012994 File Offset: 0x00010B94
		public bool Exists(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from OA_Flow_NumRule");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000121 RID: 289 RVA: 0x000129F4 File Offset: 0x00010BF4
		public bool Add(OA_Flow_NumRule model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into OA_Flow_NumRule(");
			stringBuilder.Append("Id,Datespan,Textspan,Addrule,Input,[Order],Joinchar)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@Id,@Datespan,@Textspan,@Addrule,@Input,@Order,@Joinchar)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Datespan", SqlDbType.NVarChar, 50),
				new SqlParameter("@Textspan", SqlDbType.NVarChar, 4),
				new SqlParameter("@Addrule", SqlDbType.NVarChar, 50),
				new SqlParameter("@Input", SqlDbType.NVarChar, 8),
				new SqlParameter("@Order", SqlDbType.NVarChar, 50),
				new SqlParameter("@Joinchar", SqlDbType.NVarChar, 1)
			};
			array[0].Value = (model.Id = Guid.NewGuid());
			array[1].Value = model.Datespan;
			array[2].Value = model.Textspan;
			array[3].Value = model.Addrule;
			array[4].Value = model.Input;
			array[5].Value = model.Order;
			array[6].Value = model.Joinchar;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000122 RID: 290 RVA: 0x00012B3C File Offset: 0x00010D3C
		public bool Update(OA_Flow_NumRule model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update OA_Flow_NumRule set ");
			stringBuilder.Append("Datespan=@Datespan,");
			stringBuilder.Append("Textspan=@Textspan,");
			stringBuilder.Append("Addrule=@Addrule,");
			stringBuilder.Append("Input=@Input,");
			stringBuilder.Append("[Order]=@Order,");
			stringBuilder.Append("Joinchar=@Joinchar");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Datespan", SqlDbType.NVarChar, 50),
				new SqlParameter("@Textspan", SqlDbType.NVarChar, 4),
				new SqlParameter("@Addrule", SqlDbType.NVarChar, 50),
				new SqlParameter("@Input", SqlDbType.NVarChar, 8),
				new SqlParameter("@Order", SqlDbType.NVarChar, 50),
				new SqlParameter("@Joinchar", SqlDbType.NVarChar, 1),
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.Datespan;
			array[1].Value = model.Textspan;
			array[2].Value = model.Addrule;
			array[3].Value = model.Input;
			array[4].Value = model.Order;
			array[5].Value = model.Joinchar;
			array[6].Value = model.Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000123 RID: 291 RVA: 0x00012CA8 File Offset: 0x00010EA8
		public bool Delete(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from OA_Flow_NumRule ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000124 RID: 292 RVA: 0x00012D10 File Offset: 0x00010F10
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from OA_Flow_NumRule ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000125 RID: 293 RVA: 0x00012D5C File Offset: 0x00010F5C
		public OA_Flow_NumRule GetModel(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,Datespan,Textspan,Addrule,Input,[Order],Joinchar from OA_Flow_NumRule ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			new OA_Flow_NumRule();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			return null;
		}

		// Token: 0x06000126 RID: 294 RVA: 0x00012DFC File Offset: 0x00010FFC
		public OA_Flow_NumRule DataRowToModel(DataRow row)
		{
			OA_Flow_NumRule oa_Flow_NumRule = new OA_Flow_NumRule();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					oa_Flow_NumRule.Id = new Guid(row["Id"].ToString());
				}
				if (row["Datespan"] != null)
				{
					oa_Flow_NumRule.Datespan = row["Datespan"].ToString();
				}
				if (row["Textspan"] != null)
				{
					oa_Flow_NumRule.Textspan = row["Textspan"].ToString();
				}
				if (row["Addrule"] != null)
				{
					oa_Flow_NumRule.Addrule = row["Addrule"].ToString();
				}
				if (row["Input"] != null)
				{
					oa_Flow_NumRule.Input = row["Input"].ToString();
				}
				if (row["Order"] != null)
				{
					oa_Flow_NumRule.Order = row["Order"].ToString();
				}
				if (row["Joinchar"] != null)
				{
					oa_Flow_NumRule.Joinchar = row["Joinchar"].ToString();
				}
			}
			return oa_Flow_NumRule;
		}

		// Token: 0x06000127 RID: 295 RVA: 0x00012F2C File Offset: 0x0001112C
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,Datespan,Textspan,Addrule,Input,[Order],Joinchar ");
			stringBuilder.Append(" FROM OA_Flow_NumRule ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000128 RID: 296 RVA: 0x00012F88 File Offset: 0x00011188
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,Datespan,Textspan,Addrule,Input,[Order],Joinchar ");
			stringBuilder.Append(" FROM OA_Flow_NumRule ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000129 RID: 297 RVA: 0x00013020 File Offset: 0x00011220
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM OA_Flow_NumRule ");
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

		// Token: 0x0600012A RID: 298 RVA: 0x0001307C File Offset: 0x0001127C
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
			stringBuilder.Append(")AS Row, T.*  from OA_Flow_NumRule T ");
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
