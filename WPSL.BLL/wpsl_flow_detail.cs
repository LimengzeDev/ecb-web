using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using WPSL.Model;
using YunEdu.DBUtility;

namespace WPSL.BLL
{
	// Token: 0x0200000C RID: 12
	public class wpsl_flow_detail
	{
		// Token: 0x06000095 RID: 149 RVA: 0x00009F44 File Offset: 0x00008144
		public bool Exists(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from wpsl_flow_detail");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000096 RID: 150 RVA: 0x00009FA4 File Offset: 0x000081A4
		public bool Add(wpsl_flow_detail model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into wpsl_flow_detail(");
			stringBuilder.Append("Id,ColumnId,ColumnPath,FlowId,FlowName,FlowCode,PriceLine,LastEditor,LastEditTime)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@Id,@ColumnId,@ColumnPath,@FlowId,@FlowName,@FlowCode,@PriceLine,@LastEditor,@LastEditTime)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
				new SqlParameter("@FlowId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@FlowName", SqlDbType.NVarChar, 100),
				new SqlParameter("@FlowCode", SqlDbType.NVarChar, 3),
				new SqlParameter("@PriceLine", SqlDbType.Decimal, 9),
				new SqlParameter("@LastEditor", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@LastEditTime", SqlDbType.DateTime)
			};
			array[0].Value = model.Id;
			array[1].Value = model.ColumnId;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.FlowId;
			array[4].Value = model.FlowName;
			array[5].Value = model.FlowCode;
			array[6].Value = model.PriceLine;
			array[7].Value = model.LastEditor;
			array[8].Value = model.LastEditTime;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000097 RID: 151 RVA: 0x0000A138 File Offset: 0x00008338
		public bool Update(wpsl_flow_detail model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update wpsl_flow_detail set ");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("FlowId=@FlowId,");
			stringBuilder.Append("FlowName=@FlowName,");
			stringBuilder.Append("FlowCode=@FlowCode,");
			stringBuilder.Append("PriceLine=@PriceLine,");
			stringBuilder.Append("LastEditor=@LastEditor,");
			stringBuilder.Append("LastEditTime=@LastEditTime");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
				new SqlParameter("@FlowId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@FlowName", SqlDbType.NVarChar, 100),
				new SqlParameter("@FlowCode", SqlDbType.NVarChar, 3),
				new SqlParameter("@PriceLine", SqlDbType.Decimal, 9),
				new SqlParameter("@LastEditor", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@LastEditTime", SqlDbType.DateTime),
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.ColumnId;
			array[1].Value = model.ColumnPath;
			array[2].Value = model.FlowId;
			array[3].Value = model.FlowName;
			array[4].Value = model.FlowCode;
			array[5].Value = model.PriceLine;
			array[6].Value = model.LastEditor;
			array[7].Value = model.LastEditTime;
			array[8].Value = model.Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000098 RID: 152 RVA: 0x0000A314 File Offset: 0x00008514
		public bool Delete(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from wpsl_flow_detail ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000099 RID: 153 RVA: 0x0000A37C File Offset: 0x0000857C
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from wpsl_flow_detail ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x0600009A RID: 154 RVA: 0x0000A3C8 File Offset: 0x000085C8
		public wpsl_flow_detail GetModel(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,ColumnId,ColumnPath,FlowId,FlowName,FlowCode,PriceLine,LastEditor,LastEditTime from wpsl_flow_detail ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			new wpsl_flow_detail();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			return null;
		}

		// Token: 0x0600009B RID: 155 RVA: 0x0000A468 File Offset: 0x00008668
		public wpsl_flow_detail DataRowToModel(DataRow row)
		{
			wpsl_flow_detail wpsl_flow_detail = new wpsl_flow_detail();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					wpsl_flow_detail.Id = new Guid(row["Id"].ToString());
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					wpsl_flow_detail.ColumnId = int.Parse(row["ColumnId"].ToString());
				}
				if (row["ColumnPath"] != null)
				{
					wpsl_flow_detail.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["FlowId"] != null && row["FlowId"].ToString() != "")
				{
					wpsl_flow_detail.FlowId = new Guid(row["FlowId"].ToString());
				}
				if (row["FlowName"] != null)
				{
					wpsl_flow_detail.FlowName = row["FlowName"].ToString();
				}
				if (row["FlowCode"] != null)
				{
					wpsl_flow_detail.FlowCode = row["FlowCode"].ToString();
				}
				if (row["PriceLine"] != null && row["PriceLine"].ToString() != "")
				{
					wpsl_flow_detail.PriceLine = new decimal?(decimal.Parse(row["PriceLine"].ToString()));
				}
				if (row["LastEditor"] != null && row["LastEditor"].ToString() != "")
				{
					wpsl_flow_detail.LastEditor = new Guid(row["LastEditor"].ToString());
				}
				if (row["LastEditTime"] != null && row["LastEditTime"].ToString() != "")
				{
					wpsl_flow_detail.LastEditTime = new DateTime?(DateTime.Parse(row["LastEditTime"].ToString()));
				}
			}
			return wpsl_flow_detail;
		}

		// Token: 0x0600009C RID: 156 RVA: 0x0000A690 File Offset: 0x00008890
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,ColumnId,ColumnPath,FlowId,FlowName,FlowCode,PriceLine,LastEditor,LastEditTime ");
			stringBuilder.Append(" FROM wpsl_flow_detail ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600009D RID: 157 RVA: 0x0000A6EC File Offset: 0x000088EC
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,ColumnId,ColumnPath,FlowId,FlowName,FlowCode,PriceLine,LastEditor,LastEditTime ");
			stringBuilder.Append(" FROM wpsl_flow_detail ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600009E RID: 158 RVA: 0x0000A784 File Offset: 0x00008984
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM wpsl_flow_detail ");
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

		// Token: 0x0600009F RID: 159 RVA: 0x0000A7E0 File Offset: 0x000089E0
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
			stringBuilder.Append(")AS Row, T.*  from wpsl_flow_detail T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060000A0 RID: 160 RVA: 0x0000A894 File Offset: 0x00008A94
		public int GetMaxFlowCode(Guid FlowId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ISNULL(MAX(FlowCode),200) ");
			stringBuilder.Append(" FROM wpsl_flow_detail ");
			stringBuilder.Append(" where FlowId='" + FlowId + "'AND SUBSTRING(FlowCode,1,1)=2");
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), null);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return int.Parse(dataSet.Tables[0].Rows[0][0].ToString());
			}
			return 200;
		}

		// Token: 0x060000A1 RID: 161 RVA: 0x0000A930 File Offset: 0x00008B30
		public wpsl_flow_detail GetFlow(int columnId, string typeCode)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SELECT top 1 b.* FROM dbo.wpsl_flows a RIGHT JOIN dbo.wpsl_flow_detail b ON a.ColumnId=b.ColumnId AND a.Id=b.FlowId ");
			stringBuilder.Append(" where a.ColumnId=@ColumnId and a.TypeCode=@TypeCode and a.IsEnable=1 order by b.FlowCode");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@TypeCode", SqlDbType.NVarChar, 1)
			};
			array[0].Value = columnId;
			array[1].Value = typeCode;
			new wpsl_flow_detail();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			return null;
		}

		// Token: 0x060000A2 RID: 162 RVA: 0x0000A9E8 File Offset: 0x00008BE8
		public wpsl_flow_detail GetFlow(int columnId, string typeCode, decimal priceTotal)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SELECT top 1 b.* FROM dbo.wpsl_flows a RIGHT JOIN dbo.wpsl_flow_detail b ON a.ColumnId=b.ColumnId AND a.Id=b.FlowId ");
			stringBuilder.Append(" where a.ColumnId=@ColumnId and a.TypeCode=@TypeCode and b.PriceLine>@PriceTotal and a.IsEnable=1 order by b.FlowCode");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@TypeCode", SqlDbType.NVarChar, 1),
				new SqlParameter("@PriceTotal", SqlDbType.Decimal, 9)
			};
			array[0].Value = columnId;
			array[1].Value = typeCode;
			array[2].Value = priceTotal;
			new wpsl_flow_detail();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			return null;
		}

		// Token: 0x060000A3 RID: 163 RVA: 0x0000AABC File Offset: 0x00008CBC
		public bool ExistsbyFlowIdCode(Guid FlowId, string FlowCode)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from wpsl_flow_detail");
			stringBuilder.Append(" where FlowId=@FlowId and FlowCode=@FlowCode ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@FlowId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@FlowCode", SqlDbType.NVarChar, 10)
			};
			array[0].Value = FlowId;
			array[1].Value = FlowCode;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x060000A4 RID: 164 RVA: 0x0000AB38 File Offset: 0x00008D38
		public wpsl_flow_detail GetModelByflowIdCode(Guid FlowId, string FlowCode)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,ColumnId,ColumnPath,FlowId,FlowName,FlowCode,PriceLine,LastEditor,LastEditTime from wpsl_flow_detail ");
			stringBuilder.Append(" where FlowId=@FlowId and FlowCode=@FlowCode ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@FlowId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@FlowCode", SqlDbType.NVarChar, 20)
			};
			array[0].Value = FlowId;
			array[1].Value = FlowCode;
			new wpsl_flow_detail();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			return null;
		}
	}
}
