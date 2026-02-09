using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ClassBrand.Model;
using YunEdu.DBUtility;

namespace ClassBrand.BLL
{
	// Token: 0x02000013 RID: 19
	public class ecb_welcome_message
	{
		// Token: 0x060000C1 RID: 193 RVA: 0x0000B468 File Offset: 0x00009668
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

		// Token: 0x060000C2 RID: 194 RVA: 0x0000B4CC File Offset: 0x000096CC
		public bool Add(ecb_welcome_message model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into [ecb_welcome_message] (");
			stringBuilder.Append("Id,CoumnId,ColumnPath,MessageContent,IsEnable,StarTime,EndTime)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@Id,@CoumnId,@ColumnPath,@MessageContent,@IsEnable,@StarTime,@EndTime)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CoumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
				new SqlParameter("@MessageContent", SqlDbType.NVarChar, -1),
				new SqlParameter("@IsEnable", SqlDbType.Int, 4),
				new SqlParameter("@StarTime", SqlDbType.DateTime),
				new SqlParameter("@EndTime", SqlDbType.DateTime)
			};
			array[0].Value = model.Id;
			array[1].Value = model.CoumnId;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.MessageContent;
			array[4].Value = model.IsEnable;
			array[5].Value = model.StarTime;
			array[6].Value = model.EndTime;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060000C3 RID: 195 RVA: 0x0000B63C File Offset: 0x0000983C
		public bool Update(ecb_welcome_message model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update [ecb_welcome_message] set ");
			stringBuilder.Append("CoumnId=@CoumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("MessageContent=@MessageContent,");
			stringBuilder.Append("IsEnable=@IsEnable,");
			stringBuilder.Append("StarTime=@StarTime,");
			stringBuilder.Append("EndTime=@EndTime");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@CoumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
				new SqlParameter("@MessageContent", SqlDbType.NVarChar, -1),
				new SqlParameter("@IsEnable", SqlDbType.Int, 4),
				new SqlParameter("@StarTime", SqlDbType.DateTime),
				new SqlParameter("@EndTime", SqlDbType.DateTime),
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.CoumnId;
			array[1].Value = model.ColumnPath;
			array[2].Value = model.MessageContent;
			array[3].Value = model.IsEnable;
			array[4].Value = model.StarTime;
			array[5].Value = model.EndTime;
			array[6].Value = model.Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060000C4 RID: 196 RVA: 0x0000B7DC File Offset: 0x000099DC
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

		// Token: 0x060000C5 RID: 197 RVA: 0x0000B858 File Offset: 0x00009A58
		public ecb_welcome_message GetModel(string ColumnPath)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,CoumnId,ColumnPath,MessageContent,IsEnable,StarTime,EndTime ");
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

		// Token: 0x060000C6 RID: 198 RVA: 0x0000B914 File Offset: 0x00009B14
		public ecb_welcome_message DataRowToModel(DataRow row)
		{
			ecb_welcome_message ecb_welcome_message = new ecb_welcome_message();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					ecb_welcome_message.Id = new Guid(row["Id"].ToString());
				}
				if (row["CoumnId"] != null && row["CoumnId"].ToString() != "")
				{
					ecb_welcome_message.CoumnId = new int?(int.Parse(row["CoumnId"].ToString()));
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
			}
			return ecb_welcome_message;
		}

		// Token: 0x060000C7 RID: 199 RVA: 0x0000BB34 File Offset: 0x00009D34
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

		// Token: 0x060000C8 RID: 200 RVA: 0x0000BB9C File Offset: 0x00009D9C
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
	}
}
