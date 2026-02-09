using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using OA.Model;
using YunEdu.DBUtility;

namespace OA.BLL
{
	// Token: 0x02000047 RID: 71
	public class OA_MailReceive
	{
		// Token: 0x060003BC RID: 956 RVA: 0x0003E440 File Offset: 0x0003C640
		public bool Exists(int ReceiveId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from OA_MailReceive");
			stringBuilder.Append(" where ReceiveId=@ReceiveId");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ReceiveId", SqlDbType.Int, 4)
			};
			array[0].Value = ReceiveId;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x060003BD RID: 957 RVA: 0x0003E4A0 File Offset: 0x0003C6A0
		public int Add(OA_MailReceive model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into OA_MailReceive(");
			stringBuilder.Append("MailID,ReceiverID,DeptID,ColumnID,ColumnPath,IsRead,ReadTime,IsDelete,MailType,IsReceipt,ReceiptTime,ReceiptSummary)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@MailID,@ReceiverID,@DeptID,@ColumnID,@ColumnPath,@IsRead,@ReadTime,@IsDelete,@MailType,@IsReceipt,@ReceiptTime,@ReceiptSummary)");
			stringBuilder.Append(";select @@IDENTITY");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@MailID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ReceiverID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@DeptID", SqlDbType.Int, 4),
				new SqlParameter("@ColumnID", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@IsRead", SqlDbType.Bit, 1),
				new SqlParameter("@ReadTime", SqlDbType.DateTime),
				new SqlParameter("@IsDelete", SqlDbType.Bit, 1),
				new SqlParameter("@MailType", SqlDbType.Int, 4),
				new SqlParameter("@IsReceipt", SqlDbType.Bit, 1),
				new SqlParameter("@ReceiptTime", SqlDbType.DateTime),
				new SqlParameter("@ReceiptSummary", SqlDbType.NVarChar, 150)
			};
			array[0].Value = model.MailID;
			array[1].Value = model.ReceiverID;
			array[2].Value = model.DeptID;
			array[3].Value = model.ColumnID;
			array[4].Value = model.ColumnPath;
			array[5].Value = model.IsRead;
			array[6].Value = model.ReadTime;
			array[7].Value = model.IsDelete;
			array[8].Value = model.MailType;
			array[9].Value = model.IsReceipt;
			array[10].Value = model.ReceiptTime;
			array[11].Value = model.ReceiptSummary;
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), array, null);
			if (single == null)
			{
				return 0;
			}
			return Convert.ToInt32(single);
		}

