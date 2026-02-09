using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ECB.API.Common;
using ECB.API.Model;

namespace ECB.API.BLL
{
	// Token: 0x0200008F RID: 143
	public class xy_app_msg_receive
	{
		// Token: 0x06000944 RID: 2372 RVA: 0x0009C0CC File Offset: 0x0009A2CC
		public bool Exists(Guid id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from xy_app_msg_receive");
			stringBuilder.Append(" where ");
			stringBuilder.Append(" id = @id  ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000945 RID: 2373 RVA: 0x0009C140 File Offset: 0x0009A340
		public bool Add(xy_app_msg_receive model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into xy_app_msg_receive(");
			stringBuilder.Append("id,msgId,cateId,catePath,userId,isRead,read_time,msg_title,msg_content,send_time,push_time,gt_result, gt_taskId, gt_status");
			stringBuilder.Append(") values (");
			stringBuilder.Append("@id,@msgId,@cateId,@catePath,@userId,@isRead,@read_time,@msg_title,@msg_content,@send_time,@push_time,@gt_result, @gt_taskId, @gt_status");
			stringBuilder.Append(") ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@msgId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@cateId", SqlDbType.NVarChar, 50),
				new SqlParameter("@catePath", SqlDbType.NVarChar, 50),
				new SqlParameter("@userId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@isRead", SqlDbType.Int, 4),
				new SqlParameter("@read_time", SqlDbType.DateTime),
				new SqlParameter("@msg_title", SqlDbType.NVarChar, 50),
				new SqlParameter("@msg_content", SqlDbType.NVarChar, -1),
				new SqlParameter("@send_time", SqlDbType.DateTime),
				new SqlParameter("@push_time", SqlDbType.DateTime),
				new SqlParameter("@gt_result", SqlDbType.NVarChar, 50),
				new SqlParameter("@gt_taskId", SqlDbType.NVarChar, 50),
				new SqlParameter("@gt_status", SqlDbType.NVarChar, 50)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.msgId;
			array[2].Value = model.cateId;
			array[3].Value = model.catePath;
			array[4].Value = model.userId;
			array[5].Value = model.isRead;
			array[6].Value = model.read_time;
			array[7].Value = model.msg_title;
			array[8].Value = model.msg_content;
			array[9].Value = model.send_time;
			array[10].Value = model.push_time;
			array[11].Value = model.gt_result;
			array[12].Value = model.gt_taskId;
			array[13].Value = model.gt_status;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000946 RID: 2374 RVA: 0x0009C3B0 File Offset: 0x0009A5B0
		public bool Update(xy_app_msg_receive model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update xy_app_msg_receive set ");
			stringBuilder.Append(" id = @id , ");
			stringBuilder.Append(" msgId = @msgId , ");
			stringBuilder.Append(" cateId = @cateId , ");
			stringBuilder.Append(" catePath = @catePath , ");
			stringBuilder.Append(" userId = @userId , ");
			stringBuilder.Append(" isRead = @isRead , ");
			stringBuilder.Append(" read_time = @read_time , ");
			stringBuilder.Append(" send_time = @send_time , ");
			stringBuilder.Append(" msg_title = @msg_title , ");
			stringBuilder.Append(" msg_content = @msg_content,  ");
			stringBuilder.Append("push_time=@push_time, ");
			stringBuilder.Append("gt_result=@gt_result, ");
			stringBuilder.Append("gt_taskId=@gt_taskId, ");
			stringBuilder.Append("gt_status=@gt_status ");
			stringBuilder.Append(" where id=@id  ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@msgId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@cateId", SqlDbType.NVarChar, 50),
				new SqlParameter("@catePath", SqlDbType.NVarChar, 50),
				new SqlParameter("@userId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@isRead", SqlDbType.Int, 4),
				new SqlParameter("@read_time", SqlDbType.DateTime),
				new SqlParameter("@msg_title", SqlDbType.NVarChar, 50),
				new SqlParameter("@msg_content", SqlDbType.NVarChar, -1),
				new SqlParameter("@send_time", SqlDbType.DateTime),
				new SqlParameter("@push_time", SqlDbType.DateTime),
				new SqlParameter("@gt_result", SqlDbType.NVarChar, 50),
				new SqlParameter("@gt_taskId", SqlDbType.NVarChar, 50),
				new SqlParameter("@gt_status", SqlDbType.NVarChar, 50)
			};
			array[0].Value = model.id;
			array[1].Value = model.msgId;
			array[2].Value = model.cateId;
			array[3].Value = model.catePath;
			array[4].Value = model.userId;
			array[5].Value = model.isRead;
			array[6].Value = model.read_time;
			array[7].Value = model.msg_title;
			array[8].Value = model.msg_content;
			array[9].Value = model.send_time;
			array[10].Value = model.push_time;
			array[11].Value = model.gt_result;
			array[12].Value = model.gt_taskId;
			array[13].Value = model.gt_status;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000947 RID: 2375 RVA: 0x0009C6A8 File Offset: 0x0009A8A8
		public bool Delete(Guid id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from xy_app_msg_receive ");
			stringBuilder.Append(" where id=@id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000948 RID: 2376 RVA: 0x0009C728 File Offset: 0x0009A928
		public xy_app_msg_receive GetModel(Guid id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select id, msgId, cateId, catePath, userId, isRead, read_time, msg_title, msg_content,send_time,push_time,gt_result, gt_taskId, gt_status  ");
			stringBuilder.Append("  from xy_app_msg_receive ");
			stringBuilder.Append(" where id=@id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = id;
			xy_app_msg_receive xy_app_msg_receive = new xy_app_msg_receive();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			xy_app_msg_receive result;
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				if (dataSet.Tables[0].Rows[0]["id"].ToString() != "")
				{
					xy_app_msg_receive.id = new Guid(dataSet.Tables[0].Rows[0]["id"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["msgId"].ToString() != "")
				{
					xy_app_msg_receive.msgId = new Guid(dataSet.Tables[0].Rows[0]["msgId"].ToString());
				}
				xy_app_msg_receive.cateId = dataSet.Tables[0].Rows[0]["cateId"].ToString();
				xy_app_msg_receive.catePath = dataSet.Tables[0].Rows[0]["catePath"].ToString();
				if (dataSet.Tables[0].Rows[0]["userId"].ToString() != "")
				{
					xy_app_msg_receive.userId = new Guid(dataSet.Tables[0].Rows[0]["userId"].ToString());
				}
				if (dataSet.Tables[0].Rows[0]["isRead"].ToString() != "")
				{
					xy_app_msg_receive.isRead = new int?(int.Parse(dataSet.Tables[0].Rows[0]["isRead"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["read_time"].ToString() != "")
				{
					xy_app_msg_receive.read_time = new DateTime?(DateTime.Parse(dataSet.Tables[0].Rows[0]["read_time"].ToString()));
				}
				if (dataSet.Tables[0].Rows[0]["send_time"].ToString() != "")
				{
					xy_app_msg_receive.send_time = new DateTime?((DateTime)dataSet.Tables[0].Rows[0]["send_time"]);
				}
				if (dataSet.Tables[0].Rows[0]["push_time"].ToString() != "")
				{
					xy_app_msg_receive.push_time = new DateTime?((DateTime)dataSet.Tables[0].Rows[0]["push_time"]);
				}
				xy_app_msg_receive.msg_title = dataSet.Tables[0].Rows[0]["msg_title"].ToString();
				xy_app_msg_receive.msg_content = dataSet.Tables[0].Rows[0]["msg_content"].ToString();
				xy_app_msg_receive.gt_result = dataSet.Tables[0].Rows[0]["gt_result"].ToString();
				xy_app_msg_receive.gt_taskId = dataSet.Tables[0].Rows[0]["gt_taskId"].ToString();
				xy_app_msg_receive.gt_status = dataSet.Tables[0].Rows[0]["gt_status"].ToString();
				result = xy_app_msg_receive;
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06000949 RID: 2377 RVA: 0x0009CC14 File Offset: 0x0009AE14
		public DataSet GetAllUser()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("  select  '{UserId:'''+convert(nvarchar(50),UserId)+''',Cname:'''+CName+''',ClientId:'''+isnull(ClientId,'')+'''}' as UserInfo,\r\n                                        UserId, Cname,isnull(ClientId,'') as ClientId FROM aspnet_Membership  where isnull(ClientId,'')<>'' and ClientId<>'null'");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600094A RID: 2378 RVA: 0x0009CC44 File Offset: 0x0009AE44
		public DataSet GetMsgReceive()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(" select *,left(catePath,2) as RootCate FROM xy_app_msg_receive where userId is not null and isRead=0 and datediff(day,send_time,getdate())=0 and isnull(push_time,'')=''  order by send_time ");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600094B RID: 2379 RVA: 0x0009CC74 File Offset: 0x0009AE74
		public bool UpdatePushTime(Guid id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(" update xy_app_msg_receive set push_time=GETDATE() where id=@id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600094C RID: 2380 RVA: 0x0009CCE8 File Offset: 0x0009AEE8
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select * ");
			stringBuilder.Append(" FROM xy_app_msg_receive ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600094D RID: 2381 RVA: 0x0009CD50 File Offset: 0x0009AF50
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" * ");
			stringBuilder.Append(" FROM xy_app_msg_receive ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			if (filedOrder.Trim() != "")
			{
				stringBuilder.Append(" order by " + filedOrder);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600094E RID: 2382 RVA: 0x0009CE14 File Offset: 0x0009B014
		public DataSet GetAllList()
		{
			return this.GetList("");
		}

		// Token: 0x0600094F RID: 2383 RVA: 0x0009CE34 File Offset: 0x0009B034
		public xy_app_msg_receive GetModelByCache(Guid id)
		{
			string cacheKey = "xy_app_msg_receiveModel-" + id;
			object obj = DataCache.GetCache(cacheKey);
			if (obj == null)
			{
				try
				{
					obj = this.GetModel(id);
					if (obj != null)
					{
						int configInt = ConfigHelper.GetConfigInt("ModelCache");
						DataCache.SetCache(cacheKey, obj, DateTime.Now.AddMinutes((double)configInt), TimeSpan.Zero);
					}
				}
				catch
				{
				}
			}
			return (xy_app_msg_receive)obj;
		}

		// Token: 0x06000950 RID: 2384 RVA: 0x0009CECC File Offset: 0x0009B0CC
		public List<xy_app_msg_receive> GetModelList(string strWhere)
		{
			DataSet list = this.GetList(strWhere);
			return this.DataTableToList(list.Tables[0]);
		}

		// Token: 0x06000951 RID: 2385 RVA: 0x0009CEF8 File Offset: 0x0009B0F8
		public List<xy_app_msg_receive> DataTableToList(DataTable dt)
		{
			List<xy_app_msg_receive> list = new List<xy_app_msg_receive>();
			int count = dt.Rows.Count;
			if (count > 0)
			{
				for (int i = 0; i < count; i++)
				{
					xy_app_msg_receive xy_app_msg_receive = new xy_app_msg_receive();
					if (dt.Rows[i]["id"].ToString() != "")
					{
						xy_app_msg_receive.id = new Guid(dt.Rows[i]["id"].ToString());
					}
					if (dt.Rows[i]["msgId"].ToString() != "")
					{
						xy_app_msg_receive.msgId = new Guid(dt.Rows[i]["msgId"].ToString());
					}
					xy_app_msg_receive.cateId = dt.Rows[i]["cateId"].ToString();
					xy_app_msg_receive.catePath = dt.Rows[i]["catePath"].ToString();
					if (dt.Rows[i]["userId"].ToString() != "")
					{
						xy_app_msg_receive.userId = new Guid(dt.Rows[i]["userId"].ToString());
					}
					if (dt.Rows[i]["isRead"].ToString() != "")
					{
						xy_app_msg_receive.isRead = new int?(int.Parse(dt.Rows[i]["isRead"].ToString()));
					}
					if (dt.Rows[i]["read_time"].ToString() != "")
					{
						xy_app_msg_receive.read_time = new DateTime?(DateTime.Parse(dt.Rows[i]["read_time"].ToString()));
					}
					xy_app_msg_receive.msg_title = dt.Rows[i]["msg_title"].ToString();
					xy_app_msg_receive.msg_content = dt.Rows[i]["msg_content"].ToString();
					if (dt.Rows[i]["send_time"].ToString() != "")
					{
						xy_app_msg_receive.send_time = new DateTime?(DateTime.Parse(dt.Rows[i]["send_time"].ToString()));
					}
					xy_app_msg_receive.gt_result = dt.Rows[i]["gt_result"].ToString();
					xy_app_msg_receive.gt_taskId = dt.Rows[i]["gt_taskId"].ToString();
					xy_app_msg_receive.gt_status = dt.Rows[i]["gt_status"].ToString();
					list.Add(xy_app_msg_receive);
				}
			}
			return list;
		}

		// Token: 0x06000952 RID: 2386 RVA: 0x0009D260 File Offset: 0x0009B460
		public xy_app_msg_receive DataRowToModel(DataRow row)
		{
			xy_app_msg_receive xy_app_msg_receive = new xy_app_msg_receive();
			if (row != null)
			{
				if (row["id"] != null && row["id"].ToString() != "")
				{
					xy_app_msg_receive.id = new Guid(row["id"].ToString());
				}
				if (row["msgId"] != null && row["msgId"].ToString() != "")
				{
					xy_app_msg_receive.msgId = new Guid(row["msgId"].ToString());
				}
				xy_app_msg_receive.cateId = row["cateId"].ToString();
				xy_app_msg_receive.catePath = row["catePath"].ToString();
				if (row["userId"] != null && row["userId"].ToString() != "")
				{
					xy_app_msg_receive.userId = new Guid(row["userId"].ToString());
				}
				if (row["isRead"] != null && row["isRead"].ToString() != "")
				{
					xy_app_msg_receive.isRead = new int?(int.Parse(row["isRead"].ToString()));
				}
				if (row["read_time"] != null && row["read_time"].ToString() != "")
				{
					xy_app_msg_receive.read_time = new DateTime?(DateTime.Parse(row["read_time"].ToString()));
				}
				xy_app_msg_receive.msg_title = row["msg_title"].ToString();
				xy_app_msg_receive.msg_content = row["msg_content"].ToString();
				if (row["send_time"] != null && row["send_time"].ToString() != "")
				{
					xy_app_msg_receive.send_time = new DateTime?(DateTime.Parse(row["send_time"].ToString()));
				}
				xy_app_msg_receive.gt_result = row["gt_result"].ToString();
				xy_app_msg_receive.gt_taskId = row["gt_taskId"].ToString();
				xy_app_msg_receive.gt_status = row["gt_status"].ToString();
			}
			return xy_app_msg_receive;
		}

		// Token: 0x06000953 RID: 2387 RVA: 0x0009D518 File Offset: 0x0009B718
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM xy_app_msg_receive ");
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

		// Token: 0x06000954 RID: 2388 RVA: 0x0009D58C File Offset: 0x0009B78C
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
			stringBuilder.Append(")AS Row, T.*  from xy_app_msg_receive T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000955 RID: 2389 RVA: 0x0009D650 File Offset: 0x0009B850
		public DataSet GetList(int PageSize, int PageIndex, string strWhere)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@tblName", SqlDbType.VarChar, 255),
				new SqlParameter("@fldName", SqlDbType.VarChar, 255),
				new SqlParameter("@PageSize", SqlDbType.Int),
				new SqlParameter("@PageIndex", SqlDbType.Int),
				new SqlParameter("@IsReCount", SqlDbType.Bit),
				new SqlParameter("@OrderType", SqlDbType.Bit),
				new SqlParameter("@strWhere", SqlDbType.VarChar, 1000)
			};
			array[0].Value = "xy_app_msg_receive";
			array[1].Value = "id";
			array[2].Value = PageSize;
			array[3].Value = PageIndex;
			array[4].Value = 0;
			array[5].Value = 0;
			array[6].Value = strWhere;
			return DbHelperSQL.RunProcedure("UP_GetListByPage", array, "ds", null);
		}

		// Token: 0x06000956 RID: 2390 RVA: 0x0009D754 File Offset: 0x0009B954
		public DataSet GetList(int PageSize, int PageIndex, string ShowField, string strWhere, string OrderField)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@tblName", SqlDbType.NVarChar, 4000),
				new SqlParameter("@PageSize", SqlDbType.Int),
				new SqlParameter("@PageIndex", SqlDbType.Int),
				new SqlParameter("@ShowField", SqlDbType.NVarChar, 1000),
				new SqlParameter("@OrderField", SqlDbType.NVarChar, 1000),
				new SqlParameter("@strWhere", SqlDbType.NVarChar, 1000)
			};
			array[0].Value = "xy_app_msg_receive";
			array[1].Value = PageSize;
			array[2].Value = PageIndex;
			array[3].Value = ShowField;
			array[4].Value = OrderField;
			array[5].Value = strWhere;
			return DbHelperSQL.RunProcedure("UP_GetListByPage", array, "xy_app_msg_receive", 3600, null);
		}

		// Token: 0x06000957 RID: 2391 RVA: 0x0009D840 File Offset: 0x0009BA40
		public DataSet GetList(string pkFieldName, int PageSize, int PageIndex, string FieldShow, string strWhere, string orderConditon)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@tbName", SqlDbType.NVarChar, 255),
				new SqlParameter("@FieldKey", SqlDbType.NVarChar, 1000),
				new SqlParameter("@PageSize", SqlDbType.Int),
				new SqlParameter("@PageCurrent", SqlDbType.Int),
				new SqlParameter("@FieldShow", SqlDbType.NVarChar, 1000),
				new SqlParameter("@FieldOrder", SqlDbType.NVarChar, 1000),
				new SqlParameter("@Where", SqlDbType.NVarChar, 1000)
			};
			array[0].Value = "xy_app_msg_receive";
			array[1].Value = ((pkFieldName == "") ? "id" : pkFieldName);
			array[2].Value = PageSize;
			array[3].Value = PageIndex;
			array[4].Value = FieldShow;
			array[5].Value = orderConditon;
			array[6].Value = strWhere;
			return DbHelperSQL.RunProcedure("UP_GetRecordByPageOrder", array, "xy_app_msg_receive", 3600, null);
		}

		// Token: 0x06000958 RID: 2392 RVA: 0x0009D960 File Offset: 0x0009BB60
		public bool readlmsglist(string ids)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("UPDATE xy_app_msg_receive SET isRead = 1,read_time = GETDATE()");
			stringBuilder.Append("WHERE id in (" + ids + ")");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000959 RID: 2393 RVA: 0x0009D9BC File Offset: 0x0009BBBC
		public bool readlmsglist(Guid BusinessId, Guid userId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("UPDATE xy_app_msg_receive SET isRead = 1,read_time = GETDATE()");
			stringBuilder.Append(string.Concat(new object[]
			{
				"WHERE msgId IN(SELECT id FROM xy_app_msg WHERE businessId='",
				BusinessId,
				"' ) AND isRead=0 AND userId='",
				userId,
				"'"
			}));
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x0600095A RID: 2394 RVA: 0x0009DA40 File Offset: 0x0009BC40
		public bool ReadMessage(Guid userId, string businessIds)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update xy_app_msg_receive set isRead = 1,read_time = GETDATE() ");
			stringBuilder.Append(string.Concat(new object[]
			{
				"where msgId in (select id from xy_app_msg where businessId in (",
				businessIds,
				")) and userId='",
				userId,
				"'"
			}));
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x0600095B RID: 2395 RVA: 0x0009DAC0 File Offset: 0x0009BCC0
		public bool ReadMessageById(Guid id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update xy_app_msg_receive set isRead = 1,read_time = GETDATE() ");
			stringBuilder.Append("where id=@id");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600095C RID: 2396 RVA: 0x0009DB40 File Offset: 0x0009BD40
		public int GetNoReadCount(Guid userId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM xy_app_msg_receive ");
			stringBuilder.Append(" where userId=@userId and isRead=0 and push_time is not null");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@userId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = userId;
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), array, null);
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

		// Token: 0x0600095D RID: 2397 RVA: 0x0009DBC4 File Offset: 0x0009BDC4
		public int GetReadedCount(string businessId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM xy_app_msg_receive a LEFT JOIN xy_app_msg b ON a.msgId = b.id ");
			stringBuilder.Append(" where businessId=@businessId and isRead=1 ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@businessId", SqlDbType.NVarChar, 50)
			};
			array[0].Value = businessId;
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), array, null);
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

		// Token: 0x0600095E RID: 2398 RVA: 0x0009DC44 File Offset: 0x0009BE44
		public int GetNoReadCount(string businessId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM xy_app_msg_receive a LEFT JOIN xy_app_msg b ON a.msgId = b.id ");
			stringBuilder.Append(" where businessId=@businessId and isRead=0 ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@businessId", SqlDbType.NVarChar, 50)
			};
			array[0].Value = businessId;
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), array, null);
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

		// Token: 0x0600095F RID: 2399 RVA: 0x0009DCC4 File Offset: 0x0009BEC4
		public int GetReadStatus(string businessId, Guid userId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select a.* from xy_app_msg_receive a left join xy_app_msg b on a.msgId=b.id ");
			stringBuilder.Append("where b.businessId=@businessId and userId=@userId");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@businessId", SqlDbType.NVarChar, 50),
				new SqlParameter("@userId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = businessId;
			array[1].Value = userId;
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			int result;
			if (dataSet != null && dataSet.Tables.Count > 0 && dataSet.Tables[0].Rows.Count > 0)
			{
				xy_app_msg_receive xy_app_msg_receive = this.DataRowToModel(dataSet.Tables[0].Rows[0]);
				if (xy_app_msg_receive.isRead.Value == 1)
				{
					result = 1;
				}
				else
				{
					result = 0;
				}
			}
			else
			{
				result = 2;
			}
			return result;
		}

		// Token: 0x06000960 RID: 2400 RVA: 0x0009DDD4 File Offset: 0x0009BFD4
		public DataSet GetPreList(int count, Guid userId, Guid id, DateTime EndTime, string cateId, int isRead)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("select top " + count + " a.*,b.color,b.icon ");
			stringBuilder.AppendLine("from xy_app_msg_receive a left join xy_app_msg_cate b on a.cateId=b.id ");
			stringBuilder.AppendLine("where a.userId=@userId and a.push_time is not null and a.push_time<=@EndTime and a.id<>@id and a.isRead=@isRead ");
			if (!string.IsNullOrEmpty(cateId))
			{
				stringBuilder.AppendLine(" and a.cateId=@cateId");
			}
			stringBuilder.Append("order by a.push_time desc");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@userId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@EndTime", SqlDbType.DateTime),
				new SqlParameter("@cateId", SqlDbType.NVarChar, 10),
				new SqlParameter("@isRead", SqlDbType.Int, 4)
			};
			array[0].Value = userId;
			array[1].Value = id;
			array[2].Value = EndTime;
			array[3].Value = cateId;
			array[4].Value = isRead;
			return DbHelperSQL.Query(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000961 RID: 2401 RVA: 0x0009DEFC File Offset: 0x0009C0FC
		public DataTable getNoReadGuest(Guid ClassId)
		{
			string sqlstring = string.Format(" SELECT top 10 a.userid ,count(*) Count,b.Photo,b.CName\r\n         FROM xy_app_msg_receive a LEFT JOIN aspnet_Membership b ON a.userId=b.UserId WHERE isRead=0 AND cateId='06' AND a.userid IN(SELECT ID FROM JC_StudentInfos WHERE ClassID='{0}') GROUP BY a.userId,b.Photo,b.CName ORDER BY MAX(send_time) desc", ClassId);
			return DbHelperSQL.Query(sqlstring, null).Tables[0];
		}

		// Token: 0x06000962 RID: 2402 RVA: 0x0009DF34 File Offset: 0x0009C134
		public DataTable GetReadDetail(string businessId, string isread)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine(" SELECT c.UserId,c.CName,c.Photo,CASE c.TeacherNo WHEN '' THEN '家长' ELSE '教师' END AS ident FROM xy_app_msg_receive a LEFT JOIN xy_app_msg b ON a.msgId = b.id LEFT JOIN aspnet_Membership c ON c.UserId = a.userId");
			if (isread != "")
			{
				stringBuilder.AppendFormat(" WHERE  businessId = '{0}' AND a.isRead ={1} AND c.CName IS NOT NULL", businessId, isread);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null).Tables[0];
		}

		// Token: 0x06000963 RID: 2403 RVA: 0x0009DF94 File Offset: 0x0009C194
		public bool RemindAgain(string businessIds)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update xy_app_msg_receive set push_time = NULL ");
			stringBuilder.Append("where msgId in (select id from xy_app_msg where businessId in ('" + businessIds + "')) and isRead = 0 and push_time is not null");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}
	}
}
