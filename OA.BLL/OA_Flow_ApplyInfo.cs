using System;
using System.Collections;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using OA.Model;
using YunEdu.DBUtility;

namespace OA.BLL
{
	// Token: 0x02000014 RID: 20
	public class OA_Flow_ApplyInfo
	{
		// Token: 0x060000DB RID: 219 RVA: 0x0000F750 File Offset: 0x0000D950
		public bool Exists(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from OA_Flow_ApplyInfo");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x060000DC RID: 220 RVA: 0x0000F7B0 File Offset: 0x0000D9B0
		public bool Add(OA_Flow_ApplyInfo model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into OA_Flow_ApplyInfo(");
			stringBuilder.Append("Id,Appliler,Applytype,FormData,Applilertime,FlowGroupId,FlowCode,Status,ApplyNo,ColumnId,ColumnPath,IsSued)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@Id,@Appliler,@Applytype,@FormData,@Applilertime,@FlowGroupId,@FlowCode,@Status,@ApplyNo,@ColumnId,@ColumnPath,@IsSued)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Appliler", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Applytype", SqlDbType.NVarChar, 3),
				new SqlParameter("@FormData", SqlDbType.NVarChar, -1),
				new SqlParameter("@Applilertime", SqlDbType.DateTime),
				new SqlParameter("@FlowGroupId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@FlowCode", SqlDbType.NVarChar, 3),
				new SqlParameter("@Status", SqlDbType.NVarChar, 3),
				new SqlParameter("@ApplyNo", SqlDbType.NVarChar, 50),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
				new SqlParameter("@IsSued", SqlDbType.Int, 4)
			};
			array[0].Value = (model.Id = Guid.NewGuid());
			array[1].Value = model.Appliler;
			array[2].Value = model.Applytype;
			array[3].Value = model.FormData;
			array[4].Value = model.Applilertime;
			array[5].Value = model.FlowGroupId;
			array[6].Value = model.FlowCode;
			array[7].Value = model.Status;
			array[8].Value = model.ApplyNo;
			array[9].Value = model.ColumnId;
			array[10].Value = model.ColumnPath;
			array[11].Value = model.IsSued;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060000DD RID: 221 RVA: 0x0000F9AC File Offset: 0x0000DBAC
		public bool Update(OA_Flow_ApplyInfo model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update OA_Flow_ApplyInfo set ");
			stringBuilder.Append("Appliler=@Appliler,");
			stringBuilder.Append("Applytype=@Applytype,");
			stringBuilder.Append("FormData=@FormData,");
			stringBuilder.Append("Applilertime=@Applilertime,");
			stringBuilder.Append("FlowGroupId=@FlowGroupId,");
			stringBuilder.Append("FlowCode=@FlowCode,");
			stringBuilder.Append("Status=@Status,");
			stringBuilder.Append("ApplyNo=@ApplyNo,");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("IsSued=@IsSued");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Appliler", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Applytype", SqlDbType.NVarChar, 3),
				new SqlParameter("@FormData", SqlDbType.NVarChar, -1),
				new SqlParameter("@Applilertime", SqlDbType.DateTime),
				new SqlParameter("@FlowGroupId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@FlowCode", SqlDbType.NVarChar, 3),
				new SqlParameter("@Status", SqlDbType.NVarChar, 3),
				new SqlParameter("@ApplyNo", SqlDbType.NVarChar, 50),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
				new SqlParameter("@IsSued", SqlDbType.Int, 4),
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.Appliler;
			array[1].Value = model.Applytype;
			array[2].Value = model.FormData;
			array[3].Value = model.Applilertime;
			array[4].Value = model.FlowGroupId;
			array[5].Value = model.FlowCode;
			array[6].Value = model.Status;
			array[7].Value = model.ApplyNo;
			array[8].Value = model.ColumnId;
			array[9].Value = model.ColumnPath;
			array[10].Value = model.IsSued;
			array[11].Value = model.Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060000DE RID: 222 RVA: 0x0000FC0C File Offset: 0x0000DE0C
		public bool Delete(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from OA_Flow_ApplyInfo ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060000DF RID: 223 RVA: 0x0000FC74 File Offset: 0x0000DE74
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from OA_Flow_ApplyInfo ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x060000E0 RID: 224 RVA: 0x0000FCC0 File Offset: 0x0000DEC0
		public OA_Flow_ApplyInfo GetModel(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 * from OA_Flow_ApplyInfo ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			new OA_Flow_ApplyInfo();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			return null;
		}

		// Token: 0x060000E1 RID: 225 RVA: 0x0000FD60 File Offset: 0x0000DF60
		public OA_Flow_ApplyInfo DataRowToModel(DataRow row)
		{
			OA_Flow_ApplyInfo oa_Flow_ApplyInfo = new OA_Flow_ApplyInfo();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					oa_Flow_ApplyInfo.Id = new Guid(row["Id"].ToString());
				}
				if (row["Appliler"] != null && row["Appliler"].ToString() != "")
				{
					oa_Flow_ApplyInfo.Appliler = new Guid(row["Appliler"].ToString());
				}
				if (row["Applytype"] != null)
				{
					oa_Flow_ApplyInfo.Applytype = row["Applytype"].ToString();
				}
				if (row["FormData"] != null)
				{
					oa_Flow_ApplyInfo.FormData = row["FormData"].ToString();
				}
				if (row["Applilertime"] != null && row["Applilertime"].ToString() != "")
				{
					oa_Flow_ApplyInfo.Applilertime = DateTime.Parse(row["Applilertime"].ToString());
				}
				if (row["FlowGroupId"] != null && row["FlowGroupId"].ToString() != "")
				{
					oa_Flow_ApplyInfo.FlowGroupId = new Guid(row["FlowGroupId"].ToString());
				}
				if (row["FlowCode"] != null)
				{
					oa_Flow_ApplyInfo.FlowCode = row["FlowCode"].ToString();
				}
				if (row["Status"] != null)
				{
					oa_Flow_ApplyInfo.Status = row["Status"].ToString();
				}
				if (row["ApplyNo"] != null)
				{
					oa_Flow_ApplyInfo.ApplyNo = row["ApplyNo"].ToString();
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					oa_Flow_ApplyInfo.ColumnId = int.Parse(row["ColumnId"].ToString());
				}
				if (row["ColumnPath"] != null)
				{
					oa_Flow_ApplyInfo.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["IsSued"] != null && row["IsSued"].ToString() != "")
				{
					oa_Flow_ApplyInfo.IsSued = int.Parse(row["IsSued"].ToString());
				}
			}
			return oa_Flow_ApplyInfo;
		}

		// Token: 0x060000E2 RID: 226 RVA: 0x0000FFE4 File Offset: 0x0000E1E4
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select * ");
			stringBuilder.Append(" FROM OA_Flow_ApplyInfo ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060000E3 RID: 227 RVA: 0x00010040 File Offset: 0x0000E240
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" * ");
			stringBuilder.Append(" FROM OA_Flow_ApplyInfo ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060000E4 RID: 228 RVA: 0x000100D8 File Offset: 0x0000E2D8
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM OA_Flow_ApplyInfo ");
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

		// Token: 0x060000E5 RID: 229 RVA: 0x00010134 File Offset: 0x0000E334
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
			stringBuilder.Append(")AS Row, T.*  from OA_Flow_ApplyInfo T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060000E6 RID: 230 RVA: 0x000101E8 File Offset: 0x0000E3E8
		public bool DeleteApplyInfo(Guid Id)
		{
			int num = DbHelperSQL.ExecuteSqlTran(new ArrayList
			{
				string.Format("DELETE from OA_Flow_ApplyInfo where Id='{0}'", Id),
				string.Format("DELETE from OA_Flow_InApproval where applyId='{0}'", Id),
				string.Format("DELETE from OA_Flow_ApprovalRecord where CheckId='{0}'", Id)
			}, null);
			return num > 0;
		}
	}
}
