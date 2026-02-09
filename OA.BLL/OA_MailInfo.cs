using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using OA.Model;
using YunEdu.DBUtility;

namespace OA.BLL
{
	// Token: 0x02000045 RID: 69
	public class OA_MailInfo
	{
		// Token: 0x060003A3 RID: 931 RVA: 0x0003CD70 File Offset: 0x0003AF70
		public bool Exists(Guid MailID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from OA_MailInfo");
			stringBuilder.Append(" where MailID=@MailID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@MailID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = MailID;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x060003A4 RID: 932 RVA: 0x0003CDD0 File Offset: 0x0003AFD0
		public bool Add(OA_MailInfo model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into OA_MailInfo(");
			stringBuilder.Append("MailID,ColumnID,ColumnPath,SenderID,SendTime,States,DeptID,MailTitle,MailContent,MailRank,IsFiles,IsDelete,IsDustbin,AllReceiverID,IsReceipt)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@MailID,@ColumnID,@ColumnPath,@SenderID,@SendTime,@States,@DeptID,@MailTitle,@MailContent,@MailRank,@IsFiles,@IsDelete,@IsDustbin,@AllReceiverID,@IsReceipt)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@MailID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnID", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@SenderID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SendTime", SqlDbType.DateTime),
				new SqlParameter("@States", SqlDbType.Int, 4),
				new SqlParameter("@DeptID", SqlDbType.Int, 4),
				new SqlParameter("@MailTitle", SqlDbType.NVarChar, 255),
				new SqlParameter("@MailContent", SqlDbType.NText),
				new SqlParameter("@MailRank", SqlDbType.Int, 4),
				new SqlParameter("@IsFiles", SqlDbType.Bit, 1),
				new SqlParameter("@IsDelete", SqlDbType.Bit, 1),
				new SqlParameter("@IsDustbin", SqlDbType.Bit, 1),
				new SqlParameter("@AllReceiverID", SqlDbType.NChar, 500),
				new SqlParameter("@IsReceipt", SqlDbType.Bit, 1)
			};
			array[0].Value = model.MailID;
			array[1].Value = model.ColumnID;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.SenderID;
			array[4].Value = model.SendTime;
			array[5].Value = model.States;
			array[6].Value = model.DeptID;
			array[7].Value = model.MailTitle;
			array[8].Value = model.MailContent;
			array[9].Value = model.MailRank;
			array[10].Value = model.IsFiles;
			array[11].Value = model.IsDelete;
			array[12].Value = model.IsDustbin;
			array[13].Value = model.AllReceiverID;
			array[14].Value = model.IsReceipt;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060003A5 RID: 933 RVA: 0x0003D038 File Offset: 0x0003B238
		public bool Update(OA_MailInfo model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update OA_MailInfo set ");
			stringBuilder.Append("ColumnID=@ColumnID,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("SenderID=@SenderID,");
			stringBuilder.Append("SendTime=@SendTime,");
			stringBuilder.Append("States=@States,");
			stringBuilder.Append("DeptID=@DeptID,");
			stringBuilder.Append("MailTitle=@MailTitle,");
			stringBuilder.Append("MailContent=@MailContent,");
			stringBuilder.Append("MailRank=@MailRank,");
			stringBuilder.Append("IsFiles=@IsFiles,");
			stringBuilder.Append("IsDelete=@IsDelete,");
			stringBuilder.Append("IsDustbin=@IsDustbin,");
			stringBuilder.Append("AllReceiverID=@AllReceiverID,");
			stringBuilder.Append("IsReceipt=@IsReceipt");
			stringBuilder.Append(" where MailID=@MailID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnID", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@SenderID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SendTime", SqlDbType.DateTime),
				new SqlParameter("@States", SqlDbType.Int, 4),
				new SqlParameter("@DeptID", SqlDbType.Int, 4),
				new SqlParameter("@MailTitle", SqlDbType.NVarChar, 255),
				new SqlParameter("@MailContent", SqlDbType.NText),
				new SqlParameter("@MailRank", SqlDbType.Int, 4),
				new SqlParameter("@IsFiles", SqlDbType.Bit, 1),
				new SqlParameter("@IsDelete", SqlDbType.Bit, 1),
				new SqlParameter("@IsDustbin", SqlDbType.Bit, 1),
				new SqlParameter("@AllReceiverID", SqlDbType.NChar, 500),
				new SqlParameter("@IsReceipt", SqlDbType.Bit, 1),
				new SqlParameter("@MailID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.ColumnID;
			array[1].Value = model.ColumnPath;
			array[2].Value = model.SenderID;
			array[3].Value = model.SendTime;
			array[4].Value = model.States;
			array[5].Value = model.DeptID;
			array[6].Value = model.MailTitle;
			array[7].Value = model.MailContent;
			array[8].Value = model.MailRank;
			array[9].Value = model.IsFiles;
			array[10].Value = model.IsDelete;
			array[11].Value = model.IsDustbin;
			array[12].Value = model.AllReceiverID;
			array[13].Value = model.IsReceipt;
			array[14].Value = model.MailID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060003A6 RID: 934 RVA: 0x0003D330 File Offset: 0x0003B530
		public bool Delete(Guid MailID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from OA_MailInfo ");
			stringBuilder.Append(" where MailID=@MailID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@MailID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = MailID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060003A7 RID: 935 RVA: 0x0003D398 File Offset: 0x0003B598
		public bool DeleteList(string MailIDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from OA_MailInfo ");
			stringBuilder.Append(" where MailID in (" + MailIDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x060003A8 RID: 936 RVA: 0x0003D3E4 File Offset: 0x0003B5E4
		public OA_MailInfo GetModel(Guid MailID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 MailID,ColumnID,ColumnPath,SenderID,SendTime,States,DeptID,MailTitle,MailContent,MailRank,IsFiles,IsDelete,IsDustbin,AllReceiverID,IsReceipt from OA_MailInfo ");
			stringBuilder.Append(" where MailID=@MailID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@MailID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = MailID;
			new OA_MailInfo();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			return null;
		}

		// Token: 0x060003A9 RID: 937 RVA: 0x0003D484 File Offset: 0x0003B684
		public OA_MailInfo DataRowToModel(DataRow row)
		{
			OA_MailInfo oa_MailInfo = new OA_MailInfo();
			if (row != null)
			{
				if (row["MailID"] != null && row["MailID"].ToString() != "")
				{
					oa_MailInfo.MailID = new Guid(row["MailID"].ToString());
				}
				if (row["ColumnID"] != null && row["ColumnID"].ToString() != "")
				{
					oa_MailInfo.ColumnID = new int?(int.Parse(row["ColumnID"].ToString()));
				}
				if (row["ColumnPath"] != null)
				{
					oa_MailInfo.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["SenderID"] != null && row["SenderID"].ToString() != "")
				{
					oa_MailInfo.SenderID = new Guid(row["SenderID"].ToString());
				}
				if (row["SendTime"] != null && row["SendTime"].ToString() != "")
				{
					oa_MailInfo.SendTime = new DateTime?(DateTime.Parse(row["SendTime"].ToString()));
				}
				if (row["States"] != null && row["States"].ToString() != "")
				{
					oa_MailInfo.States = new int?(int.Parse(row["States"].ToString()));
				}
				if (row["DeptID"] != null && row["DeptID"].ToString() != "")
				{
					oa_MailInfo.DeptID = new int?(int.Parse(row["DeptID"].ToString()));
				}
				if (row["MailTitle"] != null)
				{
					oa_MailInfo.MailTitle = row["MailTitle"].ToString();
				}
				if (row["MailContent"] != null)
				{
					oa_MailInfo.MailContent = row["MailContent"].ToString();
				}
				if (row["MailRank"] != null && row["MailRank"].ToString() != "")
				{
					oa_MailInfo.MailRank = new int?(int.Parse(row["MailRank"].ToString()));
				}
				if (row["IsFiles"] != null && row["IsFiles"].ToString() != "")
				{
					if (row["IsFiles"].ToString() == "1" || row["IsFiles"].ToString().ToLower() == "true")
					{
						oa_MailInfo.IsFiles = true;
					}
					else
					{
						oa_MailInfo.IsFiles = false;
					}
				}
				if (row["IsDelete"] != null && row["IsDelete"].ToString() != "")
				{
					if (row["IsDelete"].ToString() == "1" || row["IsDelete"].ToString().ToLower() == "true")
					{
						oa_MailInfo.IsDelete = true;
					}
					else
					{
						oa_MailInfo.IsDelete = false;
					}
				}
				if (row["IsDustbin"] != null && row["IsDustbin"].ToString() != "")
				{
					if (row["IsDustbin"].ToString() == "1" || row["IsDustbin"].ToString().ToLower() == "true")
					{
						oa_MailInfo.IsDustbin = true;
					}
					else
					{
						oa_MailInfo.IsDustbin = false;
					}
				}
				if (row["AllReceiverID"] != null)
				{
					oa_MailInfo.AllReceiverID = row["AllReceiverID"].ToString();
				}
				if (row["IsReceipt"] != null && row["IsReceipt"].ToString() != "")
				{
					if (row["IsReceipt"].ToString() == "1" || row["IsReceipt"].ToString().ToLower() == "true")
					{
						oa_MailInfo.IsReceipt = true;
					}
					else
					{
						oa_MailInfo.IsReceipt = false;
					}
				}
			}
			return oa_MailInfo;
		}

		// Token: 0x060003AA RID: 938 RVA: 0x0003D8F8 File Offset: 0x0003BAF8
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select MailID,ColumnID,ColumnPath,SenderID,SendTime,States,DeptID,MailTitle,MailContent,MailRank,IsFiles,IsDelete,IsDustbin,AllReceiverID,IsReceipt ");
			stringBuilder.Append(" FROM OA_MailInfo ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060003AB RID: 939 RVA: 0x0003D954 File Offset: 0x0003BB54
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" MailID,ColumnID,ColumnPath,SenderID,SendTime,States,DeptID,MailTitle,MailContent,MailRank,IsFiles,IsDelete,IsDustbin,AllReceiverID,IsReceipt ");
			stringBuilder.Append(" FROM OA_MailInfo ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060003AC RID: 940 RVA: 0x0003D9EC File Offset: 0x0003BBEC
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM OA_MailInfo ");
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

		// Token: 0x060003AD RID: 941 RVA: 0x0003DA48 File Offset: 0x0003BC48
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
				stringBuilder.Append("order by T.MailID desc");
			}
			stringBuilder.Append(")AS Row, T.*  from OA_MailInfo T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060003AE RID: 942 RVA: 0x0003DAFC File Offset: 0x0003BCFC
		public bool Update(string strWhere, string MailID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("UPDATE OA_MailInfo ");
			if (!string.IsNullOrEmpty(strWhere))
			{
				stringBuilder.Append(" SET " + strWhere);
			}
			stringBuilder.Append(" where MailID = '" + MailID + "' ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}
	}
}
