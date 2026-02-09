using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YunEdu.DBUtility;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.SQLServerDAL
{
	// Token: 0x02000043 RID: 67
	public class JK_Manages : IJK_Manages
	{
		// Token: 0x060003C7 RID: 967 RVA: 0x00043720 File Offset: 0x00041920
		public bool Exists(Guid JK_ID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@JK_ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = JK_ID;
			int num2;
			int num = DbHelperSQL.RunProcedure("UP_JK_Manages_Exists", array, out num2, null);
			return num == 1;
		}

		// Token: 0x060003C8 RID: 968 RVA: 0x00043784 File Offset: 0x00041984
		public bool Add(JK_Manages model)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@JK_ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@JK_Name", SqlDbType.NVarChar, 100),
				new SqlParameter("@JK_AreaId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@JK_NO", SqlDbType.NVarChar, 50),
				new SqlParameter("@JK_URL", SqlDbType.NVarChar, 500),
				new SqlParameter("@ManageName", SqlDbType.NVarChar, 50),
				new SqlParameter("@ManagePwd", SqlDbType.NVarChar, 100),
				new SqlParameter("@IsEnabled", SqlDbType.Bit, 1),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@CreateUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SortId", SqlDbType.Int, 4)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.JK_Name;
			array[2].Value = model.JK_AreaId;
			array[3].Value = model.JK_NO;
			array[4].Value = model.JK_URL;
			array[5].Value = model.ManageName;
			array[6].Value = model.ManagePwd;
			array[7].Value = model.IsEnabled;
			array[8].Value = model.ColumnId;
			array[9].Value = model.ColumnPath;
			array[10].Value = model.CreateTime;
			array[11].Value = model.CreateUserId;
			array[12].Value = model.SortId;
			int num;
			DbHelperSQL.RunProcedure("UP_JK_Manages_ADD", array, out num, null);
			return num > 0;
		}

		// Token: 0x060003C9 RID: 969 RVA: 0x00043988 File Offset: 0x00041B88
		public bool Update(int sortId, string JK_ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("UPDATE JK_Manages ");
			stringBuilder.Append(" set sortId = " + sortId + " ");
			stringBuilder.Append(" where JK_ID ='" + JK_ID + "' ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x060003CA RID: 970 RVA: 0x00043A00 File Offset: 0x00041C00
		public bool Update(JK_Manages model)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@JK_ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@JK_Name", SqlDbType.NVarChar, 100),
				new SqlParameter("@JK_AreaId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@JK_NO", SqlDbType.NVarChar, 50),
				new SqlParameter("@JK_URL", SqlDbType.NVarChar, 500),
				new SqlParameter("@ManageName", SqlDbType.NVarChar, 50),
				new SqlParameter("@ManagePwd", SqlDbType.NVarChar, 100),
				new SqlParameter("@IsEnabled", SqlDbType.Bit, 1),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@SortId", SqlDbType.Int, 4)
			};
			array[0].Value = model.JK_ID;
			array[1].Value = model.JK_Name;
			array[2].Value = model.JK_AreaId;
			array[3].Value = model.JK_NO;
			array[4].Value = model.JK_URL;
			array[5].Value = model.ManageName;
			array[6].Value = model.ManagePwd;
			array[7].Value = model.IsEnabled;
			array[8].Value = model.ColumnId;
			array[9].Value = model.ColumnPath;
			array[10].Value = model.SortId;
			DbHelperSQL.RunProcedure("UP_JK_Manages_Update", array, out num, null);
			return num > 0;
		}

		// Token: 0x060003CB RID: 971 RVA: 0x00043BBC File Offset: 0x00041DBC
		public bool Delete(Guid JK_ID)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@JK_ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = JK_ID;
			DbHelperSQL.RunProcedure("UP_JK_Manages_Delete", array, out num, null);
			return num > 0;
		}

		// Token: 0x060003CC RID: 972 RVA: 0x00043C1C File Offset: 0x00041E1C
		public bool DeleteList(string JK_IDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from JK_Manages ");
			stringBuilder.Append(" where JK_ID in (" + JK_IDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x060003CD RID: 973 RVA: 0x00043C78 File Offset: 0x00041E78
		public JK_Manages GetModel(Guid JK_ID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@JK_ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = JK_ID;
			JK_Manages jk_Manages = new JK_Manages();
			DataSet dataSet = DbHelperSQL.RunProcedure("UP_JK_Manages_GetModel", array, "ds", null);
			JK_Manages result;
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

		// Token: 0x060003CE RID: 974 RVA: 0x00043D14 File Offset: 0x00041F14
		public JK_Manages DataRowToModel(DataRow row)
		{
			JK_Manages jk_Manages = new JK_Manages();
			if (row != null)
			{
				if (row["JK_ID"] != null && row["JK_ID"].ToString() != "")
				{
					jk_Manages.JK_ID = new Guid(row["JK_ID"].ToString());
				}
				if (row["JK_Name"] != null)
				{
					jk_Manages.JK_Name = row["JK_Name"].ToString();
				}
				if (row["JK_AreaId"] != null && row["JK_AreaId"].ToString() != "")
				{
					jk_Manages.JK_AreaId = new Guid(row["JK_AreaId"].ToString());
				}
				if (row["JK_NO"] != null)
				{
					jk_Manages.JK_NO = row["JK_NO"].ToString();
				}
				if (row["JK_URL"] != null)
				{
					jk_Manages.JK_URL = row["JK_URL"].ToString();
				}
				if (row["ManageName"] != null)
				{
					jk_Manages.ManageName = row["ManageName"].ToString();
				}
				if (row["ManagePwd"] != null)
				{
					jk_Manages.ManagePwd = row["ManagePwd"].ToString();
				}
				if (row["IsEnabled"] != null && row["IsEnabled"].ToString() != "")
				{
					if (row["IsEnabled"].ToString() == "1" || row["IsEnabled"].ToString().ToLower() == "true")
					{
						jk_Manages.IsEnabled = true;
					}
					else
					{
						jk_Manages.IsEnabled = false;
					}
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					jk_Manages.ColumnId = new int?(int.Parse(row["ColumnId"].ToString()));
				}
				if (row["ColumnPath"] != null)
				{
					jk_Manages.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["CreateTime"] != null && row["CreateTime"].ToString() != "")
				{
					jk_Manages.CreateTime = new DateTime?(DateTime.Parse(row["CreateTime"].ToString()));
				}
				if (row["CreateUserId"] != null && row["CreateUserId"].ToString() != "")
				{
					jk_Manages.CreateUserId = new Guid(row["CreateUserId"].ToString());
				}
				if (row["SortId"] != null && row["SortId"].ToString() != "")
				{
					jk_Manages.SortId = int.Parse(row["SortId"].ToString());
				}
			}
			return jk_Manages;
		}

		// Token: 0x060003CF RID: 975 RVA: 0x000440B8 File Offset: 0x000422B8
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select JK_ID,JK_Name,JK_AreaId,JK_NO,JK_URL,ManageName,ManagePwd,IsEnabled,ColumnId,ColumnPath,CreateTime,CreateUserId,SortId ");
			stringBuilder.Append(" FROM JK_Manages ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060003D0 RID: 976 RVA: 0x00044120 File Offset: 0x00042320
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" JK_ID,JK_Name,JK_AreaId,JK_NO,JK_URL,ManageName,ManagePwd,IsEnabled,ColumnId,ColumnPath,CreateTime,CreateUserId,SortId ");
			stringBuilder.Append(" FROM JK_Manages ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060003D1 RID: 977 RVA: 0x000441CC File Offset: 0x000423CC
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM JK_Manages ");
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

		// Token: 0x060003D2 RID: 978 RVA: 0x00044240 File Offset: 0x00042440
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
				stringBuilder.Append("order by T.JK_ID desc");
			}
			stringBuilder.Append(")AS Row, T.*  from JK_Manages T ");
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
