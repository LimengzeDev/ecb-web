using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YunEdu.DBUtility;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.SQLServerDAL
{
	// Token: 0x02000045 RID: 69
	public class KQ_Configs : IKQ_Configs
	{
		// Token: 0x060003DF RID: 991 RVA: 0x00044BD0 File Offset: 0x00042DD0
		public bool Exists(Guid ConfigID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ConfigID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ConfigID;
			int num2;
			int num = DbHelperSQL.RunProcedure("UP_KQ_Configs_Exists", array, out num2, null);
			return num == 1;
		}

		// Token: 0x060003E0 RID: 992 RVA: 0x00044C34 File Offset: 0x00042E34
		public bool Add(KQ_Configs model)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ConfigID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ConfigName", SqlDbType.NVarChar, 50),
				new SqlParameter("@StartTime", SqlDbType.DateTime),
				new SqlParameter("@EndTime", SqlDbType.DateTime),
				new SqlParameter("@TimeSection", SqlDbType.Int, 4),
				new SqlParameter("@WeekId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@CreateUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@DeptId", SqlDbType.Int, 4),
				new SqlParameter("@DeptPath", SqlDbType.NVarChar, 100)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.ConfigName;
			array[2].Value = model.StartTime;
			array[3].Value = model.EndTime;
			array[4].Value = model.TimeSection;
			array[5].Value = model.WeekId;
			array[6].Value = model.ColumnId;
			array[7].Value = model.ColumnPath;
			if (model.UserId == Guid.Empty)
			{
				array[8].Value = DBNull.Value;
			}
			else
			{
				array[8].Value = model.UserId;
			}
			array[9].Value = model.CreateTime;
			array[10].Value = model.CreateUserId;
			array[11].Value = model.DeptId;
			array[12].Value = model.DeptPath;
			int num;
			DbHelperSQL.RunProcedure("UP_KQ_Configs_ADD", array, out num, null);
			return num > 0;
		}

		// Token: 0x060003E1 RID: 993 RVA: 0x00044E68 File Offset: 0x00043068
		public bool Update(KQ_Configs model)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ConfigID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ConfigName", SqlDbType.NVarChar, 50),
				new SqlParameter("@StartTime", SqlDbType.DateTime),
				new SqlParameter("@EndTime", SqlDbType.DateTime),
				new SqlParameter("@TimeSection", SqlDbType.Int, 4),
				new SqlParameter("@WeekId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@CreateUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@DeptId", SqlDbType.Int, 4),
				new SqlParameter("@DeptPath", SqlDbType.NVarChar, 100)
			};
			array[0].Value = model.ConfigID;
			array[1].Value = model.ConfigName;
			array[2].Value = model.StartTime;
			array[3].Value = model.EndTime;
			array[4].Value = model.TimeSection;
			array[5].Value = model.WeekId;
			array[6].Value = model.ColumnId;
			array[7].Value = model.ColumnPath;
			if (model.UserId == Guid.Empty)
			{
				array[8].Value = DBNull.Value;
			}
			else
			{
				array[8].Value = model.UserId;
			}
			array[9].Value = model.CreateTime;
			array[10].Value = model.CreateUserId;
			array[11].Value = model.DeptId;
			array[12].Value = model.DeptPath;
			DbHelperSQL.RunProcedure("UP_KQ_Configs_Update", array, out num, null);
			return num > 0;
		}

		// Token: 0x060003E2 RID: 994 RVA: 0x000450A0 File Offset: 0x000432A0
		public bool Delete(Guid ConfigID)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ConfigID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ConfigID;
			DbHelperSQL.RunProcedure("UP_KQ_Configs_Delete", array, out num, null);
			return num > 0;
		}

		// Token: 0x060003E3 RID: 995 RVA: 0x00045100 File Offset: 0x00043300
		public bool DeleteList(string ConfigIDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from KQ_Configs ");
			stringBuilder.Append(" where ConfigID in (" + ConfigIDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x060003E4 RID: 996 RVA: 0x0004515C File Offset: 0x0004335C
		public KQ_Configs GetModel(Guid ConfigID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ConfigID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ConfigID;
			KQ_Configs kq_Configs = new KQ_Configs();
			DataSet dataSet = DbHelperSQL.RunProcedure("UP_KQ_Configs_GetModel", array, "ds", null);
			KQ_Configs result;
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

		// Token: 0x060003E5 RID: 997 RVA: 0x000451F8 File Offset: 0x000433F8
		public KQ_Configs DataRowToModel(DataRow row)
		{
			KQ_Configs kq_Configs = new KQ_Configs();
			if (row != null)
			{
				if (row["ConfigID"] != null && row["ConfigID"].ToString() != "")
				{
					kq_Configs.ConfigID = new Guid(row["ConfigID"].ToString());
				}
				if (row["ConfigName"] != null)
				{
					kq_Configs.ConfigName = row["ConfigName"].ToString();
				}
				if (row["StartTime"] != null && row["StartTime"].ToString() != "")
				{
					kq_Configs.StartTime = new DateTime?(DateTime.Parse(row["StartTime"].ToString()));
				}
				if (row["EndTime"] != null && row["EndTime"].ToString() != "")
				{
					kq_Configs.EndTime = new DateTime?(DateTime.Parse(row["EndTime"].ToString()));
				}
				if (row["TimeSection"] != null && row["TimeSection"].ToString() != "")
				{
					kq_Configs.TimeSection = new int?(int.Parse(row["TimeSection"].ToString()));
				}
				if (row["WeekId"] != null && row["WeekId"].ToString() != "")
				{
					kq_Configs.WeekId = new int?(int.Parse(row["WeekId"].ToString()));
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					kq_Configs.ColumnId = new int?(int.Parse(row["ColumnId"].ToString()));
				}
				if (row["ColumnPath"] != null)
				{
					kq_Configs.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["UserId"] != null && row["UserId"].ToString() != "")
				{
					kq_Configs.UserId = new Guid(row["UserId"].ToString());
				}
				if (row["CreateTime"] != null && row["CreateTime"].ToString() != "")
				{
					kq_Configs.CreateTime = new DateTime?(DateTime.Parse(row["CreateTime"].ToString()));
				}
				if (row["CreateUserId"] != null && row["CreateUserId"].ToString() != "")
				{
					kq_Configs.CreateUserId = new Guid(row["CreateUserId"].ToString());
				}
				if (row["DeptId"] != null && row["DeptId"].ToString() != "")
				{
					kq_Configs.DeptId = new int?(int.Parse(row["DeptId"].ToString()));
				}
				if (row["DeptPath"] != null)
				{
					kq_Configs.DeptPath = row["DeptPath"].ToString();
				}
			}
			return kq_Configs;
		}

		// Token: 0x060003E6 RID: 998 RVA: 0x000455E4 File Offset: 0x000437E4
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ConfigID,ConfigName,StartTime,EndTime,TimeSection,WeekId,ColumnId,ColumnPath,UserId,CreateTime,CreateUserId,DeptId,DeptPath ");
			stringBuilder.Append(" FROM KQ_Configs ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060003E7 RID: 999 RVA: 0x0004564C File Offset: 0x0004384C
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" ConfigID,ConfigName,StartTime,EndTime,TimeSection,WeekId,ColumnId,ColumnPath,UserId,CreateTime,CreateUserId,DeptId,DeptPath ");
			stringBuilder.Append(" FROM KQ_Configs ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060003E8 RID: 1000 RVA: 0x000456F8 File Offset: 0x000438F8
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM KQ_Configs ");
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

		// Token: 0x060003E9 RID: 1001 RVA: 0x0004576C File Offset: 0x0004396C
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
				stringBuilder.Append("order by T.ConfigID desc");
			}
			stringBuilder.Append(")AS Row, T.*  from KQ_Configs T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060003EA RID: 1002 RVA: 0x00045830 File Offset: 0x00043A30
		public DataSet GetUsersByDeptId(string deptId)
		{
			string text = "SELECT b.TName AS CName,b.UserID  FROM JC_TeacherDept a INNER JOIN UserInfos b ON a.TeacherNo=b.UserNo WHERE a.DeptId=" + deptId + " UNION ALL SELECT b.AreaName AS CName,b.UserId FROM BM_Areas b WHERE b.DeptId=" + deptId;
			return DbHelperSQL.Query(text.ToString(), null);
		}
	}
}
