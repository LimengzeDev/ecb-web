using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using OA.Model;
using YunEdu.DBUtility;

namespace OA.BLL
{
	// Token: 0x02000056 RID: 86
	public class OA_MessageRead
	{
		// Token: 0x0600048E RID: 1166 RVA: 0x0004A478 File Offset: 0x00048678
		public bool Exists(int ReadID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from OA_MessageRead");
			stringBuilder.Append(" where ReadID=@ReadID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ReadID", SqlDbType.Int, 4)
			};
			array[0].Value = ReadID;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x0600048F RID: 1167 RVA: 0x0004A4D8 File Offset: 0x000486D8
		public int Add(OA_MessageRead model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into OA_MessageRead(");
			stringBuilder.Append("MessageID,IsRead,ReadUser,ReadTime,IsReply,ReplyMsgID)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@MessageID,@IsRead,@ReadUser,@ReadTime,@IsReply,@ReplyMsgID)");
			stringBuilder.Append(";select @@IDENTITY");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@MessageID", SqlDbType.Int, 4),
				new SqlParameter("@IsRead", SqlDbType.Bit, 1),
				new SqlParameter("@ReadUser", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ReadTime", SqlDbType.DateTime),
				new SqlParameter("@IsReply", SqlDbType.Bit, 1),
				new SqlParameter("@ReplyMsgID", SqlDbType.Int, 4)
			};
			array[0].Value = model.MessageID;
			array[1].Value = model.IsRead;
			array[2].Value = model.ReadUser;
			array[3].Value = model.ReadTime;
			array[4].Value = model.IsReply;
			array[5].Value = model.ReplyMsgID;
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), array, null);
			if (single == null)
			{
				return 0;
			}
			return Convert.ToInt32(single);
		}

