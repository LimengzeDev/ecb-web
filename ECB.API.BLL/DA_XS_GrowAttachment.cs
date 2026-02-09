using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ECB.API.Common;
using ECB.API.Model;

namespace ECB.API.BLL
{
	// Token: 0x0200000C RID: 12
	public class DA_XS_GrowAttachment
	{
		// Token: 0x060000F7 RID: 247 RVA: 0x00012740 File Offset: 0x00010940
		public bool Exists(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from DA_XS_GrowAttachment");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x060000F8 RID: 248 RVA: 0x000127A8 File Offset: 0x000109A8
		public bool Add(DA_XS_GrowAttachment model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into DA_XS_GrowAttachment(");
			stringBuilder.Append("ID,RelationId,SchoolColumnId,SchoolColumnPath,FilePath,FileName,UploadTime,FileType,SchoolYear,CreatorUserId,CreatorName)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@ID,@RelationId,@SchoolColumnId,@SchoolColumnPath,@FilePath,@FileName,@UploadTime,@FileType,@SchoolYear,@CreatorUserId,@CreatorName)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@RelationId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SchoolColumnId", SqlDbType.Int, 4),
				new SqlParameter("@SchoolColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@FilePath", SqlDbType.NVarChar, 255),
				new SqlParameter("@FileName", SqlDbType.NVarChar, 50),
				new SqlParameter("@UploadTime", SqlDbType.DateTime),
				new SqlParameter("@FileType", SqlDbType.Int, 4),
				new SqlParameter("@SchoolYear", SqlDbType.NVarChar, 10),
				new SqlParameter("@CreatorUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreatorName", SqlDbType.NVarChar, 50)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.RelationId;
			array[2].Value = model.SchoolColumnId;
			array[3].Value = model.SchoolColumnPath;
			array[4].Value = model.FilePath;
			array[5].Value = model.FileName;
			array[6].Value = model.UploadTime;
			array[7].Value = model.FileType;
			array[8].Value = model.SchoolYear;
			array[9].Value = model.CreatorUserId;
			array[10].Value = model.CreatorName;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060000F9 RID: 249 RVA: 0x000129A8 File Offset: 0x00010BA8
		public bool Update(DA_XS_GrowAttachment model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update DA_XS_GrowAttachment set ");
			stringBuilder.Append("RelationId=@RelationId,");
			stringBuilder.Append("SchoolColumnId=@SchoolColumnId,");
			stringBuilder.Append("SchoolColumnPath=@SchoolColumnPath,");
			stringBuilder.Append("FilePath=@FilePath,");
			stringBuilder.Append("FileName=@FileName,");
			stringBuilder.Append("UploadTime=@UploadTime,");
			stringBuilder.Append("FileType=@FileType,");
			stringBuilder.Append("SchoolYear=@SchoolYear,");
			stringBuilder.Append("CreatorUserId=@CreatorUserId,");
			stringBuilder.Append("CreatorName=@CreatorName");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@RelationId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SchoolColumnId", SqlDbType.Int, 4),
				new SqlParameter("@SchoolColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@FilePath", SqlDbType.NVarChar, 255),
				new SqlParameter("@FileName", SqlDbType.NVarChar, 50),
				new SqlParameter("@UploadTime", SqlDbType.DateTime),
				new SqlParameter("@FileType", SqlDbType.Int, 4),
				new SqlParameter("@SchoolYear", SqlDbType.NVarChar, 10),
				new SqlParameter("@CreatorUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreatorName", SqlDbType.NVarChar, 50),
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.RelationId;
			array[1].Value = model.SchoolColumnId;
			array[2].Value = model.SchoolColumnPath;
			array[3].Value = model.FilePath;
			array[4].Value = model.FileName;
			array[5].Value = model.UploadTime;
			array[6].Value = model.FileType;
			array[7].Value = model.SchoolYear;
			array[8].Value = model.CreatorUserId;
			array[9].Value = model.CreatorName;
			array[10].Value = model.ID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060000FA RID: 250 RVA: 0x00012C08 File Offset: 0x00010E08
		public bool Delete(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from DA_XS_GrowAttachment ");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060000FB RID: 251 RVA: 0x00012C88 File Offset: 0x00010E88
		public bool DeletebyRelationId(Guid RelationId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from DA_XS_GrowAttachment ");
			stringBuilder.Append(" where RelationId=@RelationId ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@RelationId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = RelationId;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060000FC RID: 252 RVA: 0x00012D08 File Offset: 0x00010F08
		public bool DeleteList(string IDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from DA_XS_GrowAttachment ");
			stringBuilder.Append(" where ID in (" + IDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x060000FD RID: 253 RVA: 0x00012D64 File Offset: 0x00010F64
		public DA_XS_GrowAttachment GetModel(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 ID,RelationId,SchoolColumnId,SchoolColumnPath,FilePath,FileName,UploadTime,FileType,SchoolYear,CreatorUserId,CreatorName from DA_XS_GrowAttachment ");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			DA_XS_GrowAttachment da_XS_GrowAttachment = new DA_XS_GrowAttachment();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			DA_XS_GrowAttachment result;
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

		// Token: 0x060000FE RID: 254 RVA: 0x00012E1C File Offset: 0x0001101C
		public DA_XS_GrowAttachment DataRowToModel(DataRow row)
		{
			DA_XS_GrowAttachment da_XS_GrowAttachment = new DA_XS_GrowAttachment();
			if (row != null)
			{
				if (row["ID"] != null && row["ID"].ToString() != "")
				{
					da_XS_GrowAttachment.ID = new Guid(row["ID"].ToString());
				}
				if (row["RelationId"] != null && row["RelationId"].ToString() != "")
				{
					da_XS_GrowAttachment.RelationId = new Guid(row["RelationId"].ToString());
				}
				if (row["SchoolColumnId"] != null && row["SchoolColumnId"].ToString() != "")
				{
					da_XS_GrowAttachment.SchoolColumnId = new int?(int.Parse(row["SchoolColumnId"].ToString()));
				}
				if (row["SchoolColumnPath"] != null)
				{
					da_XS_GrowAttachment.SchoolColumnPath = row["SchoolColumnPath"].ToString();
				}
				if (row["FilePath"] != null)
				{
					da_XS_GrowAttachment.FilePath = row["FilePath"].ToString();
				}
				if (row["FileName"] != null)
				{
					da_XS_GrowAttachment.FileName = row["FileName"].ToString();
				}
				if (row["UploadTime"] != null && row["UploadTime"].ToString() != "")
				{
					da_XS_GrowAttachment.UploadTime = new DateTime?(DateTime.Parse(row["UploadTime"].ToString()));
				}
				if (row["FileType"] != null && row["FileType"].ToString() != "")
				{
					da_XS_GrowAttachment.FileType = new int?(int.Parse(row["FileType"].ToString()));
				}
				if (row["SchoolYear"] != null)
				{
					da_XS_GrowAttachment.SchoolYear = row["SchoolYear"].ToString();
				}
				if (row["CreatorUserId"] != null && row["CreatorUserId"].ToString() != "")
				{
					da_XS_GrowAttachment.CreatorUserId = new Guid(row["CreatorUserId"].ToString());
				}
				if (row["CreatorName"] != null)
				{
					da_XS_GrowAttachment.CreatorName = row["CreatorName"].ToString();
				}
			}
			return da_XS_GrowAttachment;
		}

		// Token: 0x060000FF RID: 255 RVA: 0x00013108 File Offset: 0x00011308
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ID,RelationId,SchoolColumnId,SchoolColumnPath,FilePath,FileName,UploadTime,FileType,SchoolYear,CreatorUserId,CreatorName ");
			stringBuilder.Append(" FROM DA_XS_GrowAttachment ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000100 RID: 256 RVA: 0x00013170 File Offset: 0x00011370
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" ID,RelationId,SchoolColumnId,SchoolColumnPath,FilePath,FileName,UploadTime,FileType,SchoolYear,CreatorUserId,CreatorName ");
			stringBuilder.Append(" FROM DA_XS_GrowAttachment ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000101 RID: 257 RVA: 0x0001321C File Offset: 0x0001141C
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM DA_XS_GrowAttachment ");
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

		// Token: 0x06000102 RID: 258 RVA: 0x00013290 File Offset: 0x00011490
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
			stringBuilder.Append(")AS Row, T.*  from DA_XS_GrowAttachment T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000103 RID: 259 RVA: 0x00013354 File Offset: 0x00011554
		public DA_XS_GrowAttachment GetModelByRelationId(Guid RelationId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 ID,RelationId,SchoolColumnId,SchoolColumnPath,FilePath,FileName,UploadTime,FileType,SchoolYear,CreatorUserId,CreatorName from DA_XS_GrowAttachment ");
			stringBuilder.Append(" where RelationId=@RelationId ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@RelationId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = RelationId;
			DA_XS_GrowAttachment da_XS_GrowAttachment = new DA_XS_GrowAttachment();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			DA_XS_GrowAttachment result;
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

		// Token: 0x06000104 RID: 260 RVA: 0x0001340C File Offset: 0x0001160C
		public DataSet GetWorkList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select top 4 b.*,a.FileName,FilePath,FileType ");
			stringBuilder.Append(" FROM DA_XS_GrowAttachment a LEFT JOIN DA_XS_StudentWorks b  ON a.RelationId=b.ID ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}
	}
}
