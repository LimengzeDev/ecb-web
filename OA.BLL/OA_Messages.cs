using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using OA.Model;
using YunEdu.DBUtility;

namespace OA.BLL
{
	// Token: 0x02000057 RID: 87
	public class OA_Messages
	{
		// Token: 0x0600049E RID: 1182 RVA: 0x0004AE74 File Offset: 0x00049074
		public bool Exists(int MessageID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from OA_Messages");
			stringBuilder.Append(" where MessageID=@MessageID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@MessageID", SqlDbType.Int, 4)
			};
			array[0].Value = MessageID;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x0600049F RID: 1183 RVA: 0x0004AED4 File Offset: 0x000490D4
		public int Add(OA_Messages model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into OA_Messages(");
			stringBuilder.Append("MsgTitle,MsgContent,FromUser,CreateTime,IsGlobal,IsImportant,IsAdmin,IsDelete)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@MsgTitle,@MsgContent,@FromUser,@CreateTime,@IsGlobal,@IsImportant,@IsAdmin,@IsDelete)");
			stringBuilder.Append(";select @@IDENTITY");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@MsgTitle", SqlDbType.VarChar, 150),
				new SqlParameter("@MsgContent", SqlDbType.NText),
				new SqlParameter("@FromUser", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@IsGlobal", SqlDbType.Bit, 1),
				new SqlParameter("@IsImportant", SqlDbType.Bit, 1),
				new SqlParameter("@IsAdmin", SqlDbType.Bit, 1),
				new SqlParameter("@IsDelete", SqlDbType.Bit, 1)
			};
			array[0].Value = model.MsgTitle;
			array[1].Value = model.MsgContent;
			array[2].Value = model.FromUser;
			array[3].Value = model.CreateTime;
			array[4].Value = model.IsGlobal;
			array[5].Value = model.IsImportant;
			array[6].Value = model.IsAdmin;
			array[7].Value = model.IsDelete;
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), array, null);
			if (single == null)
			{
				return 0;
			}
			return Convert.ToInt32(single);
		}

