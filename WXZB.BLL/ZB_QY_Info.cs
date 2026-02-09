using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using WXZB.Model;
using YunEdu.DBUtility;

namespace WXZB.BLL
{
	// Token: 0x02000014 RID: 20
	public class ZB_QY_Info
	{
		// Token: 0x06000109 RID: 265 RVA: 0x00013E04 File Offset: 0x00012004
		public int GetMaxId()
		{
			return DbHelperSQL.GetMaxID("CompanyId", "ZB_QY_Info");
		}

		// Token: 0x0600010A RID: 266 RVA: 0x00013E28 File Offset: 0x00012028
		public bool Exists(int CompanyId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from ZB_QY_Info");
			stringBuilder.Append(" where CompanyId=@CompanyId");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@CompanyId", SqlDbType.Int, 4)
			};
			array[0].Value = CompanyId;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x0600010B RID: 267 RVA: 0x00013E8C File Offset: 0x0001208C
		public int Add(ZB_QY_Info model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into ZB_QY_Info(");
			stringBuilder.Append("CompanyName,UserName,CompanyIntro,CompanyAddress,CompanyPhone,CompanyManager,CompanyType,SetupTime,ColumnPath,ColumnId,UserId)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@CompanyName,@UserName,@CompanyIntro,@CompanyAddress,@CompanyPhone,@CompanyManager,@CompanyType,@SetupTime,@ColumnPath,@ColumnId,@UserId)");
			stringBuilder.Append(";select @@IDENTITY");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@CompanyName", SqlDbType.VarChar, 50),
				new SqlParameter("@UserName", SqlDbType.NVarChar, 50),
				new SqlParameter("@CompanyIntro", SqlDbType.NVarChar, -1),
				new SqlParameter("@CompanyAddress", SqlDbType.NVarChar, -1),
				new SqlParameter("@CompanyPhone", SqlDbType.VarChar, 20),
				new SqlParameter("@CompanyManager", SqlDbType.NVarChar, 50),
				new SqlParameter("@CompanyType", SqlDbType.NVarChar, 50),
				new SqlParameter("@SetupTime", SqlDbType.DateTime),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.CompanyName;
			array[1].Value = model.UserName;
			array[2].Value = model.CompanyIntro;
			array[3].Value = model.CompanyAddress;
			array[4].Value = model.CompanyPhone;
			array[5].Value = model.CompanyManager;
			array[6].Value = model.CompanyType;
			array[7].Value = model.SetupTime;
			array[8].Value = model.ColumnPath;
			array[9].Value = model.ColumnId;
			array[10].Value = model.UserId;
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), array, null);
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

