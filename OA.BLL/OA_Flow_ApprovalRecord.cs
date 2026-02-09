using System;
using System.Collections;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using OA.Model;
using YunEdu.DBUtility;

namespace OA.BLL
{
	// Token: 0x02000015 RID: 21
	public class OA_Flow_ApprovalRecord
	{
		// Token: 0x060000E8 RID: 232 RVA: 0x00010258 File Offset: 0x0000E458
		public bool Exists(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from OA_Flow_ApprovalRecord");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x060000E9 RID: 233 RVA: 0x000102B8 File Offset: 0x0000E4B8
		public bool Add(OA_Flow_ApprovalRecord model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into OA_Flow_ApprovalRecord(");
			stringBuilder.Append("Id,CheckId,Reason,Checkresult,CheckTime,Status,Lasteditor,Flowcode)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@Id,@CheckId,@Reason,@Checkresult,@CheckTime,@Status,@Lasteditor,@Flowcode)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CheckId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Reason", SqlDbType.NVarChar, 200),
				new SqlParameter("@Checkresult", SqlDbType.Bit, 1),
				new SqlParameter("@CheckTime", SqlDbType.DateTime),
				new SqlParameter("@Status", SqlDbType.NVarChar, 3),
				new SqlParameter("@Lasteditor", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Flowcode", SqlDbType.NVarChar, 3)
			};
			array[0].Value = (model.Id = Guid.NewGuid());
			array[1].Value = model.CheckId;
			array[2].Value = model.Reason;
			array[3].Value = model.Checkresult;
			array[4].Value = model.CheckTime;
			array[5].Value = model.Status;
			array[6].Value = model.Lasteditor;
			array[7].Value = model.Flowcode;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060000EA RID: 234 RVA: 0x00010430 File Offset: 0x0000E630
		public bool Update(OA_Flow_ApprovalRecord model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update OA_Flow_ApprovalRecord set ");
			stringBuilder.Append("CheckId=@CheckId,");
			stringBuilder.Append("Reason=@Reason,");
			stringBuilder.Append("Checkresult=@Checkresult,");
			stringBuilder.Append("CheckTime=@CheckTime,");
			stringBuilder.Append("Status=@Status,");
			stringBuilder.Append("Lasteditor=@Lasteditor,");
			stringBuilder.Append("Flowcode=@Flowcode");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@CheckId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Reason", SqlDbType.NVarChar, 200),
				new SqlParameter("@Checkresult", SqlDbType.Bit, 1),
				new SqlParameter("@CheckTime", SqlDbType.DateTime),
				new SqlParameter("@Status", SqlDbType.NVarChar, 3),
				new SqlParameter("@Lasteditor", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Flowcode", SqlDbType.NVarChar, 3),
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.CheckId;
			array[1].Value = model.Reason;
			array[2].Value = model.Checkresult;
			array[3].Value = model.CheckTime;
			array[4].Value = model.Status;
			array[5].Value = model.Lasteditor;
			array[6].Value = model.Flowcode;
			array[7].Value = model.Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060000EB RID: 235 RVA: 0x000105DC File Offset: 0x0000E7DC
		public bool Delete(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from OA_Flow_ApprovalRecord ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060000EC RID: 236 RVA: 0x00010644 File Offset: 0x0000E844
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from OA_Flow_ApprovalRecord ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x060000ED RID: 237 RVA: 0x00010690 File Offset: 0x0000E890
		public OA_Flow_ApprovalRecord GetModel(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,CheckId,Reason,Checkresult,CheckTime,Status,Lasteditor,Flowcode from OA_Flow_ApprovalRecord ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			new OA_Flow_ApprovalRecord();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			return null;
		}

		// Token: 0x060000EE RID: 238 RVA: 0x00010730 File Offset: 0x0000E930
		public OA_Flow_ApprovalRecord DataRowToModel(DataRow row)
		{
			OA_Flow_ApprovalRecord oa_Flow_ApprovalRecord = new OA_Flow_ApprovalRecord();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					oa_Flow_ApprovalRecord.Id = new Guid(row["Id"].ToString());
				}
				if (row["CheckId"] != null && row["CheckId"].ToString() != "")
				{
					oa_Flow_ApprovalRecord.CheckId = new Guid(row["CheckId"].ToString());
				}
				if (row["Reason"] != null)
				{
					oa_Flow_ApprovalRecord.Reason = row["Reason"].ToString();
				}
				if (row["Checkresult"] != null && row["Checkresult"].ToString() != "")
				{
					if (row["Checkresult"].ToString() == "1" || row["Checkresult"].ToString().ToLower() == "true")
					{
						oa_Flow_ApprovalRecord.Checkresult = true;
					}
					else
					{
						oa_Flow_ApprovalRecord.Checkresult = false;
					}
				}
				if (row["CheckTime"] != null && row["CheckTime"].ToString() != "")
				{
					oa_Flow_ApprovalRecord.CheckTime = DateTime.Parse(row["CheckTime"].ToString());
				}
				if (row["Status"] != null)
				{
					oa_Flow_ApprovalRecord.Status = row["Status"].ToString();
				}
				if (row["Lasteditor"] != null && row["Lasteditor"].ToString() != "")
				{
					oa_Flow_ApprovalRecord.Lasteditor = new Guid(row["Lasteditor"].ToString());
				}
				if (row["Flowcode"] != null)
				{
					oa_Flow_ApprovalRecord.Flowcode = row["Flowcode"].ToString();
				}
			}
			return oa_Flow_ApprovalRecord;
		}

		// Token: 0x060000EF RID: 239 RVA: 0x0001093C File Offset: 0x0000EB3C
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,CheckId,Reason,Checkresult,CheckTime,Status,Lasteditor,Flowcode ");
			stringBuilder.Append(" FROM OA_Flow_ApprovalRecord ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060000F0 RID: 240 RVA: 0x00010998 File Offset: 0x0000EB98
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,CheckId,Reason,Checkresult,CheckTime,Status,Lasteditor,Flowcode ");
			stringBuilder.Append(" FROM OA_Flow_ApprovalRecord ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060000F1 RID: 241 RVA: 0x00010A30 File Offset: 0x0000EC30
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM OA_Flow_ApprovalRecord ");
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

		// Token: 0x060000F2 RID: 242 RVA: 0x00010A8C File Offset: 0x0000EC8C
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
			stringBuilder.Append(")AS Row, T.*  from OA_Flow_ApprovalRecord T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060000F3 RID: 243 RVA: 0x00010B40 File Offset: 0x0000ED40
		public bool DeleteApprovalRecord(Guid applyId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from OA_Flow_ApprovalRecord ");
			stringBuilder.Append(" where CheckId=@ApplyId ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ApplyId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = applyId;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060000F4 RID: 244 RVA: 0x00010BA8 File Offset: 0x0000EDA8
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
