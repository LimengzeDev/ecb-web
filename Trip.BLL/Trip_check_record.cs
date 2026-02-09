using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using Trip.Model;
using YunEdu.DBUtility;

namespace Trip.BLL
{
	// Token: 0x02000003 RID: 3
	public class Trip_check_record
	{
		// Token: 0x06000011 RID: 17 RVA: 0x00002BF0 File Offset: 0x00000DF0
		public bool Exists(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from Trip_check_record");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000012 RID: 18 RVA: 0x00002C58 File Offset: 0x00000E58
		public bool Add(Trip_check_record model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into Trip_check_record(");
			stringBuilder.Append("Id,ColumnId,ColumnPath,TripId,FlowCode,CheckResult,Reason,LastEditor,LastEditTime)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@Id,@ColumnId,@ColumnPath,@TripId,@FlowCode,@CheckResult,@Reason,@LastEditor,@LastEditTime)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 50),
				new SqlParameter("@TripId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@FlowCode", SqlDbType.NVarChar, 3),
				new SqlParameter("@CheckResult", SqlDbType.Bit, 1),
				new SqlParameter("@Reason", SqlDbType.NVarChar, 500),
				new SqlParameter("@LastEditor", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@LastEditTime", SqlDbType.DateTime)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.ColumnId;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.TripId;
			array[4].Value = model.FlowCode;
			array[5].Value = model.CheckResult;
			array[6].Value = model.Reason;
			array[7].Value = model.LastEditor;
			array[8].Value = model.LastEditTime;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000013 RID: 19 RVA: 0x00002E10 File Offset: 0x00001010
		public bool Update(Trip_check_record model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update Trip_check_record set ");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("TripId=@TripId,");
			stringBuilder.Append("FlowCode=@FlowCode,");
			stringBuilder.Append("CheckResult=@CheckResult,");
			stringBuilder.Append("Reason=@Reason,");
			stringBuilder.Append("LastEditor=@LastEditor,");
			stringBuilder.Append("LastEditTime=@LastEditTime");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 50),
				new SqlParameter("@TripId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@FlowCode", SqlDbType.NVarChar, 3),
				new SqlParameter("@CheckResult", SqlDbType.Bit, 1),
				new SqlParameter("@Reason", SqlDbType.NVarChar, 500),
				new SqlParameter("@LastEditor", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@LastEditTime", SqlDbType.DateTime),
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.ColumnId;
			array[1].Value = model.ColumnPath;
			array[2].Value = model.TripId;
			array[3].Value = model.FlowCode;
			array[4].Value = model.CheckResult;
			array[5].Value = model.Reason;
			array[6].Value = model.LastEditor;
			array[7].Value = model.LastEditTime;
			array[8].Value = model.Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000014 RID: 20 RVA: 0x00003010 File Offset: 0x00001210
		public bool Delete(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from Trip_check_record ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000015 RID: 21 RVA: 0x00003090 File Offset: 0x00001290
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from Trip_check_record ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000016 RID: 22 RVA: 0x000030EC File Offset: 0x000012EC
		public Trip_check_record GetModel(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,ColumnId,ColumnPath,TripId,FlowCode,CheckResult,Reason,LastEditor,LastEditTime from Trip_check_record ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			Trip_check_record trip_check_record = new Trip_check_record();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			Trip_check_record result;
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

		// Token: 0x06000017 RID: 23 RVA: 0x000031A4 File Offset: 0x000013A4
		public Trip_check_record DataRowToModel(DataRow row)
		{
			Trip_check_record trip_check_record = new Trip_check_record();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					trip_check_record.Id = new Guid(row["Id"].ToString());
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					trip_check_record.ColumnId = new int?(int.Parse(row["ColumnId"].ToString()));
				}
				if (row["ColumnPath"] != null)
				{
					trip_check_record.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["TripId"] != null && row["TripId"].ToString() != "")
				{
					trip_check_record.TripId = new Guid(row["TripId"].ToString());
				}
				if (row["FlowCode"] != null)
				{
					trip_check_record.FlowCode = row["FlowCode"].ToString();
				}
				if (row["CheckResult"] != null && row["CheckResult"].ToString() != "")
				{
					if (row["CheckResult"].ToString() == "1" || row["CheckResult"].ToString().ToLower() == "true")
					{
						trip_check_record.CheckResult = true;
					}
					else
					{
						trip_check_record.CheckResult = false;
					}
				}
				if (row["Reason"] != null)
				{
					trip_check_record.Reason = row["Reason"].ToString();
				}
				if (row["LastEditor"] != null && row["LastEditor"].ToString() != "")
				{
					trip_check_record.LastEditor = new Guid(row["LastEditor"].ToString());
				}
				if (row["LastEditTime"] != null && row["LastEditTime"].ToString() != "")
				{
					trip_check_record.LastEditTime = new DateTime?(DateTime.Parse(row["LastEditTime"].ToString()));
				}
			}
			return trip_check_record;
		}

		// Token: 0x06000018 RID: 24 RVA: 0x00003478 File Offset: 0x00001678
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select * ");
			stringBuilder.Append(" FROM Trip_check_record ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000019 RID: 25 RVA: 0x000034E0 File Offset: 0x000016E0
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" * ");
			stringBuilder.Append(" FROM Trip_check_record ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600001A RID: 26 RVA: 0x0000358C File Offset: 0x0000178C
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM Trip_check_record ");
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

		// Token: 0x0600001B RID: 27 RVA: 0x00003600 File Offset: 0x00001800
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
			stringBuilder.Append(")AS Row, T.*  from Trip_check_record T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600001C RID: 28 RVA: 0x000036C4 File Offset: 0x000018C4
		public Trip_check_record GetModel(Guid TripId, string FlowCode)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,ColumnId,ColumnPath,TripId,FlowCode,CheckResult,Reason,LastEditor,LastEditTime from Trip_check_record ");
			stringBuilder.Append(" where TripId=@TripId and  FlowCode=@FlowCode ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@TripId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@FlowCode", SqlDbType.NVarChar, 10)
			};
			array[0].Value = TripId;
			array[1].Value = FlowCode;
			Trip_check_record trip_check_record = new Trip_check_record();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			Trip_check_record result;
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

		// Token: 0x0600001D RID: 29 RVA: 0x00003798 File Offset: 0x00001998
		public DataSet GetListSum(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select b.Id,d.CName, b.FlowGroupId,a.FlowCode,a.CheckResult,a.Reason,b.CheckFlowCode ");
			stringBuilder.Append(" FROM  Trip_check_record a left join Trip_list b on a.TripId = b.Id left join Trip_check_user c on a.FlowCode = c.FlowCode and b.FlowGroupId = c.FlowGroupId left join aspnet_Membership d on c.CheckUserId = d.UserId ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}
	}
}
