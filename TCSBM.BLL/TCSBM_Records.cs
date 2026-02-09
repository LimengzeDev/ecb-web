using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using TCSBM.Model;
using YunEdu.DBUtility;

namespace TCSBM.BLL
{
	// Token: 0x02000004 RID: 4
	public class TCSBM_Records
	{
		// Token: 0x0600001E RID: 30 RVA: 0x00003240 File Offset: 0x00001440
		public bool Exists(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from TCSBM_Records");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x0600001F RID: 31 RVA: 0x000032A8 File Offset: 0x000014A8
		public bool Add(TCSBM_Records model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into TCSBM_Records(");
			stringBuilder.Append("Id,Name,ColumnId,ColumnPath,Description,StartTime,EndTime,EnrollStartTime,EnrollEndTime,QueryCheckTime,QueryResultTime,TestDate,TestPlace,EnrolNum,PermitDesc,IsEnable,Creator,CreateTime)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@Id,@Name,@ColumnId,@ColumnPath,@Description,@StartTime,@EndTime,@EnrollStartTime,@EnrollEndTime,@QueryCheckTime,@QueryResultTime,@TestDate,@TestPlace,@EnrolNum,@PermitDesc,@IsEnable,@Creator,@CreateTime)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Name", SqlDbType.NVarChar, 50),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 50),
				new SqlParameter("@Description", SqlDbType.NVarChar, -1),
				new SqlParameter("@StartTime", SqlDbType.DateTime),
				new SqlParameter("@EndTime", SqlDbType.DateTime),
				new SqlParameter("@EnrollStartTime", SqlDbType.DateTime),
				new SqlParameter("@EnrollEndTime", SqlDbType.DateTime),
				new SqlParameter("@QueryCheckTime", SqlDbType.DateTime),
				new SqlParameter("@QueryResultTime", SqlDbType.DateTime),
				new SqlParameter("@TestDate", SqlDbType.DateTime),
				new SqlParameter("@TestPlace", SqlDbType.NVarChar, 500),
				new SqlParameter("@EnrolNum", SqlDbType.Int, 4),
				new SqlParameter("@PermitDesc", SqlDbType.NVarChar, -1),
				new SqlParameter("@IsEnable", SqlDbType.Bit, 1),
				new SqlParameter("@Creator", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateTime", SqlDbType.DateTime)
			};
			array[0].Value = model.Id;
			array[1].Value = model.Name;
			array[2].Value = model.ColumnId;
			array[3].Value = model.ColumnPath;
			array[4].Value = model.Description;
			array[5].Value = model.StartTime;
			array[6].Value = model.EndTime;
			array[7].Value = model.EnrollStartTime;
			array[8].Value = model.EnrollEndTime;
			array[9].Value = model.QueryCheckTime;
			array[10].Value = model.QueryResultTime;
			array[11].Value = model.TestDate;
			array[12].Value = model.TestPlace;
			array[13].Value = model.EnrolNum;
			array[14].Value = model.PermitDesc;
			array[15].Value = model.IsEnable;
			array[16].Value = model.Creator;
			array[17].Value = model.CreateTime;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000020 RID: 32 RVA: 0x000035A8 File Offset: 0x000017A8
		public bool Update(TCSBM_Records model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update TCSBM_Records set ");
			stringBuilder.Append("Name=@Name,");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("Description=@Description,");
			stringBuilder.Append("StartTime=@StartTime,");
			stringBuilder.Append("EndTime=@EndTime,");
			stringBuilder.Append("EnrollStartTime=@EnrollStartTime,");
			stringBuilder.Append("EnrollEndTime=@EnrollEndTime,");
			stringBuilder.Append("QueryCheckTime=@QueryCheckTime,");
			stringBuilder.Append("QueryResultTime=@QueryResultTime,");
			stringBuilder.Append("TestDate=@TestDate,");
			stringBuilder.Append("TestPlace=@TestPlace,");
			stringBuilder.Append("EnrolNum=@EnrolNum,");
			stringBuilder.Append("PermitDesc=@PermitDesc,");
			stringBuilder.Append("IsEnable=@IsEnable,");
			stringBuilder.Append("Creator=@Creator,");
			stringBuilder.Append("CreateTime=@CreateTime");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Name", SqlDbType.NVarChar, 50),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 50),
				new SqlParameter("@Description", SqlDbType.NVarChar, -1),
				new SqlParameter("@StartTime", SqlDbType.DateTime),
				new SqlParameter("@EndTime", SqlDbType.DateTime),
				new SqlParameter("@EnrollStartTime", SqlDbType.DateTime),
				new SqlParameter("@EnrollEndTime", SqlDbType.DateTime),
				new SqlParameter("@QueryCheckTime", SqlDbType.DateTime),
				new SqlParameter("@QueryResultTime", SqlDbType.DateTime),
				new SqlParameter("@TestDate", SqlDbType.DateTime),
				new SqlParameter("@TestPlace", SqlDbType.NVarChar, 500),
				new SqlParameter("@EnrolNum", SqlDbType.Int, 4),
				new SqlParameter("@PermitDesc", SqlDbType.NVarChar, -1),
				new SqlParameter("@IsEnable", SqlDbType.Bit, 1),
				new SqlParameter("@Creator", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.Name;
			array[1].Value = model.ColumnId;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.Description;
			array[4].Value = model.StartTime;
			array[5].Value = model.EndTime;
			array[6].Value = model.EnrollStartTime;
			array[7].Value = model.EnrollEndTime;
			array[8].Value = model.QueryCheckTime;
			array[9].Value = model.QueryResultTime;
			array[10].Value = model.TestDate;
			array[11].Value = model.TestPlace;
			array[12].Value = model.EnrolNum;
			array[13].Value = model.PermitDesc;
			array[14].Value = model.IsEnable;
			array[15].Value = model.Creator;
			array[16].Value = model.CreateTime;
			array[17].Value = model.Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000021 RID: 33 RVA: 0x0000395C File Offset: 0x00001B5C
		public bool Delete(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from TCSBM_Records ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000022 RID: 34 RVA: 0x000039DC File Offset: 0x00001BDC
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from TCSBM_Records ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000023 RID: 35 RVA: 0x00003A38 File Offset: 0x00001C38
		public TCSBM_Records GetModel(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,Name,ColumnId,ColumnPath,Description,StartTime,EndTime,EnrollStartTime,EnrollEndTime,QueryCheckTime,QueryResultTime,TestDate,TestPlace,EnrolNum,PermitDesc,IsEnable,Creator,CreateTime from TCSBM_Records ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			TCSBM_Records tcsbm_Records = new TCSBM_Records();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			TCSBM_Records result;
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

		// Token: 0x06000024 RID: 36 RVA: 0x00003AF0 File Offset: 0x00001CF0
		public TCSBM_Records DataRowToModel(DataRow row)
		{
			TCSBM_Records tcsbm_Records = new TCSBM_Records();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					tcsbm_Records.Id = new Guid(row["Id"].ToString());
				}
				if (row["Name"] != null)
				{
					tcsbm_Records.Name = row["Name"].ToString();
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					tcsbm_Records.ColumnId = new int?(int.Parse(row["ColumnId"].ToString()));
				}
				if (row["ColumnPath"] != null)
				{
					tcsbm_Records.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["Description"] != null)
				{
					tcsbm_Records.Description = row["Description"].ToString();
				}
				if (row["StartTime"] != null && row["StartTime"].ToString() != "")
				{
					tcsbm_Records.StartTime = new DateTime?(DateTime.Parse(row["StartTime"].ToString()));
				}
				if (row["EndTime"] != null && row["EndTime"].ToString() != "")
				{
					tcsbm_Records.EndTime = new DateTime?(DateTime.Parse(row["EndTime"].ToString()));
				}
				if (row["EnrollStartTime"] != null && row["EnrollStartTime"].ToString() != "")
				{
					tcsbm_Records.EnrollStartTime = new DateTime?(DateTime.Parse(row["EnrollStartTime"].ToString()));
				}
				if (row["EnrollEndTime"] != null && row["EnrollEndTime"].ToString() != "")
				{
					tcsbm_Records.EnrollEndTime = new DateTime?(DateTime.Parse(row["EnrollEndTime"].ToString()));
				}
				if (row["QueryCheckTime"] != null && row["QueryCheckTime"].ToString() != "")
				{
					tcsbm_Records.QueryCheckTime = new DateTime?(DateTime.Parse(row["QueryCheckTime"].ToString()));
				}
				if (row["QueryResultTime"] != null && row["QueryResultTime"].ToString() != "")
				{
					tcsbm_Records.QueryResultTime = new DateTime?(DateTime.Parse(row["QueryResultTime"].ToString()));
				}
				if (row["TestDate"] != null && row["TestDate"].ToString() != "")
				{
					tcsbm_Records.TestDate = new DateTime?(DateTime.Parse(row["TestDate"].ToString()));
				}
				if (row["TestPlace"] != null)
				{
					tcsbm_Records.TestPlace = row["TestPlace"].ToString();
				}
				if (row["EnrolNum"] != null && row["EnrolNum"].ToString() != "")
				{
					tcsbm_Records.EnrolNum = new int?(int.Parse(row["EnrolNum"].ToString()));
				}
				if (row["PermitDesc"] != null)
				{
					tcsbm_Records.PermitDesc = row["PermitDesc"].ToString();
				}
				if (row["IsEnable"] != null && row["IsEnable"].ToString() != "")
				{
					if (row["IsEnable"].ToString() == "1" || row["IsEnable"].ToString().ToLower() == "true")
					{
						tcsbm_Records.IsEnable = true;
					}
					else
					{
						tcsbm_Records.IsEnable = false;
					}
				}
				if (row["Creator"] != null && row["Creator"].ToString() != "")
				{
					tcsbm_Records.Creator = new Guid(row["Creator"].ToString());
				}
				if (row["CreateTime"] != null && row["CreateTime"].ToString() != "")
				{
					tcsbm_Records.CreateTime = new DateTime?(DateTime.Parse(row["CreateTime"].ToString()));
				}
			}
			return tcsbm_Records;
		}

		// Token: 0x06000025 RID: 37 RVA: 0x00004070 File Offset: 0x00002270
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,Name,ColumnId,ColumnPath,Description,StartTime,EndTime,EnrollStartTime,EnrollEndTime,QueryCheckTime,QueryResultTime,TestDate,TestPlace,EnrolNum,PermitDesc,IsEnable,Creator,CreateTime ");
			stringBuilder.Append(" FROM TCSBM_Records ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000026 RID: 38 RVA: 0x000040D8 File Offset: 0x000022D8
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,Name,ColumnId,ColumnPath,Description,StartTime,EndTime,EnrollStartTime,EnrollEndTime,QueryCheckTime,QueryResultTime,TestDate,TestPlace,EnrolNum,PermitDesc,IsEnable,Creator,CreateTime ");
			stringBuilder.Append(" FROM TCSBM_Records ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000027 RID: 39 RVA: 0x00004184 File Offset: 0x00002384
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM TCSBM_Records ");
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

		// Token: 0x06000028 RID: 40 RVA: 0x000041F8 File Offset: 0x000023F8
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
			stringBuilder.Append(")AS Row, T.*  from TCSBM_Records T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000029 RID: 41 RVA: 0x000042BC File Offset: 0x000024BC
		public int UpdateEnable(int ColumnId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update TCSBM_Records ");
			stringBuilder.Append("set IsEnable=0 where ColumnId=" + ColumnId);
			return DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
		}
	}
}
