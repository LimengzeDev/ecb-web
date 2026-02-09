using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YunEdu.DBUtility;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.SQLServerDAL
{
	// Token: 0x0200005C RID: 92
	public class SMS_Config : ISMS_Config
	{
		// Token: 0x060004FF RID: 1279 RVA: 0x00057FE0 File Offset: 0x000561E0
		public bool Exists(Guid Id)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			int num2;
			int num = DbHelperSQL.RunProcedure("UP_SMS_Config_Exists", array, out num2, null);
			return num == 1;
		}

		// Token: 0x06000500 RID: 1280 RVA: 0x00058044 File Offset: 0x00056244
		public bool Add(SMS_Config model)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@ApiInterfaceg", SqlDbType.NVarChar, 500),
				new SqlParameter("@Account", SqlDbType.NVarChar, 50),
				new SqlParameter("@Password", SqlDbType.NVarChar, 255),
				new SqlParameter("@Alipay", SqlDbType.NVarChar, 255),
				new SqlParameter("@AliService", SqlDbType.NVarChar, 50),
				new SqlParameter("@Alipartner", SqlDbType.NVarChar, 50),
				new SqlParameter("@AliSignType", SqlDbType.Int, 4),
				new SqlParameter("@IsEnable", SqlDbType.Bit, 1),
				new SqlParameter("@MaxSendCount", SqlDbType.Int, 4),
				new SqlParameter("@SignName", SqlDbType.NVarChar, 256)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.ColumnId;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.UserId;
			array[4].Value = model.CreateTime;
			array[5].Value = model.ApiInterfaceg;
			array[6].Value = model.Account;
			array[7].Value = model.Password;
			array[8].Value = model.Alipay;
			array[9].Value = model.AliService;
			array[10].Value = model.Alipartner;
			array[11].Value = model.AliSignType;
			array[12].Value = model.IsEnable;
			array[13].Value = model.MaxSendCount;
			array[14].Value = model.SignName;
			int num;
			DbHelperSQL.RunProcedure("UP_SMS_Config_ADD", array, out num, null);
			return num > 0;
		}

		// Token: 0x06000501 RID: 1281 RVA: 0x00058294 File Offset: 0x00056494
		public bool Update(SMS_Config model)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@ApiInterfaceg", SqlDbType.NVarChar, 500),
				new SqlParameter("@Account", SqlDbType.NVarChar, 50),
				new SqlParameter("@Password", SqlDbType.NVarChar, 255),
				new SqlParameter("@Alipay", SqlDbType.NVarChar, 255),
				new SqlParameter("@AliService", SqlDbType.NVarChar, 50),
				new SqlParameter("@Alipartner", SqlDbType.NVarChar, 50),
				new SqlParameter("@AliSignType", SqlDbType.Int, 4),
				new SqlParameter("@IsEnable", SqlDbType.Bit, 1),
				new SqlParameter("@MaxSendCount", SqlDbType.Int, 4),
				new SqlParameter("@SignName", SqlDbType.NVarChar, 256)
			};
			array[0].Value = model.Id;
			array[1].Value = model.ColumnId;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.UserId;
			array[4].Value = model.CreateTime;
			array[5].Value = model.ApiInterfaceg;
			array[6].Value = model.Account;
			array[7].Value = model.Password;
			array[8].Value = model.Alipay;
			array[9].Value = model.AliService;
			array[10].Value = model.Alipartner;
			array[11].Value = model.AliSignType;
			array[12].Value = model.IsEnable;
			array[13].Value = model.MaxSendCount;
			array[14].Value = model.SignName;
			DbHelperSQL.RunProcedure("UP_SMS_Config_Update", array, out num, null);
			return num > 0;
		}

		// Token: 0x06000502 RID: 1282 RVA: 0x000584E8 File Offset: 0x000566E8
		public bool Delete(Guid Id)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			DbHelperSQL.RunProcedure("UP_SMS_Config_Delete", array, out num, null);
			return num > 0;
		}

		// Token: 0x06000503 RID: 1283 RVA: 0x00058548 File Offset: 0x00056748
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from SMS_Config ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000504 RID: 1284 RVA: 0x000585A4 File Offset: 0x000567A4
		public SMS_Config GetModel(Guid Id)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			SMS_Config sms_Config = new SMS_Config();
			DataSet dataSet = DbHelperSQL.RunProcedure("UP_SMS_Config_GetModel", array, "ds", null);
			SMS_Config result;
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

		// Token: 0x06000505 RID: 1285 RVA: 0x00058640 File Offset: 0x00056840
		public SMS_Config DataRowToModel(DataRow row)
		{
			SMS_Config sms_Config = new SMS_Config();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					sms_Config.Id = new Guid(row["Id"].ToString());
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					sms_Config.ColumnId = new int?(int.Parse(row["ColumnId"].ToString()));
				}
				if (row["ColumnPath"] != null)
				{
					sms_Config.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["UserId"] != null && row["UserId"].ToString() != "")
				{
					sms_Config.UserId = new Guid(row["UserId"].ToString());
				}
				if (row["CreateTime"] != null && row["CreateTime"].ToString() != "")
				{
					sms_Config.CreateTime = new DateTime?(DateTime.Parse(row["CreateTime"].ToString()));
				}
				if (row["ApiInterfaceg"] != null)
				{
					sms_Config.ApiInterfaceg = row["ApiInterfaceg"].ToString();
				}
				if (row["Account"] != null)
				{
					sms_Config.Account = row["Account"].ToString();
				}
				if (row["Password"] != null)
				{
					sms_Config.Password = row["Password"].ToString();
				}
				if (row["Alipay"] != null)
				{
					sms_Config.Alipay = row["Alipay"].ToString();
				}
				if (row["AliService"] != null)
				{
					sms_Config.AliService = row["AliService"].ToString();
				}
				if (row["Alipartner"] != null)
				{
					sms_Config.Alipartner = row["Alipartner"].ToString();
				}
				if (row["AliSignType"] != null && row["AliSignType"].ToString() != "")
				{
					sms_Config.AliSignType = new int?(int.Parse(row["AliSignType"].ToString()));
				}
				if (row["IsEnable"] != null && row["IsEnable"].ToString() != "")
				{
					if (row["IsEnable"].ToString() == "1" || row["IsEnable"].ToString().ToLower() == "true")
					{
						sms_Config.IsEnable = true;
					}
					else
					{
						sms_Config.IsEnable = false;
					}
				}
				if (row["MaxSendCount"] != null && row["MaxSendCount"].ToString() != "")
				{
					sms_Config.MaxSendCount = new int?(int.Parse(row["MaxSendCount"].ToString()));
				}
				if (row["SignName"] != null)
				{
					sms_Config.SignName = row["SignName"].ToString();
				}
			}
			return sms_Config;
		}

		// Token: 0x06000506 RID: 1286 RVA: 0x00058A44 File Offset: 0x00056C44
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,ColumnId,ColumnPath,UserId,CreateTime,ApiInterfaceg,Account,Password,Alipay,AliService,Alipartner,AliSignType,IsEnable,MaxSendCount,SignName ");
			stringBuilder.Append(" FROM SMS_Config ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000507 RID: 1287 RVA: 0x00058AAC File Offset: 0x00056CAC
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,ColumnId,ColumnPath,UserId,CreateTime,ApiInterfaceg,Account,Password,Alipay,AliService,Alipartner,AliSignType,IsEnable,MaxSendCount,SignName ");
			stringBuilder.Append(" FROM SMS_Config ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000508 RID: 1288 RVA: 0x00058B58 File Offset: 0x00056D58
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM SMS_Config ");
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

		// Token: 0x06000509 RID: 1289 RVA: 0x00058BCC File Offset: 0x00056DCC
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
			stringBuilder.Append(")AS Row, T.*  from SMS_Config T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600050A RID: 1290 RVA: 0x00058C90 File Offset: 0x00056E90
		public SMS_Config GetModel(int columnId, string columnPath)
		{
			DataSet list = this.GetList(0, "charindex(columnpath,'" + columnPath + "')>0", "columnId desc");
			SMS_Config result;
			if (list != null && list.Tables.Count > 0 && list.Tables[0].Rows.Count > 0)
			{
				DataRow[] array = list.Tables[0].Select("columnId=" + columnId.ToString());
				DataRow dataRow;
				if (array.Length > 0)
				{
					dataRow = array[0];
				}
				else
				{
					dataRow = list.Tables[0].Rows[0];
				}
				if (dataRow != null)
				{
					result = this.DataRowToModel(dataRow);
				}
				else
				{
					result = null;
				}
			}
			else
			{
				result = null;
			}
			return result;
		}
	}
}
