using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using OA.Model;
using YunEdu.DBUtility;

namespace OA.BLL
{
	// Token: 0x02000042 RID: 66
	public class OA_Labs
	{
		// Token: 0x06000379 RID: 889 RVA: 0x0003AC50 File Offset: 0x00038E50
		public bool Exists(int LabID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from OA_Labs");
			stringBuilder.Append(" where LabID=@LabID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@LabID", SqlDbType.Int, 4)
			};
			array[0].Value = LabID;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x0600037A RID: 890 RVA: 0x0003ACB0 File Offset: 0x00038EB0
		public int Add(OA_Labs model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into OA_Labs(");
			stringBuilder.Append("LabNo,LabName,ManagerName,ManagerID,Accommodate,Infomation,LabPlace,LabStatus,AreaId,AreaPath)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@LabNo,@LabName,@ManagerName,@ManagerID,@Accommodate,@Infomation,@LabPlace,@LabStatus,@AreaId,@AreaPath)");
			stringBuilder.Append(";select @@IDENTITY");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@LabNo", SqlDbType.VarChar, 50),
				new SqlParameter("@LabName", SqlDbType.NVarChar, 50),
				new SqlParameter("@ManagerName", SqlDbType.NVarChar, 50),
				new SqlParameter("@ManagerID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Accommodate", SqlDbType.Int, 4),
				new SqlParameter("@Infomation", SqlDbType.NVarChar, 500),
				new SqlParameter("@LabPlace", SqlDbType.NVarChar, 50),
				new SqlParameter("@LabStatus", SqlDbType.Int, 4),
				new SqlParameter("@AreaId", SqlDbType.Int, 4),
				new SqlParameter("@AreaPath", SqlDbType.VarChar, 50)
			};
			array[0].Value = model.LabNo;
			array[1].Value = model.LabName;
			array[2].Value = model.ManagerName;
			array[3].Value = model.ManagerID;
			array[4].Value = model.Accommodate;
			array[5].Value = model.Infomation;
			array[6].Value = model.LabPlace;
			array[7].Value = model.LabStatus;
			array[8].Value = model.AreaId;
			array[9].Value = model.AreaPath;
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), array, null);
			if (single == null)
			{
				return 0;
			}
			return Convert.ToInt32(single);
		}

		// Token: 0x0600037B RID: 891 RVA: 0x0003AE6C File Offset: 0x0003906C
		public bool Update(OA_Labs model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update OA_Labs set ");
			stringBuilder.Append("LabNo=@LabNo,");
			stringBuilder.Append("LabName=@LabName,");
			stringBuilder.Append("ManagerName=@ManagerName,");
			stringBuilder.Append("ManagerID=@ManagerID,");
			stringBuilder.Append("Accommodate=@Accommodate,");
			stringBuilder.Append("Infomation=@Infomation,");
			stringBuilder.Append("LabPlace=@LabPlace,");
			stringBuilder.Append("LabStatus=@LabStatus,");
			stringBuilder.Append("AreaId=@AreaId,");
			stringBuilder.Append("AreaPath=@AreaPath");
			stringBuilder.Append(" where LabID=@LabID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@LabNo", SqlDbType.VarChar, 50),
				new SqlParameter("@LabName", SqlDbType.NVarChar, 50),
				new SqlParameter("@ManagerName", SqlDbType.NVarChar, 50),
				new SqlParameter("@ManagerID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Accommodate", SqlDbType.Int, 4),
				new SqlParameter("@Infomation", SqlDbType.NVarChar, 500),
				new SqlParameter("@LabPlace", SqlDbType.NVarChar, 50),
				new SqlParameter("@LabStatus", SqlDbType.Int, 4),
				new SqlParameter("@AreaId", SqlDbType.Int, 4),
				new SqlParameter("@AreaPath", SqlDbType.VarChar, 50),
				new SqlParameter("@LabID", SqlDbType.Int, 4)
			};
			array[0].Value = model.LabNo;
			array[1].Value = model.LabName;
			array[2].Value = model.ManagerName;
			array[3].Value = model.ManagerID;
			array[4].Value = model.Accommodate;
			array[5].Value = model.Infomation;
			array[6].Value = model.LabPlace;
			array[7].Value = model.LabStatus;
			array[8].Value = model.AreaId;
			array[9].Value = model.AreaPath;
			array[10].Value = model.LabID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600037C RID: 892 RVA: 0x0003B09C File Offset: 0x0003929C
		public bool Delete(int LabID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from OA_Labs ");
			stringBuilder.Append(" where LabID=@LabID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@LabID", SqlDbType.Int, 4)
			};
			array[0].Value = LabID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600037D RID: 893 RVA: 0x0003B104 File Offset: 0x00039304
		public bool DeleteList(string LabIDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from OA_Labs ");
			stringBuilder.Append(" where LabID in (" + LabIDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x0600037E RID: 894 RVA: 0x0003B150 File Offset: 0x00039350
		public OA_Labs GetModel(int LabID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 LabID,LabNo,LabName,ManagerName,ManagerID,Accommodate,Infomation,LabPlace,LabStatus,AreaId,AreaPath from OA_Labs ");
			stringBuilder.Append(" where LabID=@LabID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@LabID", SqlDbType.Int, 4)
			};
			array[0].Value = LabID;
			new OA_Labs();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			return null;
		}

		// Token: 0x0600037F RID: 895 RVA: 0x0003B1F0 File Offset: 0x000393F0
		public OA_Labs DataRowToModel(DataRow row)
		{
			OA_Labs oa_Labs = new OA_Labs();
			if (row != null)
			{
				if (row["LabID"] != null && row["LabID"].ToString() != "")
				{
					oa_Labs.LabID = int.Parse(row["LabID"].ToString());
				}
				if (row["LabNo"] != null)
				{
					oa_Labs.LabNo = row["LabNo"].ToString();
				}
				if (row["LabName"] != null)
				{
					oa_Labs.LabName = row["LabName"].ToString();
				}
				if (row["ManagerName"] != null)
				{
					oa_Labs.ManagerName = row["ManagerName"].ToString();
				}
				if (row["ManagerID"] != null && row["ManagerID"].ToString() != "")
				{
					oa_Labs.ManagerID = new Guid(row["ManagerID"].ToString());
				}
				if (row["Accommodate"] != null && row["Accommodate"].ToString() != "")
				{
					oa_Labs.Accommodate = new int?(int.Parse(row["Accommodate"].ToString()));
				}
				if (row["Infomation"] != null)
				{
					oa_Labs.Infomation = row["Infomation"].ToString();
				}
				if (row["LabPlace"] != null)
				{
					oa_Labs.LabPlace = row["LabPlace"].ToString();
				}
				if (row["LabStatus"] != null && row["LabStatus"].ToString() != "")
				{
					oa_Labs.LabStatus = new int?(int.Parse(row["LabStatus"].ToString()));
				}
				if (row["AreaId"] != null && row["AreaId"].ToString() != "")
				{
					oa_Labs.AreaId = new int?(int.Parse(row["AreaId"].ToString()));
				}
				if (row["AreaPath"] != null)
				{
					oa_Labs.AreaPath = row["AreaPath"].ToString();
				}
			}
			return oa_Labs;
		}

		// Token: 0x06000380 RID: 896 RVA: 0x0003B440 File Offset: 0x00039640
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select LabID,LabNo,LabName,ManagerName,ManagerID,Accommodate,Infomation,LabPlace,LabStatus,AreaId,AreaPath ");
			stringBuilder.Append(" FROM OA_Labs ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000381 RID: 897 RVA: 0x0003B49C File Offset: 0x0003969C
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" LabID,LabNo,LabName,ManagerName,ManagerID,Accommodate,Infomation,LabPlace,LabStatus,AreaId,AreaPath ");
			stringBuilder.Append(" FROM OA_Labs ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000382 RID: 898 RVA: 0x0003B534 File Offset: 0x00039734
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM OA_Labs ");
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

		// Token: 0x06000383 RID: 899 RVA: 0x0003B590 File Offset: 0x00039790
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
				stringBuilder.Append("order by T.LabID desc");
			}
			stringBuilder.Append(")AS Row, T.*  from OA_Labs T ");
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
