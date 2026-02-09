using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YunEdu.DBUtility;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.SQLServerDAL
{
	// Token: 0x02000067 RID: 103
	public class YWDA_Project : IYWDA_Project
	{
		// Token: 0x06000596 RID: 1430 RVA: 0x0005FC24 File Offset: 0x0005DE24
		public int GetMaxId()
		{
			return DbHelperSQL.GetMaxID("ID", "YWDA_Project");
		}

		// Token: 0x06000597 RID: 1431 RVA: 0x0005FC48 File Offset: 0x0005DE48
		public bool Exists(int ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from YWDA_Project");
			stringBuilder.Append(" where ID=@ID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.Int, 4)
			};
			array[0].Value = ID;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000598 RID: 1432 RVA: 0x0005FCAC File Offset: 0x0005DEAC
		public int Add(YWDA_Project model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into YWDA_Project(");
			stringBuilder.Append("Name,ParentId,Path,Depth,ColumnId,ColumnPath,UploadFreq,IsAuto)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@Name,@ParentId,@Path,@Depth,@ColumnId,@ColumnPath,@UploadFreq,@IsAuto)");
			stringBuilder.Append(";select @@IDENTITY");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Name", SqlDbType.NVarChar, 100),
				new SqlParameter("@ParentId", SqlDbType.Int, 4),
				new SqlParameter("@Path", SqlDbType.NVarChar, 100),
				new SqlParameter("@Depth", SqlDbType.Int, 4),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@UploadFreq", SqlDbType.Int, 4),
				new SqlParameter("@IsAuto", SqlDbType.Bit, 1)
			};
			array[0].Value = model.Name;
			array[1].Value = model.ParentId;
			array[2].Value = model.Path;
			array[3].Value = model.Depth;
			array[4].Value = model.ColumnId;
			array[5].Value = model.ColumnPath;
			array[6].Value = model.UploadFreq;
			array[7].Value = model.IsAuto;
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

		// Token: 0x06000599 RID: 1433 RVA: 0x0005FE4C File Offset: 0x0005E04C
		public bool Update(YWDA_Project model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update YWDA_Project set ");
			stringBuilder.Append("Name=@Name,");
			stringBuilder.Append("ParentId=@ParentId,");
			stringBuilder.Append("Path=@Path,");
			stringBuilder.Append("Depth=@Depth,");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("UploadFreq=@UploadFreq,");
			stringBuilder.Append("IsAuto=@IsAuto");
			stringBuilder.Append(" where ID=@ID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Name", SqlDbType.NVarChar, 100),
				new SqlParameter("@ParentId", SqlDbType.Int, 4),
				new SqlParameter("@Path", SqlDbType.NVarChar, 100),
				new SqlParameter("@Depth", SqlDbType.Int, 4),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@UploadFreq", SqlDbType.Int, 4),
				new SqlParameter("@IsAuto", SqlDbType.Bit, 1),
				new SqlParameter("@ID", SqlDbType.Int, 4)
			};
			array[0].Value = model.Name;
			array[1].Value = model.ParentId;
			array[2].Value = model.Path;
			array[3].Value = model.Depth;
			array[4].Value = model.ColumnId;
			array[5].Value = model.ColumnPath;
			array[6].Value = model.UploadFreq;
			array[7].Value = model.IsAuto;
			array[8].Value = model.ID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600059A RID: 1434 RVA: 0x00060048 File Offset: 0x0005E248
		public bool Delete(int ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from YWDA_Project ");
			stringBuilder.Append(" where ID=@ID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.Int, 4)
			};
			array[0].Value = ID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600059B RID: 1435 RVA: 0x000600C4 File Offset: 0x0005E2C4
		public bool DeleteList(string IDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from YWDA_Project ");
			stringBuilder.Append(" where ID in (" + IDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x0600059C RID: 1436 RVA: 0x00060120 File Offset: 0x0005E320
		public YWDA_Project GetModel(int ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 ID,Name,ParentId,Path,Depth,ColumnId,ColumnPath,UploadFreq,IsAuto from YWDA_Project ");
			stringBuilder.Append(" where ID=@ID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.Int, 4)
			};
			array[0].Value = ID;
			YWDA_Project ywda_Project = new YWDA_Project();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			YWDA_Project result;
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

		// Token: 0x0600059D RID: 1437 RVA: 0x000601D8 File Offset: 0x0005E3D8
		public YWDA_Project DataRowToModel(DataRow row)
		{
			YWDA_Project ywda_Project = new YWDA_Project();
			if (row != null)
			{
				if (row["ID"] != null && row["ID"].ToString() != "")
				{
					ywda_Project.ID = int.Parse(row["ID"].ToString());
				}
				if (row["Name"] != null)
				{
					ywda_Project.Name = row["Name"].ToString();
				}
				if (row["ParentId"] != null && row["ParentId"].ToString() != "")
				{
					ywda_Project.ParentId = new int?(int.Parse(row["ParentId"].ToString()));
				}
				if (row["Path"] != null)
				{
					ywda_Project.Path = row["Path"].ToString();
				}
				if (row["Depth"] != null && row["Depth"].ToString() != "")
				{
					ywda_Project.Depth = new int?(int.Parse(row["Depth"].ToString()));
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					ywda_Project.ColumnId = new int?(int.Parse(row["ColumnId"].ToString()));
				}
				if (row["ColumnPath"] != null)
				{
					ywda_Project.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["UploadFreq"] != null && row["UploadFreq"].ToString() != "")
				{
					ywda_Project.UploadFreq = new int?(int.Parse(row["UploadFreq"].ToString()));
				}
				if (row["IsAuto"] != null && row["IsAuto"].ToString() != "")
				{
					if (row["IsAuto"].ToString() == "1" || row["IsAuto"].ToString().ToLower() == "true")
					{
						ywda_Project.IsAuto = true;
					}
					else
					{
						ywda_Project.IsAuto = false;
					}
				}
			}
			return ywda_Project;
		}

		// Token: 0x0600059E RID: 1438 RVA: 0x000604B4 File Offset: 0x0005E6B4
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ID,Name,ParentId,Path,Depth,ColumnId,ColumnPath,UploadFreq,IsAuto ");
			stringBuilder.Append(" FROM YWDA_Project ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600059F RID: 1439 RVA: 0x0006051C File Offset: 0x0005E71C
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" ID,Name,ParentId,Path,Depth,ColumnId,ColumnPath,UploadFreq,IsAuto ");
			stringBuilder.Append(" FROM YWDA_Project ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060005A0 RID: 1440 RVA: 0x000605C8 File Offset: 0x0005E7C8
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM YWDA_Project ");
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

		// Token: 0x060005A1 RID: 1441 RVA: 0x0006063C File Offset: 0x0005E83C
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
			stringBuilder.Append(")AS Row, T.*  from YWDA_Project T ");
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
