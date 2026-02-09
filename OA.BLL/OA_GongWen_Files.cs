using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using OA.Model;
using YunEdu.DBUtility;

namespace OA.BLL
{
	// Token: 0x0200003A RID: 58
	public class OA_GongWen_Files
	{
		// Token: 0x0600030C RID: 780 RVA: 0x00035D48 File Offset: 0x00033F48
		public bool Exists(int FileID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from OA_GongWen_Files");
			stringBuilder.Append(" where FileID=@FileID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@FileID", SqlDbType.Int, 4)
			};
			array[0].Value = FileID;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x0600030D RID: 781 RVA: 0x00035DA8 File Offset: 0x00033FA8
		public int Add(OA_GongWen_Files model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into OA_GongWen_Files(");
			stringBuilder.Append("GongWenID,FileName,FilePath,Size,IsDelete,CreateTime,CreateUser)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@GongWenID,@FileName,@FilePath,@Size,@IsDelete,@CreateTime,@CreateUser)");
			stringBuilder.Append(";select @@IDENTITY");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@GongWenID", SqlDbType.Int, 4),
				new SqlParameter("@FileName", SqlDbType.NVarChar, 50),
				new SqlParameter("@FilePath", SqlDbType.VarChar, 255),
				new SqlParameter("@Size", SqlDbType.Int, 4),
				new SqlParameter("@IsDelete", SqlDbType.Bit, 1),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@CreateUser", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.GongWenID;
			array[1].Value = model.FileName;
			array[2].Value = model.FilePath;
			array[3].Value = model.Size;
			array[4].Value = model.IsDelete;
			array[5].Value = model.CreateTime;
			array[6].Value = model.CreateUser;
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), array, null);
			if (single == null)
			{
				return 0;
			}
			return Convert.ToInt32(single);
		}

