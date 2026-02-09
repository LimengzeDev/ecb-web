using System;
using System.Collections;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using OA.Model;
using YunEdu.DBUtility;

namespace OA.BLL
{
	// Token: 0x02000013 RID: 19
	public class OA_Flow
	{
		// Token: 0x060000CE RID: 206 RVA: 0x0000EC58 File Offset: 0x0000CE58
		public bool Exists(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from OA_Flow");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x060000CF RID: 207 RVA: 0x0000ECB8 File Offset: 0x0000CEB8
		public bool Add(OA_Flow model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into OA_Flow(");
			stringBuilder.Append("Id,CategoryId,FlowName,FlowDescription,FormDesign,Mode,Range,NumruleId,ColumnId,ColumnPath,LastEditor,LastEditTime)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@Id,@CategoryId,@FlowName,@FlowDescription,@FormDesign,@Mode,@Range,@NumruleId,@ColumnId,@ColumnPath,@LastEditor,@LastEditTime)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CategoryId", SqlDbType.NVarChar, 2),
				new SqlParameter("@FlowName", SqlDbType.NVarChar, 50),
				new SqlParameter("@FlowDescription", SqlDbType.NVarChar, 250),
				new SqlParameter("@FormDesign", SqlDbType.NVarChar, -1),
				new SqlParameter("@Mode", SqlDbType.Int, 4),
				new SqlParameter("@Range", SqlDbType.NVarChar, -1),
				new SqlParameter("@NumruleId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
				new SqlParameter("@LastEditor", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@LastEditTime", SqlDbType.DateTime)
			};
			array[0].Value = (model.Id = Guid.NewGuid());
			array[1].Value = model.CategoryId;
			array[2].Value = model.FlowName;
			array[3].Value = model.FlowDescription;
			array[4].Value = model.FormDesign;
			array[5].Value = model.Mode;
			array[6].Value = model.Range;
			array[7].Value = model.NumruleId;
			array[8].Value = model.ColumnId;
			array[9].Value = model.ColumnPath;
			array[10].Value = model.LastEditor;
			array[11].Value = model.LastEditTime;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060000D0 RID: 208 RVA: 0x0000EEB8 File Offset: 0x0000D0B8
		public bool Update(OA_Flow model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update OA_Flow set ");
			stringBuilder.Append("CategoryId=@CategoryId,");
			stringBuilder.Append("FlowName=@FlowName,");
			stringBuilder.Append("FlowDescription=@FlowDescription,");
			stringBuilder.Append("FormDesign=@FormDesign,");
			stringBuilder.Append("Mode=@Mode,");
			stringBuilder.Append("Range=@Range,");
			stringBuilder.Append("NumruleId=@NumruleId,");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("LastEditor=@LastEditor,");
			stringBuilder.Append("LastEditTime=@LastEditTime");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@CategoryId", SqlDbType.NVarChar, 2),
				new SqlParameter("@FlowName", SqlDbType.NVarChar, 50),
				new SqlParameter("@FlowDescription", SqlDbType.NVarChar, 250),
				new SqlParameter("@FormDesign", SqlDbType.NVarChar, -1),
				new SqlParameter("@Mode", SqlDbType.Int, 4),
				new SqlParameter("@Range", SqlDbType.NVarChar, -1),
				new SqlParameter("@NumruleId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
				new SqlParameter("@LastEditor", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@LastEditTime", SqlDbType.DateTime),
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.CategoryId;
			array[1].Value = model.FlowName;
			array[2].Value = model.FlowDescription;
			array[3].Value = model.FormDesign;
			array[4].Value = model.Mode;
			array[5].Value = model.Range;
			array[6].Value = model.NumruleId;
			array[7].Value = model.ColumnId;
			array[8].Value = model.ColumnPath;
			array[9].Value = model.LastEditor;
			array[10].Value = model.LastEditTime;
			array[11].Value = model.Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060000D1 RID: 209 RVA: 0x0000F11C File Offset: 0x0000D31C
		public bool Delete(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from OA_Flow ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060000D2 RID: 210 RVA: 0x0000F184 File Offset: 0x0000D384
		public bool DeleteFlow(Guid Id)
		{
			int num = DbHelperSQL.ExecuteSqlTran(new ArrayList
			{
				string.Format("DELETE from OA_Flow_CheckUser where FlowGroupId='{0}'", Id),
				string.Format("DELETE from OA_Flow where Id='{0}'", Id)
			}, null);
			return num > 0;
		}

		// Token: 0x060000D3 RID: 211 RVA: 0x0000F1D4 File Offset: 0x0000D3D4
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from OA_Flow ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x060000D4 RID: 212 RVA: 0x0000F220 File Offset: 0x0000D420
		public OA_Flow GetModel(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,CategoryId,FlowName,FlowDescription,FormDesign,Mode,Range,NumruleId,ColumnId,ColumnPath,LastEditor,LastEditTime from OA_Flow ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			new OA_Flow();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			return null;
		}

		// Token: 0x060000D5 RID: 213 RVA: 0x0000F2C0 File Offset: 0x0000D4C0
		public OA_Flow DataRowToModel(DataRow row)
		{
			OA_Flow oa_Flow = new OA_Flow();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					oa_Flow.Id = new Guid(row["Id"].ToString());
				}
				if (row["CategoryId"] != null)
				{
					oa_Flow.CategoryId = row["CategoryId"].ToString();
				}
				if (row["FlowName"] != null)
				{
					oa_Flow.FlowName = row["FlowName"].ToString();
				}
				if (row["FlowDescription"] != null)
				{
					oa_Flow.FlowDescription = row["FlowDescription"].ToString();
				}
				if (row["FormDesign"] != null)
				{
					oa_Flow.FormDesign = row["FormDesign"].ToString();
				}
				if (row["Mode"] != null && row["Mode"].ToString() != "")
				{
					oa_Flow.Mode = new int?(int.Parse(row["Mode"].ToString()));
				}
				if (row["Range"] != null)
				{
					oa_Flow.Range = row["Range"].ToString();
				}
				if (row["NumruleId"] != null && row["NumruleId"].ToString() != "")
				{
					oa_Flow.NumruleId = new Guid(row["NumruleId"].ToString());
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					oa_Flow.ColumnId = int.Parse(row["ColumnId"].ToString());
				}
				if (row["ColumnPath"] != null)
				{
					oa_Flow.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["LastEditor"] != null && row["LastEditor"].ToString() != "")
				{
					oa_Flow.LastEditor = new Guid(row["LastEditor"].ToString());
				}
				if (row["LastEditTime"] != null && row["LastEditTime"].ToString() != "")
				{
					oa_Flow.LastEditTime = (DateTime)row["LastEditTime"];
				}
			}
			return oa_Flow;
		}

		// Token: 0x060000D6 RID: 214 RVA: 0x0000F544 File Offset: 0x0000D744
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,CategoryId,FlowName,FlowDescription,FormDesign,Mode,Range,NumruleId,ColumnId,ColumnPath,LastEditor,LastEditTime ");
			stringBuilder.Append(" FROM OA_Flow ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060000D7 RID: 215 RVA: 0x0000F5A0 File Offset: 0x0000D7A0
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,CategoryId,FlowName,FlowDescription,FormDesign,Mode,Range,NumruleId,ColumnId,ColumnPath,LastEditor,LastEditTime ");
			stringBuilder.Append(" FROM OA_Flow ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060000D8 RID: 216 RVA: 0x0000F638 File Offset: 0x0000D838
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM OA_Flow ");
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

		// Token: 0x060000D9 RID: 217 RVA: 0x0000F694 File Offset: 0x0000D894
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
			stringBuilder.Append(")AS Row, T.*  from OA_Flow T ");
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
