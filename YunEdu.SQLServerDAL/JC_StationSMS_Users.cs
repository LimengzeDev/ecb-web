using System;
using System.Collections;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YunEdu.DBUtility;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.SQLServerDAL
{
	// Token: 0x0200002A RID: 42
	public class JC_StationSMS_Users : IJC_StationSMS_Users
	{
		// Token: 0x06000239 RID: 569 RVA: 0x00023C04 File Offset: 0x00021E04
		public bool Exists(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from JC_StationSMS_Users");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x0600023A RID: 570 RVA: 0x00023C6C File Offset: 0x00021E6C
		public bool Add(JC_StationSMS_Users model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into JC_StationSMS_Users(");
			stringBuilder.Append("ID,StationID,Cname,UserName,IsRead,ReadTime)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@ID,@StationID,@Cname,@UserName,@IsRead,@ReadTime)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@StationID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Cname", SqlDbType.NVarChar, 100),
				new SqlParameter("@UserName", SqlDbType.NVarChar, 100),
				new SqlParameter("@IsRead", SqlDbType.Bit, 1),
				new SqlParameter("@ReadTime", SqlDbType.DateTime)
			};
			array[0].Value = model.ID;
			array[1].Value = model.StationID;
			array[2].Value = model.Cname;
			array[3].Value = model.UserName;
			array[4].Value = model.IsRead;
			array[5].Value = model.ReadTime;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600023B RID: 571 RVA: 0x00023DB8 File Offset: 0x00021FB8
		public bool Update(JC_StationSMS_Users model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update JC_StationSMS_Users set ");
			stringBuilder.Append("StationID=@StationID,");
			stringBuilder.Append("Cname=@Cname,");
			stringBuilder.Append("UserName=@UserName,");
			stringBuilder.Append("IsRead=@IsRead,");
			stringBuilder.Append("ReadTime=@ReadTime");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@StationID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Cname", SqlDbType.NVarChar, 100),
				new SqlParameter("@UserName", SqlDbType.NVarChar, 100),
				new SqlParameter("@IsRead", SqlDbType.Bit, 1),
				new SqlParameter("@ReadTime", SqlDbType.DateTime),
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.StationID;
			array[1].Value = model.Cname;
			array[2].Value = model.UserName;
			array[3].Value = model.IsRead;
			array[4].Value = model.ReadTime;
			array[5].Value = model.ID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600023C RID: 572 RVA: 0x00023F28 File Offset: 0x00022128
		public bool Delete(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from JC_StationSMS_Users ");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600023D RID: 573 RVA: 0x00023FA8 File Offset: 0x000221A8
		public bool DeleteList(string IDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from JC_StationSMS_Users ");
			stringBuilder.Append(" where ID in (" + IDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x0600023E RID: 574 RVA: 0x00024004 File Offset: 0x00022204
		public JC_StationSMS_Users GetModel(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 ID,StationID,Cname,UserName,IsRead,ReadTime from JC_StationSMS_Users ");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			JC_StationSMS_Users jc_StationSMS_Users = new JC_StationSMS_Users();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			JC_StationSMS_Users result;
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

		// Token: 0x0600023F RID: 575 RVA: 0x000240BC File Offset: 0x000222BC
		public JC_StationSMS_Users DataRowToModel(DataRow row)
		{
			JC_StationSMS_Users jc_StationSMS_Users = new JC_StationSMS_Users();
			if (row != null)
			{
				if (row["ID"] != null && row["ID"].ToString() != "")
				{
					jc_StationSMS_Users.ID = new Guid(row["ID"].ToString());
				}
				if (row["StationID"] != null && row["StationID"].ToString() != "")
				{
					jc_StationSMS_Users.StationID = new Guid(row["StationID"].ToString());
				}
				if (row["Cname"] != null)
				{
					jc_StationSMS_Users.Cname = row["Cname"].ToString();
				}
				if (row["UserName"] != null)
				{
					jc_StationSMS_Users.UserName = row["UserName"].ToString();
				}
				if (row["IsRead"] != null && row["IsRead"].ToString() != "")
				{
					if (row["IsRead"].ToString() == "1" || row["IsRead"].ToString().ToLower() == "true")
					{
						jc_StationSMS_Users.IsRead = true;
					}
					else
					{
						jc_StationSMS_Users.IsRead = false;
					}
				}
				if (row["ReadTime"] != null && row["ReadTime"].ToString() != "")
				{
					jc_StationSMS_Users.ReadTime = new DateTime?(DateTime.Parse(row["ReadTime"].ToString()));
				}
			}
			return jc_StationSMS_Users;
		}

		// Token: 0x06000240 RID: 576 RVA: 0x000242C0 File Offset: 0x000224C0
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ID,StationID,Cname,UserName,IsRead,ReadTime ");
			stringBuilder.Append(" FROM JC_StationSMS_Users ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000241 RID: 577 RVA: 0x00024328 File Offset: 0x00022528
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" ID,StationID,Cname,UserName,IsRead,ReadTime ");
			stringBuilder.Append(" FROM JC_StationSMS_Users ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000242 RID: 578 RVA: 0x000243D4 File Offset: 0x000225D4
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM JC_StationSMS_Users ");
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

		// Token: 0x06000243 RID: 579 RVA: 0x00024448 File Offset: 0x00022648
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
			stringBuilder.Append(")AS Row, T.*  from JC_StationSMS_Users T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000244 RID: 580 RVA: 0x0002450C File Offset: 0x0002270C
		public bool BatAdd(Guid StationSmsId, DataTable dtUsers)
		{
			if (StationSmsId != Guid.Empty && dtUsers.Rows.Count > 0 && dtUsers.Columns.Contains("UserName") && dtUsers.Columns.Contains("Name"))
			{
				ArrayList arrayList = new ArrayList();
				foreach (object obj in dtUsers.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					if (dataRow["UserName"].ToString() != "")
					{
						arrayList.Add(string.Format("INSERT INTO [YunEdu].[dbo].[JC_StationSMS_Users]\r\n                                                       ([ID],[StationID],[Cname],[UserName],[IsRead])\r\n                                                 VALUES\r\n                                                       ('{0}','{1}','{2}','{3}',{4})", new object[]
						{
							Guid.NewGuid(),
							StationSmsId,
							dataRow["Name"],
							dataRow["UserName"],
							0
						}));
					}
				}
				if (DbHelperSQL.ExecuteSqlTran(arrayList, null) > 0)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000245 RID: 581 RVA: 0x00024664 File Offset: 0x00022864
		public JC_StationSMS_Users GetModel(Guid ID, string UserName)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 ID,StationID,Cname,UserName,IsRead,ReadTime from JC_StationSMS_Users ");
			stringBuilder.Append(" where StationID=@ID and UserName=@UserName");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserName", SqlDbType.NVarChar, 100)
			};
			array[0].Value = ID;
			array[1].Value = UserName;
			JC_StationSMS_Users jc_StationSMS_Users = new JC_StationSMS_Users();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			JC_StationSMS_Users result;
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

		// Token: 0x06000246 RID: 582 RVA: 0x00024738 File Offset: 0x00022938
		public bool DeleteByStation(Guid StationSmsId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from JC_StationSMS_Users ");
			stringBuilder.Append(" where StationID ='" + StationSmsId.ToString() + "'");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}
	}
}
