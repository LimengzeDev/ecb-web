using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YunEdu.DBUtility;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.SQLServerDAL
{
	// Token: 0x0200001D RID: 29
	public class JC_Message : IJC_Message
	{
		// Token: 0x0600018F RID: 399 RVA: 0x00018CB4 File Offset: 0x00016EB4
		public bool Exists(Guid Id)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			int num2;
			int num = DbHelperSQL.RunProcedure("UP_JC_Message_Exists", array, out num2, null);
			return num == 1;
		}

		// Token: 0x06000190 RID: 400 RVA: 0x00018D18 File Offset: 0x00016F18
		public bool Add(JC_Message model)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnID", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@RoleId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@MessageType", SqlDbType.NVarChar, 100),
				new SqlParameter("@ContentId", SqlDbType.NVarChar, 256),
				new SqlParameter("@Title", SqlDbType.NVarChar, 100),
				new SqlParameter("@Content", SqlDbType.Text),
				new SqlParameter("@MessageLevel", SqlDbType.Int, 4),
				new SqlParameter("@SendType", SqlDbType.Int, 4),
				new SqlParameter("@CreateDate", SqlDbType.DateTime),
				new SqlParameter("@IsRevoke", SqlDbType.Bit, 1),
				new SqlParameter("@RevokeDate", SqlDbType.DateTime),
				new SqlParameter("@IsDelete", SqlDbType.Bit, 1),
				new SqlParameter("@DeleteDate", SqlDbType.DateTime),
				new SqlParameter("@SchoolYear", SqlDbType.NVarChar, 10)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.ColumnID;
			array[2].Value = model.ColumnPath;
			if (model.RoleId == Guid.Empty)
			{
				array[3].Value = DBNull.Value;
			}
			else
			{
				array[3].Value = model.RoleId;
			}
			array[4].Value = model.MessageType;
			array[5].Value = model.ContentId;
			array[6].Value = model.Title;
			array[7].Value = model.Content;
			array[8].Value = model.MessageLevel;
			array[9].Value = model.SendType;
			array[10].Value = model.CreateDate;
			array[11].Value = model.IsRevoke;
			array[12].Value = model.RevokeDate;
			array[13].Value = model.IsDelete;
			array[14].Value = model.DeleteDate;
			array[15].Value = model.SchoolYear;
			int num;
			DbHelperSQL.RunProcedure("UP_JC_Message_ADD", array, out num, null);
			return num > 0;
		}

		// Token: 0x06000191 RID: 401 RVA: 0x00018FB4 File Offset: 0x000171B4
		public bool Update(JC_Message model)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnID", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@RoleId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@MessageType", SqlDbType.NVarChar, 100),
				new SqlParameter("@ContentId", SqlDbType.NVarChar, 256),
				new SqlParameter("@Title", SqlDbType.NVarChar, 100),
				new SqlParameter("@Content", SqlDbType.Text),
				new SqlParameter("@MessageLevel", SqlDbType.Int, 4),
				new SqlParameter("@SendType", SqlDbType.Int, 4),
				new SqlParameter("@CreateDate", SqlDbType.DateTime),
				new SqlParameter("@IsRevoke", SqlDbType.Bit, 1),
				new SqlParameter("@RevokeDate", SqlDbType.DateTime),
				new SqlParameter("@IsDelete", SqlDbType.Bit, 1),
				new SqlParameter("@DeleteDate", SqlDbType.DateTime),
				new SqlParameter("@SchoolYear", SqlDbType.NVarChar, 10)
			};
			array[0].Value = model.Id;
			array[1].Value = model.ColumnID;
			array[2].Value = model.ColumnPath;
			if (model.RoleId == Guid.Empty)
			{
				array[3].Value = DBNull.Value;
			}
			else
			{
				array[3].Value = model.RoleId;
			}
			array[4].Value = model.MessageType;
			array[5].Value = model.ContentId;
			array[6].Value = model.Title;
			array[7].Value = model.Content;
			array[8].Value = model.MessageLevel;
			array[9].Value = model.SendType;
			array[10].Value = model.CreateDate;
			array[11].Value = model.IsRevoke;
			array[12].Value = model.RevokeDate;
			array[13].Value = model.IsDelete;
			array[14].Value = model.DeleteDate;
			array[15].Value = model.SchoolYear;
			DbHelperSQL.RunProcedure("UP_JC_Message_Update", array, out num, null);
			return num > 0;
		}

		// Token: 0x06000192 RID: 402 RVA: 0x00019250 File Offset: 0x00017450
		public bool Delete(Guid Id)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			DbHelperSQL.RunProcedure("UP_JC_Message_Delete", array, out num, null);
			return num > 0;
		}

		// Token: 0x06000193 RID: 403 RVA: 0x000192B0 File Offset: 0x000174B0
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from JC_Message ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000194 RID: 404 RVA: 0x0001930C File Offset: 0x0001750C
		public JC_Message GetModel(Guid Id)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			JC_Message jc_Message = new JC_Message();
			DataSet dataSet = DbHelperSQL.RunProcedure("UP_JC_Message_GetModel", array, "ds", null);
			JC_Message result;
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				result = this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06000195 RID: 405 RVA: 0x000193A8 File Offset: 0x000175A8
		public JC_Message DataRowToModel(DataRow row)
		{
			JC_Message jc_Message = new JC_Message();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					jc_Message.Id = new Guid(row["Id"].ToString());
				}
				if (row["ColumnID"] != null && row["ColumnID"].ToString() != "")
				{
					jc_Message.ColumnID = new int?(int.Parse(row["ColumnID"].ToString()));
				}
				if (row["ColumnPath"] != null)
				{
					jc_Message.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["RoleId"] != null && row["RoleId"].ToString() != "")
				{
					jc_Message.RoleId = new Guid(row["RoleId"].ToString());
				}
				if (row["MessageType"] != null)
				{
					jc_Message.MessageType = row["MessageType"].ToString();
				}
				if (row["ContentId"] != null)
				{
					jc_Message.ContentId = row["ContentId"].ToString();
				}
				if (row["Title"] != null)
				{
					jc_Message.Title = row["Title"].ToString();
				}
				if (row["Content"] != null)
				{
					jc_Message.Content = row["Content"].ToString();
				}
				if (row["MessageLevel"] != null && row["MessageLevel"].ToString() != "")
				{
					jc_Message.MessageLevel = new int?(int.Parse(row["MessageLevel"].ToString()));
				}
				if (row["SendType"] != null && row["SendType"].ToString() != "")
				{
					jc_Message.SendType = new int?(int.Parse(row["SendType"].ToString()));
				}
				if (row["CreateDate"] != null && row["CreateDate"].ToString() != "")
				{
					jc_Message.CreateDate = new DateTime?(DateTime.Parse(row["CreateDate"].ToString()));
				}
				if (row["IsRevoke"] != null && row["IsRevoke"].ToString() != "")
				{
					if (row["IsRevoke"].ToString() == "1" || row["IsRevoke"].ToString().ToLower() == "true")
					{
						jc_Message.IsRevoke = true;
					}
					else
					{
						jc_Message.IsRevoke = false;
					}
				}
				if (row["RevokeDate"] != null && row["RevokeDate"].ToString() != "")
				{
					jc_Message.RevokeDate = new DateTime?(DateTime.Parse(row["RevokeDate"].ToString()));
				}
				if (row["IsDelete"] != null && row["IsDelete"].ToString() != "")
				{
					if (row["IsDelete"].ToString() == "1" || row["IsDelete"].ToString().ToLower() == "true")
					{
						jc_Message.IsDelete = true;
					}
					else
					{
						jc_Message.IsDelete = false;
					}
				}
				if (row["DeleteDate"] != null && row["DeleteDate"].ToString() != "")
				{
					jc_Message.DeleteDate = new DateTime?(DateTime.Parse(row["DeleteDate"].ToString()));
				}
				if (row["SchoolYear"] != null)
				{
					jc_Message.SchoolYear = row["SchoolYear"].ToString();
				}
			}
			return jc_Message;
		}

		// Token: 0x06000196 RID: 406 RVA: 0x00019890 File Offset: 0x00017A90
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,ColumnID,ColumnPath,RoleId,MessageType,ContentId,Title,Content,MessageLevel,SendType,CreateDate,IsRevoke,RevokeDate,IsDelete,DeleteDate,SchoolYear ");
			stringBuilder.Append(" FROM JC_Message ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000197 RID: 407 RVA: 0x000198F8 File Offset: 0x00017AF8
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,ColumnID,ColumnPath,RoleId,MessageType,ContentId,Title,Content,MessageLevel,SendType,CreateDate,IsRevoke,RevokeDate,IsDelete,DeleteDate,SchoolYear ");
			stringBuilder.Append(" FROM JC_Message ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000198 RID: 408 RVA: 0x000199A4 File Offset: 0x00017BA4
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM JC_Message ");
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

		// Token: 0x06000199 RID: 409 RVA: 0x00019A18 File Offset: 0x00017C18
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
			stringBuilder.Append(")AS Row, T.*  from JC_Message T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600019A RID: 410 RVA: 0x00019ADC File Offset: 0x00017CDC
		public bool AddMessage(Guid userId, string messageType, string contentId, Dictionary<string, Dictionary<string, string>> areas)
		{
			bool result;
			if (userId == Guid.Empty)
			{
				result = false;
			}
			else if (string.IsNullOrEmpty(contentId))
			{
				result = false;
			}
			else
			{
				Guid guid = Guid.NewGuid();
				ArrayList arrayList = new ArrayList();
				string value = "declare @SchoolYear nvarchar(10) select @SchoolYear=SchoolYear from JC_TermInfos where  SchoolColumnId=" + areas[userId.ToString()]["columnId"] + " and IsCurrentTerm=1 ";
				string value2 = string.Format("INSERT INTO JC_Message ([Id],[ColumnID],[ColumnPath],[RoleId],[MessageType],[ContentId],[Title],[Content],[MessageLevel],[SendType],[CreateDate],[IsRevoke],[RevokeDate],[IsDelete],[DeleteDate],[SchoolYear]) VALUES ('{0}',{1},'{2}',{3},'{4}','{5}',{6},{7},{8},{9},{10},{11},{12},{13},{14},@SchoolYear)", new object[]
				{
					guid,
					areas[userId.ToString()]["columnId"],
					areas[userId.ToString()]["columnPath"],
					"null",
					messageType,
					contentId,
					"null",
					"null",
					1,
					1,
					"GETDATE()",
					"0",
					"null",
					"0",
					"null"
				});
				string value3 = string.Format("INSERT INTO JC_MessageRead ([MessageId] ,[UserId],[IsRead],[ReadTime],[RoleId],[ColumnID] ,[ColumnPath],[SchoolYear]) VALUES ('{0}','{1}',{2},{3},{4},{5},'{6}',@SchoolYear)", new object[]
				{
					guid,
					userId,
					"0",
					"null",
					"null",
					areas[userId.ToString()]["columnId"],
					areas[userId.ToString()]["columnPath"]
				});
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append(value);
				stringBuilder.Append(value2);
				stringBuilder.Append(value3);
				arrayList.Add(stringBuilder.ToString());
				int num = DbHelperSQL.ExecuteSqlTran(arrayList, null);
				result = (num > 0);
			}
			return result;
		}

		// Token: 0x0600019B RID: 411 RVA: 0x00019D08 File Offset: 0x00017F08
		public bool AddMessage(List<string> userList, string messageType, string contentId, Dictionary<string, Dictionary<string, string>> areas)
		{
			bool result;
			if (userList == null || userList.Count <= 0)
			{
				result = false;
			}
			else if (string.IsNullOrEmpty(contentId))
			{
				result = false;
			}
			else
			{
				Guid guid = Guid.NewGuid();
				ArrayList arrayList = new ArrayList();
				StringBuilder stringBuilder = new StringBuilder();
				string value = "declare @SchoolYear nvarchar(10) select @SchoolYear=SchoolYear from JC_TermInfos where  SchoolColumnId=" + areas[userList[0]]["columnId"] + " and IsCurrentTerm=1 ";
				string value2 = string.Format("INSERT INTO JC_Message ([Id],[ColumnID],[ColumnPath],[RoleId],[MessageType],[ContentId],[Title],[Content],[MessageLevel],[SendType],[CreateDate],[IsRevoke],[RevokeDate],[IsDelete],[DeleteDate],[SchoolYear]) VALUES ('{0}',{1},'{2}',{3},'{4}','{5}',{6},{7},{8},{9},{10},{11},{12},{13},{14},@SchoolYear)", new object[]
				{
					guid,
					"null",
					"null",
					"null",
					messageType.ToString(),
					contentId,
					"null",
					"null",
					1,
					2,
					"GETDATE()",
					"0",
					"null",
					"0",
					"null"
				});
				stringBuilder.Append(value);
				stringBuilder.Append(value2);
				foreach (string text in userList)
				{
					if (!string.IsNullOrEmpty(text))
					{
						string value3 = string.Format("INSERT INTO JC_MessageRead ([MessageId] ,[UserId],[IsRead],[ReadTime],[RoleId],[ColumnID] ,[ColumnPath],[SchoolYear]) VALUES ('{0}','{1}',{2},{3},{4},{5},'{6}',@SchoolYear)", new object[]
						{
							guid,
							text,
							"0",
							"null",
							"null",
							areas[text.ToString()]["columnId"],
							areas[text.ToString()]["columnPath"]
						});
						stringBuilder.Append(value3);
					}
				}
				arrayList.Add(stringBuilder.ToString());
				int num = DbHelperSQL.ExecuteSqlTran(arrayList, null);
				result = (num > 0);
			}
			return result;
		}

		// Token: 0x0600019C RID: 412 RVA: 0x00019F50 File Offset: 0x00018150
		public bool AddMessageByRole(Guid roleId, string messageType, string contentId, Dictionary<string, Dictionary<string, string>> areas)
		{
			bool result;
			if (roleId == Guid.Empty)
			{
				result = false;
			}
			else if (string.IsNullOrEmpty(contentId))
			{
				result = false;
			}
			else
			{
				string sqlstring = "select SchoolYear from JC_TermInfos where  SchoolColumnId=" + areas[roleId.ToString()]["columnId"] + " and IsCurrentTerm=1 ";
				object single = DbHelperSQL.GetSingle(sqlstring, null);
				Guid guid = Guid.NewGuid();
				JC_Message jc_Message = new JC_Message();
				jc_Message.ColumnID = new int?(int.Parse(areas[roleId.ToString()]["columnId"]));
				jc_Message.ColumnPath = areas[roleId.ToString()]["columnPath"];
				jc_Message.RoleId = roleId;
				jc_Message.MessageType = messageType.ToString();
				jc_Message.ContentId = contentId;
				jc_Message.MessageLevel = new int?(1);
				jc_Message.SendType = new int?(3);
				jc_Message.CreateDate = new DateTime?(DateTime.Now);
				jc_Message.IsDelete = false;
				if (single != null)
				{
					jc_Message.SchoolYear = single.ToString();
				}
				bool flag = this.Add(jc_Message);
				result = flag;
			}
			return result;
		}

		// Token: 0x0600019D RID: 413 RVA: 0x0001A0B0 File Offset: 0x000182B0
		public bool AddMessage(string messageType, string contentId, string columnId, string columnPath)
		{
			bool result;
			if (string.IsNullOrEmpty(columnId) || string.IsNullOrEmpty(columnPath))
			{
				result = false;
			}
			else if (string.IsNullOrEmpty(contentId))
			{
				result = false;
			}
			else
			{
				string sqlstring = "select SchoolYear from JC_TermInfos where  SchoolColumnId=" + columnId + " and IsCurrentTerm=1 ";
				object single = DbHelperSQL.GetSingle(sqlstring, null);
				Guid guid = Guid.NewGuid();
				JC_Message jc_Message = new JC_Message();
				jc_Message.ColumnID = new int?(int.Parse(columnId));
				jc_Message.ColumnPath = columnPath;
				jc_Message.RoleId = Guid.Empty;
				jc_Message.MessageType = messageType.ToString();
				jc_Message.ContentId = contentId;
				jc_Message.MessageLevel = new int?(1);
				jc_Message.SendType = new int?(4);
				jc_Message.CreateDate = new DateTime?(DateTime.Now);
				jc_Message.IsDelete = false;
				if (single != null)
				{
					jc_Message.SchoolYear = single.ToString();
				}
				bool flag = this.Add(jc_Message);
				result = flag;
			}
			return result;
		}

		// Token: 0x0600019E RID: 414 RVA: 0x0001A1C8 File Offset: 0x000183C8
		public JC_Message GetModel(string messageType, string contentId, Guid userId, bool unread)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SELECT a.* FROM JC_Message a LEFT JOIN JC_MessageRead b ON a.Id=b.MessageId WHERE a.MessageType=@MessageType AND a.ContentId=@ContentId and b.UserId=@UserId ");
			if (unread)
			{
				stringBuilder.Append(" and b.IsRead=0 ");
			}
			stringBuilder.Append(" and a.IsDelete=0");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@MessageType", SqlDbType.NVarChar, 100),
				new SqlParameter("@ContentId", SqlDbType.NVarChar, 256),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = messageType;
			array[1].Value = contentId;
			array[2].Value = userId;
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			JC_Message result = null;
			if (dataSet != null && dataSet.Tables.Count > 0 && dataSet.Tables[0].Rows.Count > 0)
			{
				result = this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			return result;
		}

		// Token: 0x0600019F RID: 415 RVA: 0x0001A2E4 File Offset: 0x000184E4
		public JC_Message GetModel(string messageType, string contentId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SELECT a.* FROM JC_Message a WHERE a.MessageType=@MessageType AND a.ContentId=@ContentId and a.IsDelete=0 and a.IsRevoke=0");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@MessageType", SqlDbType.NVarChar, 100),
				new SqlParameter("@ContentId", SqlDbType.NVarChar, 256)
			};
			array[0].Value = messageType;
			array[1].Value = contentId;
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			JC_Message result = null;
			if (dataSet != null && dataSet.Tables.Count > 0 && dataSet.Tables[0].Rows.Count > 0)
			{
				result = this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			return result;
		}

		// Token: 0x060001A0 RID: 416 RVA: 0x0001A3B8 File Offset: 0x000185B8
		public bool Delete(string messageType, string contentId)
		{
			JC_Message model = this.GetModel(messageType, contentId);
			int num = 0;
			if (model != null)
			{
				num = DbHelperSQL.ExecuteSqlTran(new ArrayList
				{
					string.Format("delete JC_MessageRead where MessageId='{0}'", model.Id),
					string.Format("delete JC_Message where Id='{0}'", model.Id)
				}, null);
			}
			return num > 0;
		}

		// Token: 0x060001A1 RID: 417 RVA: 0x0001A43C File Offset: 0x0001863C
		public DataSet GetMessageCount(Guid userId, string messageTypeList, string columnPath)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@messageTypeList", SqlDbType.NVarChar, 500),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100)
			};
			array[0].Value = messageTypeList;
			array[1].Value = userId;
			array[2].Value = columnPath;
			return DbHelperSQL.RunProcedure("UP_GetMessageCount", array, "ds", null);
		}

		// Token: 0x060001A2 RID: 418 RVA: 0x0001A4C4 File Offset: 0x000186C4
		public bool IsRead(Guid userId, string contentId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SELECT * FROM JC_Message a left join JC_MessageRead b on a.id=b.MessageId and b.UserId=@UserId WHERE  a.ContentId=@ContentId and a.IsDelete=0 and a.IsRevoke=0");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier),
				new SqlParameter("@ContentId", SqlDbType.NVarChar, 256)
			};
			array[0].Value = userId;
			array[1].Value = contentId;
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			return dataSet != null && dataSet.Tables.Count > 0 && dataSet.Tables[0].Rows.Count > 0 && dataSet.Tables[0].Rows[0]["IsRead"] != DBNull.Value && (dataSet.Tables[0].Rows[0]["IsRead"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsRead"].ToString().ToLower() == "true");
		}
	}
}