		// Token: 0x0600010C RID: 268 RVA: 0x0001408C File Offset: 0x0001228C
		public bool Update(ZB_QY_Info model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update ZB_QY_Info set ");
			stringBuilder.Append("CompanyName=@CompanyName,");
			stringBuilder.Append("UserName=@UserName,");
			stringBuilder.Append("CompanyIntro=@CompanyIntro,");
			stringBuilder.Append("CompanyAddress=@CompanyAddress,");
			stringBuilder.Append("CompanyPhone=@CompanyPhone,");
			stringBuilder.Append("CompanyManager=@CompanyManager,");
			stringBuilder.Append("CompanyType=@CompanyType,");
			stringBuilder.Append("SetupTime=@SetupTime,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("UserId=@UserId");
			stringBuilder.Append(" where CompanyId=@CompanyId");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@CompanyName", SqlDbType.VarChar, 50),
				new SqlParameter("@UserName", SqlDbType.NVarChar, 50),
				new SqlParameter("@CompanyIntro", SqlDbType.NVarChar, -1),
				new SqlParameter("@CompanyAddress", SqlDbType.NVarChar, -1),
				new SqlParameter("@CompanyPhone", SqlDbType.VarChar, 20),
				new SqlParameter("@CompanyManager", SqlDbType.NVarChar, 50),
				new SqlParameter("@CompanyType", SqlDbType.NVarChar, 50),
				new SqlParameter("@SetupTime", SqlDbType.DateTime),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CompanyId", SqlDbType.Int, 4)
			};
			array[0].Value = model.CompanyName;
			array[1].Value = model.UserName;
			array[2].Value = model.CompanyIntro;
			array[3].Value = model.CompanyAddress;
			array[4].Value = model.CompanyPhone;
			array[5].Value = model.CompanyManager;
			array[6].Value = model.CompanyType;
			array[7].Value = model.SetupTime;
			array[8].Value = model.ColumnPath;
			array[9].Value = model.ColumnId;
			array[10].Value = model.UserId;
			array[11].Value = model.CompanyId;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600010D RID: 269 RVA: 0x0001430C File Offset: 0x0001250C
		public bool Delete(int CompanyId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ZB_QY_Info ");
			stringBuilder.Append(" where CompanyId=@CompanyId");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@CompanyId", SqlDbType.Int, 4)
			};
			array[0].Value = CompanyId;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600010E RID: 270 RVA: 0x00014388 File Offset: 0x00012588
		public bool DeleteList(string CompanyIdlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ZB_QY_Info ");
			stringBuilder.Append(" where CompanyId in (" + CompanyIdlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x0600010F RID: 271 RVA: 0x000143E4 File Offset: 0x000125E4
		public ZB_QY_Info GetModel(int CompanyId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 CompanyId,CompanyName,UserName,CompanyIntro,CompanyAddress,CompanyPhone,CompanyManager,CompanyType,SetupTime,ColumnPath,ColumnId,UserId from ZB_QY_Info ");
			stringBuilder.Append(" where CompanyId=@CompanyId");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@CompanyId", SqlDbType.Int, 4)
			};
			array[0].Value = CompanyId;
			ZB_QY_Info zb_QY_Info = new ZB_QY_Info();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			ZB_QY_Info result;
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

		// Token: 0x06000110 RID: 272 RVA: 0x0001449C File Offset: 0x0001269C
		public ZB_QY_Info DataRowToModel(DataRow row)
		{
			ZB_QY_Info zb_QY_Info = new ZB_QY_Info();
			if (row != null)
			{
				if (row["CompanyId"] != null && row["CompanyId"].ToString() != "")
				{
					zb_QY_Info.CompanyId = int.Parse(row["CompanyId"].ToString());
				}
				if (row["CompanyName"] != null)
				{
					zb_QY_Info.CompanyName = row["CompanyName"].ToString();
				}
				if (row["UserName"] != null)
				{
					zb_QY_Info.UserName = row["UserName"].ToString();
				}
				if (row["CompanyIntro"] != null)
				{
					zb_QY_Info.CompanyIntro = row["CompanyIntro"].ToString();
				}
				if (row["CompanyAddress"] != null)
				{
					zb_QY_Info.CompanyAddress = row["CompanyAddress"].ToString();
				}
				if (row["CompanyPhone"] != null)
				{
					zb_QY_Info.CompanyPhone = row["CompanyPhone"].ToString();
				}
				if (row["CompanyManager"] != null)
				{
					zb_QY_Info.CompanyManager = row["CompanyManager"].ToString();
				}
				if (row["CompanyType"] != null)
				{
					zb_QY_Info.CompanyType = row["CompanyType"].ToString();
				}
				if (row["SetupTime"] != null && row["SetupTime"].ToString() != "")
				{
					zb_QY_Info.SetupTime = new DateTime?(DateTime.Parse(row["SetupTime"].ToString()));
				}
				if (row["ColumnPath"] != null)
				{
					zb_QY_Info.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					zb_QY_Info.ColumnId = new int?(int.Parse(row["ColumnId"].ToString()));
				}
				if (row["UserId"] != null && row["UserId"].ToString() != "")
				{
					zb_QY_Info.UserId = new Guid(row["UserId"].ToString());
				}
			}
			return zb_QY_Info;
		}

		// Token: 0x06000111 RID: 273 RVA: 0x00014764 File Offset: 0x00012964
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select CompanyId,CompanyName,UserName,CompanyIntro,CompanyAddress,CompanyPhone,CompanyManager,CompanyType,SetupTime,ColumnPath,ColumnId,UserId ");
			stringBuilder.Append(" FROM ZB_QY_Info ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000112 RID: 274 RVA: 0x000147CC File Offset: 0x000129CC
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" CompanyId,CompanyName,UserName,CompanyIntro,CompanyAddress,CompanyPhone,CompanyManager,CompanyType,SetupTime,ColumnPath,ColumnId,UserId ");
			stringBuilder.Append(" FROM ZB_QY_Info ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000113 RID: 275 RVA: 0x00014878 File Offset: 0x00012A78
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM ZB_QY_Info ");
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

		// Token: 0x06000114 RID: 276 RVA: 0x000148EC File Offset: 0x00012AEC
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
				stringBuilder.Append("order by T.CompanyId desc");
			}
			stringBuilder.Append(")AS Row, T.*  from ZB_QY_Info T ");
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
