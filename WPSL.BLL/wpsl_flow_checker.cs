using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using WPSL.Model;
using YunEdu.DBUtility;

namespace WPSL.BLL
{
	// Token: 0x0200000B RID: 11
	public class wpsl_flow_checker
	{
		// Token: 0x06000086 RID: 134 RVA: 0x000094C0 File Offset: 0x000076C0
		public bool Exists(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from wpsl_flow_checker");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000087 RID: 135 RVA: 0x00009520 File Offset: 0x00007720
		public bool Add(wpsl_flow_checker model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into wpsl_flow_checker(");
			stringBuilder.Append("Id,ColumnId,ColumnPath,CheckUserId,FlowId,FlowCode,LastEditor,LastEditTime)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@Id,@ColumnId,@ColumnPath,@CheckUserId,@FlowId,@FlowCode,@LastEditor,@LastEditTime)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
				new SqlParameter("@CheckUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@FlowId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@FlowCode", SqlDbType.NVarChar, 3),
				new SqlParameter("@LastEditor", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@LastEditTime", SqlDbType.DateTime)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.ColumnId;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.CheckUserId;
			array[4].Value = model.FlowId;
			array[5].Value = model.FlowCode;
			array[6].Value = model.LastEditor;
			array[7].Value = model.LastEditTime;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000088 RID: 136 RVA: 0x00009694 File Offset: 0x00007894
		public bool Update(wpsl_flow_checker model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update wpsl_flow_checker set ");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("CheckUserId=@CheckUserId,");
			stringBuilder.Append("FlowId=@FlowId,");
			stringBuilder.Append("FlowCode=@FlowCode,");
			stringBuilder.Append("LastEditor=@LastEditor,");
			stringBuilder.Append("LastEditTime=@LastEditTime");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
				new SqlParameter("@CheckUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@FlowId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@FlowCode", SqlDbType.NVarChar, 3),
				new SqlParameter("@LastEditor", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@LastEditTime", SqlDbType.DateTime),
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.ColumnId;
			array[1].Value = model.ColumnPath;
			array[2].Value = model.CheckUserId;
			array[3].Value = model.FlowId;
			array[4].Value = model.FlowCode;
			array[5].Value = model.LastEditor;
			array[6].Value = model.LastEditTime;
			array[7].Value = model.Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000089 RID: 137 RVA: 0x00009844 File Offset: 0x00007A44
		public bool Delete(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from wpsl_flow_checker ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600008A RID: 138 RVA: 0x000098AC File Offset: 0x00007AAC
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from wpsl_flow_checker ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x0600008B RID: 139 RVA: 0x000098F8 File Offset: 0x00007AF8
		public wpsl_flow_checker GetModel(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,ColumnId,ColumnPath,CheckUserId,FlowId,FlowCode,LastEditor,LastEditTime from wpsl_flow_checker ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			new wpsl_flow_checker();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			return null;
		}

		// Token: 0x0600008C RID: 140 RVA: 0x00009998 File Offset: 0x00007B98
		public wpsl_flow_checker DataRowToModel(DataRow row)
		{
			wpsl_flow_checker wpsl_flow_checker = new wpsl_flow_checker();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					wpsl_flow_checker.Id = new Guid(row["Id"].ToString());
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					wpsl_flow_checker.ColumnId = int.Parse(row["ColumnId"].ToString());
				}
				if (row["ColumnPath"] != null)
				{
					wpsl_flow_checker.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["CheckUserId"] != null && row["CheckUserId"].ToString() != "")
				{
					wpsl_flow_checker.CheckUserId = new Guid(row["CheckUserId"].ToString());
				}
				if (row["FlowId"] != null && row["FlowId"].ToString() != "")
				{
					wpsl_flow_checker.FlowId = new Guid(row["FlowId"].ToString());
				}
				if (row["FlowCode"] != null)
				{
					wpsl_flow_checker.FlowCode = row["FlowCode"].ToString();
				}
				if (row["LastEditor"] != null && row["LastEditor"].ToString() != "")
				{
					wpsl_flow_checker.LastEditor = new Guid(row["LastEditor"].ToString());
				}
				if (row["LastEditTime"] != null && row["LastEditTime"].ToString() != "")
				{
					wpsl_flow_checker.LastEditTime = new DateTime?(DateTime.Parse(row["LastEditTime"].ToString()));
				}
			}
			return wpsl_flow_checker;
		}

		// Token: 0x0600008D RID: 141 RVA: 0x00009B98 File Offset: 0x00007D98
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,ColumnId,ColumnPath,CheckUserId,FlowId,FlowCode,LastEditor,LastEditTime ");
			stringBuilder.Append(" FROM wpsl_flow_checker ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600008E RID: 142 RVA: 0x00009BF4 File Offset: 0x00007DF4
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,ColumnId,ColumnPath,CheckUserId,FlowId,FlowCode,LastEditor,LastEditTime ");
			stringBuilder.Append(" FROM wpsl_flow_checker ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600008F RID: 143 RVA: 0x00009C8C File Offset: 0x00007E8C
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM wpsl_flow_checker ");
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

		// Token: 0x06000090 RID: 144 RVA: 0x00009CE8 File Offset: 0x00007EE8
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
			stringBuilder.Append(")AS Row, T.*  from wpsl_flow_checker T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000091 RID: 145 RVA: 0x00009D9C File Offset: 0x00007F9C
		public bool Delete(Guid FlowId, string FlowCode)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from wpsl_flow_checker ");
			stringBuilder.Append(" where FlowId=@FlowId AND FlowCode=@FlowCode");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@FlowId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@FlowCode", SqlDbType.NVarChar, 3)
			};
			array[0].Value = FlowId;
			array[1].Value = FlowCode;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000092 RID: 146 RVA: 0x00009E20 File Offset: 0x00008020
		public bool ExistsbyFlowIdCode(Guid FlowId, string FlowCode, Guid CheckUserId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from wpsl_flow_checker");
			stringBuilder.Append(" where  FlowId=@FlowId AND FlowCode=@FlowCode AND CheckUserId=@CheckUserId ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@FlowId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@FlowCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@CheckUserId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = FlowId;
			array[1].Value = FlowCode;
			array[2].Value = CheckUserId;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000093 RID: 147 RVA: 0x00009EBC File Offset: 0x000080BC
		public DataSet GetdataList(Guid FlowId, string FlowCode)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select b.CName,c.UserName,a.* from wpsl_flow_checker a LEFT JOIN dbo.aspnet_Membership b ON a.CheckUserId=b.UserId LEFT JOIN dbo.aspnet_Users c ON a.CheckUserId=c.UserId");
			stringBuilder.Append(" where a.FlowId=@FlowId  AND a.FlowCode=@FlowCode");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@FlowId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@FlowCode", SqlDbType.NVarChar, 3)
			};
			array[0].Value = FlowId;
			array[1].Value = FlowCode;
			new wpsl_flow_checker();
			return DbHelperSQL.Query(stringBuilder.ToString(), array, null);
		}
	}
}
