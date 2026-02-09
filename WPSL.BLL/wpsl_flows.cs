using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using WPSL.Common;
using WPSL.Model;
using YunEdu.DBUtility;

namespace WPSL.BLL
{
	// Token: 0x0200000A RID: 10
	public class wpsl_flows
	{
		// Token: 0x06000076 RID: 118 RVA: 0x0000897C File Offset: 0x00006B7C
		public bool Exists(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from wpsl_flows");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000077 RID: 119 RVA: 0x000089DC File Offset: 0x00006BDC
		public bool Add(wpsl_flows model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into wpsl_flows(");
			stringBuilder.Append("Id,ColumnId,ColumnPath,Name,TypeCode,IsEnable,CreateTime,LastEditor)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@Id,@ColumnId,@ColumnPath,@Name,@TypeCode,@IsEnable,@CreateTime,@LastEditor)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
				new SqlParameter("@Name", SqlDbType.NVarChar, 100),
				new SqlParameter("@TypeCode", SqlDbType.Int, 4),
				new SqlParameter("@IsEnable", SqlDbType.Bit, 1),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@LastEditor", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.Id;
			array[1].Value = model.ColumnId;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.Name;
			array[4].Value = model.TypeCode;
			array[5].Value = model.IsEnable;
			array[6].Value = model.CreateTime;
			array[7].Value = model.LastEditor;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000078 RID: 120 RVA: 0x00008B50 File Offset: 0x00006D50
		public bool Update(wpsl_flows model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update wpsl_flows set ");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("Name=@Name,");
			stringBuilder.Append("TypeCode=@TypeCode,");
			stringBuilder.Append("IsEnable=@IsEnable,");
			stringBuilder.Append("CreateTime=@CreateTime,");
			stringBuilder.Append("LastEditor=@LastEditor");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
				new SqlParameter("@Name", SqlDbType.NVarChar, 100),
				new SqlParameter("@TypeCode", SqlDbType.Int, 4),
				new SqlParameter("@IsEnable", SqlDbType.Bit, 1),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@LastEditor", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.ColumnId;
			array[1].Value = model.ColumnPath;
			array[2].Value = model.Name;
			array[3].Value = model.TypeCode;
			array[4].Value = model.IsEnable;
			array[5].Value = model.CreateTime;
			array[6].Value = model.LastEditor;
			array[7].Value = model.Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000079 RID: 121 RVA: 0x00008D00 File Offset: 0x00006F00
		public bool Delete(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from wpsl_flows ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600007A RID: 122 RVA: 0x00008D68 File Offset: 0x00006F68
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from wpsl_flows ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x0600007B RID: 123 RVA: 0x00008DB4 File Offset: 0x00006FB4
		public wpsl_flows GetModel(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,ColumnId,ColumnPath,Name,TypeCode,IsEnable,CreateTime,LastEditor from wpsl_flows ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			new wpsl_flows();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			return null;
		}

		// Token: 0x0600007C RID: 124 RVA: 0x00008E54 File Offset: 0x00007054
		public wpsl_flows DataRowToModel(DataRow row)
		{
			wpsl_flows wpsl_flows = new wpsl_flows();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					wpsl_flows.Id = new Guid(row["Id"].ToString());
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					wpsl_flows.ColumnId = int.Parse(row["ColumnId"].ToString());
				}
				if (row["ColumnPath"] != null)
				{
					wpsl_flows.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["Name"] != null)
				{
					wpsl_flows.Name = row["Name"].ToString();
				}
				if (row["TypeCode"] != null && row["TypeCode"].ToString() != "")
				{
					wpsl_flows.TypeCode = new int?(int.Parse(row["TypeCode"].ToString()));
				}
				if (row["IsEnable"] != null && row["IsEnable"].ToString() != "")
				{
					if (row["IsEnable"].ToString() == "1" || row["IsEnable"].ToString().ToLower() == "true")
					{
						wpsl_flows.IsEnable = true;
					}
					else
					{
						wpsl_flows.IsEnable = false;
					}
				}
				if (row["CreateTime"] != null && row["CreateTime"].ToString() != "")
				{
					wpsl_flows.CreateTime = new DateTime?(DateTime.Parse(row["CreateTime"].ToString()));
				}
				if (row["LastEditor"] != null && row["LastEditor"].ToString() != "")
				{
					wpsl_flows.LastEditor = new Guid(row["LastEditor"].ToString());
				}
			}
			return wpsl_flows;
		}

		// Token: 0x0600007D RID: 125 RVA: 0x00009088 File Offset: 0x00007288
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,ColumnId,ColumnPath,Name,TypeCode,IsEnable,CreateTime,LastEditor ");
			stringBuilder.Append(" FROM wpsl_flows ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600007E RID: 126 RVA: 0x000090E4 File Offset: 0x000072E4
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,ColumnId,ColumnPath,Name,TypeCode,IsEnable,CreateTime,LastEditor ");
			stringBuilder.Append(" FROM wpsl_flows ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600007F RID: 127 RVA: 0x0000917C File Offset: 0x0000737C
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM wpsl_flows ");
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

		// Token: 0x06000080 RID: 128 RVA: 0x000091D8 File Offset: 0x000073D8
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
			stringBuilder.Append(")AS Row, T.*  from wpsl_flows T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000081 RID: 129 RVA: 0x0000928C File Offset: 0x0000748C
		public bool StopFlows(int ColumnId, int TypeCode)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("update wpsl_flows set IsEnable=0 where ColumnId=@ColumnId AND TypeCode=@TypeCode;");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@TypeCode", SqlDbType.Int, 4)
			};
			array[0].Value = ColumnId;
			array[1].Value = TypeCode;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000082 RID: 130 RVA: 0x00009304 File Offset: 0x00007504
		public bool DeleteAllByFlowId(Guid FlowId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("delete from wpsl_flows where Id=@FlowId;");
			stringBuilder.AppendLine("delete FROM wpsl_flow_detail where FlowId=@FlowId;");
			stringBuilder.AppendLine("delete FROM wpsl_flow_checker where FlowId=@FlowId;");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@FlowId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = FlowId;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000083 RID: 131 RVA: 0x00009378 File Offset: 0x00007578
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
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000084 RID: 132 RVA: 0x000093FC File Offset: 0x000075FC
		public wpsl_flows GetModel(int columnId, CommonEnum.TypeCode typeCode)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,ColumnId,ColumnPath,Name,TypeCode,IsEnable,CreateTime,LastEditor from wpsl_flows ");
			stringBuilder.Append(" where ColumnId=@ColumnId and TypeCode=@TypeCode and IsEnable=1 ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@TypeCode", SqlDbType.Int, 4)
			};
			array[0].Value = columnId;
			array[1].Value = (int)typeCode;
			new wpsl_flows();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			return null;
		}
	}
}
