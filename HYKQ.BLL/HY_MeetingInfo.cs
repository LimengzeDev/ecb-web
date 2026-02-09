using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using HYKQ.Model;
using Newtonsoft.Json;
using YunEdu.DBUtility;

namespace HYKQ.BLL
{
	// Token: 0x02000003 RID: 3
	public class HY_MeetingInfo
	{
		// Token: 0x0600000E RID: 14 RVA: 0x00002888 File Offset: 0x00000A88
		public bool Exists(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from HY_MeetingInfo");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x0600000F RID: 15 RVA: 0x000028F0 File Offset: 0x00000AF0
		public bool Add(HY_MeetingInfo model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into HY_MeetingInfo(");
			stringBuilder.Append("Id,NO,Name,Depth,Master,RoomId,StartTime,EndTime,Remind,RemindType,RemindTime,SignIn,SignInTime,SignOut,SignOutTime,Publish,PublishTime,PublishBy,ColumnId,ColumnPath,LastEditBy,LastEditTime,Creator,CreateTime)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@Id,@NO,@Name,@Depth,@Master,@RoomId,@StartTime,@EndTime,@Remind,@RemindType,@RemindTime,@SignIn,@SignInTime,@SignOut,@SignOutTime,@Publish,@PublishTime,@PublishBy,@ColumnId,@ColumnPath,@LastEditBy,@LastEditTime,@Creator,@CreateTime)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@NO", SqlDbType.NVarChar, 50),
				new SqlParameter("@Name", SqlDbType.NVarChar, 256),
				new SqlParameter("@Depth", SqlDbType.NVarChar, 200),
				new SqlParameter("@Master", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@RoomId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@StartTime", SqlDbType.DateTime),
				new SqlParameter("@EndTime", SqlDbType.DateTime),
				new SqlParameter("@Remind", SqlDbType.TinyInt, 1),
				new SqlParameter("@RemindType", SqlDbType.NVarChar, 50),
				new SqlParameter("@RemindTime", SqlDbType.DateTime),
				new SqlParameter("@SignIn", SqlDbType.TinyInt, 1),
				new SqlParameter("@SignInTime", SqlDbType.DateTime),
				new SqlParameter("@SignOut", SqlDbType.TinyInt, 1),
				new SqlParameter("@SignOutTime", SqlDbType.DateTime),
				new SqlParameter("@Publish", SqlDbType.TinyInt, 1),
				new SqlParameter("@PublishTime", SqlDbType.DateTime),
				new SqlParameter("@PublishBy", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@LastEditBy", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@LastEditTime", SqlDbType.DateTime),
				new SqlParameter("@Creator", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateTime", SqlDbType.DateTime)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.NO;
			array[2].Value = model.Name;
			array[3].Value = model.Depth;
			array[4].Value = model.Master;
			array[5].Value = model.RoomId;
			array[6].Value = model.StartTime;
			array[7].Value = model.EndTime;
			array[8].Value = model.Remind;
			array[9].Value = model.RemindType;
			array[10].Value = model.RemindTime;
			array[11].Value = model.SignIn;
			array[12].Value = model.SignInTime;
			array[13].Value = model.SignOut;
			array[14].Value = model.SignOutTime;
			array[15].Value = model.Publish;
			array[16].Value = model.PublishTime;
			array[17].Value = model.PublishBy;
			array[18].Value = model.ColumnId;
			array[19].Value = model.ColumnPath;
			array[20].Value = model.LastEditBy;
			array[21].Value = model.LastEditTime;
			array[22].Value = model.Creator;
			array[23].Value = model.CreateTime;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000010 RID: 16 RVA: 0x00002CE4 File Offset: 0x00000EE4
		public bool Update(HY_MeetingInfo model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update HY_MeetingInfo set ");
			stringBuilder.Append("NO=@NO,");
			stringBuilder.Append("Name=@Name,");
			stringBuilder.Append("Depth=@Depth,");
			stringBuilder.Append("Master=@Master,");
			stringBuilder.Append("RoomId=@RoomId,");
			stringBuilder.Append("StartTime=@StartTime,");
			stringBuilder.Append("EndTime=@EndTime,");
			stringBuilder.Append("Remind=@Remind,");
			stringBuilder.Append("RemindType=@RemindType,");
			stringBuilder.Append("RemindTime=@RemindTime,");
			stringBuilder.Append("SignIn=@SignIn,");
			stringBuilder.Append("SignInTime=@SignInTime,");
			stringBuilder.Append("SignOut=@SignOut,");
			stringBuilder.Append("SignOutTime=@SignOutTime,");
			stringBuilder.Append("Publish=@Publish,");
			stringBuilder.Append("PublishTime=@PublishTime,");
			stringBuilder.Append("PublishBy=@PublishBy,");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("LastEditBy=@LastEditBy,");
			stringBuilder.Append("LastEditTime=@LastEditTime,");
			stringBuilder.Append("Creator=@Creator,");
			stringBuilder.Append("CreateTime=@CreateTime");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@NO", SqlDbType.NVarChar, 50),
				new SqlParameter("@Name", SqlDbType.NVarChar, 256),
				new SqlParameter("@Depth", SqlDbType.NVarChar, 200),
				new SqlParameter("@Master", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@RoomId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@StartTime", SqlDbType.DateTime),
				new SqlParameter("@EndTime", SqlDbType.DateTime),
				new SqlParameter("@Remind", SqlDbType.TinyInt, 1),
				new SqlParameter("@RemindType", SqlDbType.NVarChar, 50),
				new SqlParameter("@RemindTime", SqlDbType.DateTime),
				new SqlParameter("@SignIn", SqlDbType.TinyInt, 1),
				new SqlParameter("@SignInTime", SqlDbType.DateTime),
				new SqlParameter("@SignOut", SqlDbType.TinyInt, 1),
				new SqlParameter("@SignOutTime", SqlDbType.DateTime),
				new SqlParameter("@Publish", SqlDbType.TinyInt, 1),
				new SqlParameter("@PublishTime", SqlDbType.DateTime),
				new SqlParameter("@PublishBy", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@LastEditBy", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@LastEditTime", SqlDbType.DateTime),
				new SqlParameter("@Creator", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.NO;
			array[1].Value = model.Name;
			array[2].Value = model.Depth;
			array[3].Value = model.Master;
			array[4].Value = model.RoomId;
			array[5].Value = model.StartTime;
			array[6].Value = model.EndTime;
			array[7].Value = model.Remind;
			array[8].Value = model.RemindType;
			array[9].Value = model.RemindTime;
			array[10].Value = model.SignIn;
			array[11].Value = model.SignInTime;
			array[12].Value = model.SignOut;
			array[13].Value = model.SignOutTime;
			array[14].Value = model.Publish;
			array[15].Value = model.PublishTime;
			array[16].Value = model.PublishBy;
			array[17].Value = model.ColumnId;
			array[18].Value = model.ColumnPath;
			array[19].Value = model.LastEditBy;
			array[20].Value = model.LastEditTime;
			array[21].Value = model.Creator;
			array[22].Value = model.CreateTime;
			array[23].Value = model.Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000011 RID: 17 RVA: 0x000031D4 File Offset: 0x000013D4
		public bool Delete(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from HY_MeetingInfo ");
			stringBuilder.Append(" where Id=@Id ");
			stringBuilder.Append("delete from HY_PeopleAttend ");
			stringBuilder.Append(" where MeetingId=@Id ");
			stringBuilder.Append("delete from HY_Attachments ");
			stringBuilder.Append(" where MeetingId=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000012 RID: 18 RVA: 0x00003284 File Offset: 0x00001484
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from HY_MeetingInfo ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000013 RID: 19 RVA: 0x000032E0 File Offset: 0x000014E0
		public HY_MeetingInfo GetModel(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,NO,Name,Depth,Master,RoomId,StartTime,EndTime,Remind,RemindType,RemindTime,SignIn,SignInTime,SignOut,SignOutTime,Publish,PublishTime,PublishBy,ColumnId,ColumnPath,LastEditBy,LastEditTime,Creator,CreateTime from HY_MeetingInfo ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			HY_MeetingInfo hy_MeetingInfo = new HY_MeetingInfo();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			HY_MeetingInfo result;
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

		// Token: 0x06000014 RID: 20 RVA: 0x00003398 File Offset: 0x00001598
		public HY_MeetingInfo DataRowToModel(DataRow row)
		{
			HY_MeetingInfo hy_MeetingInfo = new HY_MeetingInfo();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					hy_MeetingInfo.Id = new Guid(row["Id"].ToString());
				}
				if (row["NO"] != null)
				{
					hy_MeetingInfo.NO = row["NO"].ToString();
				}
				if (row["Name"] != null)
				{
					hy_MeetingInfo.Name = row["Name"].ToString();
				}
				if (row["Depth"] != null)
				{
					hy_MeetingInfo.Depth = row["Depth"].ToString();
				}
				if (row["Master"] != null && row["Master"].ToString() != "")
				{
					hy_MeetingInfo.Master = new Guid(row["Master"].ToString());
				}
				if (row["RoomId"] != null && row["RoomId"].ToString() != "")
				{
					hy_MeetingInfo.RoomId = new Guid(row["RoomId"].ToString());
					HY_Room model = new HY_Room().GetModel(hy_MeetingInfo.RoomId);
					if (model != null)
					{
						hy_MeetingInfo.Where = model.RoomAddr + " " + model.RoomName;
					}
				}
				if (row["StartTime"] != null && row["StartTime"].ToString() != "")
				{
					hy_MeetingInfo.StartTime = DateTime.Parse(row["StartTime"].ToString());
				}
				if (row["EndTime"] != null && row["EndTime"].ToString() != "")
				{
					hy_MeetingInfo.EndTime = DateTime.Parse(row["EndTime"].ToString());
				}
				if (row["Remind"] != null && row["Remind"].ToString() != "")
				{
					hy_MeetingInfo.Remind = int.Parse(row["Remind"].ToString());
				}
				if (row["RemindType"] != null)
				{
					hy_MeetingInfo.RemindType = row["RemindType"].ToString();
				}
				if (row["RemindTime"] != null && row["RemindTime"].ToString() != "")
				{
					hy_MeetingInfo.RemindTime = DateTime.Parse(row["RemindTime"].ToString());
				}
				if (row["SignIn"] != null && row["SignIn"].ToString() != "")
				{
					hy_MeetingInfo.SignIn = int.Parse(row["SignIn"].ToString());
				}
				if (row["SignInTime"] != null && row["SignInTime"].ToString() != "")
				{
					hy_MeetingInfo.SignInTime = DateTime.Parse(row["SignInTime"].ToString());
				}
				if (row["SignOut"] != null && row["SignOut"].ToString() != "")
				{
					hy_MeetingInfo.SignOut = int.Parse(row["SignOut"].ToString());
				}
				if (row["SignOutTime"] != null && row["SignOutTime"].ToString() != "")
				{
					hy_MeetingInfo.SignOutTime = DateTime.Parse(row["SignOutTime"].ToString());
				}
				if (row["Publish"] != null && row["Publish"].ToString() != "")
				{
					hy_MeetingInfo.Publish = int.Parse(row["Publish"].ToString());
				}
				if (row["PublishTime"] != null && row["PublishTime"].ToString() != "")
				{
					hy_MeetingInfo.PublishTime = DateTime.Parse(row["PublishTime"].ToString());
				}
				if (row["PublishBy"] != null && row["PublishBy"].ToString() != "")
				{
					hy_MeetingInfo.PublishBy = new Guid(row["PublishBy"].ToString());
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					hy_MeetingInfo.ColumnId = int.Parse(row["ColumnId"].ToString());
				}
				if (row["ColumnPath"] != null)
				{
					hy_MeetingInfo.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["LastEditBy"] != null && row["LastEditBy"].ToString() != "")
				{
					hy_MeetingInfo.LastEditBy = new Guid(row["LastEditBy"].ToString());
				}
				if (row["LastEditTime"] != null && row["LastEditTime"].ToString() != "")
				{
					hy_MeetingInfo.LastEditTime = DateTime.Parse(row["LastEditTime"].ToString());
				}
				if (row["Creator"] != null && row["Creator"].ToString() != "")
				{
					hy_MeetingInfo.Creator = new Guid(row["Creator"].ToString());
				}
				if (row["CreateTime"] != null && row["CreateTime"].ToString() != "")
				{
					hy_MeetingInfo.CreateTime = DateTime.Parse(row["CreateTime"].ToString());
				}
			}
			return hy_MeetingInfo;
		}

		// Token: 0x06000015 RID: 21 RVA: 0x00003ABC File Offset: 0x00001CBC
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,NO,Name,Depth,Master,RoomId,StartTime,EndTime,Remind,RemindType,RemindTime,SignIn,SignInTime,SignOut,SignOutTime,Publish,PublishTime,PublishBy,ColumnId,ColumnPath,LastEditBy,LastEditTime,Creator,CreateTime ");
			stringBuilder.Append(" FROM HY_MeetingInfo ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000016 RID: 22 RVA: 0x00003B24 File Offset: 0x00001D24
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,NO,Name,Depth,Master,RoomId,StartTime,EndTime,Remind,RemindType,RemindTime,SignIn,SignInTime,SignOut,SignOutTime,Publish,PublishTime,PublishBy,ColumnId,ColumnPath,LastEditBy,LastEditTime,Creator,CreateTime ");
			stringBuilder.Append(" FROM HY_MeetingInfo ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000017 RID: 23 RVA: 0x00003BD0 File Offset: 0x00001DD0
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM HY_MeetingInfo ");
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

		// Token: 0x06000018 RID: 24 RVA: 0x00003C44 File Offset: 0x00001E44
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
			stringBuilder.Append(")AS Row, T.*  from HY_MeetingInfo T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000019 RID: 25 RVA: 0x00003D08 File Offset: 0x00001F08
		public string[] GetselUser(Guid MeetingInfoId, bool _judge)
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (_judge)
			{
				stringBuilder.Append(" select m.CName,m.UserId,c.UserName from dbo.HY_MeetingInfo h  ");
				stringBuilder.Append("  LEFT JOIN dbo.aspnet_Membership m  ON h.Master=m.UserId  ");
				stringBuilder.Append(" left join aspnet_Users c on m.UserId=c.UserId");
				stringBuilder.Append("  where h.Id=@MeetingInfoId  ");
			}
			else
			{
				stringBuilder.Append(" SELECT m.CName,m.UserId,c.UserName FROM dbo.HY_PeopleAttend p  ");
				stringBuilder.Append(" LEFT JOIN dbo.aspnet_Membership m ON p.UserId=m.UserId left join aspnet_Users c on m.UserId=c.UserId ");
				stringBuilder.Append("  where MeetingId=@MeetingInfoId  ");
			}
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@MeetingInfoId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = MeetingInfoId;
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			string[] array2 = new string[]
			{
				"",
				""
			};
			List<selUser> list = new List<selUser>();
			List<string> list2 = new List<string>();
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				foreach (object obj in dataSet.Tables[0].Rows)
				{
					DataRow dataRow = (DataRow)obj;
					if (dataRow["CName"] != null && !string.IsNullOrEmpty(dataRow["CName"].ToString()))
					{
						list2.Add(dataRow["CName"].ToString());
						list.Add(new selUser
						{
							Name = dataRow["CName"].ToString(),
							UserName = dataRow["UserName"].ToString(),
							UserId = dataRow["UserId"].ToString()
						});
					}
				}
				array2[0] = string.Join(",", list2);
				array2[1] = JsonConvert.SerializeObject(list, new JsonSerializerSettings
				{
					NullValueHandling = NullValueHandling.Ignore
				}).TrimStart(new char[]
				{
					'['
				}).TrimEnd(new char[]
				{
					']'
				}) + ",";
			}
			return array2;
		}

		// Token: 0x0600001A RID: 26 RVA: 0x00003F88 File Offset: 0x00002188
		public bool Update(HY_MeetingInfo model, List<HY_PeopleAttend> viewers, List<HY_Attachments> files)
		{
			int num = 0;
			using (SqlConnection sqlConnection = new SqlConnection(DbHelperSQL.Connection[0]))
			{
				sqlConnection.Open();
				SqlCommand sqlCommand = new SqlCommand();
				sqlCommand.Connection = sqlConnection;
				SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
				sqlCommand.Transaction = sqlTransaction;
				try
				{
					StringBuilder stringBuilder = new StringBuilder();
					stringBuilder.Clear();
					stringBuilder.Append("update HY_MeetingInfo set ");
					stringBuilder.Append("NO=@NO,");
					stringBuilder.Append("Name=@Name,");
					stringBuilder.Append("Depth=@Depth,");
					stringBuilder.Append("Master=@Master,");
					stringBuilder.Append("RoomId=@RoomId,");
					stringBuilder.Append("StartTime=@StartTime,");
					stringBuilder.Append("EndTime=@EndTime,");
					stringBuilder.Append("Remind=@Remind,");
					stringBuilder.Append("RemindType=@RemindType,");
					stringBuilder.Append("RemindTime=@RemindTime,");
					stringBuilder.Append("SignIn=@SignIn,");
					stringBuilder.Append("SignInTime=@SignInTime,");
					stringBuilder.Append("SignOut=@SignOut,");
					stringBuilder.Append("SignOutTime=@SignOutTime,");
					stringBuilder.Append("Publish=@Publish,");
					stringBuilder.Append("PublishTime=@PublishTime,");
					stringBuilder.Append("PublishBy=@PublishBy,");
					stringBuilder.Append("ColumnId=@ColumnId,");
					stringBuilder.Append("ColumnPath=@ColumnPath,");
					stringBuilder.Append("LastEditBy=@LastEditBy,");
					stringBuilder.Append("LastEditTime=@LastEditTime,");
					stringBuilder.Append("Creator=@Creator,");
					stringBuilder.Append("CreateTime=@CreateTime");
					stringBuilder.Append(" where Id=@Id ");
					SqlParameter[] array = new SqlParameter[]
					{
						new SqlParameter("@NO", SqlDbType.NVarChar, 50),
						new SqlParameter("@Name", SqlDbType.NVarChar, 256),
						new SqlParameter("@Depth", SqlDbType.NVarChar, 200),
						new SqlParameter("@Master", SqlDbType.UniqueIdentifier, 16),
						new SqlParameter("@RoomId", SqlDbType.UniqueIdentifier, 16),
						new SqlParameter("@StartTime", SqlDbType.DateTime),
						new SqlParameter("@EndTime", SqlDbType.DateTime),
						new SqlParameter("@Remind", SqlDbType.TinyInt, 1),
						new SqlParameter("@RemindType", SqlDbType.NVarChar, 50),
						new SqlParameter("@RemindTime", SqlDbType.DateTime),
						new SqlParameter("@SignIn", SqlDbType.TinyInt, 1),
						new SqlParameter("@SignInTime", SqlDbType.DateTime),
						new SqlParameter("@SignOut", SqlDbType.TinyInt, 1),
						new SqlParameter("@SignOutTime", SqlDbType.DateTime),
						new SqlParameter("@Publish", SqlDbType.TinyInt, 1),
						new SqlParameter("@PublishTime", SqlDbType.DateTime),
						new SqlParameter("@PublishBy", SqlDbType.UniqueIdentifier, 16),
						new SqlParameter("@ColumnId", SqlDbType.Int, 4),
						new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100),
						new SqlParameter("@LastEditBy", SqlDbType.UniqueIdentifier, 16),
						new SqlParameter("@LastEditTime", SqlDbType.DateTime),
						new SqlParameter("@Creator", SqlDbType.UniqueIdentifier, 16),
						new SqlParameter("@CreateTime", SqlDbType.DateTime),
						new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
					};
					array[0].Value = model.NO;
					array[1].Value = model.Name;
					array[2].Value = model.Depth;
					array[3].Value = model.Master;
					array[4].Value = model.RoomId;
					array[5].Value = model.StartTime;
					array[6].Value = model.EndTime;
					array[7].Value = model.Remind;
					array[8].Value = model.RemindType;
					array[9].Value = model.RemindTime;
					array[10].Value = model.SignIn;
					array[11].Value = model.SignInTime;
					array[12].Value = model.SignOut;
					array[13].Value = model.SignOutTime;
					array[14].Value = model.Publish;
					array[15].Value = model.PublishTime;
					array[16].Value = model.PublishBy;
					array[17].Value = model.ColumnId;
					array[18].Value = model.ColumnPath;
					array[19].Value = model.LastEditBy;
					array[20].Value = model.LastEditTime;
					array[21].Value = model.Creator;
					array[22].Value = model.CreateTime;
					array[23].Value = model.Id;
					HY_MeetingInfo.PrepareCommand(sqlCommand, sqlConnection, null, stringBuilder.ToString(), array);
					num = sqlCommand.ExecuteNonQuery();
					sqlCommand.Parameters.Clear();
					if (num > 0)
					{
						stringBuilder.Clear();
						stringBuilder.Append("delete from HY_PeopleAttend ");
						stringBuilder.Append(" where MeetingId=@Id ");
						SqlParameter[] array2 = new SqlParameter[]
						{
							new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
						};
						array2[0].Value = model.Id;
						HY_MeetingInfo.PrepareCommand(sqlCommand, sqlConnection, null, stringBuilder.ToString(), array2);
						sqlCommand.ExecuteNonQuery();
						sqlCommand.Parameters.Clear();
						if (viewers.Count > 0)
						{
							foreach (HY_PeopleAttend hy_PeopleAttend in viewers)
							{
								stringBuilder.Clear();
								stringBuilder.Append("insert into HY_PeopleAttend(Id,MeetingId,UserId,Name)");
								stringBuilder.Append(" values (@Id,@MeetingId,@UserId,@Name)");
								SqlParameter[] array3 = new SqlParameter[]
								{
									new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
									new SqlParameter("@MeetingId", SqlDbType.UniqueIdentifier, 16),
									new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
									new SqlParameter("@Name", SqlDbType.NVarChar, 50)
								};
								array3[0].Value = (hy_PeopleAttend.Id = Guid.NewGuid());
								array3[1].Value = model.Id;
								array3[2].Value = hy_PeopleAttend.UserId;
								array3[3].Value = hy_PeopleAttend.Name;
								HY_MeetingInfo.PrepareCommand(sqlCommand, sqlConnection, null, stringBuilder.ToString(), array3);
								sqlCommand.ExecuteNonQuery();
								sqlCommand.Parameters.Clear();
							}
						}
						stringBuilder.Clear();
						stringBuilder.Append("delete from HY_Attachments ");
						stringBuilder.Append(" where MeetingId=@Id ");
						SqlParameter[] array4 = new SqlParameter[]
						{
							new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
						};
						array4[0].Value = model.Id;
						HY_MeetingInfo.PrepareCommand(sqlCommand, sqlConnection, null, stringBuilder.ToString(), array4);
						sqlCommand.ExecuteNonQuery();
						sqlCommand.Parameters.Clear();
						if (viewers.Count > 0)
						{
							foreach (HY_Attachments hy_Attachments in files)
							{
								stringBuilder.Clear();
								stringBuilder.Append("insert into HY_Attachments(Id,MeetingId,Attachment,AttachName,CreateDate)");
								stringBuilder.Append(" values (@Id,@MeetingId,@Attachment,@AttachName,@CreateDate)");
								SqlParameter[] array5 = new SqlParameter[]
								{
									new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
									new SqlParameter("@MeetingId", SqlDbType.UniqueIdentifier, 16),
									new SqlParameter("@Attachment", SqlDbType.NVarChar, 256),
									new SqlParameter("@AttachName", SqlDbType.NVarChar, 100),
									new SqlParameter("@CreateDate", SqlDbType.DateTime)
								};
								array5[0].Value = Guid.NewGuid();
								array5[1].Value = model.Id;
								array5[2].Value = hy_Attachments.Attachment;
								array5[3].Value = hy_Attachments.AttachName;
								array5[4].Value = DateTime.Now;
								HY_MeetingInfo.PrepareCommand(sqlCommand, sqlConnection, null, stringBuilder.ToString(), array5);
								sqlCommand.ExecuteNonQuery();
								sqlCommand.Parameters.Clear();
							}
						}
						sqlTransaction.Commit();
					}
				}
				catch (SqlException ex)
				{
					num = 0;
					sqlTransaction.Rollback();
					throw new Exception(ex.Message);
				}
				finally
				{
					sqlCommand.Dispose();
					sqlConnection.Close();
				}
			}
			return num > 0;
		}

		// Token: 0x0600001B RID: 27 RVA: 0x0000497C File Offset: 0x00002B7C
		public bool Add(HY_MeetingInfo model, List<HY_PeopleAttend> viewers, List<HY_Attachments> files)
		{
			int num = 0;
			using (SqlConnection sqlConnection = new SqlConnection(DbHelperSQL.Connection[0]))
			{
				sqlConnection.Open();
				SqlCommand sqlCommand = new SqlCommand();
				sqlCommand.Connection = sqlConnection;
				SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
				sqlCommand.Transaction = sqlTransaction;
				try
				{
					StringBuilder stringBuilder = new StringBuilder();
					stringBuilder.Clear();
					stringBuilder.Append("insert into HY_MeetingInfo(");
					stringBuilder.Append("Id,NO,Name,Depth,Master,RoomId,StartTime,EndTime,Remind,RemindType,RemindTime,SignIn,SignInTime,SignOut,SignOutTime,Publish,PublishTime,PublishBy,ColumnId,ColumnPath,LastEditBy,LastEditTime,Creator,CreateTime)");
					stringBuilder.Append(" values (");
					stringBuilder.Append("@Id,@NO,@Name,@Depth,@Master,@RoomId,@StartTime,@EndTime,@Remind,@RemindType,@RemindTime,@SignIn,@SignInTime,@SignOut,@SignOutTime,@Publish,@PublishTime,@PublishBy,@ColumnId,@ColumnPath,@LastEditBy,@LastEditTime,@Creator,@CreateTime)");
					SqlParameter[] array = new SqlParameter[]
					{
						new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
						new SqlParameter("@NO", SqlDbType.NVarChar, 50),
						new SqlParameter("@Name", SqlDbType.NVarChar, 256),
						new SqlParameter("@Depth", SqlDbType.NVarChar, 200),
						new SqlParameter("@Master", SqlDbType.UniqueIdentifier, 16),
						new SqlParameter("@RoomId", SqlDbType.UniqueIdentifier, 16),
						new SqlParameter("@StartTime", SqlDbType.DateTime),
						new SqlParameter("@EndTime", SqlDbType.DateTime),
						new SqlParameter("@Remind", SqlDbType.TinyInt, 1),
						new SqlParameter("@RemindType", SqlDbType.NVarChar, 50),
						new SqlParameter("@RemindTime", SqlDbType.DateTime),
						new SqlParameter("@SignIn", SqlDbType.TinyInt, 1),
						new SqlParameter("@SignInTime", SqlDbType.DateTime),
						new SqlParameter("@SignOut", SqlDbType.TinyInt, 1),
						new SqlParameter("@SignOutTime", SqlDbType.DateTime),
						new SqlParameter("@Publish", SqlDbType.TinyInt, 1),
						new SqlParameter("@PublishTime", SqlDbType.DateTime),
						new SqlParameter("@PublishBy", SqlDbType.UniqueIdentifier, 16),
						new SqlParameter("@ColumnId", SqlDbType.Int, 4),
						new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100),
						new SqlParameter("@LastEditBy", SqlDbType.UniqueIdentifier, 16),
						new SqlParameter("@LastEditTime", SqlDbType.DateTime),
						new SqlParameter("@Creator", SqlDbType.UniqueIdentifier, 16),
						new SqlParameter("@CreateTime", SqlDbType.DateTime)
					};
					array[0].Value = model.Id;
					array[1].Value = model.NO;
					array[2].Value = model.Name;
					array[3].Value = model.Depth;
					array[4].Value = model.Master;
					array[5].Value = model.RoomId;
					array[6].Value = model.StartTime;
					array[7].Value = model.EndTime;
					array[8].Value = model.Remind;
					array[9].Value = model.RemindType;
					array[10].Value = model.RemindTime;
					array[11].Value = model.SignIn;
					array[12].Value = model.SignInTime;
					array[13].Value = model.SignOut;
					array[14].Value = model.SignOutTime;
					array[15].Value = model.Publish;
					array[16].Value = model.PublishTime;
					array[17].Value = model.PublishBy;
					array[18].Value = model.ColumnId;
					array[19].Value = model.ColumnPath;
					array[20].Value = model.LastEditBy;
					array[21].Value = model.LastEditTime;
					array[22].Value = model.Creator;
					array[23].Value = model.CreateTime;
					HY_MeetingInfo.PrepareCommand(sqlCommand, sqlConnection, null, stringBuilder.ToString(), array);
					num = sqlCommand.ExecuteNonQuery();
					sqlCommand.Parameters.Clear();
					if (num > 0)
					{
						if (viewers.Count > 0)
						{
							foreach (HY_PeopleAttend hy_PeopleAttend in viewers)
							{
								stringBuilder.Clear();
								stringBuilder.Append("insert into HY_PeopleAttend(Id,MeetingId,UserId,Name)");
								stringBuilder.Append(" values (@Id,@MeetingId,@UserId,@Name)");
								SqlParameter[] array2 = new SqlParameter[]
								{
									new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
									new SqlParameter("@MeetingId", SqlDbType.UniqueIdentifier, 16),
									new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
									new SqlParameter("@Name", SqlDbType.NVarChar, 50)
								};
								array2[0].Value = (hy_PeopleAttend.Id = Guid.NewGuid());
								array2[1].Value = model.Id;
								array2[2].Value = hy_PeopleAttend.UserId;
								array2[3].Value = hy_PeopleAttend.Name;
								HY_MeetingInfo.PrepareCommand(sqlCommand, sqlConnection, null, stringBuilder.ToString(), array2);
								sqlCommand.ExecuteNonQuery();
								sqlCommand.Parameters.Clear();
							}
						}
						if (viewers.Count > 0)
						{
							foreach (HY_Attachments hy_Attachments in files)
							{
								stringBuilder.Clear();
								stringBuilder.Append("insert into HY_Attachments(Id,MeetingId,Attachment,AttachName,CreateDate)");
								stringBuilder.Append(" values (@Id,@MeetingId,@Attachment,@AttachName,@CreateDate)");
								SqlParameter[] array3 = new SqlParameter[]
								{
									new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
									new SqlParameter("@MeetingId", SqlDbType.UniqueIdentifier, 16),
									new SqlParameter("@Attachment", SqlDbType.NVarChar, 256),
									new SqlParameter("@AttachName", SqlDbType.NVarChar, 100),
									new SqlParameter("@CreateDate", SqlDbType.DateTime)
								};
								array3[0].Value = Guid.NewGuid();
								array3[1].Value = model.Id;
								array3[2].Value = hy_Attachments.Attachment;
								array3[3].Value = hy_Attachments.AttachName;
								array3[4].Value = DateTime.Now;
								HY_MeetingInfo.PrepareCommand(sqlCommand, sqlConnection, null, stringBuilder.ToString(), array3);
								sqlCommand.ExecuteNonQuery();
								sqlCommand.Parameters.Clear();
							}
						}
						sqlTransaction.Commit();
					}
				}
				catch (SqlException ex)
				{
					num = 0;
					sqlTransaction.Rollback();
					throw new Exception(ex.Message);
				}
				finally
				{
					sqlCommand.Dispose();
					sqlConnection.Close();
				}
			}
			return num > 0;
		}

		// Token: 0x0600001C RID: 28 RVA: 0x00005168 File Offset: 0x00003368
		private static void PrepareCommand(SqlCommand cmd, SqlConnection conn, SqlTransaction trans, string cmdText, SqlParameter[] cmdParms)
		{
			if (conn.State != ConnectionState.Open)
			{
				conn.Open();
			}
			cmd.Connection = conn;
			cmd.CommandText = cmdText;
			if (trans != null)
			{
				cmd.Transaction = trans;
			}
			cmd.CommandType = CommandType.Text;
			if (cmdParms != null)
			{
				foreach (SqlParameter sqlParameter in cmdParms)
				{
					if ((sqlParameter.Direction == ParameterDirection.InputOutput || sqlParameter.Direction == ParameterDirection.Input) && sqlParameter.Value == null)
					{
						sqlParameter.Value = DBNull.Value;
					}
					cmd.Parameters.Add(sqlParameter);
				}
			}
		}
	}
}