		// Token: 0x060003BE RID: 958 RVA: 0x0003E6B0 File Offset: 0x0003C8B0
		public bool Update(OA_MailReceive model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update OA_MailReceive set ");
			stringBuilder.Append("MailID=@MailID,");
			stringBuilder.Append("ReceiverID=@ReceiverID,");
			stringBuilder.Append("DeptID=@DeptID,");
			stringBuilder.Append("ColumnID=@ColumnID,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("IsRead=@IsRead,");
			stringBuilder.Append("ReadTime=@ReadTime,");
			stringBuilder.Append("IsDelete=@IsDelete,");
			stringBuilder.Append("MailType=@MailType,");
			stringBuilder.Append("IsReceipt=@IsReceipt,");
			stringBuilder.Append("ReceiptTime=@ReceiptTime,");
			stringBuilder.Append("ReceiptSummary=@ReceiptSummary");
			stringBuilder.Append(" where ReceiveId=@ReceiveId");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@MailID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ReceiverID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@DeptID", SqlDbType.Int, 4),
				new SqlParameter("@ColumnID", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@IsRead", SqlDbType.Bit, 1),
				new SqlParameter("@ReadTime", SqlDbType.DateTime),
				new SqlParameter("@IsDelete", SqlDbType.Bit, 1),
				new SqlParameter("@MailType", SqlDbType.Int, 4),
				new SqlParameter("@IsReceipt", SqlDbType.Bit, 1),
				new SqlParameter("@ReceiptTime", SqlDbType.DateTime),
				new SqlParameter("@ReceiptSummary", SqlDbType.NVarChar, 150),
				new SqlParameter("@ReceiveId", SqlDbType.Int, 4)
			};
			array[0].Value = model.MailID;
			array[1].Value = model.ReceiverID;
			array[2].Value = model.DeptID;
			array[3].Value = model.ColumnID;
			array[4].Value = model.ColumnPath;
			array[5].Value = model.IsRead;
			array[6].Value = model.ReadTime;
			array[7].Value = model.IsDelete;
			array[8].Value = model.MailType;
			array[9].Value = model.IsReceipt;
			array[10].Value = model.ReceiptTime;
			array[11].Value = model.ReceiptSummary;
			array[12].Value = model.ReceiveId;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060003BF RID: 959 RVA: 0x0003E94C File Offset: 0x0003CB4C
		public bool Delete(int ReceiveId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from OA_MailReceive ");
			stringBuilder.Append(" where ReceiveId=@ReceiveId");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ReceiveId", SqlDbType.Int, 4)
			};
			array[0].Value = ReceiveId;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060003C0 RID: 960 RVA: 0x0003E9B4 File Offset: 0x0003CBB4
		public bool DeleteList(string ReceiveIdlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from OA_MailReceive ");
			stringBuilder.Append(" where ReceiveId in (" + ReceiveIdlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x060003C1 RID: 961 RVA: 0x0003EA00 File Offset: 0x0003CC00
		public OA_MailReceive GetModel(int ReceiveId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 ReceiveId,MailID,ReceiverID,DeptID,ColumnID,ColumnPath,IsRead,ReadTime,IsDelete,MailType,IsReceipt,ReceiptTime,ReceiptSummary from OA_MailReceive ");
			stringBuilder.Append(" where ReceiveId=@ReceiveId");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ReceiveId", SqlDbType.Int, 4)
			};
			array[0].Value = ReceiveId;
			new OA_MailReceive();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			return null;
		}

		// Token: 0x060003C2 RID: 962 RVA: 0x0003EAA0 File Offset: 0x0003CCA0
		public OA_MailReceive DataRowToModel(DataRow row)
		{
			OA_MailReceive oa_MailReceive = new OA_MailReceive();
			if (row != null)
			{
				if (row["ReceiveId"] != null && row["ReceiveId"].ToString() != "")
				{
					oa_MailReceive.ReceiveId = int.Parse(row["ReceiveId"].ToString());
				}
				if (row["MailID"] != null && row["MailID"].ToString() != "")
				{
					oa_MailReceive.MailID = new Guid(row["MailID"].ToString());
				}
				if (row["ReceiverID"] != null && row["ReceiverID"].ToString() != "")
				{
					oa_MailReceive.ReceiverID = new Guid(row["ReceiverID"].ToString());
				}
				if (row["DeptID"] != null && row["DeptID"].ToString() != "")
				{
					oa_MailReceive.DeptID = new int?(int.Parse(row["DeptID"].ToString()));
				}
				if (row["ColumnID"] != null && row["ColumnID"].ToString() != "")
				{
					oa_MailReceive.ColumnID = new int?(int.Parse(row["ColumnID"].ToString()));
				}
				if (row["ColumnPath"] != null)
				{
					oa_MailReceive.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["IsRead"] != null && row["IsRead"].ToString() != "")
				{
					if (row["IsRead"].ToString() == "1" || row["IsRead"].ToString().ToLower() == "true")
					{
						oa_MailReceive.IsRead = true;
					}
					else
					{
						oa_MailReceive.IsRead = false;
					}
				}
				if (row["ReadTime"] != null && row["ReadTime"].ToString() != "")
				{
					oa_MailReceive.ReadTime = new DateTime?(DateTime.Parse(row["ReadTime"].ToString()));
				}
				if (row["IsDelete"] != null && row["IsDelete"].ToString() != "")
				{
					if (row["IsDelete"].ToString() == "1" || row["IsDelete"].ToString().ToLower() == "true")
					{
						oa_MailReceive.IsDelete = true;
					}
					else
					{
						oa_MailReceive.IsDelete = false;
					}
				}
				if (row["MailType"] != null && row["MailType"].ToString() != "")
				{
					oa_MailReceive.MailType = new int?(int.Parse(row["MailType"].ToString()));
				}
				if (row["IsReceipt"] != null && row["IsReceipt"].ToString() != "")
				{
					if (row["IsReceipt"].ToString() == "1" || row["IsReceipt"].ToString().ToLower() == "true")
					{
						oa_MailReceive.IsReceipt = true;
					}
					else
					{
						oa_MailReceive.IsReceipt = false;
					}
				}
				if (row["ReceiptTime"] != null && row["ReceiptTime"].ToString() != "")
				{
					oa_MailReceive.ReceiptTime = new DateTime?(DateTime.Parse(row["ReceiptTime"].ToString()));
				}
				if (row["ReceiptSummary"] != null)
				{
					oa_MailReceive.ReceiptSummary = row["ReceiptSummary"].ToString();
				}
			}
			return oa_MailReceive;
		}

		// Token: 0x060003C3 RID: 963 RVA: 0x0003EE9C File Offset: 0x0003D09C
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ReceiveId,MailID,ReceiverID,DeptID,ColumnID,ColumnPath,IsRead,ReadTime,IsDelete,MailType,IsReceipt,ReceiptTime,ReceiptSummary ");
			stringBuilder.Append(" FROM OA_MailReceive ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060003C4 RID: 964 RVA: 0x0003EEF8 File Offset: 0x0003D0F8
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" ReceiveId,MailID,ReceiverID,DeptID,ColumnID,ColumnPath,IsRead,ReadTime,IsDelete,MailType,IsReceipt,ReceiptTime,ReceiptSummary ");
			stringBuilder.Append(" FROM OA_MailReceive ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060003C5 RID: 965 RVA: 0x0003EF90 File Offset: 0x0003D190
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM OA_MailReceive ");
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

		// Token: 0x060003C6 RID: 966 RVA: 0x0003EFEC File Offset: 0x0003D1EC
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
				stringBuilder.Append("order by T.ReceiveId desc");
			}
			stringBuilder.Append(")AS Row, T.*  from OA_MailReceive T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060003C7 RID: 967 RVA: 0x0003F0A0 File Offset: 0x0003D2A0
		public List<OA_MailReceive> GetModelList(string strWhere)
		{
			DataSet list = this.GetList(strWhere);
			return this.DataTableToList(list.Tables[0]);
		}

		// Token: 0x060003C8 RID: 968 RVA: 0x0003F0C8 File Offset: 0x0003D2C8
		public List<OA_MailReceive> DataTableToList(DataTable dt)
		{
			List<OA_MailReceive> list = new List<OA_MailReceive>();
			int count = dt.Rows.Count;
			if (count > 0)
			{
				for (int i = 0; i < count; i++)
				{
					OA_MailReceive oa_MailReceive = this.DataRowToModel(dt.Rows[i]);
					if (oa_MailReceive != null)
					{
						list.Add(oa_MailReceive);
					}
				}
			}
			return list;
		}

		// Token: 0x060003C9 RID: 969 RVA: 0x0003F118 File Offset: 0x0003D318
		public OA_MailReceive GetModelByMail(string mailId, string userId)
		{
			IList<OA_MailReceive> modelList = this.GetModelList(string.Concat(new string[]
			{
				"MailID='",
				mailId,
				"' and ReceiverID='",
				userId,
				"'"
			}));
			if (modelList.Count <= 0)
			{
				return null;
			}
			return modelList[0];
		}

		// Token: 0x060003CA RID: 970 RVA: 0x0003F16C File Offset: 0x0003D36C
		public bool Update(string strWhere, string ReceiveIdlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("UPDATE OA_MailReceive ");
			if (!string.IsNullOrEmpty(strWhere))
			{
				stringBuilder.Append(" SET " + strWhere);
			}
			stringBuilder.Append(" where ReceiveId in (" + ReceiveIdlist + ") ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x060003CB RID: 971 RVA: 0x0003F1D0 File Offset: 0x0003D3D0
		public bool Delete(Guid MailId)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@MailId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = MailId;
			string sqlstring = "DELETE FROM OA_MailReceive where MailID=@MailId";
			int num = DbHelperSQL.ExecuteSql(sqlstring, array, null);
			return num > 0;
		}
	}
}
