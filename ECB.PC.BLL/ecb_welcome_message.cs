using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ECB.PC.Model;
using YunEdu.DBUtility;

namespace ECB.PC.BLL
{
	// Token: 0x0200003B RID: 59
	public class ecb_welcome_message
	{
		// Token: 0x06000321 RID: 801 RVA: 0x0002CAB8 File Offset: 0x0002ACB8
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

		// Token: 0x06000322 RID: 802 RVA: 0x0002CB1C File Offset: 0x0002AD1C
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
			array[0].Value = Guid.NewGuid();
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

		// Token: 0x06000323 RID: 803 RVA: 0x0002CCE4 File Offset: 0x0002AEE4
		public bool Update(ecb_welcome_message model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update ecb_welcome_message set ");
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
				new SqlParameter("@Type", SqlDbType.Int, 4),
				new SqlParameter("@SendType", SqlDbType.Int, 4),
				new SqlParameter("@Ids", SqlDbType.NVarChar, -1),
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.ColumnId;
			array[1].Value = model.ColumnPath;
			array[2].Value = model.MessageContent;
			array[3].Value = model.IsEnable;
			array[4].Value = model.StarTime;
			array[5].Value = model.EndTime;
			array[6].Value = model.Type;
			array[7].Value = model.SendType;
			array[8].Value = model.Ids;
			array[9].Value = model.Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000324 RID: 804 RVA: 0x0002CF00 File Offset: 0x0002B100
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

		// Token: 0x06000325 RID: 805 RVA: 0x0002CF78 File Offset: 0x0002B178
		public ecb_welcome_message GetModel(string ColumnPath)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,ColumnId,ColumnPath,MessageContent,IsEnable,StarTime,EndTime,Type,SendType,Ids");
			stringBuilder.Append(" FROM ecb_welcome_message ");
			stringBuilder.Append(" where ColumnPath=@ColumnPath ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500)
			};
			array[0].Value = ColumnPath;
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			bool flag = dataSet.Tables[0].Rows.Count > 0;
			ecb_welcome_message result;
			if (flag)
			{
				result = this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06000326 RID: 806 RVA: 0x0002D02C File Offset: 0x0002B22C
		public ecb_welcome_message DataRowToModel(DataRow row)
		{
			ecb_welcome_message ecb_welcome_message = new ecb_welcome_message();
			bool flag = row != null;
			if (flag)
			{
				bool flag2 = row["Id"] != null && row["Id"].ToString() != "";
				if (flag2)
				{
					ecb_welcome_message.Id = new Guid(row["Id"].ToString());
				}
				bool flag3 = row["ColumnId"] != null && row["ColumnId"].ToString() != "";
				if (flag3)
				{
					ecb_welcome_message.ColumnId = new int?(int.Parse(row["ColumnId"].ToString()));
				}
				bool flag4 = row["ColumnPath"] != null;
				if (flag4)
				{
					ecb_welcome_message.ColumnPath = row["ColumnPath"].ToString();
				}
				bool flag5 = row["MessageContent"] != null;
				if (flag5)
				{
					ecb_welcome_message.MessageContent = row["MessageContent"].ToString();
				}
				bool flag6 = row["IsEnable"] != null && row["IsEnable"].ToString() != "";
				if (flag6)
				{
					ecb_welcome_message.IsEnable = new int?(int.Parse(row["IsEnable"].ToString()));
				}
				bool flag7 = row["StarTime"] != null && row["StarTime"].ToString() != "";
				if (flag7)
				{
					ecb_welcome_message.StarTime = new DateTime?(DateTime.Parse(row["StarTime"].ToString()));
				}
				bool flag8 = row["EndTime"] != null && row["EndTime"].ToString() != "";
				if (flag8)
				{
					ecb_welcome_message.EndTime = new DateTime?(DateTime.Parse(row["EndTime"].ToString()));
				}
				bool flag9 = row["Type"] != null && row["Type"].ToString() != "";
				if (flag9)
				{
					ecb_welcome_message.Type = new int?(int.Parse(row["Type"].ToString()));
				}
				bool flag10 = row["SendType"] != null && row["SendType"].ToString() != "";
				if (flag10)
				{
					ecb_welcome_message.SendType = new int?(int.Parse(row["SendType"].ToString()));
				}
				bool flag11 = row["Ids"] != null;
				if (flag11)
				{
					ecb_welcome_message.Ids = row["Ids"].ToString();
				}
			}
			return ecb_welcome_message;
		}

		// Token: 0x06000327 RID: 807 RVA: 0x0002D318 File Offset: 0x0002B518
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select * ");
			stringBuilder.Append(" FROM [ecb_welcome_message] ");
			bool flag = strWhere.Trim() != "";
			if (flag)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000328 RID: 808 RVA: 0x0002D37C File Offset: 0x0002B57C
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

		// Token: 0x06000329 RID: 809 RVA: 0x0002D3E0 File Offset: 0x0002B5E0
		public ecb_welcome_message GetModel(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,ColumnId,ColumnPath,MessageContent,IsEnable,StarTime,EndTime,Type,SendType,Ids");
			stringBuilder.Append(" FROM ecb_welcome_message ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier)
			};
			array[0].Value = Id;
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			bool flag = dataSet.Tables[0].Rows.Count > 0;
			ecb_welcome_message result;
			if (flag)
			{
				result = this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			else
			{
				result = null;
			}
			return result;
		}
	}
}