		// Token: 0x060004A0 RID: 1184 RVA: 0x0004B054 File Offset: 0x00049254
		public bool Update(OA_Messages model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update OA_Messages set ");
			stringBuilder.Append("MsgTitle=@MsgTitle,");
			stringBuilder.Append("MsgContent=@MsgContent,");
			stringBuilder.Append("FromUser=@FromUser,");
			stringBuilder.Append("CreateTime=@CreateTime,");
			stringBuilder.Append("IsGlobal=@IsGlobal,");
			stringBuilder.Append("IsImportant=@IsImportant,");
			stringBuilder.Append("IsAdmin=@IsAdmin,");
			stringBuilder.Append("IsDelete=@IsDelete");
			stringBuilder.Append(" where MessageID=@MessageID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@MsgTitle", SqlDbType.VarChar, 150),
				new SqlParameter("@MsgContent", SqlDbType.NText),
				new SqlParameter("@FromUser", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@IsGlobal", SqlDbType.Bit, 1),
				new SqlParameter("@IsImportant", SqlDbType.Bit, 1),
				new SqlParameter("@IsAdmin", SqlDbType.Bit, 1),
				new SqlParameter("@IsDelete", SqlDbType.Bit, 1),
				new SqlParameter("@MessageID", SqlDbType.Int, 4)
			};
			array[0].Value = model.MsgTitle;
			array[1].Value = model.MsgContent;
			array[2].Value = model.FromUser;
			array[3].Value = model.CreateTime;
			array[4].Value = model.IsGlobal;
			array[5].Value = model.IsImportant;
			array[6].Value = model.IsAdmin;
			array[7].Value = model.IsDelete;
			array[8].Value = model.MessageID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060004A1 RID: 1185 RVA: 0x0004B22C File Offset: 0x0004942C
		public bool Delete(int MessageID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from OA_Messages ");
			stringBuilder.Append(" where MessageID=@MessageID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@MessageID", SqlDbType.Int, 4)
			};
			array[0].Value = MessageID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060004A2 RID: 1186 RVA: 0x0004B294 File Offset: 0x00049494
		public bool DeleteList(string MessageIDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from OA_Messages ");
			stringBuilder.Append(" where MessageID in (" + MessageIDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x060004A3 RID: 1187 RVA: 0x0004B2E0 File Offset: 0x000494E0
		public OA_Messages GetModel(int MessageID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 MessageID,MsgTitle,MsgContent,FromUser,CreateTime,IsGlobal,IsImportant,IsAdmin,IsDelete from OA_Messages ");
			stringBuilder.Append(" where MessageID=@MessageID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@MessageID", SqlDbType.Int, 4)
			};
			array[0].Value = MessageID;
			new OA_Messages();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			return null;
		}

		// Token: 0x060004A4 RID: 1188 RVA: 0x0004B380 File Offset: 0x00049580
		public OA_Messages DataRowToModel(DataRow row)
		{
			OA_Messages oa_Messages = new OA_Messages();
			if (row != null)
			{
				if (row["MessageID"] != null && row["MessageID"].ToString() != "")
				{
					oa_Messages.MessageID = int.Parse(row["MessageID"].ToString());
				}
				if (row["MsgTitle"] != null)
				{
					oa_Messages.MsgTitle = row["MsgTitle"].ToString();
				}
				if (row["MsgContent"] != null)
				{
					oa_Messages.MsgContent = row["MsgContent"].ToString();
				}
				if (row["FromUser"] != null && row["FromUser"].ToString() != "")
				{
					oa_Messages.FromUser = new Guid(row["FromUser"].ToString());
				}
				if (row["CreateTime"] != null && row["CreateTime"].ToString() != "")
				{
					oa_Messages.CreateTime = new DateTime?(DateTime.Parse(row["CreateTime"].ToString()));
				}
				if (row["IsGlobal"] != null && row["IsGlobal"].ToString() != "")
				{
					if (row["IsGlobal"].ToString() == "1" || row["IsGlobal"].ToString().ToLower() == "true")
					{
						oa_Messages.IsGlobal = true;
					}
					else
					{
						oa_Messages.IsGlobal = false;
					}
				}
				if (row["IsImportant"] != null && row["IsImportant"].ToString() != "")
				{
					if (row["IsImportant"].ToString() == "1" || row["IsImportant"].ToString().ToLower() == "true")
					{
						oa_Messages.IsImportant = true;
					}
					else
					{
						oa_Messages.IsImportant = false;
					}
				}
				if (row["IsAdmin"] != null && row["IsAdmin"].ToString() != "")
				{
					if (row["IsAdmin"].ToString() == "1" || row["IsAdmin"].ToString().ToLower() == "true")
					{
						oa_Messages.IsAdmin = true;
					}
					else
					{
						oa_Messages.IsAdmin = false;
					}
				}
				if (row["IsDelete"] != null && row["IsDelete"].ToString() != "")
				{
					if (row["IsDelete"].ToString() == "1" || row["IsDelete"].ToString().ToLower() == "true")
					{
						oa_Messages.IsDelete = true;
					}
					else
					{
						oa_Messages.IsDelete = false;
					}
				}
			}
			return oa_Messages;
		}

		// Token: 0x060004A5 RID: 1189 RVA: 0x0004B68C File Offset: 0x0004988C
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select MessageID,MsgTitle,MsgContent,FromUser,CreateTime,IsGlobal,IsImportant,IsAdmin,IsDelete ");
			stringBuilder.Append(" FROM OA_Messages ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060004A6 RID: 1190 RVA: 0x0004B6E8 File Offset: 0x000498E8
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" MessageID,MsgTitle,MsgContent,FromUser,CreateTime,IsGlobal,IsImportant,IsAdmin,IsDelete ");
			stringBuilder.Append(" FROM OA_Messages ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060004A7 RID: 1191 RVA: 0x0004B780 File Offset: 0x00049980
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM OA_Messages ");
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

		// Token: 0x060004A8 RID: 1192 RVA: 0x0004B7DC File Offset: 0x000499DC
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
				stringBuilder.Append("order by T.MessageID desc");
			}
			stringBuilder.Append(")AS Row, T.*  from OA_Messages T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060004A9 RID: 1193 RVA: 0x0004B890 File Offset: 0x00049A90
		public int GetUserMessageCount(string userId, bool IsRead, bool showMax)
		{
			string text = "(IsGlobal=1 or MessageID in (select MessageID from OA_MessageRead where ReadUser='" + userId + "'";
			if (IsRead)
			{
				text += " and IsRead=1";
			}
			else
			{
				text += " and IsRead=0";
			}
			text += "))";
			if (showMax)
			{
				return this.GetRecordCount(text);
			}
			if (this.GetRecordCount(text) <= 99)
			{
				return this.GetRecordCount(text);
			}
			return 99;
		}

		// Token: 0x060004AA RID: 1194 RVA: 0x0004B8F8 File Offset: 0x00049AF8
		public static void SendMessage(string senduserId, string msgTitle, string MsgContent, bool important, bool isAdmin)
		{
			OA_Messages oa_Messages = new OA_Messages();
			oa_Messages.Add(new OA_Messages
			{
				MsgTitle = msgTitle,
				MsgContent = MsgContent,
				FromUser = new Guid(senduserId),
				CreateTime = new DateTime?(DateTime.Now),
				IsGlobal = true,
				IsImportant = important,
				IsAdmin = isAdmin,
				IsDelete = false
			});
		}

		// Token: 0x060004AB RID: 1195 RVA: 0x0004B960 File Offset: 0x00049B60
		public static void SendMessage(string senduserId, string toUserList, string msgTitle, string MsgContent, bool important, bool isAdmin)
		{
			OA_MessageRead oa_MessageRead = new OA_MessageRead();
			OA_Messages oa_Messages = new OA_Messages();
			int num = oa_Messages.Add(new OA_Messages
			{
				MsgTitle = msgTitle,
				MsgContent = MsgContent,
				FromUser = new Guid(senduserId),
				CreateTime = new DateTime?(DateTime.Now),
				IsGlobal = false,
				IsImportant = important,
				IsAdmin = isAdmin,
				IsDelete = false
			});
			if (num > 0)
			{
				for (int i = 0; i < toUserList.Split(new char[]
				{
					','
				}).Length; i++)
				{
					string text = toUserList.Split(new char[]
					{
						','
					})[i];
					if (!string.IsNullOrWhiteSpace(text))
					{
						oa_MessageRead.Add(new OA_MessageRead
						{
							MessageID = new int?(num),
							IsRead = false,
							ReadUser = new Guid(text),
							IsReply = false,
							ReplyMsgID = new int?(0)
						});
					}
				}
			}
		}
	}
}