		// Token: 0x06000490 RID: 1168 RVA: 0x0004A618 File Offset: 0x00048818
		public bool Update(OA_MessageRead model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update OA_MessageRead set ");
			stringBuilder.Append("MessageID=@MessageID,");
			stringBuilder.Append("IsRead=@IsRead,");
			stringBuilder.Append("ReadUser=@ReadUser,");
			stringBuilder.Append("ReadTime=@ReadTime,");
			stringBuilder.Append("IsReply=@IsReply,");
			stringBuilder.Append("ReplyMsgID=@ReplyMsgID");
			stringBuilder.Append(" where ReadID=@ReadID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@MessageID", SqlDbType.Int, 4),
				new SqlParameter("@IsRead", SqlDbType.Bit, 1),
				new SqlParameter("@ReadUser", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ReadTime", SqlDbType.DateTime),
				new SqlParameter("@IsReply", SqlDbType.Bit, 1),
				new SqlParameter("@ReplyMsgID", SqlDbType.Int, 4),
				new SqlParameter("@ReadID", SqlDbType.Int, 4)
			};
			array[0].Value = model.MessageID;
			array[1].Value = model.IsRead;
			array[2].Value = model.ReadUser;
			array[3].Value = model.ReadTime;
			array[4].Value = model.IsReply;
			array[5].Value = model.ReplyMsgID;
			array[6].Value = model.ReadID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000491 RID: 1169 RVA: 0x0004A798 File Offset: 0x00048998
		public bool Delete(int ReadID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from OA_MessageRead ");
			stringBuilder.Append(" where ReadID=@ReadID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ReadID", SqlDbType.Int, 4)
			};
			array[0].Value = ReadID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000492 RID: 1170 RVA: 0x0004A800 File Offset: 0x00048A00
		public bool DeleteList(string ReadIDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from OA_MessageRead ");
			stringBuilder.Append(" where ReadID in (" + ReadIDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000493 RID: 1171 RVA: 0x0004A84C File Offset: 0x00048A4C
		public OA_MessageRead GetModel(int ReadID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 ReadID,MessageID,IsRead,ReadUser,ReadTime,IsReply,ReplyMsgID from OA_MessageRead ");
			stringBuilder.Append(" where ReadID=@ReadID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ReadID", SqlDbType.Int, 4)
			};
			array[0].Value = ReadID;
			new OA_MessageRead();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			return null;
		}

		// Token: 0x06000494 RID: 1172 RVA: 0x0004A8EC File Offset: 0x00048AEC
		public OA_MessageRead DataRowToModel(DataRow row)
		{
			OA_MessageRead oa_MessageRead = new OA_MessageRead();
			if (row != null)
			{
				if (row["ReadID"] != null && row["ReadID"].ToString() != "")
				{
					oa_MessageRead.ReadID = int.Parse(row["ReadID"].ToString());
				}
				if (row["MessageID"] != null && row["MessageID"].ToString() != "")
				{
					oa_MessageRead.MessageID = new int?(int.Parse(row["MessageID"].ToString()));
				}
				if (row["IsRead"] != null && row["IsRead"].ToString() != "")
				{
					if (row["IsRead"].ToString() == "1" || row["IsRead"].ToString().ToLower() == "true")
					{
						oa_MessageRead.IsRead = true;
					}
					else
					{
						oa_MessageRead.IsRead = false;
					}
				}
				if (row["ReadUser"] != null && row["ReadUser"].ToString() != "")
				{
					oa_MessageRead.ReadUser = new Guid(row["ReadUser"].ToString());
				}
				if (row["ReadTime"] != null && row["ReadTime"].ToString() != "")
				{
					oa_MessageRead.ReadTime = new DateTime?(DateTime.Parse(row["ReadTime"].ToString()));
				}
				if (row["IsReply"] != null && row["IsReply"].ToString() != "")
				{
					if (row["IsReply"].ToString() == "1" || row["IsReply"].ToString().ToLower() == "true")
					{
						oa_MessageRead.IsReply = true;
					}
					else
					{
						oa_MessageRead.IsReply = false;
					}
				}
				if (row["ReplyMsgID"] != null && row["ReplyMsgID"].ToString() != "")
				{
					oa_MessageRead.ReplyMsgID = new int?(int.Parse(row["ReplyMsgID"].ToString()));
				}
			}
			return oa_MessageRead;
		}

		// Token: 0x06000495 RID: 1173 RVA: 0x0004AB58 File Offset: 0x00048D58
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ReadID,MessageID,IsRead,ReadUser,ReadTime,IsReply,ReplyMsgID ");
			stringBuilder.Append(" FROM OA_MessageRead ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000496 RID: 1174 RVA: 0x0004ABB4 File Offset: 0x00048DB4
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" ReadID,MessageID,IsRead,ReadUser,ReadTime,IsReply,ReplyMsgID ");
			stringBuilder.Append(" FROM OA_MessageRead ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000497 RID: 1175 RVA: 0x0004AC4C File Offset: 0x00048E4C
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM OA_MessageRead ");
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

		// Token: 0x06000498 RID: 1176 RVA: 0x0004ACA8 File Offset: 0x00048EA8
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
				stringBuilder.Append("order by T.ReadID desc");
			}
			stringBuilder.Append(")AS Row, T.*  from OA_MessageRead T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000499 RID: 1177 RVA: 0x0004AD5C File Offset: 0x00048F5C
		public List<OA_MessageRead> GetModelList(string strWhere)
		{
			DataSet list = this.GetList(strWhere);
			return this.DataTableToList(list.Tables[0]);
		}

		// Token: 0x0600049A RID: 1178 RVA: 0x0004AD84 File Offset: 0x00048F84
		public List<OA_MessageRead> DataTableToList(DataTable dt)
		{
			List<OA_MessageRead> list = new List<OA_MessageRead>();
			int count = dt.Rows.Count;
			if (count > 0)
			{
				for (int i = 0; i < count; i++)
				{
					OA_MessageRead oa_MessageRead = this.DataRowToModel(dt.Rows[i]);
					if (oa_MessageRead != null)
					{
						list.Add(oa_MessageRead);
					}
				}
			}
			return list;
		}

		// Token: 0x0600049B RID: 1179 RVA: 0x0004ADD4 File Offset: 0x00048FD4
		public OA_MessageRead GetModelByMsgID(string msgId, string userId)
		{
			List<OA_MessageRead> modelList = this.GetModelList(string.Concat(new string[]
			{
				"MessageID=",
				msgId,
				" and ReadUser='",
				userId,
				"'"
			}));
			if (modelList.Count > 0)
			{
				return modelList[0];
			}
			return null;
		}

		// Token: 0x0600049C RID: 1180 RVA: 0x0004AE2C File Offset: 0x0004902C
		public string GetMessageStauts(string messageId, string userId)
		{
			OA_MessageRead modelByMsgID = this.GetModelByMsgID(messageId, userId);
			string result;
			if (modelByMsgID == null)
			{
				result = "<font color='red'>未读</font>";
			}
			else if (modelByMsgID.IsRead)
			{
				result = "<font color='green'>已读</font>";
			}
			else
			{
				result = "<font color='red'>未读</font>";
			}
			return result;
		}
	}
}
