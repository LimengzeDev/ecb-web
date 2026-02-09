using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YunEdu.DBUtility;
using YunEdu.Model;

namespace YunEdu.DAL
{
	// Token: 0x0200000F RID: 15
	public class Site_Messages
	{
		// Token: 0x060000BC RID: 188 RVA: 0x0000F674 File Offset: 0x0000E674
		public bool Exists(Guid MessageId)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@MessageId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = MessageId;
			int num2;
			int num = DbHelperSQL.RunProcedure("Site_Messages_Exists", array, out num2, null);
			return num == 1;
		}

		// Token: 0x060000BD RID: 189 RVA: 0x0000F6D8 File Offset: 0x0000E6D8
		public void Add(Site_Messages model)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@MessageId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@MessageTitle", SqlDbType.NVarChar, 100),
				new SqlParameter("@MessageContent", SqlDbType.NText),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@IsShow", SqlDbType.Bit, 1),
				new SqlParameter("@IsTop", SqlDbType.Bit, 1),
				new SqlParameter("@MessageColor", SqlDbType.Int, 4),
				new SqlParameter("@MessageTypeId", SqlDbType.Int, 4),
				new SqlParameter("@MessageModelId", SqlDbType.Int, 4),
				new SqlParameter("@MessageAddDate", SqlDbType.DateTime),
				new SqlParameter("@MessageBold", SqlDbType.Bit, 1)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.MessageTitle;
			array[2].Value = model.MessageContent;
			array[3].Value = Guid.NewGuid();
			array[4].Value = model.IsShow;
			array[5].Value = model.IsTop;
			array[6].Value = model.MessageColor;
			array[7].Value = model.MessageTypeId;
			array[8].Value = model.MessageModelId;
			array[9].Value = model.MessageAddDate;
			array[10].Value = model.MessageBold;
			int num;
			DbHelperSQL.RunProcedure("Site_Messages_ADD", array, out num, null);
		}

		// Token: 0x060000BE RID: 190 RVA: 0x0000F880 File Offset: 0x0000E880
		public bool Update(Site_Messages model)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@MessageId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@MessageTitle", SqlDbType.NVarChar, 100),
				new SqlParameter("@MessageContent", SqlDbType.NText),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@IsShow", SqlDbType.Bit, 1),
				new SqlParameter("@IsTop", SqlDbType.Bit, 1),
				new SqlParameter("@MessageColor", SqlDbType.Int, 4),
				new SqlParameter("@MessageTypeId", SqlDbType.Int, 4),
				new SqlParameter("@MessageModelId", SqlDbType.Int, 4),
				new SqlParameter("@MessageAddDate", SqlDbType.DateTime),
				new SqlParameter("@MessageBold", SqlDbType.Bit, 1)
			};
			array[0].Value = model.MessageId;
			array[1].Value = model.MessageTitle;
			array[2].Value = model.MessageContent;
			array[3].Value = model.UserId;
			array[4].Value = model.IsShow;
			array[5].Value = model.IsTop;
			array[6].Value = model.MessageColor;
			array[7].Value = model.MessageTypeId;
			array[8].Value = model.MessageModelId;
			array[9].Value = model.MessageAddDate;
			array[10].Value = model.MessageBold;
			DbHelperSQL.RunProcedure("Site_Messages_Update", array, out num, null);
			return num > 0;
		}

		// Token: 0x060000BF RID: 191 RVA: 0x0000FA44 File Offset: 0x0000EA44
		public bool Delete(Guid MessageId)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@MessageId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = MessageId;
			DbHelperSQL.RunProcedure("Site_Messages_Delete", array, out num, null);
			return num > 0;
		}

		// Token: 0x060000C0 RID: 192 RVA: 0x0000FAA4 File Offset: 0x0000EAA4
		public bool DeleteList(string MessageIdlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from Site_Messages ");
			stringBuilder.Append(" where MessageId in (" + MessageIdlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x060000C1 RID: 193 RVA: 0x0000FB00 File Offset: 0x0000EB00
		public Site_Messages GetModel(Guid MessageId)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@MessageId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = MessageId;
			Site_Messages site_Messages = new Site_Messages();
			DataSet dataSet = DbHelperSQL.RunProcedure("Site_Messages_GetModel", array, "ds", null);
			Site_Messages result;
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				if (dataSet.Tables[0].Rows[0]["MessageId"] != null && dataSet.Tables[0].Rows[0]["MessageId"].ToString() != "")
				{
					site_Messages.MessageId = new Guid(dataSet.Tables[0].Rows[0]["MessageId"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["MessageTitle"] != null && dataSet.Tables[0].Rows[0]["MessageTitle"].ToString() != "")
				{
					site_Messages.MessageTitle = dataSet.Tables[0].Rows[0]["MessageTitle"].ToString();
				}
				if (dataSet.Tables[0].Rows[0]["MessageContent"] != null && dataSet.Tables[0].Rows[0]["MessageContent"].ToString() != "")
				{
					site_Messages.MessageContent = dataSet.Tables[0].Rows[0]["MessageContent"].ToString();
				}
				if (dataSet.Tables[0].Rows[0]["UserId"] != null && dataSet.Tables[0].Rows[0]["UserId"].ToString() != "")
				{
					site_Messages.UserId = new Guid(dataSet.Tables[0].Rows[0]["UserId"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["IsShow"] != null && dataSet.Tables[0].Rows[0]["IsShow"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["IsShow"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsShow"].ToString().ToLower() == "true")
					{
						site_Messages.IsShow = true;
					}
					else
					{
						site_Messages.IsShow = false;
					}
				}
				if (dataSet.Tables[0].Rows[0]["IsTop"] != null && dataSet.Tables[0].Rows[0]["IsTop"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["IsTop"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsTop"].ToString().ToLower() == "true")
					{
						site_Messages.IsTop = true;
					}
					else
					{
						site_Messages.IsTop = false;
					}
				}
				if (dataSet.Tables[0].Rows[0]["MessageColor"] != null && dataSet.Tables[0].Rows[0]["MessageColor"].ToString() != "")
				{
					site_Messages.MessageColor = new int?(int.Parse(dataSet.Tables[0].Rows[0]["MessageColor"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["MessageTypeId"] != null && dataSet.Tables[0].Rows[0]["MessageTypeId"].ToString() != "")
				{
					site_Messages.MessageTypeId = new int?(int.Parse(dataSet.Tables[0].Rows[0]["MessageTypeId"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["MessageModelId"] != null && dataSet.Tables[0].Rows[0]["MessageModelId"].ToString() != "")
				{
					site_Messages.MessageModelId = new int?(int.Parse(dataSet.Tables[0].Rows[0]["MessageModelId"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["MessageAddDate"] != null && dataSet.Tables[0].Rows[0]["MessageAddDate"].ToString() != "")
				{
					site_Messages.MessageAddDate = new DateTime?(DateTime.Parse(dataSet.Tables[0].Rows[0]["MessageAddDate"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["MessageBold"] != null && dataSet.Tables[0].Rows[0]["MessageBold"].ToString() != "")
				{
					if (dataSet.Tables[0].Rows[0]["MessageBold"].ToString() == "1" || dataSet.Tables[0].Rows[0]["MessageBold"].ToString().ToLower() == "true")
					{
						site_Messages.MessageBold = true;
					}
					else
					{
						site_Messages.MessageBold = false;
					}
				}
				result = site_Messages;
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x060000C2 RID: 194 RVA: 0x000102FC File Offset: 0x0000F2FC
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select MessageId,MessageTitle,MessageContent,UserId,IsShow,IsTop,MessageColor,MessageTypeId,MessageModelId,MessageAddDate,MessageBold ");
			stringBuilder.Append(" FROM Site_Messages ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060000C3 RID: 195 RVA: 0x00010364 File Offset: 0x0000F364
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" MessageId,MessageTitle,MessageContent,UserId,IsShow,IsTop,MessageColor,MessageTypeId,MessageModelId,MessageAddDate,MessageBold ");
			stringBuilder.Append(" FROM Site_Messages ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060000C4 RID: 196 RVA: 0x00010410 File Offset: 0x0000F410
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM Site_Messages ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), null);
			int result;
			if (single == null)
			{
				result = 0;
			}
			else
			{
				result = Convert.ToInt32(single);
			}
			return result;
		}

		// Token: 0x060000C5 RID: 197 RVA: 0x00010484 File Offset: 0x0000F484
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
				stringBuilder.Append("order by T.MessageId desc");
			}
			stringBuilder.Append(")AS Row, T.*  from Site_Messages T ");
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
