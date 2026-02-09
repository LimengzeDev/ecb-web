using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YunEdu.DBUtility;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.SQLServerDAL
{
	// Token: 0x02000029 RID: 41
	public class JC_StationSMS_Info : IJC_StationSMS_Info
	{
		// Token: 0x0600022D RID: 557 RVA: 0x00023120 File Offset: 0x00021320
		public bool Exists(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from JC_StationSMS_Info");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x0600022E RID: 558 RVA: 0x00023188 File Offset: 0x00021388
		public bool Add(JC_StationSMS_Info model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into JC_StationSMS_Info(");
			stringBuilder.Append("ID,SchoolColumnID,SchoolColumnPath,NoteTitle,NoteContent,NoteDate,UserID,IsEnabled,SmsType)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@ID,@SchoolColumnID,@SchoolColumnPath,@NoteTitle,@NoteContent,@NoteDate,@UserID,@IsEnabled,@SmsType)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SchoolColumnID", SqlDbType.Int, 4),
				new SqlParameter("@SchoolColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@NoteTitle", SqlDbType.NVarChar, 255),
				new SqlParameter("@NoteContent", SqlDbType.NVarChar, -1),
				new SqlParameter("@NoteDate", SqlDbType.DateTime),
				new SqlParameter("@UserID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@IsEnabled", SqlDbType.Bit, 1),
				new SqlParameter("@SmsType", SqlDbType.Int, 4)
			};
			array[0].Value = model.ID;
			array[1].Value = model.SchoolColumnID;
			array[2].Value = model.SchoolColumnPath;
			array[3].Value = model.NoteTitle;
			array[4].Value = model.NoteContent;
			array[5].Value = model.NoteDate;
			array[6].Value = model.UserID;
			array[7].Value = model.IsEnabled;
			array[8].Value = model.SmsType;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600022F RID: 559 RVA: 0x00023340 File Offset: 0x00021540
		public bool Update(JC_StationSMS_Info model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update JC_StationSMS_Info set ");
			stringBuilder.Append("SchoolColumnID=@SchoolColumnID,");
			stringBuilder.Append("SchoolColumnPath=@SchoolColumnPath,");
			stringBuilder.Append("NoteTitle=@NoteTitle,");
			stringBuilder.Append("NoteContent=@NoteContent,");
			stringBuilder.Append("NoteDate=@NoteDate,");
			stringBuilder.Append("UserID=@UserID,");
			stringBuilder.Append("IsEnabled=@IsEnabled");
			stringBuilder.Append("SmsType=@SmsType");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@SchoolColumnID", SqlDbType.Int, 4),
				new SqlParameter("@SchoolColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@NoteTitle", SqlDbType.NVarChar, 255),
				new SqlParameter("@NoteContent", SqlDbType.NVarChar, -1),
				new SqlParameter("@NoteDate", SqlDbType.DateTime),
				new SqlParameter("@UserID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@IsEnabled", SqlDbType.Bit, 1),
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SmsType", SqlDbType.Int, 4)
			};
			array[0].Value = model.SchoolColumnID;
			array[1].Value = model.SchoolColumnPath;
			array[2].Value = model.NoteTitle;
			array[3].Value = model.NoteContent;
			array[4].Value = model.NoteDate;
			array[5].Value = model.UserID;
			array[6].Value = model.IsEnabled;
			array[7].Value = model.ID;
			array[8].Value = model.SmsType;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000230 RID: 560 RVA: 0x00023540 File Offset: 0x00021740
		public bool Delete(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from JC_StationSMS_Info ");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000231 RID: 561 RVA: 0x000235C0 File Offset: 0x000217C0
		public bool DeleteList(string IDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from JC_StationSMS_Info ");
			stringBuilder.Append(" where ID in (" + IDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000232 RID: 562 RVA: 0x0002361C File Offset: 0x0002181C
		public JC_StationSMS_Info GetModel(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 ID,SchoolColumnID,SchoolColumnPath,NoteTitle,NoteContent,NoteDate,UserID,IsEnabled,SmsType from JC_StationSMS_Info ");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			JC_StationSMS_Info jc_StationSMS_Info = new JC_StationSMS_Info();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			JC_StationSMS_Info result;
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

		// Token: 0x06000233 RID: 563 RVA: 0x000236D4 File Offset: 0x000218D4
		public JC_StationSMS_Info DataRowToModel(DataRow row)
		{
			JC_StationSMS_Info jc_StationSMS_Info = new JC_StationSMS_Info();
			if (row != null)
			{
				if (row["ID"] != null && row["ID"].ToString() != "")
				{
					jc_StationSMS_Info.ID = new Guid(row["ID"].ToString());
				}
				if (row["SchoolColumnID"] != null && row["SchoolColumnID"].ToString() != "")
				{
					jc_StationSMS_Info.SchoolColumnID = new int?(int.Parse(row["SchoolColumnID"].ToString()));
				}
				if (row["SchoolColumnPath"] != null)
				{
					jc_StationSMS_Info.SchoolColumnPath = row["SchoolColumnPath"].ToString();
				}
				if (row["NoteTitle"] != null)
				{
					jc_StationSMS_Info.NoteTitle = row["NoteTitle"].ToString();
				}
				if (row["NoteContent"] != null)
				{
					jc_StationSMS_Info.NoteContent = row["NoteContent"].ToString();
				}
				if (row["NoteDate"] != null && row["NoteDate"].ToString() != "")
				{
					jc_StationSMS_Info.NoteDate = new DateTime?(DateTime.Parse(row["NoteDate"].ToString()));
				}
				if (row["UserID"] != null && row["UserID"].ToString() != "")
				{
					jc_StationSMS_Info.UserID = new Guid(row["UserID"].ToString());
				}
				if (row["IsEnabled"] != null && row["IsEnabled"].ToString() != "")
				{
					if (row["IsEnabled"].ToString() == "1" || row["IsEnabled"].ToString().ToLower() == "true")
					{
						jc_StationSMS_Info.IsEnabled = true;
					}
					else
					{
						jc_StationSMS_Info.IsEnabled = false;
					}
				}
				if (row["SmsType"] != null && row["SmsType"].ToString() != "")
				{
					jc_StationSMS_Info.SmsType = new int?(int.Parse(row["SmsType"].ToString()));
				}
			}
			return jc_StationSMS_Info;
		}

		// Token: 0x06000234 RID: 564 RVA: 0x000239AC File Offset: 0x00021BAC
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ID,SchoolColumnID,SchoolColumnPath,NoteTitle,NoteContent,NoteDate,UserID,IsEnabled,SmsType ");
			stringBuilder.Append(" FROM JC_StationSMS_Info ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000235 RID: 565 RVA: 0x00023A14 File Offset: 0x00021C14
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" ID,SchoolColumnID,SchoolColumnPath,NoteTitle,NoteContent,NoteDate,UserID,IsEnabled,SmsType ");
			stringBuilder.Append(" FROM JC_StationSMS_Info ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000236 RID: 566 RVA: 0x00023AC0 File Offset: 0x00021CC0
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM JC_StationSMS_Info ");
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

		// Token: 0x06000237 RID: 567 RVA: 0x00023B34 File Offset: 0x00021D34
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
				stringBuilder.Append("order by T.ID desc");
			}
			stringBuilder.Append(")AS Row, T.*  from JC_StationSMS_Info T ");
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