		// Token: 0x0600030E RID: 782 RVA: 0x00035F08 File Offset: 0x00034108
		public bool Update(OA_GongWen_Files model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update OA_GongWen_Files set ");
			stringBuilder.Append("GongWenID=@GongWenID,");
			stringBuilder.Append("FileName=@FileName,");
			stringBuilder.Append("FilePath=@FilePath,");
			stringBuilder.Append("Size=@Size,");
			stringBuilder.Append("IsDelete=@IsDelete,");
			stringBuilder.Append("CreateTime=@CreateTime,");
			stringBuilder.Append("CreateUser=@CreateUser");
			stringBuilder.Append(" where FileID=@FileID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@GongWenID", SqlDbType.Int, 4),
				new SqlParameter("@FileName", SqlDbType.NVarChar, 50),
				new SqlParameter("@FilePath", SqlDbType.VarChar, 255),
				new SqlParameter("@Size", SqlDbType.Int, 4),
				new SqlParameter("@IsDelete", SqlDbType.Bit, 1),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@CreateUser", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@FileID", SqlDbType.Int, 4)
			};
			array[0].Value = model.GongWenID;
			array[1].Value = model.FileName;
			array[2].Value = model.FilePath;
			array[3].Value = model.Size;
			array[4].Value = model.IsDelete;
			array[5].Value = model.CreateTime;
			array[6].Value = model.CreateUser;
			array[7].Value = model.FileID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600030F RID: 783 RVA: 0x000360B4 File Offset: 0x000342B4
		public bool Delete(int FileID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from OA_GongWen_Files ");
			stringBuilder.Append(" where FileID=@FileID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@FileID", SqlDbType.Int, 4)
			};
			array[0].Value = FileID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000310 RID: 784 RVA: 0x0003611C File Offset: 0x0003431C
		public bool DeleteList(string FileIDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from OA_GongWen_Files ");
			stringBuilder.Append(" where FileID in (" + FileIDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000311 RID: 785 RVA: 0x00036168 File Offset: 0x00034368
		public OA_GongWen_Files GetModel(int FileID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 FileID,GongWenID,FileName,FilePath,Size,IsDelete,CreateTime,CreateUser from OA_GongWen_Files ");
			stringBuilder.Append(" where FileID=@FileID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@FileID", SqlDbType.Int, 4)
			};
			array[0].Value = FileID;
			new OA_GongWen_Files();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			return null;
		}

		// Token: 0x06000312 RID: 786 RVA: 0x00036208 File Offset: 0x00034408
		public OA_GongWen_Files DataRowToModel(DataRow row)
		{
			OA_GongWen_Files oa_GongWen_Files = new OA_GongWen_Files();
			if (row != null)
			{
				if (row["FileID"] != null && row["FileID"].ToString() != "")
				{
					oa_GongWen_Files.FileID = int.Parse(row["FileID"].ToString());
				}
				if (row["GongWenID"] != null && row["GongWenID"].ToString() != "")
				{
					oa_GongWen_Files.GongWenID = new int?(int.Parse(row["GongWenID"].ToString()));
				}
				if (row["FileName"] != null)
				{
					oa_GongWen_Files.FileName = row["FileName"].ToString();
				}
				if (row["FilePath"] != null)
				{
					oa_GongWen_Files.FilePath = row["FilePath"].ToString();
				}
				if (row["Size"] != null && row["Size"].ToString() != "")
				{
					oa_GongWen_Files.Size = new int?(int.Parse(row["Size"].ToString()));
				}
				if (row["IsDelete"] != null && row["IsDelete"].ToString() != "")
				{
					if (row["IsDelete"].ToString() == "1" || row["IsDelete"].ToString().ToLower() == "true")
					{
						oa_GongWen_Files.IsDelete = true;
					}
					else
					{
						oa_GongWen_Files.IsDelete = false;
					}
				}
				if (row["CreateTime"] != null && row["CreateTime"].ToString() != "")
				{
					oa_GongWen_Files.CreateTime = new DateTime?(DateTime.Parse(row["CreateTime"].ToString()));
				}
				if (row["CreateUser"] != null && row["CreateUser"].ToString() != "")
				{
					oa_GongWen_Files.CreateUser = new Guid(row["CreateUser"].ToString());
				}
			}
			return oa_GongWen_Files;
		}

		// Token: 0x06000313 RID: 787 RVA: 0x00036444 File Offset: 0x00034644
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select FileID,GongWenID,FileName,FilePath,Size,IsDelete,CreateTime,CreateUser ");
			stringBuilder.Append(" FROM OA_GongWen_Files ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000314 RID: 788 RVA: 0x000364A0 File Offset: 0x000346A0
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" FileID,GongWenID,FileName,FilePath,Size,IsDelete,CreateTime,CreateUser ");
			stringBuilder.Append(" FROM OA_GongWen_Files ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000315 RID: 789 RVA: 0x00036538 File Offset: 0x00034738
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM OA_GongWen_Files ");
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

		// Token: 0x06000316 RID: 790 RVA: 0x00036594 File Offset: 0x00034794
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
				stringBuilder.Append("order by T.FileID desc");
			}
			stringBuilder.Append(")AS Row, T.*  from OA_GongWen_Files T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000317 RID: 791 RVA: 0x00036648 File Offset: 0x00034848
		public List<OA_GongWen_Files> GetModelList(string strWhere)
		{
			DataSet list = this.GetList(strWhere);
			return this.DataTableToList(list.Tables[0]);
		}

		// Token: 0x06000318 RID: 792 RVA: 0x00036670 File Offset: 0x00034870
		public List<OA_GongWen_Files> DataTableToList(DataTable dt)
		{
			List<OA_GongWen_Files> list = new List<OA_GongWen_Files>();
			int count = dt.Rows.Count;
			if (count > 0)
			{
				for (int i = 0; i < count; i++)
				{
					OA_GongWen_Files oa_GongWen_Files = this.DataRowToModel(dt.Rows[i]);
					if (oa_GongWen_Files != null)
					{
						list.Add(oa_GongWen_Files);
					}
				}
			}
			return list;
		}
	}
}
