using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using DBSX.Model;
using YunEdu.DBUtility;

namespace DBSX.BLL
{
	// Token: 0x02000002 RID: 2
	public class DBSX_Config
	{
		// Token: 0x06000002 RID: 2 RVA: 0x00002058 File Offset: 0x00000258
		public bool Exists(int Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from DBSX_Config");
			stringBuilder.Append(" where Id=@Id");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.Int, 4)
			};
			array[0].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000003 RID: 3 RVA: 0x000020B8 File Offset: 0x000002B8
		public int Add(DBSX_Config model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into DBSX_Config(");
			stringBuilder.Append("ColumnId,ColumnPath,IsRemindEnable,RemindTimeSpan,WxConfigId,XFBackGroudColor,XFFontColor,GRBackGroudColor,GRFontColor,SysBackGroudColor,SysFontColor)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@ColumnId,@ColumnPath,@IsRemindEnable,@RemindTimeSpan,@WxConfigId,@XFBackGroudColor,@XFFontColor,@GRBackGroudColor,@GRFontColor,@SysBackGroudColor,@SysFontColor)");
			stringBuilder.Append(";select @@IDENTITY");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 50),
				new SqlParameter("@IsRemindEnable", SqlDbType.Bit, 1),
				new SqlParameter("@RemindTimeSpan", SqlDbType.Int, 4),
				new SqlParameter("@WxConfigId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@XFBackGroudColor", SqlDbType.NVarChar, 7),
				new SqlParameter("@XFFontColor", SqlDbType.NVarChar, 7),
				new SqlParameter("@GRBackGroudColor", SqlDbType.NVarChar, 7),
				new SqlParameter("@GRFontColor", SqlDbType.NVarChar, 7),
				new SqlParameter("@SysBackGroudColor", SqlDbType.NVarChar, 7),
				new SqlParameter("@SysFontColor", SqlDbType.NVarChar, 7)
			};
			array[0].Value = model.ColumnId;
			array[1].Value = model.ColumnPath;
			array[2].Value = model.IsRemindEnable;
			array[3].Value = model.RemindTimeSpan;
			array[4].Value = model.WxConfigId;
			array[5].Value = model.XFBackGroudColor;
			array[6].Value = model.XFFontColor;
			array[7].Value = model.GRBackGroudColor;
			array[8].Value = model.GRFontColor;
			array[9].Value = model.SysBackGroudColor;
			array[10].Value = model.SysFontColor;
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), array, null);
			if (single == null)
			{
				return 0;
			}
			return Convert.ToInt32(single);
		}

		// Token: 0x06000004 RID: 4 RVA: 0x0000228C File Offset: 0x0000048C
		public bool Update(DBSX_Config model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update DBSX_Config set ");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("IsRemindEnable=@IsRemindEnable,");
			stringBuilder.Append("RemindTimeSpan=@RemindTimeSpan,");
			stringBuilder.Append("WxConfigId=@WxConfigId,");
			stringBuilder.Append("XFBackGroudColor=@XFBackGroudColor,");
			stringBuilder.Append("XFFontColor=@XFFontColor,");
			stringBuilder.Append("GRBackGroudColor=@GRBackGroudColor,");
			stringBuilder.Append("GRFontColor=@GRFontColor,");
			stringBuilder.Append("SysBackGroudColor=@SysBackGroudColor,");
			stringBuilder.Append("SysFontColor=@SysFontColor");
			stringBuilder.Append(" where Id=@Id");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 50),
				new SqlParameter("@IsRemindEnable", SqlDbType.Bit, 1),
				new SqlParameter("@RemindTimeSpan", SqlDbType.Int, 4),
				new SqlParameter("@WxConfigId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@XFBackGroudColor", SqlDbType.NVarChar, 7),
				new SqlParameter("@XFFontColor", SqlDbType.NVarChar, 7),
				new SqlParameter("@GRBackGroudColor", SqlDbType.NVarChar, 7),
				new SqlParameter("@GRFontColor", SqlDbType.NVarChar, 7),
				new SqlParameter("@SysBackGroudColor", SqlDbType.NVarChar, 7),
				new SqlParameter("@SysFontColor", SqlDbType.NVarChar, 7),
				new SqlParameter("@Id", SqlDbType.Int, 4)
			};
			array[0].Value = model.ColumnId;
			array[1].Value = model.ColumnPath;
			array[2].Value = model.IsRemindEnable;
			array[3].Value = model.RemindTimeSpan;
			array[4].Value = model.WxConfigId;
			array[5].Value = model.XFBackGroudColor;
			array[6].Value = model.XFFontColor;
			array[7].Value = model.GRBackGroudColor;
			array[8].Value = model.GRFontColor;
			array[9].Value = model.SysBackGroudColor;
			array[10].Value = model.SysFontColor;
			array[11].Value = model.Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000005 RID: 5 RVA: 0x000024E0 File Offset: 0x000006E0
		public bool Delete(int Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from DBSX_Config ");
			stringBuilder.Append(" where Id=@Id");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.Int, 4)
			};
			array[0].Value = Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000006 RID: 6 RVA: 0x00002548 File Offset: 0x00000748
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from DBSX_Config ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000007 RID: 7 RVA: 0x00002594 File Offset: 0x00000794
		public DBSX_Config GetModel(int Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,ColumnId,ColumnPath,IsRemindEnable,RemindTimeSpan,WxConfigId,XFBackGroudColor,XFFontColor,GRBackGroudColor,GRFontColor,SysBackGroudColor,SysFontColor from DBSX_Config ");
			stringBuilder.Append(" where Id=@Id");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.Int, 4)
			};
			array[0].Value = Id;
			new DBSX_Config();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			return null;
		}

		// Token: 0x06000008 RID: 8 RVA: 0x00002634 File Offset: 0x00000834
		public DBSX_Config DataRowToModel(DataRow row)
		{
			DBSX_Config dbsx_Config = new DBSX_Config();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					dbsx_Config.Id = int.Parse(row["Id"].ToString());
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					dbsx_Config.ColumnId = new int?(int.Parse(row["ColumnId"].ToString()));
				}
				if (row["ColumnPath"] != null)
				{
					dbsx_Config.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["IsRemindEnable"] != null && row["IsRemindEnable"].ToString() != "")
				{
					if (row["IsRemindEnable"].ToString() == "1" || row["IsRemindEnable"].ToString().ToLower() == "true")
					{
						dbsx_Config.IsRemindEnable = true;
					}
					else
					{
						dbsx_Config.IsRemindEnable = false;
					}
				}
				if (row["RemindTimeSpan"] != null && row["RemindTimeSpan"].ToString() != "")
				{
					dbsx_Config.RemindTimeSpan = new int?(int.Parse(row["RemindTimeSpan"].ToString()));
				}
				if (row["WxConfigId"] != null && row["WxConfigId"].ToString() != "")
				{
					dbsx_Config.WxConfigId = new Guid(row["WxConfigId"].ToString());
				}
				if (row["XFBackGroudColor"] != null)
				{
					dbsx_Config.XFBackGroudColor = row["XFBackGroudColor"].ToString();
				}
				if (row["XFFontColor"] != null)
				{
					dbsx_Config.XFFontColor = row["XFFontColor"].ToString();
				}
				if (row["GRBackGroudColor"] != null)
				{
					dbsx_Config.GRBackGroudColor = row["GRBackGroudColor"].ToString();
				}
				if (row["GRFontColor"] != null)
				{
					dbsx_Config.GRFontColor = row["GRFontColor"].ToString();
				}
				if (row["SysBackGroudColor"] != null)
				{
					dbsx_Config.SysBackGroudColor = row["SysBackGroudColor"].ToString();
				}
				if (row["SysFontColor"] != null)
				{
					dbsx_Config.SysFontColor = row["SysFontColor"].ToString();
				}
			}
			return dbsx_Config;
		}

		// Token: 0x06000009 RID: 9 RVA: 0x000028D4 File Offset: 0x00000AD4
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,ColumnId,ColumnPath,IsRemindEnable,RemindTimeSpan,WxConfigId,XFBackGroudColor,XFFontColor,GRBackGroudColor,GRFontColor,SysBackGroudColor,SysFontColor ");
			stringBuilder.Append(" FROM DBSX_Config ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600000A RID: 10 RVA: 0x00002930 File Offset: 0x00000B30
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,ColumnId,ColumnPath,IsRemindEnable,RemindTimeSpan,WxConfigId,XFBackGroudColor,XFFontColor,GRBackGroudColor,GRFontColor,SysBackGroudColor,SysFontColor ");
			stringBuilder.Append(" FROM DBSX_Config ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600000B RID: 11 RVA: 0x000029C8 File Offset: 0x00000BC8
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM DBSX_Config ");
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

		// Token: 0x0600000C RID: 12 RVA: 0x00002A24 File Offset: 0x00000C24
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
			stringBuilder.Append(")AS Row, T.*  from DBSX_Config T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600000D RID: 13 RVA: 0x00002AD8 File Offset: 0x00000CD8
		public DBSX_Config GetModelByColumnId(int _columnid)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 * from DBSX_Config ");
			stringBuilder.Append(" where ColumnId=@ColumnId");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4)
			};
			array[0].Value = _columnid;
			new DBSX_Config();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			return null;
		}
	}
}
