using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using OA.Common;
using OA.Model;
using YunEdu.DBUtility;

namespace OA.BLL
{
	// Token: 0x0200004E RID: 78
	public class OA_WorkCheckSetting
	{
		// Token: 0x0600041C RID: 1052 RVA: 0x000432AC File Offset: 0x000414AC
		public int Add(OA_WorkCheckSetting model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into OA_WorkCheckSetting(");
			stringBuilder.Append("WorkDate,Season,WorkBeginTime,WorkEndTime,StartDate,CreateUser,CreateTime,AreaId,AreaPath)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@WorkDate,@Season,@WorkBeginTime,@WorkEndTime,@StartDate,@CreateUser,@CreateTime,@AreaId,@AreaPath)");
			stringBuilder.Append(";select @@IDENTITY");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@WorkDate", SqlDbType.VarChar, 20),
				new SqlParameter("@Season", SqlDbType.NVarChar, 10),
				new SqlParameter("@WorkBeginTime", SqlDbType.VarChar, 10),
				new SqlParameter("@WorkEndTime", SqlDbType.VarChar, 10),
				new SqlParameter("@StartDate", SqlDbType.DateTime),
				new SqlParameter("@CreateUser", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@AreaId", SqlDbType.Int, 4),
				new SqlParameter("@AreaPath", SqlDbType.VarChar, 50)
			};
			array[0].Value = model.WorkDate;
			array[1].Value = model.Season;
			array[2].Value = model.WorkBeginTime;
			array[3].Value = model.WorkEndTime;
			array[4].Value = model.StartDate;
			array[5].Value = model.CreateUser;
			array[6].Value = model.CreateTime;
			array[7].Value = model.AreaId;
			array[8].Value = model.AreaPath;
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), array, null);
			if (single == null)
			{
				return 0;
			}
			return Convert.ToInt32(single);
		}

