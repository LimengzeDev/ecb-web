using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using OA.Common;
using OA.Model;
using YunEdu.DBUtility;

namespace OA.BLL
{
	// Token: 0x02000031 RID: 49
	public class JC_Message
	{
		// Token: 0x06000277 RID: 631 RVA: 0x0002DD60 File Offset: 0x0002BF60
		public JC_Message()
		{
			string connectionString = ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString;
			this._XueYunConnection[0] = connectionString;
		}

		// Token: 0x06000278 RID: 632 RVA: 0x0002DDA0 File Offset: 0x0002BFA0
		public bool Exists(Guid Id)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			int num2;
			int num = DbHelperSQL.RunProcedure("UP_JC_Message_Exists", array, out num2, this._XueYunConnection);
			return num == 1;
		}

		// Token: 0x06000279 RID: 633 RVA: 0x0002DDF0 File Offset: 0x0002BFF0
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
			DbHelperSQL.RunProcedure("UP_JC_Message_ADD", array, out num, this._XueYunConnection);
			return num > 0;
		}

		// Token: 0x0600027A RID: 634 RVA: 0x0002E060 File Offset: 0x0002C260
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
			DbHelperSQL.RunProcedure("UP_JC_Message_Update", array, out num, this._XueYunConnection);
			return num > 0;
		}

		// Token: 0x0600027B RID: 635 RVA: 0x0002E2D4 File Offset: 0x0002C4D4
		public bool Delete(Guid Id)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			DbHelperSQL.RunProcedure("UP_JC_Message_Delete", array, out num, this._XueYunConnection);
			return num > 0;
		}

		// Token: 0x0600027C RID: 636 RVA: 0x0002E328 File Offset: 0x0002C528
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from JC_Message ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), this._XueYunConnection);
			return num > 0;
		}

		// Token: 0x0600027D RID: 637 RVA: 0x0002E378 File Offset: 0x0002C578
		public JC_Message GetModel(Guid Id)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			new JC_Message();
			DataSet dataSet = DbHelperSQL.RunProcedure("UP_JC_Message_GetModel", array, "ds", this._XueYunConnection);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			return null;
		}

		// Token: 0x0600027E RID: 638 RVA: 0x0002E404 File Offset: 0x0002C604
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

		// Token: 0x0600027F RID: 639 RVA: 0x0002E81C File Offset: 0x0002CA1C
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,ColumnID,ColumnPath,RoleId,MessageType,ContentId,Title,Content,MessageLevel,SendType,CreateDate,IsRevoke,RevokeDate,IsDelete,DeleteDate,SchoolYear ");
			stringBuilder.Append(" FROM JC_Message ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), this._XueYunConnection);
		}

		// Token: 0x06000280 RID: 640 RVA: 0x0002E87C File Offset: 0x0002CA7C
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
			return DbHelperSQL.Query(stringBuilder.ToString(), this._XueYunConnection);
		}

		// Token: 0x06000281 RID: 641 RVA: 0x0002E918 File Offset: 0x0002CB18
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM JC_Message ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), this._XueYunConnection);
			if (single == null)
			{
				return 0;
			}
			return Convert.ToInt32(single);
		}

		// Token: 0x06000282 RID: 642 RVA: 0x0002E978 File Offset: 0x0002CB78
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
			return DbHelperSQL.Query(stringBuilder.ToString(), this._XueYunConnection);
		}

		// Token: 0x06000283 RID: 643 RVA: 0x0002EA34 File Offset: 0x0002CC34
		public bool AddMessage(Guid userId, CodeTable.MessageType messageType, string contentId)
		{
			Dictionary<string, Dictionary<string, string>> dictionary = new Dictionary<string, Dictionary<string, string>>();
			aspnet_Membership aspnet_Membership = new aspnet_Membership();
			aspnet_Membership model = aspnet_Membership.GetModel(userId);
			if (model != null)
			{
				Dictionary<string, string> dictionary2 = new Dictionary<string, string>();
				dictionary2.Add("columnId", model.ColumnID.ToString());
				dictionary2.Add("columnPath", model.ColumnPath.ToString());
				dictionary.Add(userId.ToString(), dictionary2);
				return this.AddMessage(userId, messageType.ToString(), contentId, dictionary);
			}
			return false;
		}

		// Token: 0x06000284 RID: 644 RVA: 0x0002EAB8 File Offset: 0x0002CCB8
		public bool AddMessage(List<string> userList, CodeTable.MessageType messageType, string contentId)
		{
			Dictionary<string, Dictionary<string, string>> dictionary = new Dictionary<string, Dictionary<string, string>>();
			aspnet_Membership aspnet_Membership = new aspnet_Membership();
			foreach (string text in userList)
			{
				if (!string.IsNullOrEmpty(text))
				{
					aspnet_Membership model = aspnet_Membership.GetModel(new Guid(text));
					if (model != null)
					{
						dictionary.Add(text, new Dictionary<string, string>
						{
							{
								"columnId",
								model.ColumnID.ToString()
							},
							{
								"columnPath",
								model.ColumnPath.ToString()
							}
						});
					}
				}
			}
			return this.AddMessage(userList, messageType.ToString(), contentId, dictionary);
		}

		// Token: 0x06000285 RID: 645 RVA: 0x0002EB7C File Offset: 0x0002CD7C
		private bool AddMessageByRole(Guid roleId, string columnId, string columnPath, CodeTable.MessageType messageType, string contentId)
		{
			Dictionary<string, Dictionary<string, string>> dictionary = new Dictionary<string, Dictionary<string, string>>();
			Dictionary<string, string> dictionary2 = new Dictionary<string, string>();
			dictionary2.Add("columnId", columnId);
			dictionary2.Add("columnPath", columnPath);
			dictionary.Add(roleId.ToString(), dictionary2);
			return this.AddMessageByRole(roleId, messageType.ToString(), contentId, dictionary);
		}

		// Token: 0x06000286 RID: 646 RVA: 0x0002EBD7 File Offset: 0x0002CDD7
		public bool AddMessage(CodeTable.MessageType messageType, string contentId, string columnId, string columnPath)
		{
			return this.AddMessage(messageType.ToString(), contentId, columnId, columnPath);
		}

		// Token: 0x06000287 RID: 647 RVA: 0x0002EBEE File Offset: 0x0002CDEE
		public JC_Message GetModel(CodeTable.MessageType messageType, string contentId, Guid userId, bool unread)
		{
			return this.GetModel(messageType.ToString(), contentId, userId, unread);
		}

		// Token: 0x06000288 RID: 648 RVA: 0x0002EC05 File Offset: 0x0002CE05
		public JC_Message GetModel(CodeTable.MessageType messageType, string contentId)
		{
			return this.GetModel(messageType.ToString(), contentId);
		}

		// Token: 0x06000289 RID: 649 RVA: 0x0002EC1C File Offset: 0x0002CE1C
		public bool DeleteMessage(CodeTable.MessageType messageType, string contentId, Guid userId)
		{
			bool result = false;
			JC_Message model = this.GetModel(messageType, contentId, userId, false);
			if (model != null)
			{
				model.IsDelete = true;
				model.DeleteDate = new DateTime?(DateTime.Now);
				result = this.Update(model);
			}
			return result;
		}

		// Token: 0x0600028A RID: 650 RVA: 0x0002EC5C File Offset: 0x0002CE5C
		public bool DeleteMessage(CodeTable.MessageType messageType, string contentId)
		{
			bool result = false;
			JC_Message model = this.GetModel(messageType, contentId);
			if (model != null)
			{
				model.IsDelete = true;
				model.DeleteDate = new DateTime?(DateTime.Now);
				result = this.Update(model);
			}
			return result;
		}

		// Token: 0x0600028B RID: 651 RVA: 0x0002EC98 File Offset: 0x0002CE98
		public bool AddMessage(Guid userId, string messageType, string contentId, Dictionary<string, Dictionary<string, string>> areas)
		{
			if (userId == Guid.Empty)
			{
				return false;
			}
			if (string.IsNullOrEmpty(contentId))
			{
				return false;
			}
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
			int num = DbHelperSQL.ExecuteSqlTran(arrayList, this._XueYunConnection);
			return num > 0;
		}

		// Token: 0x0600028C RID: 652 RVA: 0x0002EE98 File Offset: 0x0002D098
		public bool AddMessage(List<string> userList, string messageType, string contentId, Dictionary<string, Dictionary<string, string>> areas)
		{
			if (userList == null || userList.Count <= 0)
			{
				return false;
			}
			if (string.IsNullOrEmpty(contentId))
			{
				return false;
			}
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
			int num = DbHelperSQL.ExecuteSqlTran(arrayList, this._XueYunConnection);
			return num > 0;
		}

		// Token: 0x0600028D RID: 653 RVA: 0x0002F0A0 File Offset: 0x0002D2A0
		public bool AddMessageByRole(Guid roleId, string messageType, string contentId, Dictionary<string, Dictionary<string, string>> areas)
		{
			if (roleId == Guid.Empty)
			{
				return false;
			}
			if (string.IsNullOrEmpty(contentId))
			{
				return false;
			}
			string sqlstring = "select SchoolYear from JC_TermInfos where  SchoolColumnId=" + areas[roleId.ToString()]["columnId"] + " and IsCurrentTerm=1 ";
			object single = DbHelperSQL.GetSingle(sqlstring, this._XueYunConnection);
			Guid.NewGuid();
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
			return this.Add(jc_Message);
		}

		// Token: 0x0600028E RID: 654 RVA: 0x0002F1C4 File Offset: 0x0002D3C4
		public bool AddMessage(string messageType, string contentId, string columnId, string columnPath)
		{
			if (string.IsNullOrEmpty(columnId) || string.IsNullOrEmpty(columnPath))
			{
				return false;
			}
			if (string.IsNullOrEmpty(contentId))
			{
				return false;
			}
			string sqlstring = "select SchoolYear from JC_TermInfos where  SchoolColumnId=" + columnId + " and IsCurrentTerm=1 ";
			object single = DbHelperSQL.GetSingle(sqlstring, null);
			Guid.NewGuid();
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
			return this.Add(jc_Message);
		}

		// Token: 0x0600028F RID: 655 RVA: 0x0002F294 File Offset: 0x0002D494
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
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, this._XueYunConnection);
			JC_Message result = null;
			if (dataSet != null && dataSet.Tables.Count > 0 && dataSet.Tables[0].Rows.Count > 0)
			{
				result = this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			return result;
		}

		// Token: 0x06000290 RID: 656 RVA: 0x0002F394 File Offset: 0x0002D594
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
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, this._XueYunConnection);
			JC_Message result = null;
			if (dataSet != null && dataSet.Tables.Count > 0 && dataSet.Tables[0].Rows.Count > 0)
			{
				result = this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			return result;
		}

		// Token: 0x06000291 RID: 657 RVA: 0x0002F458 File Offset: 0x0002D658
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
				}, this._XueYunConnection);
			}
			return num > 0;
		}

		// Token: 0x06000292 RID: 658 RVA: 0x0002F4C8 File Offset: 0x0002D6C8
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
			return DbHelperSQL.RunProcedure("UP_GetMessageCount", array, "ds", this._XueYunConnection);
		}

		// Token: 0x06000293 RID: 659 RVA: 0x0002F54C File Offset: 0x0002D74C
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
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, this._XueYunConnection);
			return dataSet != null && dataSet.Tables.Count > 0 && dataSet.Tables[0].Rows.Count > 0 && dataSet.Tables[0].Rows[0]["IsRead"] != DBNull.Value && (dataSet.Tables[0].Rows[0]["IsRead"].ToString() == "1" || dataSet.Tables[0].Rows[0]["IsRead"].ToString().ToLower() == "true");
		}

		// Token: 0x04000012 RID: 18
		private string[] _XueYunConnection = new string[1];
	}
}
