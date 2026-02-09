using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using DBSX.Model;
using YunEdu.DBUtility;

namespace DBSX.BLL
{
	// Token: 0x02000003 RID: 3
	public class DBSX_Records
	{
		// Token: 0x0600000F RID: 15 RVA: 0x00002B80 File Offset: 0x00000D80
		public bool Exists(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from DBSX_Records");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000010 RID: 16 RVA: 0x00002BE0 File Offset: 0x00000DE0
		public bool Add(DBSX_Records model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into DBSX_Records(");
			stringBuilder.Append("Id,ColumnId,ColumnPath,Category,Content,StartTime,EndTime,IsNeedRemind,IsRemindedZN,IsRemindedWX,Level,UserId,Creator,CreateTime)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@Id,@ColumnId,@ColumnPath,@Category,@Content,@StartTime,@EndTime,@IsNeedRemind,@IsRemindedZN,@IsRemindedWX,@Level,@UserId,@Creator,@CreateTime)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 50),
				new SqlParameter("@Category", SqlDbType.NVarChar, 1),
				new SqlParameter("@Content", SqlDbType.NVarChar, -1),
				new SqlParameter("@StartTime", SqlDbType.DateTime),
				new SqlParameter("@EndTime", SqlDbType.DateTime),
				new SqlParameter("@IsNeedRemind", SqlDbType.Bit, 1),
				new SqlParameter("@IsRemindedZN", SqlDbType.Bit, 1),
				new SqlParameter("@IsRemindedWX", SqlDbType.Bit, 1),
				new SqlParameter("@Level", SqlDbType.NVarChar, 1),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Creator", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateTime", SqlDbType.DateTime)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.ColumnId;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.Category;
			array[4].Value = model.Content;
			array[5].Value = model.StartTime;
			array[6].Value = model.EndTime;
			array[7].Value = model.IsNeedRemind;
			array[8].Value = model.IsRemindedZN;
			array[9].Value = model.IsRemindedWX;
			array[10].Value = model.Level;
			array[11].Value = model.UserId;
			array[12].Value = model.Creator;
			array[13].Value = model.CreateTime;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000011 RID: 17 RVA: 0x00002E1C File Offset: 0x0000101C
		public bool Update(DBSX_Records model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update DBSX_Records set ");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("Category=@Category,");
			stringBuilder.Append("Content=@Content,");
			stringBuilder.Append("StartTime=@StartTime,");
			stringBuilder.Append("EndTime=@EndTime,");
			stringBuilder.Append("IsNeedRemind=@IsNeedRemind,");
			stringBuilder.Append("IsRemindedZN=@IsRemindedZN,");
			stringBuilder.Append("IsRemindedWX=@IsRemindedWX,");
			stringBuilder.Append("Level=@Level,");
			stringBuilder.Append("UserId=@UserId,");
			stringBuilder.Append("Creator=@Creator,");
			stringBuilder.Append("CreateTime=@CreateTime");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 50),
				new SqlParameter("@Category", SqlDbType.NVarChar, 1),
				new SqlParameter("@Content", SqlDbType.NVarChar, -1),
				new SqlParameter("@StartTime", SqlDbType.DateTime),
				new SqlParameter("@EndTime", SqlDbType.DateTime),
				new SqlParameter("@IsNeedRemind", SqlDbType.Bit, 1),
				new SqlParameter("@IsRemindedZN", SqlDbType.Bit, 1),
				new SqlParameter("@IsRemindedWX", SqlDbType.Bit, 1),
				new SqlParameter("@Level", SqlDbType.NVarChar, 1),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Creator", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.ColumnId;
			array[1].Value = model.ColumnPath;
			array[2].Value = model.Category;
			array[3].Value = model.Content;
			array[4].Value = model.StartTime;
			array[5].Value = model.EndTime;
			array[6].Value = model.IsNeedRemind;
			array[7].Value = model.IsRemindedZN;
			array[8].Value = model.IsRemindedWX;
			array[9].Value = model.Level;
			array[10].Value = model.UserId;
			array[11].Value = model.Creator;
			array[12].Value = model.CreateTime;
			array[13].Value = model.Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000012 RID: 18 RVA: 0x000030DC File Offset: 0x000012DC
		public bool Delete(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from DBSX_Records ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000013 RID: 19 RVA: 0x00003144 File Offset: 0x00001344
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from DBSX_Records ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000014 RID: 20 RVA: 0x00003190 File Offset: 0x00001390
		public DBSX_Records GetModel(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,ColumnId,ColumnPath,Category,Content,StartTime,EndTime,IsNeedRemind,IsRemindedZN,IsRemindedWX,Level,UserId,Creator,CreateTime from DBSX_Records ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			new DBSX_Records();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			return null;
		}

		// Token: 0x06000015 RID: 21 RVA: 0x00003230 File Offset: 0x00001430
		public DBSX_Records DataRowToModel(DataRow row)
		{
			DBSX_Records dbsx_Records = new DBSX_Records();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					dbsx_Records.Id = new Guid(row["Id"].ToString());
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					dbsx_Records.ColumnId = new int?(int.Parse(row["ColumnId"].ToString()));
				}
				if (row["ColumnPath"] != null)
				{
					dbsx_Records.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["Category"] != null)
				{
					dbsx_Records.Category = row["Category"].ToString();
				}
				if (row["Content"] != null)
				{
					dbsx_Records.Content = row["Content"].ToString();
				}
				if (row["StartTime"] != null && row["StartTime"].ToString() != "")
				{
					dbsx_Records.StartTime = new DateTime?(DateTime.Parse(row["StartTime"].ToString()));
				}
				if (row["EndTime"] != null && row["EndTime"].ToString() != "")
				{
					dbsx_Records.EndTime = new DateTime?(DateTime.Parse(row["EndTime"].ToString()));
				}
				if (row["IsNeedRemind"] != null && row["IsNeedRemind"].ToString() != "")
				{
					if (row["IsNeedRemind"].ToString() == "1" || row["IsNeedRemind"].ToString().ToLower() == "true")
					{
						dbsx_Records.IsNeedRemind = true;
					}
					else
					{
						dbsx_Records.IsNeedRemind = false;
					}
				}
				if (row["IsRemindedZN"] != null && row["IsRemindedZN"].ToString() != "")
				{
					if (row["IsRemindedZN"].ToString() == "1" || row["IsRemindedZN"].ToString().ToLower() == "true")
					{
						dbsx_Records.IsRemindedZN = true;
					}
					else
					{
						dbsx_Records.IsRemindedZN = false;
					}
				}
				if (row["IsRemindedWX"] != null && row["IsRemindedWX"].ToString() != "")
				{
					if (row["IsRemindedWX"].ToString() == "1" || row["IsRemindedWX"].ToString().ToLower() == "true")
					{
						dbsx_Records.IsRemindedWX = true;
					}
					else
					{
						dbsx_Records.IsRemindedWX = false;
					}
				}
				if (row["Level"] != null)
				{
					dbsx_Records.Level = row["Level"].ToString();
				}
				if (row["UserId"] != null && row["UserId"].ToString() != "")
				{
					dbsx_Records.UserId = new Guid(row["UserId"].ToString());
				}
				if (row["Creator"] != null && row["Creator"].ToString() != "")
				{
					dbsx_Records.Creator = new Guid(row["Creator"].ToString());
				}
				if (row["CreateTime"] != null && row["CreateTime"].ToString() != "")
				{
					dbsx_Records.CreateTime = new DateTime?(DateTime.Parse(row["CreateTime"].ToString()));
				}
			}
			return dbsx_Records;
		}

		// Token: 0x06000016 RID: 22 RVA: 0x00003628 File Offset: 0x00001828
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,ColumnId,ColumnPath,Category,Content,StartTime,EndTime,IsNeedRemind,IsRemindedZN,IsRemindedWX,Level,UserId,Creator,CreateTime ");
			stringBuilder.Append(" FROM DBSX_Records ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000017 RID: 23 RVA: 0x00003684 File Offset: 0x00001884
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,ColumnId,ColumnPath,Category,Content,StartTime,EndTime,IsNeedRemind,IsRemindedZN,IsRemindedWX,Level,UserId,Creator,CreateTime ");
			stringBuilder.Append(" FROM DBSX_Records ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000018 RID: 24 RVA: 0x0000371C File Offset: 0x0000191C
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM DBSX_Records ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), null);
			if (single == null)
			{
				return 0;
			}
			return Convert.ToInt32(single);
		}

		// Token: 0x06000019 RID: 25 RVA: 0x00003778 File Offset: 0x00001978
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
			stringBuilder.Append(")AS Row, T.*  from DBSX_Records T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600001A RID: 26 RVA: 0x0000382C File Offset: 0x00001A2C
		public bool Exists(Guid Id, Guid UserId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from DBSX_Records");
			stringBuilder.Append(" where Id=@Id and ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}
	}
}