		// Token: 0x0600041D RID: 1053 RVA: 0x00043444 File Offset: 0x00041644
		public bool Update(OA_WorkCheckSetting model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update OA_WorkCheckSetting set ");
			stringBuilder.Append("WorkDate=@WorkDate,");
			stringBuilder.Append("Season=@Season,");
			stringBuilder.Append("WorkBeginTime=@WorkBeginTime,");
			stringBuilder.Append("WorkEndTime=@WorkEndTime,");
			stringBuilder.Append("StartDate=@StartDate,");
			stringBuilder.Append("CreateUser=@CreateUser,");
			stringBuilder.Append("CreateTime=@CreateTime,");
			stringBuilder.Append("AreaId=@AreaId,");
			stringBuilder.Append("AreaPath=@AreaPath");
			stringBuilder.Append(" where SetID=@SetID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@WorkDate", SqlDbType.VarChar, 20),
				new SqlParameter("@Season", SqlDbType.NVarChar, 10),
				new SqlParameter("@WorkBeginTime", SqlDbType.VarChar, 10),
				new SqlParameter("@WorkEndTime", SqlDbType.VarChar, 10),
				new SqlParameter("@StartDate", SqlDbType.DateTime),
				new SqlParameter("@CreateUser", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@AreaId", SqlDbType.Int, 4),
				new SqlParameter("@AreaPath", SqlDbType.VarChar, 50),
				new SqlParameter("@SetID", SqlDbType.Int, 4)
			};
			array[0].Value = model.WorkDate;
			array[1].Value = model.Season;
			array[2].Value = model.WorkBeginTime;
			array[3].Value = model.WorkEndTime;
			array[4].Value = model.StartDate;
			array[5].Value = model.CreateUser;
			array[6].Value = model.CreateTime;
			array[7].Value = model.AreaId;
			array[8].Value = model.AreaPath;
			array[9].Value = model.SetID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600041E RID: 1054 RVA: 0x00043644 File Offset: 0x00041844
		public bool Delete(int SetID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from OA_WorkCheckSetting ");
			stringBuilder.Append(" where SetID=@SetID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@SetID", SqlDbType.Int, 4)
			};
			array[0].Value = SetID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600041F RID: 1055 RVA: 0x000436AC File Offset: 0x000418AC
		public bool DeleteList(string SetIDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from OA_WorkCheckSetting ");
			stringBuilder.Append(" where SetID in (" + SetIDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000420 RID: 1056 RVA: 0x000436F8 File Offset: 0x000418F8
		public OA_WorkCheckSetting GetModel(int SetID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 SetID,WorkDate,Season,WorkBeginTime,WorkEndTime,StartDate,CreateUser,CreateTime,AreaId,AreaPath from OA_WorkCheckSetting ");
			stringBuilder.Append(" where SetID=@SetID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@SetID", SqlDbType.Int, 4)
			};
			array[0].Value = SetID;
			new OA_WorkCheckSetting();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			return null;
		}

		// Token: 0x06000421 RID: 1057 RVA: 0x00043798 File Offset: 0x00041998
		public OA_WorkCheckSetting DataRowToModel(DataRow row)
		{
			OA_WorkCheckSetting oa_WorkCheckSetting = new OA_WorkCheckSetting();
			if (row != null)
			{
				if (row["SetID"] != null && row["SetID"].ToString() != "")
				{
					oa_WorkCheckSetting.SetID = int.Parse(row["SetID"].ToString());
				}
				if (row["WorkDate"] != null)
				{
					oa_WorkCheckSetting.WorkDate = row["WorkDate"].ToString();
				}
				if (row["Season"] != null)
				{
					oa_WorkCheckSetting.Season = row["Season"].ToString();
				}
				if (row["WorkBeginTime"] != null)
				{
					oa_WorkCheckSetting.WorkBeginTime = row["WorkBeginTime"].ToString();
				}
				if (row["WorkEndTime"] != null)
				{
					oa_WorkCheckSetting.WorkEndTime = row["WorkEndTime"].ToString();
				}
				if (row["StartDate"] != null && row["StartDate"].ToString() != "")
				{
					oa_WorkCheckSetting.StartDate = new DateTime?(DateTime.Parse(row["StartDate"].ToString()));
				}
				if (row["CreateUser"] != null && row["CreateUser"].ToString() != "")
				{
					oa_WorkCheckSetting.CreateUser = new Guid(row["CreateUser"].ToString());
				}
				if (row["CreateTime"] != null && row["CreateTime"].ToString() != "")
				{
					oa_WorkCheckSetting.CreateTime = new DateTime?(DateTime.Parse(row["CreateTime"].ToString()));
				}
				if (row["AreaId"] != null && row["AreaId"].ToString() != "")
				{
					oa_WorkCheckSetting.AreaId = new int?(int.Parse(row["AreaId"].ToString()));
				}
				if (row["AreaPath"] != null)
				{
					oa_WorkCheckSetting.AreaPath = row["AreaPath"].ToString();
				}
			}
			return oa_WorkCheckSetting;
		}

		// Token: 0x06000422 RID: 1058 RVA: 0x000439C4 File Offset: 0x00041BC4
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select SetID,WorkDate,Season,WorkBeginTime,WorkEndTime,StartDate,CreateUser,CreateTime,AreaId,AreaPath ");
			stringBuilder.Append(" FROM OA_WorkCheckSetting ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000423 RID: 1059 RVA: 0x00043A20 File Offset: 0x00041C20
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" SetID,WorkDate,Season,WorkBeginTime,WorkEndTime,StartDate,CreateUser,CreateTime,AreaId,AreaPath ");
			stringBuilder.Append(" FROM OA_WorkCheckSetting ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000424 RID: 1060 RVA: 0x00043AB8 File Offset: 0x00041CB8
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM OA_WorkCheckSetting ");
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

		// Token: 0x06000425 RID: 1061 RVA: 0x00043B14 File Offset: 0x00041D14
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
				stringBuilder.Append("order by T.SetID desc");
			}
			stringBuilder.Append(")AS Row, T.*  from OA_WorkCheckSetting T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000426 RID: 1062 RVA: 0x00043BC8 File Offset: 0x00041DC8
		public List<OA_WorkCheckSetting> GetModelList(string strWhere)
		{
			DataSet list = this.GetList(strWhere);
			return this.DataTableToList(list.Tables[0]);
		}

		// Token: 0x06000427 RID: 1063 RVA: 0x00043BF0 File Offset: 0x00041DF0
		public List<OA_WorkCheckSetting> DataTableToList(DataTable dt)
		{
			List<OA_WorkCheckSetting> list = new List<OA_WorkCheckSetting>();
			int count = dt.Rows.Count;
			if (count > 0)
			{
				for (int i = 0; i < count; i++)
				{
					OA_WorkCheckSetting oa_WorkCheckSetting = this.DataRowToModel(dt.Rows[i]);
					if (oa_WorkCheckSetting != null)
					{
						list.Add(oa_WorkCheckSetting);
					}
				}
			}
			return list;
		}

		// Token: 0x06000428 RID: 1064 RVA: 0x00043C40 File Offset: 0x00041E40
		public int GetSetID(string areaPath)
		{
			string modelField = GetRecordByPageOrder.GetModelField("OA_WorkCheckSetting", "SetID", "AreaPath= '" + areaPath + "'");
			if (modelField != "")
			{
				return int.Parse(modelField);
			}
			return -1;
		}

		// Token: 0x06000429 RID: 1065 RVA: 0x00043C84 File Offset: 0x00041E84
		public OA_WorkCheckSetting GetNomalSet()
		{
			IList<OA_WorkCheckSetting> modelList = this.GetModelList("AreaID=1");
			if (modelList.Count <= 0)
			{
				return null;
			}
			return modelList[0];
		}
	}
}
