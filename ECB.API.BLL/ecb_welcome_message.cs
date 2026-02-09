using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ECB.API.Common;
using ECB.API.Model;

namespace ECB.API.BLL
{
	// Token: 0x02000041 RID: 65
	public class ecb_welcome_message
	{
		// Token: 0x06000451 RID: 1105 RVA: 0x00040F80 File Offset: 0x0003F180
		public bool Exists(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from [ecb_welcome_message]");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier)
			};
			array[0].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000452 RID: 1106 RVA: 0x00040FE4 File Offset: 0x0003F1E4
		public bool Add(ecb_welcome_message model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into [ecb_welcome_message] (");
			stringBuilder.Append("Id,ColumnId,ColumnPath,MessageContent,IsEnable,StarTime,EndTime,Type,SendType,Ids)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@Id,@ColumnId,@ColumnPath,@MessageContent,@IsEnable,@StarTime,@EndTime,@Type,@SendType,@Ids)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
				new SqlParameter("@MessageContent", SqlDbType.NVarChar, -1),
				new SqlParameter("@IsEnable", SqlDbType.Int, 4),
				new SqlParameter("@StarTime", SqlDbType.DateTime),
				new SqlParameter("@EndTime", SqlDbType.DateTime),
				new SqlParameter("@Type", SqlDbType.Int, 4),
				new SqlParameter("@SendType", SqlDbType.Int, 4),
				new SqlParameter("@Ids", SqlDbType.NVarChar, -1)
			};
			array[0].Value = model.Id;
			array[1].Value = model.ColumnId;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.MessageContent;
			array[4].Value = model.IsEnable;
			array[5].Value = model.StarTime;
			array[6].Value = model.EndTime;
			array[7].Value = model.Type;
			array[8].Value = model.SendType;
			array[9].Value = model.Ids;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000453 RID: 1107 RVA: 0x000411BC File Offset: 0x0003F3BC
		public bool Update(ecb_welcome_message model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update [ecb_welcome_message] set ");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("MessageContent=@MessageContent,");
			stringBuilder.Append("IsEnable=@IsEnable,");
			stringBuilder.Append("StarTime=@StarTime,");
			stringBuilder.Append("EndTime=@EndTime,");
			stringBuilder.Append("Type=@Type,");
			stringBuilder.Append("SendType=@SendType,");
			stringBuilder.Append("Ids=@Ids");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
				new SqlParameter("@MessageContent", SqlDbType.NVarChar, -1),
				new SqlParameter("@IsEnable", SqlDbType.Int, 4),
				new SqlParameter("@StarTime", SqlDbType.DateTime),
				new SqlParameter("@EndTime", SqlDbType.DateTime),
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Type", SqlDbType.Int, 4),
				new SqlParameter("@SendType", SqlDbType.Int, 4),
				new SqlParameter("@Ids", SqlDbType.NVarChar, -1)
			};
			array[0].Value = model.ColumnId;
			array[1].Value = model.ColumnPath;
			array[2].Value = model.MessageContent;
			array[3].Value = model.IsEnable;
			array[4].Value = model.StarTime;
			array[5].Value = model.EndTime;
			array[6].Value = model.Id;
			array[7].Value = model.Type;
			array[8].Value = model.SendType;
			array[9].Value = model.Ids;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000454 RID: 1108 RVA: 0x000413E8 File Offset: 0x0003F5E8
		public bool Delete(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from [ecb_welcome_message] ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier)
			};
			array[0].Value = Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000455 RID: 1109 RVA: 0x00041464 File Offset: 0x0003F664
		public ecb_welcome_message GetModel(string ColumnPath)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,ColumnId,ColumnPath,MessageContent,IsEnable,StarTime,EndTime,Type,SendType,Ids ");
			stringBuilder.Append(" FROM ecb_welcome_message ");
			stringBuilder.Append(" where ColumnPath=@ColumnPath ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500)
			};
			array[0].Value = ColumnPath;
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			ecb_welcome_message result;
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

		// Token: 0x06000456 RID: 1110 RVA: 0x00041520 File Offset: 0x0003F720
		public ecb_welcome_message DataRowToModel(DataRow row)
		{
			ecb_welcome_message ecb_welcome_message = new ecb_welcome_message();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					ecb_welcome_message.Id = new Guid(row["Id"].ToString());
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					ecb_welcome_message.ColumnId = new int?(int.Parse(row["ColumnId"].ToString()));
				}
				if (row["ColumnPath"] != null)
				{
					ecb_welcome_message.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["MessageContent"] != null)
				{
					ecb_welcome_message.MessageContent = row["MessageContent"].ToString();
				}
				if (row["IsEnable"] != null && row["IsEnable"].ToString() != "")
				{
					ecb_welcome_message.IsEnable = new int?(int.Parse(row["IsEnable"].ToString()));
				}
				if (row["StarTime"] != null && row["StarTime"].ToString() != "")
				{
					ecb_welcome_message.StarTime = new DateTime?(DateTime.Parse(row["StarTime"].ToString()));
				}
				if (row["EndTime"] != null && row["EndTime"].ToString() != "")
				{
					ecb_welcome_message.EndTime = new DateTime?(DateTime.Parse(row["EndTime"].ToString()));
				}
				if (row["Type"] != null && row["Type"].ToString() != "")
				{
					ecb_welcome_message.Type = new int?(int.Parse(row["Type"].ToString()));
				}
				if (row["SendType"] != null && row["SendType"].ToString() != "")
				{
					ecb_welcome_message.SendType = new int?(int.Parse(row["SendType"].ToString()));
				}
				if (row["Ids"] != null && row["Ids"].ToString() != "")
				{
					ecb_welcome_message.Ids = row["Ids"].ToString();
				}
			}
			return ecb_welcome_message;
		}

		// Token: 0x06000457 RID: 1111 RVA: 0x00041838 File Offset: 0x0003FA38
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select * ");
			stringBuilder.Append(" FROM [ecb_welcome_message] ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000458 RID: 1112 RVA: 0x000418A0 File Offset: 0x0003FAA0
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" * ");
			stringBuilder.Append(" FROM ecb_welcome_message ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000459 RID: 1113 RVA: 0x0004194C File Offset: 0x0003FB4C
		public bool Exists(string ColumnPath)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from [ecb_welcome_message]");
			stringBuilder.Append(" where ColumnPath=@ColumnPath ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500)
			};
			array[0].Value = ColumnPath;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x0600045A RID: 1114 RVA: 0x000419B0 File Offset: 0x0003FBB0
		public ecb_welcome_message GetMessageModel(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,ColumnId,ColumnPath,MessageContent,IsEnable,StarTime,EndTime,Type,SendType,Ids ");
			stringBuilder.Append(" FROM ecb_welcome_message ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			ecb_welcome_message result;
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

		// Token: 0x0600045B RID: 1115 RVA: 0x00041A6C File Offset: 0x0003FC6C
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM ecb_welcome_message ");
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
	}
}
